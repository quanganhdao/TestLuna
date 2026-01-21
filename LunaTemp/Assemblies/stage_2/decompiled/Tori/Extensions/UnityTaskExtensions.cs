using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

namespace Tori.Extensions
{
	public static class UnityTaskExtensions
	{
		public static Task AsTask(this IEnumerator coroutine)
		{
			return UnityTask.FromCoroutine(coroutine);
		}

		public static async void Forget(this Task task)
		{
			try
			{
				await task;
			}
			catch (Exception ex2)
			{
				Exception ex = ex2;
				Debug.LogException(ex);
			}
		}

		public static async void Forget<T>(this Task<T> task)
		{
			try
			{
				await task;
			}
			catch (Exception ex2)
			{
				Exception ex = ex2;
				Debug.LogException(ex);
			}
		}

		public static Task ToTask(this AsyncOperation asyncOp)
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			asyncOp.completed += delegate
			{
				tcs.TrySetResult(true);
			};
			return tcs.Task;
		}

		public static Task ToTask(this AsyncOperation asyncOp, IProgress<float> progress)
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			UnityMainThreadDispatcher.Instance.StartCoroutine(WaitForAsyncOperationWithProgress(asyncOp, progress, tcs));
			return tcs.Task;
		}

		private static IEnumerator WaitForAsyncOperationWithProgress(AsyncOperation asyncOp, IProgress<float> progress, TaskCompletionSource<bool> tcs)
		{
			while (!asyncOp.isDone)
			{
				progress?.Report(asyncOp.progress);
				yield return null;
			}
			progress?.Report(1f);
			tcs.TrySetResult(true);
		}

		public static Task ToTask(this YieldInstruction yieldInstruction)
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			UnityMainThreadDispatcher.Instance.StartCoroutine(WaitForYieldInstruction(yieldInstruction, tcs));
			return tcs.Task;
		}

		private static IEnumerator WaitForYieldInstruction(YieldInstruction yieldInstruction, TaskCompletionSource<bool> tcs)
		{
			yield return yieldInstruction;
			tcs.TrySetResult(true);
		}

		public static Task ToTask(this CustomYieldInstruction customYield)
		{
			TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
			UnityMainThreadDispatcher.Instance.StartCoroutine(WaitForCustomYieldInstruction(customYield, tcs));
			return tcs.Task;
		}

		private static IEnumerator WaitForCustomYieldInstruction(CustomYieldInstruction customYield, TaskCompletionSource<bool> tcs)
		{
			yield return customYield;
			tcs.TrySetResult(true);
		}

		public static async Task<T> Timeout<T>(this Task<T> task, float seconds)
		{
			Task timeoutTask = UnityTask.WaitForSeconds(seconds);
			if (await Task.WhenAny(task, timeoutTask) == timeoutTask)
			{
				throw new TimeoutException($"Task timed out after {seconds} seconds");
			}
			return await task;
		}

		public static async Task Timeout(this Task task, float seconds)
		{
			Task timeoutTask = UnityTask.WaitForSeconds(seconds);
			if (await Task.WhenAny(task, timeoutTask) == timeoutTask)
			{
				throw new TimeoutException($"Task timed out after {seconds} seconds");
			}
			await task;
		}

		public static IEnumerator ToCoroutine(this Task task)
		{
			while (!task.IsCompleted)
			{
				yield return null;
			}
			if (task.IsFaulted)
			{
				throw task.Exception;
			}
		}

		public static IEnumerator ToCoroutine<T>(this Task<T> task, Action<T> onResult)
		{
			while (!task.IsCompleted)
			{
				yield return null;
			}
			if (task.IsFaulted)
			{
				throw task.Exception;
			}
			onResult?.Invoke(task.Result);
		}
	}
}
