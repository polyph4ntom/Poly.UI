using Poly.Events;
using UnityEngine;
using UnityEngine.UIElements;

namespace Poly.CommonUI
{
    [UxmlElement]
    public partial class VPolyExpandableButtonMenu : VisualElement
    {
        private readonly Button headerButton;
        private readonly VisualElement buttonsContainerContent;
        private bool isContentVisible = false;

        private readonly VisualElement buttonsContainer;

        public FPolyAction<VPolyExpandableButtonMenu> OnMenuClicked { get; } = new();
        
        public VPolyExpandableButtonMenu()
        {
            AddToClassList("poly-expandable-button-menu");

            buttonsContainer = new VisualElement
            {
                name = "buttons-container",
            };
            buttonsContainer.AddToClassList("poly-expandable-button-menu__container");
            buttonsContainer.pickingMode = PickingMode.Ignore;
            
            var buttonsContainerHeader = new VisualElement
            {
                name = "buttons-container-header",
            };
            buttonsContainerHeader.AddToClassList("poly-expandable-button-menu__container-header");
            buttonsContainerHeader.pickingMode = PickingMode.Ignore;
            
            buttonsContainerContent = new VisualElement
            {
                name = "buttons-container-content",
            };
            buttonsContainerContent.AddToClassList("poly-expandable-button-menu__container-content");
            buttonsContainerContent.pickingMode = PickingMode.Ignore;
            
            headerButton = new Button
            {
                name = "hearer-button",
            };
            headerButton.AddToClassList("poly-expandable-button-menu__switch");
            headerButton.pickingMode = PickingMode.Position;
            
            Add(buttonsContainer);
            buttonsContainer.Add(buttonsContainerHeader);
            
            buttonsContainerHeader.Add(headerButton);

            headerButton.clicked += () =>
            {
                OnMenuClicked.Broadcast(this);
                SwitchContentVisibility();
            };
        }
        
        public void SetHeaderButtonImage(Texture2D headerButtonTexture)
        {
            headerButton.style.backgroundImage = headerButtonTexture;
        }

        public void AddToContent(VisualElement element)
        {
            buttonsContainerContent.Add(element);
        }

        public void HideContent()
        {
            if (!isContentVisible)
            {
                return;
            }
            
            buttonsContainer.Remove(buttonsContainerContent);
            isContentVisible = false;
        }

        private void SwitchContentVisibility()
        {
            if (!isContentVisible)
            {
                buttonsContainer.Add(buttonsContainerContent);
                isContentVisible = true;
            }
            else
            {
                buttonsContainer.Remove(buttonsContainerContent);
                isContentVisible = false;
            }
        }
    }
}
