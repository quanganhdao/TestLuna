// using System;
// using System.Collections;
// using System.Collections.Generic;
// using System.Runtime.CompilerServices;
// using System.Threading;
// using System.Threading.Tasks;
// using DG.Tweening;
// using UnityEngine;

// #region UnityTask - Task-based utilities for Unity (Replacement for UniTask)

// /// <summary>
// /// A utility class that provides Task-based async operations for Unity.
// /// Usage: await UnityTask.Delay(1000);
// ///        await UnityTask.WaitForSeconds(1f);
// ///        await UnityTask.Yield();
// /// </summary>
// namespace Tori.Extensions
// {
// 	public static class UnityTask
// 	{
// 		// Cached completed task for compatibility with older .NET versions (Luna)
// 		private static readonly Task _completedTask = Task.FromResult(true);

// 		/// <summary>
// 		/// Creates a completed task
// 		/// </summary>
// 		public static Task CompletedTask => _completedTask;

// 		/// <summary>
// 		/// Delay for specified milliseconds
// 		/// </summary>
// 		public static Task Delay(int milliseconds, bool ignoreTimeScale = false, CancellationToken cancellationToken = default)
// 		{
// 			return DelayAsync(milliseconds / 1000f, ignoreTimeScale, cancellationToken);
// 		}

// 		/// <summary>
// 		/// Delay for specified TimeSpan
// 		/// </summary>
// 		public static Task Delay(TimeSpan timeSpan, bool ignoreTimeScale = false, CancellationToken cancellationToken = default)
// 		{
// 			return DelayAsync((float)timeSpan.TotalSeconds, ignoreTimeScale, cancellationToken);
// 		}

// 		/// <summary>
// 		/// Wait for seconds
// 		/// </summary>
// 		public static Task WaitForSeconds(float seconds, bool ignoreTimeScale = false, CancellationToken cancellationToken = default)
// 		{
// 			return DelayAsync(seconds, ignoreTimeScale, cancellationToken);
// 		}

// 		/// <summary>
// 		/// Wait until next frame
// 		/// </summary>
// 		public static Task Yield()
// 		{
// 			return YieldAsync();
// 		}

// 		/// <summary>
// 		/// Wait until next frame
// 		/// </summary>
// 		public static Task NextFrame()
// 		{
// 			return YieldAsync();
// 		}

// 		/// <summary>
// 		/// Wait until end of frame
// 		/// </summary>
// 		public static Task WaitForEndOfFrame()
// 		{
// 			return WaitForEndOfFrameAsync();
// 		}

// 		/// <summary>
// 		/// Wait until fixed update
// 		/// </summary>
// 		public static Task WaitForFixedUpdate()
// 		{
// 			return WaitForFixedUpdateAsync();
// 		}

// 		/// <summary>
// 		/// Wait until condition is true
// 		/// </summary>
// 		public static Task WaitUntil(Func<bool> condition, CancellationToken cancellationToken = default)
// 		{
// 			return WaitUntilAsync(condition, cancellationToken);
// 		}

// 		/// <summary>
// 		/// Wait while condition is true
// 		/// </summary>
// 		public static Task WaitWhile(Func<bool> condition, CancellationToken cancellationToken = default)
// 		{
// 			return WaitWhileAsync(condition, cancellationToken);
// 		}

// 		/// <summary>
// 		/// Wait until value changes
// 		/// </summary>
// 		public static Task WaitUntilValueChanged<T, U>(T target, Func<T, U> selector, CancellationToken cancellationToken = default) where T : class
// 		{
// 			return WaitUntilValueChangedAsync(target, selector, cancellationToken);
// 		}

// 		/// <summary>
// 		/// Run multiple tasks and wait for all to complete
// 		/// </summary>
// 		public static Task WhenAll(params Task[] tasks)
// 		{
// 			return Task.WhenAll(tasks);
// 		}

