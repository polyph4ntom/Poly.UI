using System.Threading.Tasks;
using Poly.GameFramework.Core;
using UnityEngine;
using UnityEngine.UIElements;

namespace Poly.UI
{
    [RequireComponent(typeof(UIDocument))]
    public abstract class APolyView : APolyMonoBehaviour
    {
        public VisualElement Root { get; private set; }
        
        private readonly TaskCompletionSource<bool> isViewReady = new();
        protected UIDocument uiDocument;

        private void Start()
        {
            uiDocument = GetComponent<UIDocument>();
            Root = uiDocument.rootVisualElement;
            ConstructViewHierarchy();
            isViewReady.SetResult(true);
        }

        protected abstract void ConstructViewHierarchy();

        protected internal virtual async Task InitializePolyView<TView>(FPolyViewModel<TView> viewModel)
            where TView : APolyView

        {
            await isViewReady.Task;
        }

        protected internal virtual void OnPreShow()
        {
        }

        protected internal virtual void OnPostShow()
        {
            
        }

        protected internal virtual void OnPreHide()
        {
        }

        protected internal virtual void OnPostHide()
        {
            
        }
    }
}