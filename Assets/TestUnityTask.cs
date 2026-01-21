// using System.Collections;
// using System.Threading.Tasks;
// using DG.Tweening;
// using Tori.Extensions;
// using UnityEngine;
// using UnityEngine.UI;

// public class TestUnityTask : MonoBehaviour
// {
// 	[Header("Test Objects")]
// 	[SerializeField] private Transform testObject;
// 	[SerializeField] private CanvasGroup canvasGroup;
// 	[SerializeField] private Image testImage;

// 	[Header("Settings")]
// 	[SerializeField] private Vector3 targetPosition = new Vector3(5, 0, 0);
// 	[SerializeField] private Vector3 targetScale = new Vector3(2, 2, 2);
// 	[SerializeField] private float duration = 1f;

// 	private void Start()
// 	{
// 		// Uncomment để test
// 		// TestAllFeatures().Forget();
// 	}

// 	[ContextMenu("Test All Features")]
// 	public void RunTestAll()
// 	{
// 		TestAllFeatures().Forget();
// 	}

// 	/// <summary>
// 	/// Test tất cả các tính năng
// 	/// </summary>
// 	private async Task TestAllFeatures()
// 	{
// 		Debug.Log("=== BẮT ĐẦU TEST ===");

// 		await TestDelay();
// 		await TestDOTweenMove();
// 		await TestDOTweenScale();
// 		await TestDOTweenFade();
// 		await TestSequence();
// 		await TestWaitUntil();
// 		await TestWhenAll();

// 		Debug.Log("=== HOÀN THÀNH TẤT CẢ TEST ===");
// 	}

// 	/// <summary>
// 	/// Test Delay - giống UniTask.Delay
// 	/// </summary>
// 	[ContextMenu("Test Delay")]
// 	public async Task TestDelay()
// 	{
// 		Debug.Log("[Delay] Bắt đầu chờ 1 giây...");
// 		await UnityTask.Delay(1000);
// 		Debug.Log("[Delay] Đã chờ xong 1 giây!");

// 		Debug.Log("[Delay] Chờ thêm 0.5 giây bằng WaitForSeconds...");
// 		await UnityTask.WaitForSeconds(0.5f);
// 		Debug.Log("[Delay] Hoàn thành!");
// 	}

// 	/// <summary>
// 	/// Test DOTween Move
// 	/// </summary>
// 	[ContextMenu("Test DOTween Move")]
// 	public async Task TestDOTweenMove()
// 	{
// 		if (testObject == null)
// 		{
// 			Debug.LogWarning("testObject is null!");
// 			return;
// 		}

// 		Vector3 originalPos = testObject.position;

// 		Debug.Log("[Move] Bắt đầu move đến target...");
// 		await testObject.DOMove(targetPosition, duration).SetEase(Ease.OutBack);
// 		Debug.Log("[Move] Đã đến target!");

// 		Debug.Log("[Move] Move về vị trí ban đầu...");
// 		await testObject.DOMove(originalPos, duration).SetEase(Ease.InOutSine);
// 		Debug.Log("[Move] Hoàn thành!");
// 	}

// 	/// <summary>
// 	/// Test DOTween Scale
// 	/// </summary>
// 	[ContextMenu("Test DOTween Scale")]
// 	public async Task TestDOTweenScale()
// 	{
// 		if (testObject == null)
// 		{
// 			Debug.LogWarning("testObject is null!");
// 			return;
// 		}

// 		Vector3 originalScale = testObject.localScale;

// 		Debug.Log("[Scale] Bắt đầu scale lên...");
// 		await testObject.DOScale(targetScale, duration).SetEase(Ease.OutElastic);
// 		Debug.Log("[Scale] Đã scale xong!");

// 		Debug.Log("[Scale] Scale về ban đầu...");
// 		await testObject.DOScale(originalScale, duration).SetEase(Ease.InOutQuad);
// 		Debug.Log("[Scale] Hoàn thành!");
// 	}

// 	/// <summary>
// 	/// Test DOTween Fade với CanvasGroup
// 	/// </summary>
// 	[ContextMenu("Test DOTween Fade")]
// 	public async Task TestDOTweenFade()
// 	{
// 		if (canvasGroup == null)
// 		{
// 			Debug.LogWarning("canvasGroup is null! Skipping fade test.");
// 			return;
// 		}

// 		Debug.Log("[Fade] Bắt đầu fade out...");
// 		await canvasGroup.DOFade(0f, duration);
// 		Debug.Log("[Fade] Đã fade out!");

// 		Debug.Log("[Fade] Fade in lại...");
// 		await canvasGroup.DOFade(1f, duration);
// 		Debug.Log("[Fade] Hoàn thành!");
// 	}

