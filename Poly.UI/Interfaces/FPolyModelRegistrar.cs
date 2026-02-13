using System.Threading.Tasks;
using Poly.Common;
using Poly.GameFramework.Core;
using Poly.Log;

namespace Poly.UI
{
	public abstract class FPolyModelRegistrar
	{
		public virtual Task RegisterModels(APolyWorldBase world, FPolyLocalPlayerBase localPlayer)
		{
			FPolyLog.Log("Poly.UI","Empty ModelRegistrar set. No UI will be displayed on request!");
			return Task.CompletedTask;
		}
	}
}