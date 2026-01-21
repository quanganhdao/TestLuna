using System.Threading.Tasks;
using DG.Tweening;

namespace Tori.Extensions
{
	public static class DOTweenTaskExtensions
	{
		public static Task ToTask(this Tween tween, bool completeIfKilled = false)
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			if (tween == null || !tween.IsActive())
			{
				tcs.TrySetResult(true);
				return tcs.Task;
			}
			tween.OnComplete(delegate
			{
				tcs.TrySetResult(true);
			});
			tween.OnKill(delegate
			{
				if (completeIfKilled)
				{
					tcs.TrySetResult(true);
				}
				else
				{
					tcs.TrySetCanceled();
				}
			});
			return tcs.Task;
		}

		public static TweenAwaiter GetAwaiter(this Tween tween)
		{
			return new TweenAwaiter(tween);
		}
	}
}