// 	/// <summary>
// 	/// Test DOTween Sequence
// 	/// </summary>
// 	[ContextMenu("Test DOTween Sequence")]
// 	public async Task TestSequence()
// 	{
// 		if (testObject == null)
// 		{
// 			Debug.LogWarning("testObject is null!");
// 			return;
// 		}

// 		Vector3 originalPos = testObject.position;
// 		Vector3 originalScale = testObject.localScale;

// 		Debug.Log("[Sequence] Bắt đầu chạy sequence...");

// 		var sequence = DOTween.Sequence()
// 			.Append(testObject.DOMove(targetPosition, duration * 0.5f))
// 			.Append(testObject.DOScale(targetScale, duration * 0.5f))
// 			.Append(testObject.DORotate(new Vector3(0, 180, 0), duration * 0.5f))
// 			.Append(testObject.DOMove(originalPos, duration * 0.5f))
// 			.Join(testObject.DOScale(originalScale, duration * 0.5f))
// 			.Join(testObject.DORotate(Vector3.zero, duration * 0.5f));

// 		await sequence;
// 		Debug.Log("[Sequence] Hoàn thành!");
// 	}

// 	/// <summary>
// 	/// Test WaitUntil
// 	/// </summary>
// 	[ContextMenu("Test WaitUntil")]
// 	public async Task TestWaitUntil()
// 	{
// 		Debug.Log("[WaitUntil] Chờ cho đến khi nhấn Space...");
// 		await UnityTask.WaitUntil(() => Input.GetKeyDown(KeyCode.Space));
// 		Debug.Log("[WaitUntil] Đã nhấn Space!");
// 	}

// 	/// <summary>
// 	/// Test WhenAll - chạy nhiều task song song
// 	/// </summary>
// 	[ContextMenu("Test WhenAll")]
// 	public async Task TestWhenAll()
// 	{
// 		if (testObject == null)
// 		{
// 			Debug.LogWarning("testObject is null!");
// 			return;
// 		}

// 		Debug.Log("[WhenAll] Chạy move + scale + rotate cùng lúc...");

// 		Vector3 originalPos = testObject.position;
// 		Vector3 originalScale = testObject.localScale;

// 		await Task.WhenAll(
// 			testObject.DOMove(targetPosition, duration).ToTask(),
// 			testObject.DOScale(targetScale, duration).ToTask(),
// 			testObject.DORotate(new Vector3(0, 360, 0), duration, RotateMode.FastBeyond360).ToTask()
// 		);

// 		Debug.Log("[WhenAll] Tất cả hoàn thành! Reset về ban đầu...");

// 		await Task.WhenAll(
// 			testObject.DOMove(originalPos, duration * 0.5f).ToTask(),
// 			testObject.DOScale(originalScale, duration * 0.5f).ToTask(),
// 			testObject.DORotate(Vector3.zero, duration * 0.5f).ToTask()
// 		);

// 		Debug.Log("[WhenAll] Hoàn thành!");
// 	}

// 	/// <summary>
// 	/// Test Punch effects
// 	/// </summary>
// 	[ContextMenu("Test Punch Effects")]
// 	public async Task TestPunchEffects()
// 	{
// 		if (testObject == null)
// 		{
// 			Debug.LogWarning("testObject is null!");
// 			return;
// 		}

// 		Debug.Log("[Punch] Punch Scale...");
// 		await testObject.DOPunchScale(Vector3.one * 0.5f, duration, 10, 1);

// 		Debug.Log("[Punch] Punch Position...");
// 		await testObject.DOPunchPosition(Vector3.up * 2f, duration, 10, 1);

// 		Debug.Log("[Punch] Punch Rotation...");
// 		await testObject.DOPunchRotation(new Vector3(0, 0, 30), duration, 10, 1);

// 		Debug.Log("[Punch] Hoàn thành!");
// 	}

// 	/// <summary>
// 	/// Test Shake effects
// 	/// </summary>
// 	[ContextMenu("Test Shake Effects")]
// 	public async Task TestShakeEffects()
// 	{
// 		if (testObject == null)
// 		{
// 			Debug.LogWarning("testObject is null!");
// 			return;
// 		}

// 		Debug.Log("[Shake] Shake Position...");
// 		await testObject.DOShakePosition(duration, 1f, 10, 90, false, true);

// 		Debug.Log("[Shake] Shake Rotation...");
// 		await testObject.DOShakeRotation(duration, 30f, 10, 90, true);

// 		Debug.Log("[Shake] Shake Scale...");
// 		await testObject.DOShakeScale(duration, 0.5f, 10, 90, true);

// 		Debug.Log("[Shake] Hoàn thành!");
// 	}

