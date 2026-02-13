using System.Collections.Generic;
using Poly.Settings;
using UnityEngine;

namespace Poly.UI
{
    [System.Serializable]
    public class FPolyUIViewRegistry
    {
        [field: SerializeField] 
        public List<APolyView> Views { get; private set; }

        public bool TryToRetrieveView<TViewType>(out TViewType view) where TViewType : APolyView
        {
            foreach (var v in Views)
            {
                if (v.GetType() != typeof(TViewType))
                {
                    continue;
                }

                view = (TViewType) v;
                return true;
            }

            view = null;
            return false;
        }
    }
    
    [CreateAssetMenu(menuName = "Polyphantom/Settings/PolyUIViewRegistry")]
    public class OPolyUIViewRegistryAsset : OPolyDevSettingsAsset<FPolyUIViewRegistry> { }
}
