using System.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

public class TestUnityTask2 : MonoBehaviour
{
	[SerializeField] private Transform targetTransform;

	[ContextMenu("Test Tween Position")]
	public void TestTween()
	{
		Vector3 startPosition = targetTransform.position;
		Vector3 endPosition = startPosition + new Vector3(0, 5, 0);

		TweenTEst().ContinueWith(_ =>
		{
			Debug.Log("Tweening Completed");
		});
	}

	public async Task TweenTEst()
	{
		await targetTransform.DOPunchScale(new Vector3(1, 1, 1), 1.0f).AsTask();
		await targetTransform.DORotate(new Vector3(0, 180, 0), 2.0f).AsTask();
		await Task.Delay(1000);
		await targetTransform.DOMoveY(10, 3.0f).AsTask();
		transform.DOPunchScale(new Vector3(1, 1, 1), 1.0f).OnComplete(() =>
		{
			Debug.Log("Punch Scale Completed");
		});
	}
}