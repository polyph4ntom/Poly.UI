using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Poly.CommonUI
{
    public enum ETabExpandButtonPosition
    {
        Top,
        Left,
        Right,
        Bottom
    }
    
    public class VPolyExpandableTab : VisualElement
    {
        public VPolyExpandableTab(ETabExpandButtonPosition expandButtonPosition, string label, Texture2D icon, float percentOffset)
        {
            switch (expandButtonPosition)
            {
                case ETabExpandButtonPosition.Top:
                    InitializeTopExpandDirection(label, icon, percentOffset);
                    break;
                case ETabExpandButtonPosition.Left:
                    break;
                case ETabExpandButtonPosition.Right:
                    break;
                case ETabExpandButtonPosition.Bottom:
                    InitializeBottomExpandDirection(label, icon, percentOffset);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void InitializeBottomExpandDirection(string label, Texture2D icon, float percentOffset)
        {
            AddToClassList("poly-expandable-tab__top");

            var content = new VisualElement
            {
                name = "content"
            };
            content.AddToClassList("poly-expandable-tab__content");
            
            var expandButton = new VisualElement
            {
                name = "expandButton"
            };
            expandButton.AddToClassList("poly-expandable-tab__button-bottom");
            expandButton.style.left = new StyleLength(new Length(percentOffset, LengthUnit.Percent));
            
            var tabIcon = new VisualElement
            {
                name = "tabIcon",
                style =
                {
                    backgroundImage = icon
                }
            };
            tabIcon.AddToClassList("poly-expandable-tab__tab-icon");

            var tabLabel = new Label
            {
                name = "tabLabel",
                text = label
            };
            tabLabel.AddToClassList("poly-expandable-tab__tab-label");
            
            expandButton.Add(tabIcon);
            expandButton.Add(tabLabel);
            
            Add(content);
            Add(expandButton);
        }
        
        private void InitializeTopExpandDirection(string label, Texture2D icon, float percentOffset)
        {
            AddToClassList("poly-expandable-tab__bottom");

            var content = new VisualElement
            {
                name = "content"
            };
            content.AddToClassList("poly-expandable-tab__content");
            
            var expandButton = new VisualElement
            {
                name = "expandButton"
            };
            expandButton.AddToClassList("poly-expandable-tab__button-top");
            expandButton.style.left = new StyleLength(new Length(percentOffset, LengthUnit.Percent));

            var tabIcon = new VisualElement
            {
                name = "tabIcon",
                style =
                {
                    backgroundImage = icon
                }
            };
            tabIcon.AddToClassList("poly-expandable-tab__tab-icon");

            var tabLabel = new Label
            {
                name = "tabLabel",
                text = label
            };
            tabLabel.AddToClassList("poly-expandable-tab__tab-label");
            
            expandButton.Add(tabIcon);
            expandButton.Add(tabLabel);
            Add(expandButton);
            Add(content);
        }
    }
}