// 		/// <summary>
// 		/// Run multiple tasks and wait for any to complete
// 		/// </summary>
// 		public static Task<Task> WhenAny(params Task[] tasks)
// 		{
// 			return Task.WhenAny(tasks);
// 		}

// 		/// <summary>
// 		/// Create a task from an existing coroutine
// 		/// </summary>
// 		public static Task FromCoroutine(IEnumerator coroutine)
// 		{
// 			return CoroutineToTaskAsync(coroutine);
// 		}

// 		/// <summary>
// 		/// Create a task from an Action (runs on main thread)
// 		/// </summary>
// 		public static Task Run(Action action)
// 		{
// 			var tcs = new TaskCompletionSource<bool>();
// 			UnityMainThreadDispatcher.Instance.Enqueue(() =>
// 			{
// 				try
// 				{
// 					action?.Invoke();
// 					tcs.SetResult(true);
// 				}
// 				catch (Exception ex)
// 				{
// 					tcs.SetException(ex);
// 				}
// 			});
// 			return tcs.Task;
// 		}

// 		/// <summary>
// 		/// Create a completed task with result
// 		/// </summary>
// 		public static Task<T> FromResult<T>(T result) => Task.FromResult(result);

// 		#region Async Implementations

// 		private static Task DelayAsync(float seconds, bool ignoreTimeScale, CancellationToken cancellationToken)
// 		{
// 			var tcs = new TaskCompletionSource<bool>();
// 			UnityMainThreadDispatcher.Instance.StartCoroutine(DelayCoroutine(seconds, ignoreTimeScale, cancellationToken, tcs));
// 			return tcs.Task;
// 		}

// 		private static IEnumerator DelayCoroutine(float seconds, bool ignoreTimeScale, CancellationToken cancellationToken, TaskCompletionSource<bool> tcs)
// 		{
// 			if (ignoreTimeScale)
// 			{
// 				float elapsed = 0f;
// 				while (elapsed < seconds)
// 				{
// 					if (cancellationToken.IsCancellationRequested)
// 					{
// 						tcs.TrySetCanceled();
// 						yield break;
// 					}
// 					elapsed += Time.unscaledDeltaTime;
// 					yield return null;
// 				}
// 			}
// 			else
// 			{
// 				float elapsed = 0f;
// 				while (elapsed < seconds)
// 				{
// 					if (cancellationToken.IsCancellationRequested)
// 					{
// 						tcs.TrySetCanceled();
// 						yield break;
// 					}
// 					elapsed += Time.deltaTime;
// 					yield return null;
// 				}
// 			}
// 			tcs.TrySetResult(true);
// 		}

// 		private static Task YieldAsync()
// 		{
// 			var tcs = new TaskCompletionSource<bool>();
// 			UnityMainThreadDispatcher.Instance.StartCoroutine(YieldCoroutine(tcs));
// 			return tcs.Task;
// 		}

// 		private static IEnumerator YieldCoroutine(TaskCompletionSource<bool> tcs)
// 		{
// 			yield return null;
// 			tcs.TrySetResult(true);
// 		}

// 		private static Task WaitForEndOfFrameAsync()
// 		{
// 			var tcs = new TaskCompletionSource<bool>();
// 			UnityMainThreadDispatcher.Instance.StartCoroutine(WaitForEndOfFrameCoroutine(tcs));
// 			return tcs.Task;
// 		}

// 		private static IEnumerator WaitForEndOfFrameCoroutine(TaskCompletionSource<bool> tcs)
// 		{
// 			yield return new WaitForEndOfFrame();
// 			tcs.TrySetResult(true);
// 		}

// 		private static Task WaitForFixedUpdateAsync()
// 		{
// 			var tcs = new TaskCompletionSource<bool>();
// 			UnityMainThreadDispatcher.Instance.StartCoroutine(WaitForFixedUpdateCoroutine(tcs));
// 			return tcs.Task;
// 		}

