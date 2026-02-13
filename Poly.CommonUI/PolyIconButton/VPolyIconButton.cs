using Poly.Events;
using UnityEngine.UIElements;

namespace Poly.CommonUI
{
	[UxmlElement]
	public partial class VPolyIconButton : VisualElement
	{
		public Label Label { get; private set; }
		public VisualElement Icon { get; private set; }
		
		[UxmlAttribute]
		public string labelText = "BUTON_NAME_TMP";

		public FPolyAction OnClick { get; private set; } = new();

		public VPolyIconButton()
		{
			AddToClassList("poly-icon-button");

			Label = new Label()
			{
				name = "label",
				pickingMode = PickingMode.Ignore,
			};
			Label.AddToClassList("poly-icon-button__label");

			Icon = new VisualElement()
			{
				name = "icon",
				pickingMode = PickingMode.Ignore,
			};
			Icon.AddToClassList("poly-icon-button__icon");
			
			Add(Icon);
			Add(Label);

			RegisterCallback<AttachToPanelEvent>(evt =>
			{
				UpdateLabel();
			});
			
			this.AddManipulator(new Clickable(OnClick.Broadcast));
		}

		private void UpdateLabel()
		{
			Label.text = labelText;
		}

		public void FocusButton()
		{
			Icon.AddToClassList("poly-icon-button__icon_focused");
			Label.AddToClassList("poly-icon-button__label_focused");
		}

		public void UnfocusButton()
		{
			Icon.RemoveFromClassList("poly-icon-button__icon_focused");
			Label.RemoveFromClassList("poly-icon-button__label_focused");
		}
	}
}