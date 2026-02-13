using UnityEngine;
using UnityEngine.UIElements;

namespace Poly.CommonUI
{
    [UxmlElement]
    public partial class VPolySlider : VisualElement
    {
        private VisualElement fillElement;
        private TextElement textElement;
        
        public VPolySlider()
        {
            AddToClassList("poly-slider");

            var fillContainer = new VisualElement
            {
                name = "fill-container"
            };
            fillContainer.AddToClassList("poly-slider__fill-container");

            fillElement = new VisualElement
            {
                name = "fill-element"
            };
            fillElement.AddToClassList("poly-slider__fill-element");

            var textContainer = new VisualElement
            {
                name = "text-container"
            };
            textContainer.AddToClassList("poly-slider__text-container");

            textElement = new TextElement
            {
                name = "text-element",
                text = "LOADING 21.37%"
            };
            textElement.AddToClassList("poly-slider__text-element");

            textContainer.Add(textElement);
            fillContainer.Add(fillElement);
            Add(fillContainer);
            Add(textContainer);
        }

        public void SetFillAmount(float value)
        {
            fillElement.style.width = new StyleLength(new Length(value * 100f, LengthUnit.Percent));
        }

        public void SetText(string label, float value)
        {
            var floorVal = Mathf.Floor(value * 100f);
            textElement.text = $"{label} ({floorVal}%)";
        }
    }
}
