using Poly.Events;
using UnityEngine;
using UnityEngine.UIElements;

namespace Poly.UI
{
	public class FPolyButton
	{
		public Button Button { get; private set; }

		public FPolyAction OnClick { get; } = new();
		public FPolyAction OnHover { get; } = new();
    
		public FPolyButton(Button buttonElement, Sprite icon, string label = "")
		{
			Button = buttonElement;

			if (icon != null)
			{
				Button.style.backgroundImage = new StyleBackground(icon);
			}

			if (!string.IsNullOrEmpty(label))
			{
				Button.text = label;
			}

			buttonElement.RegisterCallback<PointerEnterEvent>(_ => OnHover.Broadcast());
			buttonElement.clicked += OnClick.Broadcast;
		}
	}
}
