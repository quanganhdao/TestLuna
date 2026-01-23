using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class TestSliceSprites : MonoBehaviour
{
	[SerializeField] private Transform imageCOntainer;

	[SerializeField] private Sprite spriteToSlice;
	[SerializeField] private int width;
	[SerializeField] private int height;
	private void Start()
	{
		TestCut();
	}
	[ContextMenu("Test Cut")]
	public void TestCut()
	{
		_ = Cut();
	}

	public async Task Cut()
	{
		var sprites = await SpriteSliceUtility.SliceSpriteAsync(spriteToSlice, width, height);
		var childs = imageCOntainer.GetComponentsInChildren<Image>();

		for (int i = 0; i < childs.Length && i < sprites.Count; i++)
		{
			childs[i].sprite = sprites[i];
		}
	}

}