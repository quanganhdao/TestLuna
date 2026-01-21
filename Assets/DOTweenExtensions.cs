using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

/// <summary>
/// Task helper methods similar to Task but with additional utilities.
/// </summary>
public static class TaskEx
{
    private static TaskExRunner _runner;

    private static TaskExRunner Runner
    {
        get
        {
            if (_runner == null)
            {
                var go = new GameObject("[TaskExRunner]");
                GameObject.DontDestroyOnLoad(go);
                _runner = go.AddComponent<TaskExRunner>();
            }
            return _runner;
        }
    }

    /// <summary>
    /// Wait until a condition becomes true. Checks every frame.
    /// </summary>
    /// <param name="predicate">The condition to check</param>
    /// <returns>A Task that completes when the condition is true</returns>
    public static Task WaitUntil(Func<bool> predicate)
    {
        if (predicate())
        {
            return Task.FromResult(true);
        }

        var tcs = new TaskCompletionSource<bool>();
        Runner.AddCondition(predicate, tcs);
        return tcs.Task;
    }

    /// <summary>
    /// Wait while a condition is true. Checks every frame.
    /// </summary>
    /// <param name="predicate">The condition to check</param>
    /// <returns>A Task that completes when the condition becomes false</returns>
    public static Task WaitWhile(Func<bool> predicate)
    {
        return WaitUntil(() => !predicate());
    }

    /// <summary>
    /// Wait for a specified number of frames.
    /// </summary>
    /// <param name="frameCount">Number of frames to wait</param>
    /// <returns>A Task that completes after the specified frames</returns>
    public static Task WaitForFrames(int frameCount)
    {
        if (frameCount <= 0)
        {
            return Task.FromResult(true);
        }

        int targetFrame = Time.frameCount + frameCount;
        return WaitUntil(() => Time.frameCount >= targetFrame);
    }

    /// <summary>
    /// Wait for the next frame.
    /// </summary>
    /// <returns>A Task that completes on the next frame</returns>
    public static Task NextFrame()
    {
        return WaitForFrames(1);
    }

    /// <summary>
    /// Wait for end of current frame.
    /// </summary>
    /// <returns>A Task that completes at the end of the frame</returns>
    public static Task EndOfFrame()
    {
        var tcs = new TaskCompletionSource<bool>();
        Runner.AddEndOfFrame(tcs);
        return tcs.Task;
    }
}

/// <summary>
/// MonoBehaviour runner for frame-based task operations.
/// </summary>
public class TaskExRunner : MonoBehaviour
{
    private readonly List<(Func<bool> predicate, TaskCompletionSource<bool> tcs)> _conditions =
        new List<(Func<bool>, TaskCompletionSource<bool>)>();

    private readonly List<TaskCompletionSource<bool>> _endOfFrameList =
        new List<TaskCompletionSource<bool>>();

    public void AddCondition(Func<bool> predicate, TaskCompletionSource<bool> tcs)
    {
        _conditions.Add((predicate, tcs));
    }

    public void AddEndOfFrame(TaskCompletionSource<bool> tcs)
    {
        _endOfFrameList.Add(tcs);
        StartCoroutine(EndOfFrameCoroutine());
    }

    private IEnumerator EndOfFrameCoroutine()
    {
        yield return new WaitForEndOfFrame();

        for (int i = _endOfFrameList.Count - 1; i >= 0; i--)
        {
            _endOfFrameList[i].TrySetResult(true);
            _endOfFrameList.RemoveAt(i);
        }
    }

    private void Update()
    {
        for (int i = _conditions.Count - 1; i >= 0; i--)
        {
            var (predicate, tcs) = _conditions[i];

            try
            {
                if (predicate())
                {
                    tcs.TrySetResult(true);
                    _conditions.RemoveAt(i);
                }
            }
            catch (Exception ex)
            {
                tcs.TrySetException(ex);
                _conditions.RemoveAt(i);
            }
        }
    }
}

public static class DOTweenExtensions
{
    /// <summary>
    /// Extension method to await a Tween completion. Works with Luna Playable.
    /// </summary>
    /// <param name="tween">The tween to await</param>
    /// <returns>A Task that completes when the tween finishes</returns>
    public static Task AsTask(this Tween tween)
    {
        if (tween == null || !tween.IsActive())
        {
            return Task.FromResult(true);
        }

        var tcs = new TaskCompletionSource<bool>();

        tween.OnComplete(() => tcs.TrySetResult(true));
        tween.OnKill(() => tcs.TrySetResult(false));

        return tcs.Task;
    }

    /// <summary>
    /// Extension method to await a Sequence completion. Works with Luna Playable.
    /// </summary>
    /// <param name="sequence">The sequence to await</param>
    /// <returns>A Task that completes when the sequence finishes</returns>
    public static Task AsTask(this Sequence sequence)
    {
        if (sequence == null || !sequence.IsActive())
        {
            return Task.FromResult(true);
        }

        var tcs = new TaskCompletionSource<bool>();

        sequence.OnComplete(() => tcs.TrySetResult(true));
        sequence.OnKill(() => tcs.TrySetResult(false));

        return tcs.Task;
    }
}
