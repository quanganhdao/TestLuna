using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using DG.Tweening;

namespace Tori.Extensions
{
	public struct TweenAwaiter : INotifyCompletion
	{
		private readonly Tween _tween;

		private readonly TaskCompletionSource<bool> _tcs;

		public bool IsCompleted => _tween == null || !_tween.IsActive() || _tween.IsComplete() || _tcs.Task.IsCompleted;

		public TweenAwaiter(Tween tween)
		{
			_tween = tween;
			_tcs = new TaskCompletionSource<bool>();
			if (tween == null || !tween.IsActive() || tween.IsComplete())
			{
				_tcs.TrySetResult(true);
			}
		}

		public void GetResult()
		{
			if (_tcs.Task.IsFaulted)
			{
				throw _tcs.Task.Exception;
			}
		}

		public void OnCompleted(Action continuation)
		{
			if (_tween == null || !_tween.IsActive())
			{
				continuation?.Invoke();
				return;
			}
			TaskCompletionSource<bool> tcs = _tcs;
			_tween.OnComplete(delegate
			{
				tcs.TrySetResult(true);
				continuation?.Invoke();
			});
			_tween.OnKill(delegate
			{
				tcs.TrySetResult(true);
				continuation?.Invoke();
			});
		}
	}
}
