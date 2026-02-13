using System;
using System.Threading.Tasks;
using Poly.Common;
using Poly.GameFramework.Core;
using Poly.Log;
using Poly.Settings;
using UnityEngine;
using UnityEngine.UIElements;

namespace Poly.UI
{
    public abstract class FPolyViewModel
    {
        public abstract void ShowView();
        public abstract void HideView(long delay = 0);
    }

    public abstract class FPolyViewModel<TView> : FPolyViewModel
        where TView : APolyView
    {
        protected TView view;
        protected APolyWorldBase world;
        
        protected internal virtual async Task<bool> PrepareViewModel(APolyWorldBase polyWorld)
        {
            world = polyWorld;

            var registry = FPolyDevSettingsDatabase.Get<FPolyUIViewRegistry>();
            if (registry.TryToRetrieveView<TView>(out var viewToSpawn))
            { 
                view = polyWorld.SpawnObject(viewToSpawn); 
                
                try
                {
                    await view.InitializePolyView(this);
                    view.Root.style.display = new StyleEnum<DisplayStyle>(DisplayStyle.None);
                }
                catch (Exception e)
                {
                    FPolyLog.Error("Poly.UI", "Failed to initialize PolyView" + e);
                    throw;
                }
                
                PrepareViewModel_Internal(); 
                return true;
            }

            Debug.LogError($"There is no view associated with the {typeof(TView)} in the registry!");
            return false;
        }
        
         protected abstract void PrepareViewModel_Internal();
        
         public override void ShowView()
         {
             if (view.Root.style.display == new StyleEnum<DisplayStyle>(DisplayStyle.Flex))
             {
                 return;
             }
             
             view.OnPreShow();
             view.Root.style.display = new StyleEnum<DisplayStyle>(DisplayStyle.Flex);
             view.OnPostShow();
         }
        
         public override void HideView(long delay = 0)
         {
             if (view.Root.style.display == new StyleEnum<DisplayStyle>(DisplayStyle.None))
             {
                 return;
             }

             if (delay > 0)
             {
                 view.Root.schedule.Execute(() =>
                 {
                     view.OnPreHide();
                     view.Root.style.display = new StyleEnum<DisplayStyle>(DisplayStyle.None);
                     view.OnPostHide();
                 }).ExecuteLater(delay);
             }
             else
             {
                 view.OnPreHide();
                 view.Root.style.display = new StyleEnum<DisplayStyle>(DisplayStyle.None);
                 view.OnPostHide();
             }
         }
    }
}