// 		private static IEnumerator WaitForFixedUpdateCoroutine(TaskCompletionSource<bool> tcs)
// 		{
// 			yield return new WaitForFixedUpdate();
// 			tcs.TrySetResult(true);
// 		}

// 		private static Task WaitUntilAsync(Func<bool> condition, CancellationToken cancellationToken)
// 		{
// 			var tcs = new TaskCompletionSource<bool>();
// 			UnityMainThreadDispatcher.Instance.StartCoroutine(WaitUntilCoroutine(condition, cancellationToken, tcs));
// 			return tcs.Task;
// 		}

// 		private static IEnumerator WaitUntilCoroutine(Func<bool> condition, CancellationToken cancellationToken, TaskCompletionSource<bool> tcs)
// 		{
// 			while (!condition())
// 			{
// 				if (cancellationToken.IsCancellationRequested)
// 				{
// 					tcs.TrySetCanceled();
// 					yield break;
// 				}
// 				yield return null;
// 			}
// 			tcs.TrySetResult(true);
// 		}

// 		private static Task WaitWhileAsync(Func<bool> condition, CancellationToken cancellationToken)
// 		{
// 			var tcs = new TaskCompletionSource<bool>();
// 			UnityMainThreadDispatcher.Instance.StartCoroutine(WaitWhileCoroutine(condition, cancellationToken, tcs));
// 			return tcs.Task;
// 		}

// 		private static IEnumerator WaitWhileCoroutine(Func<bool> condition, CancellationToken cancellationToken, TaskCompletionSource<bool> tcs)
// 		{
// 			while (condition())
// 			{
// 				if (cancellationToken.IsCancellationRequested)
// 				{
// 					tcs.TrySetCanceled();
// 					yield break;
// 				}
// 				yield return null;
// 			}
// 			tcs.TrySetResult(true);
// 		}

// 		private static Task WaitUntilValueChangedAsync<T, U>(T target, Func<T, U> selector, CancellationToken cancellationToken) where T : class
// 		{
// 			var tcs = new TaskCompletionSource<bool>();
// 			UnityMainThreadDispatcher.Instance.StartCoroutine(WaitUntilValueChangedCoroutine(target, selector, cancellationToken, tcs));
// 			return tcs.Task;
// 		}

// 		private static IEnumerator WaitUntilValueChangedCoroutine<T, U>(T target, Func<T, U> selector, CancellationToken cancellationToken, TaskCompletionSource<bool> tcs) where T : class
// 		{
// 			if (target == null)
// 			{
// 				tcs.TrySetResult(true);
// 				yield break;
// 			}
// 			U initialValue = selector(target);
// 			while (target != null && Equals(selector(target), initialValue))
// 			{
// 				if (cancellationToken.IsCancellationRequested)
// 				{
// 					tcs.TrySetCanceled();
// 					yield break;
// 				}
// 				yield return null;
// 			}
// 			tcs.TrySetResult(true);
// 		}

// 		private static Task CoroutineToTaskAsync(IEnumerator coroutine)
// 		{
// 			var tcs = new TaskCompletionSource<bool>();
// 			UnityMainThreadDispatcher.Instance.StartCoroutine(CoroutineWrapper(coroutine, tcs));
// 			return tcs.Task;
// 		}

// 		private static IEnumerator CoroutineWrapper(IEnumerator coroutine, TaskCompletionSource<bool> tcs)
// 		{
// 			yield return coroutine;
// 			tcs.TrySetResult(true);
// 		}

// 		#endregion
// 	}

// #endregion

// 	#region UnityMainThreadDispatcher - Singleton MonoBehaviour to run coroutines and dispatch to main thread

// 	public class UnityMainThreadDispatcher : MonoBehaviour
// 	{
// 		private static UnityMainThreadDispatcher _instance;
// 		private readonly Queue<Action> _executionQueue = new Queue<Action>();

