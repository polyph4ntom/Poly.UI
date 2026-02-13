using Poly.Events;
using UnityEngine;
using UnityEngine.UIElements;

namespace Poly.UI
{
	public class FPolySwitchableButton
	{
		public Button Button { get; private set; }

		public FPolyAction<bool> OnClick { get; } = new();
		public FPolyAction OnHover { get; } = new();
    
		private readonly Sprite onSprite;
		private readonly Sprite offSprite;
		private bool isButtonChecked;
    
		public FPolySwitchableButton(Button buttonElement, Sprite onIcon, Sprite offIcon, string label = "", bool isClicked = false)
		{
			Button = buttonElement;
			isButtonChecked = isClicked;

			if (onIcon != null && offIcon != null)
			{
				onSprite = onIcon;
				offSprite = offIcon;
				Button.style.backgroundImage = new StyleBackground(isButtonChecked ? offIcon : onIcon);
			}

			if (!string.IsNullOrEmpty(label))
			{
				buttonElement.text = label;
			}

			buttonElement.RegisterCallback<PointerEnterEvent>(_ => OnHover.Broadcast());
			buttonElement.clicked += OnButtonClicked;
		}

		private void OnButtonClicked()
		{
			isButtonChecked = !isButtonChecked;
			Button.style.backgroundImage = new StyleBackground(isButtonChecked ? offSprite : onSprite);
			OnClick.Broadcast(isButtonChecked);
		}
	}
}


