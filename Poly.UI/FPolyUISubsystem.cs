using System.Collections.Generic;
using System;
using System.Threading.Tasks;
using Poly.Common;
using Poly.GameFramework.Core;
using Poly.Log;

namespace Poly.UI
{
	public class FPolyUISubsystem : FPolyLocalPlayerSubsystem
	{
		private readonly Dictionary<Type, FPolyViewModel> viewModelsRegistry = new();

		public async Task RegisterViewModelWithView<TViewModel, TView>(APolyWorldBase world)
			where TView : APolyView
			where TViewModel : FPolyViewModel<TView>
		{
			var newViewModel = Activator.CreateInstance<TViewModel>();

			try
			{
				var result = await newViewModel.PrepareViewModel(world);
				if (!result)
				{
					FPolyLog.Error("Poly.UI", "View model you are trying to register doesn't match provided TView Type: " + typeof(TView).Name);
					return;
				}

				if (viewModelsRegistry.ContainsKey(typeof(TView)))
				{
					viewModelsRegistry[typeof(TView)] = newViewModel;
					return;
				}

				viewModelsRegistry.Add(typeof(TView), newViewModel);
			}
			catch (Exception e)
			{
				FPolyLog.Error("Poly.UI", "RegisterViewModelWithView failed: " + e);
				throw;
			}
		}
		
		public void ShowView<TView>() where TView : APolyView
		{
			if (viewModelsRegistry.TryGetValue(typeof(TView), out var viewModel))
			{
				viewModel.ShowView();
				return;
			}
		
			FPolyLog.Error("Poly.UI", "View you are trying to show doesn't exist");
		}
		
		public void HideView<TView>(long delay = 0) where TView : APolyView
		{
			if (viewModelsRegistry.TryGetValue(typeof(TView), out var viewModel))
			{
				viewModel.HideView(delay);
				return;
			}
		
			FPolyLog.Error("Poly.UI", "View you are trying to hide doesn't exist");
		}
	}
}