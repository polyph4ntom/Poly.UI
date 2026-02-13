using System.Collections.Generic;
using Poly.Events;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI.Poly.CommonUI
{
	[UxmlElement]
	public partial class VPolyTabbedMenu : VisualElement
	{
		private readonly TabView tabView;
		private Dictionary<string, Tab> registeredTabs = new();

		public FPolyAction<Tab> OnNewTabSelected { get; } = new();
		
		public VPolyTabbedMenu()
		{
			AddToClassList("poly-tabbed-menu");

			tabView = new TabView
			{
				name = "poly-tabbed-menu",
			};
			
			Add(tabView);
		}

		public Tab AddTab(Texture2D icon, string labelText)
		{
			var tab = new Tab($"{labelText}", icon)
			{
				name = "tab",
			};
			tab.selected += OnTabSelected;
			
			var scroll = new ScrollView
			{
				name = "buttons",
				mode = ScrollViewMode.Horizontal
			};
			scroll.AddToClassList("poly-tabbed-menu__scroll-entry");

			tab.Add(scroll);
			tabView.Add(tab);
			
			registeredTabs.Add(labelText, tab);

			return tab;
		}

		private void OnTabSelected(Tab tab)
		{
			OnNewTabSelected.Broadcast(tab);
		}
	}
}