// 		public static UnityMainThreadDispatcher Instance
// 		{
// 			get
// 			{
// 				if (_instance == null)
// 				{
// 					var go = new GameObject("[UnityMainThreadDispatcher]");
// 					_instance = go.AddComponent<UnityMainThreadDispatcher>();
// 					DontDestroyOnLoad(go);
// 				}
// 				return _instance;
// 			}
// 		}

// 		private void Awake()
// 		{
// 			if (_instance != null && _instance != this)
// 			{
// 				Destroy(gameObject);
// 				return;
// 			}
// 			_instance = this;
// 		}

// 		private void Update()
// 		{
// 			lock (_executionQueue)
// 			{
// 				while (_executionQueue.Count > 0)
// 				{
// 					_executionQueue.Dequeue()?.Invoke();
// 				}
// 			}
// 		}

// 		public void Enqueue(Action action)
// 		{
// 			lock (_executionQueue)
// 			{
// 				_executionQueue.Enqueue(action);
// 			}
// 		}

// 		private void OnDestroy()
// 		{
// 			if (_instance == this)
// 				_instance = null;
// 		}
// 	}

// 	#endregion

// 	#region Extensions for Task

// 	public static class UnityTaskExtensions
// 	{
// 		/// <summary>
// 		/// Convert IEnumerator to Task (để await được coroutine cũ)
// 		/// </summary>
// 		public static Task AsTask(this IEnumerator coroutine)
// 		{
// 			return UnityTask.FromCoroutine(coroutine);
// 		}

// 		/// <summary>
// 		/// Fire and forget a Task (like UniTask.Forget)
// 		/// </summary>
// 		public static async void Forget(this Task task)
// 		{
// 			try
// 			{
// 				await task;
// 			}
// 			catch (Exception ex)
// 			{
// 				Debug.LogException(ex);
// 			}
// 		}

// 		/// <summary>
// 		/// Fire and forget a Task with result
// 		/// </summary>
// 		public static async void Forget<T>(this Task<T> task)
// 		{
// 			try
// 			{
// 				await task;
// 			}
// 			catch (Exception ex)
// 			{
// 				Debug.LogException(ex);
// 			}
// 		}

// 		/// <summary>
// 		/// Convert AsyncOperation to Task
// 		/// </summary>
// 		public static Task ToTask(this AsyncOperation asyncOp)
// 		{
// 			var tcs = new TaskCompletionSource<bool>();
// 			asyncOp.completed += _ => tcs.TrySetResult(true);
// 			return tcs.Task;
// 		}

// 		/// <summary>
// 		/// Convert AsyncOperation to Task with progress callback
// 		/// </summary>
// 		public static Task ToTask(this AsyncOperation asyncOp, IProgress<float> progress)
// 		{
// 			var tcs = new TaskCompletionSource<bool>();
// 			UnityMainThreadDispatcher.Instance.StartCoroutine(WaitForAsyncOperationWithProgress(asyncOp, progress, tcs));
// 			return tcs.Task;
// 		}

// 		private static IEnumerator WaitForAsyncOperationWithProgress(AsyncOperation asyncOp, IProgress<float> progress, TaskCompletionSource<bool> tcs)
// 		{
// 			while (!asyncOp.isDone)
// 			{
// 				progress?.Report(asyncOp.progress);
// 				yield return null;
// 			}
// 			progress?.Report(1f);
// 			tcs.TrySetResult(true);
// 		}

// 		/// <summary>
// 		/// Convert YieldInstruction to Task
// 		/// </summary>
// 		public static Task ToTask(this YieldInstruction yieldInstruction)
// 		{
// 			var tcs = new TaskCompletionSource<bool>();
// 			UnityMainThreadDispatcher.Instance.StartCoroutine(WaitForYieldInstruction(yieldInstruction, tcs));
// 			return tcs.Task;
// 		}

// 		private static IEnumerator WaitForYieldInstruction(YieldInstruction yieldInstruction, TaskCompletionSource<bool> tcs)
// 		{
// 			yield return yieldInstruction;
// 			tcs.TrySetResult(true);
// 		}

