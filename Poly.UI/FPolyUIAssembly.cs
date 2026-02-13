using Poly.Settings;
using UnityEngine;

namespace Poly.UI
{
	public static class FPolyUIAssembly
	{
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
		public static void LoadAssembly()
		{
			FPolyDevSettingsDatabase.Register<FPolyUIViewRegistry>("SETTINGS_View");
		}
	}
}