// 	/// <summary>
// 	/// Test Color Tween (nếu có Image)
// 	/// </summary>
// 	[ContextMenu("Test Color Tween")]
// 	public async Task TestColorTween()
// 	{
// 		if (testImage == null)
// 		{
// 			Debug.LogWarning("testImage is null! Skipping color test.");
// 			return;
// 		}

// 		Color originalColor = testImage.color;

// 		Debug.Log("[Color] Đổi màu sang đỏ...");
// 		await testImage.DOColor(Color.red, duration);

// 		Debug.Log("[Color] Đổi màu sang xanh lá...");
// 		await testImage.DOColor(Color.green, duration);

// 		Debug.Log("[Color] Đổi màu sang xanh dương...");
// 		await testImage.DOColor(Color.blue, duration);

// 		Debug.Log("[Color] Về màu ban đầu...");
// 		await testImage.DOColor(originalColor, duration);

// 		Debug.Log("[Color] Hoàn thành!");
// 	}

// 	/// <summary>
// 	/// Test kết hợp Delay và Tween
// 	/// </summary>
// 	[ContextMenu("Test Combined")]
// 	public async Task TestCombined()
// 	{
// 		if (testObject == null)
// 		{
// 			Debug.LogWarning("testObject is null!");
// 			return;
// 		}

// 		Debug.Log("[Combined] Bắt đầu chuỗi animation phức tạp...");

// 		// Move
// 		await testObject.DOMove(targetPosition, duration);

// 		// Chờ 0.5s
// 		await UnityTask.Delay(500);

// 		// Scale với bounce
// 		await testObject.DOScale(targetScale, duration).SetEase(Ease.OutBounce);

// 		// Chờ frame tiếp theo
// 		await UnityTask.NextFrame();

// 		// Rotate
// 		await testObject.DORotate(new Vector3(0, 180, 0), duration);

// 		// Chờ 1 frame
// 		await UnityTask.Yield();

// 		// Reset tất cả
// 		await Task.WhenAll(
// 			testObject.DOMove(Vector3.zero, duration * 0.5f).ToTask(),
// 			testObject.DOScale(Vector3.one, duration * 0.5f).ToTask(),
// 			testObject.DORotate(Vector3.zero, duration * 0.5f).ToTask()
// 		);

// 		Debug.Log("[Combined] Hoàn thành chuỗi animation!");
// 	}

// 	/// <summary>
// 	/// Test Timeout - tính năng mới với Task
// 	/// </summary>
// 	[ContextMenu("Test Timeout")]
// 	public async Task TestTimeout()
// 	{
// 		Debug.Log("[Timeout] Test timeout sau 2 giây nếu không nhấn Space...");

// 		try
// 		{
// 			await UnityTask.WaitUntil(() => Input.GetKeyDown(KeyCode.Space)).Timeout(2f);
// 			Debug.Log("[Timeout] Đã nhấn Space trước timeout!");
// 		}
// 		catch (System.TimeoutException)
// 		{
// 			Debug.Log("[Timeout] Đã timeout sau 2 giây!");
// 		}
// 	}

// 	/// <summary>
// 	/// Test convert từ Coroutine cũ sang Task
// 	/// </summary>
// 	[ContextMenu("Test Coroutine To Task")]
// 	public async Task TestCoroutineToTask()
// 	{
// 		Debug.Log("[CoroutineToTask] Chạy coroutine cũ bằng Task...");

// 		await OldStyleCoroutine().AsTask();

// 		Debug.Log("[CoroutineToTask] Hoàn thành!");
// 	}

// 	private IEnumerator OldStyleCoroutine()
// 	{
// 		Debug.Log("[OldCoroutine] Bắt đầu...");
// 		yield return new WaitForSeconds(1f);
// 		Debug.Log("[OldCoroutine] Sau 1 giây...");
// 		yield return new WaitForSeconds(0.5f);
// 		Debug.Log("[OldCoroutine] Kết thúc!");
// 	}

// 	/// <summary>
// 	/// Test WaitForEndOfFrame và WaitForFixedUpdate
// 	/// </summary>
// 	[ContextMenu("Test Frame Waits")]
// 	public async Task TestFrameWaits()
// 	{
// 		Debug.Log("[FrameWaits] Chờ end of frame...");
// 		await UnityTask.WaitForEndOfFrame();
// 		Debug.Log("[FrameWaits] Sau end of frame!");

// 		Debug.Log("[FrameWaits] Chờ fixed update...");
// 		await UnityTask.WaitForFixedUpdate();
// 		Debug.Log("[FrameWaits] Sau fixed update!");

// 		Debug.Log("[FrameWaits] Hoàn thành!");
// 	}
// }