// 		/// <summary>
// 		/// Convert CustomYieldInstruction to Task
// 		/// </summary>
// 		public static Task ToTask(this CustomYieldInstruction customYield)
// 		{
// 			var tcs = new TaskCompletionSource<bool>();
// 			UnityMainThreadDispatcher.Instance.StartCoroutine(WaitForCustomYieldInstruction(customYield, tcs));
// 			return tcs.Task;
// 		}

// 		private static IEnumerator WaitForCustomYieldInstruction(CustomYieldInstruction customYield, TaskCompletionSource<bool> tcs)
// 		{
// 			yield return customYield;
// 			tcs.TrySetResult(true);
// 		}

// 		/// <summary>
// 		/// Add timeout to a Task
// 		/// </summary>
// 		public static async Task<T> Timeout<T>(this Task<T> task, float seconds)
// 		{
// 			var timeoutTask = UnityTask.WaitForSeconds(seconds);
// 			var completedTask = await Task.WhenAny(task, timeoutTask);
// 			if (completedTask == timeoutTask)
// 			{
// 				throw new TimeoutException($"Task timed out after {seconds} seconds");
// 			}
// 			return await task;
// 		}

// 		/// <summary>
// 		/// Add timeout to a Task
// 		/// </summary>
// 		public static async Task Timeout(this Task task, float seconds)
// 		{
// 			var timeoutTask = UnityTask.WaitForSeconds(seconds);
// 			var completedTask = await Task.WhenAny(task, timeoutTask);
// 			if (completedTask == timeoutTask)
// 			{
// 				throw new TimeoutException($"Task timed out after {seconds} seconds");
// 			}
// 			await task;
// 		}

// 		/// <summary>
// 		/// Convert Task to Coroutine
// 		/// </summary>
// 		public static IEnumerator ToCoroutine(this Task task)
// 		{
// 			while (!task.IsCompleted)
// 			{
// 				yield return null;
// 			}
// 			if (task.IsFaulted)
// 			{
// 				throw task.Exception;
// 			}
// 		}

// 		/// <summary>
// 		/// Convert Task<T> to Coroutine with result callback
// 		/// </summary>
// 		public static IEnumerator ToCoroutine<T>(this Task<T> task, Action<T> onResult)
// 		{
// 			while (!task.IsCompleted)
// 			{
// 				yield return null;
// 			}
// 			if (task.IsFaulted)
// 			{
// 				throw task.Exception;
// 			}
// 			onResult?.Invoke(task.Result);
// 		}
// 	}

// 	#endregion

// 	#region DOTween Extensions

// 	public static class DOTweenTaskExtensions
// 	{
// 		/// <summary>
// 		/// Convert DOTween Tween to Task
// 		/// await transform.DOMove(target, 1f).ToTask();
// 		/// </summary>
// 		public static Task ToTask(this Tween tween, bool completeIfKilled = false)
// 		{
// 			var tcs = new TaskCompletionSource<bool>();

// 			if (tween == null || !tween.IsActive())
// 			{
// 				tcs.TrySetResult(true);
// 				return tcs.Task;
// 			}

// 			tween.OnComplete(() => tcs.TrySetResult(true));
// 			tween.OnKill(() =>
// 			{
// 				if (completeIfKilled)
// 				{
// 					tcs.TrySetResult(true);
// 				}
// 				else
// 				{
// 					tcs.TrySetCanceled();
// 				}
// 			});

// 			return tcs.Task;
// 		}

// 		/// <summary>
// 		/// Get awaiter for Tween - enables direct await on tween
// 		/// await transform.DOMove(target, 1f);
// 		/// Note: This returns a TaskAwaiter from ToTask() for Luna compatibility
// 		/// </summary>
// 		public static System.Runtime.CompilerServices.TaskAwaiter GetAwaiter(this Tween tween)
// 		{
// 			return tween.ToTask().GetAwaiter();
// 		}
// 	}

// 	#endregion
// }
