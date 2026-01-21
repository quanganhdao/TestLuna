using System;
using System.Collections.Generic;
using UnityEngine;

namespace Tori.Extensions
{
	public class UnityMainThreadDispatcher : MonoBehaviour
	{
		private static UnityMainThreadDispatcher _instance;

		private readonly Queue<Action> _executionQueue = new Queue<Action>();

		public static UnityMainThreadDispatcher Instance
		{
			get
			{
				if (_instance == null)
				{
					GameObject go = new GameObject("[UnityMainThreadDispatcher]");
					_instance = go.AddComponent<UnityMainThreadDispatcher>();
					UnityEngine.Object.DontDestroyOnLoad(go);
				}
				return _instance;
			}
		}

		private void Awake()
		{
			if (_instance != null && _instance != this)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
			else
			{
				_instance = this;
			}
		}

		private void Update()
		{
			lock (_executionQueue)
			{
				while (_executionQueue.Count > 0)
				{
					_executionQueue.Dequeue()?.Invoke();
				}
			}
		}

		public void Enqueue(Action action)
		{
			lock (_executionQueue)
			{
				_executionQueue.Enqueue(action);
			}
		}

		private void OnDestroy()
		{
			if (_instance == this)
			{
				_instance = null;
			}
		}
	}
}
