using System;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace Tori.Extensions
{
	public static class UnityTask
	{
		private static readonly Task _completedTask = Task.FromResult(true);

		public static Task CompletedTask => _completedTask;

		public static Task Delay(int milliseconds, bool ignoreTimeScale = false, CancellationToken cancellationToken = default(CancellationToken))
		{
			return DelayAsync((float)milliseconds / 1000f, ignoreTimeScale, cancellationToken);
		}

		public static Task Delay(TimeSpan timeSpan, bool ignoreTimeScale = false, CancellationToken cancellationToken = default(CancellationToken))
		{
			return DelayAsync((float)timeSpan.TotalSeconds, ignoreTimeScale, cancellationToken);
		}

		public static Task WaitForSeconds(float seconds, bool ignoreTimeScale = false, CancellationToken cancellationToken = default(CancellationToken))
		{
			return DelayAsync(seconds, ignoreTimeScale, cancellationToken);
		}

		public static Task Yield()
		{
			return YieldAsync();
		}

		public static Task NextFrame()
		{
			return YieldAsync();
		}

		public static Task WaitForEndOfFrame()
		{
			return WaitForEndOfFrameAsync();
		}

		public static Task WaitForFixedUpdate()
		{
			return WaitForFixedUpdateAsync();
		}

		public static Task WaitUntil(Func<bool> condition, CancellationToken cancellationToken = default(CancellationToken))
		{
			return WaitUntilAsync(condition, cancellationToken);
		}

		public static Task WaitWhile(Func<bool> condition, CancellationToken cancellationToken = default(CancellationToken))
		{
			return WaitWhileAsync(condition, cancellationToken);
		}

		public static Task WaitUntilValueChanged<T, U>(T target, Func<T, U> selector, CancellationToken cancellationToken = default(CancellationToken)) where T : class
		{
			return WaitUntilValueChangedAsync(target, selector, cancellationToken);
		}

		public static Task WhenAll(params Task[] tasks)
		{
			return Task.WhenAll(tasks);
		}

		public static Task<Task> WhenAny(params Task[] tasks)
		{
			return Task.WhenAny(tasks);
		}

		public static Task FromCoroutine(IEnumerator coroutine)
		{
			return CoroutineToTaskAsync(coroutine);
		}

		public static Task Run(Action action)
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			UnityMainThreadDispatcher.Instance.Enqueue(delegate
			{
				try
				{
					action?.Invoke();
					tcs.SetResult(true);
				}
				catch (Exception exception)
				{
					tcs.SetException(exception);
				}
			});
			return tcs.Task;
		}

		public static Task<T> FromResult<T>(T result)
		{
			return Task.FromResult(result);
		}

		private static Task DelayAsync(float seconds, bool ignoreTimeScale, CancellationToken cancellationToken)
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			UnityMainThreadDispatcher.Instance.StartCoroutine(DelayCoroutine(seconds, ignoreTimeScale, cancellationToken, tcs));
			return tcs.Task;
		}

		private static IEnumerator DelayCoroutine(float seconds, bool ignoreTimeScale, CancellationToken cancellationToken, TaskCompletionSource<bool> tcs)
		{
			if (ignoreTimeScale)
			{
				float elapsed2 = 0f;
				while (elapsed2 < seconds)
				{
					if (cancellationToken.IsCancellationRequested)
					{
						tcs.TrySetCanceled();
						yield break;
					}
					elapsed2 += Time.unscaledDeltaTime;
					yield return null;
				}
			}
			else
			{
				float elapsed = 0f;
				while (elapsed < seconds)
				{
					if (cancellationToken.IsCancellationRequested)
					{
						tcs.TrySetCanceled();
						yield break;
					}
					elapsed += Time.deltaTime;
					yield return null;
				}
			}
			tcs.TrySetResult(true);
		}

		private static Task YieldAsync()
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			UnityMainThreadDispatcher.Instance.StartCoroutine(YieldCoroutine(tcs));
			return tcs.Task;
		}

		private static IEnumerator YieldCoroutine(TaskCompletionSource<bool> tcs)
		{
			yield return null;
			tcs.TrySetResult(true);
		}

		private static Task WaitForEndOfFrameAsync()
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			UnityMainThreadDispatcher.Instance.StartCoroutine(WaitForEndOfFrameCoroutine(tcs));
			return tcs.Task;
		}

		private static IEnumerator WaitForEndOfFrameCoroutine(TaskCompletionSource<bool> tcs)
		{
			yield return new WaitForEndOfFrame();
			tcs.TrySetResult(true);
		}

		private static Task WaitForFixedUpdateAsync()
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			UnityMainThreadDispatcher.Instance.StartCoroutine(WaitForFixedUpdateCoroutine(tcs));
			return tcs.Task;
		}

		private static IEnumerator WaitForFixedUpdateCoroutine(TaskCompletionSource<bool> tcs)
		{
			yield return new WaitForFixedUpdate();
			tcs.TrySetResult(true);
		}

		private static Task WaitUntilAsync(Func<bool> condition, CancellationToken cancellationToken)
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			UnityMainThreadDispatcher.Instance.StartCoroutine(WaitUntilCoroutine(condition, cancellationToken, tcs));
			return tcs.Task;
		}

		private static IEnumerator WaitUntilCoroutine(Func<bool> condition, CancellationToken cancellationToken, TaskCompletionSource<bool> tcs)
		{
			while (!condition())
			{
				if (cancellationToken.IsCancellationRequested)
				{
					tcs.TrySetCanceled();
					yield break;
				}
				yield return null;
			}
			tcs.TrySetResult(true);
		}

		private static Task WaitWhileAsync(Func<bool> condition, CancellationToken cancellationToken)
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			UnityMainThreadDispatcher.Instance.StartCoroutine(WaitWhileCoroutine(condition, cancellationToken, tcs));
			return tcs.Task;
		}

		private static IEnumerator WaitWhileCoroutine(Func<bool> condition, CancellationToken cancellationToken, TaskCompletionSource<bool> tcs)
		{
			while (condition())
			{
				if (cancellationToken.IsCancellationRequested)
				{
					tcs.TrySetCanceled();
					yield break;
				}
				yield return null;
			}
			tcs.TrySetResult(true);
		}

		private static Task WaitUntilValueChangedAsync<T, U>(T target, Func<T, U> selector, CancellationToken cancellationToken) where T : class
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			UnityMainThreadDispatcher.Instance.StartCoroutine(WaitUntilValueChangedCoroutine(target, selector, cancellationToken, tcs));
			return tcs.Task;
		}

		private static IEnumerator WaitUntilValueChangedCoroutine<T, U>(T target, Func<T, U> selector, CancellationToken cancellationToken, TaskCompletionSource<bool> tcs) where T : class
		{
			if (target == null)
			{
				tcs.TrySetResult(true);
				yield break;
			}
			U initialValue = selector(target);
			while (target != null && object.Equals(selector(target), initialValue))
			{
				if (cancellationToken.IsCancellationRequested)
				{
					tcs.TrySetCanceled();
					yield break;
				}
				yield return null;
			}
			tcs.TrySetResult(true);
		}

		private static Task CoroutineToTaskAsync(IEnumerator coroutine)
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			UnityMainThreadDispatcher.Instance.StartCoroutine(CoroutineWrapper(coroutine, tcs));
			return tcs.Task;
		}

		private static IEnumerator CoroutineWrapper(IEnumerator coroutine, TaskCompletionSource<bool> tcs)
		{
			yield return coroutine;
			tcs.TrySetResult(true);
		}
	}
}
