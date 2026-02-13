using UnityEngine.UIElements;

namespace Poly.CommonUI
{
    [UxmlElement]
    public partial class VPolyToggleRow : VisualElement
    {
        [UxmlAttribute] 
        public int toggleCount = 5;

        public VPolyToggleRow()
        {
            AddToClassList("poly-toggle-row");

            var leftArea = new VisualElement
            {
                name = "left-area",
            };
            leftArea.AddToClassList("poly-toggle-row__leftArea");

            var rightArea = new VisualElement
            {
                name = "right-area",
            };
            rightArea.AddToClassList("poly-toggle-row__rightArea");

            var label = new Label();
            label.text = "Poly";
            leftArea.Add(label);

            for (var i = 0; i < toggleCount; i++)
            {
                var toggle1 = new Toggle();
                rightArea.Add(toggle1);
            }
            
            Add(leftArea);
            Add(rightArea);
        }

    }
}
