using UnityEngine;
using UnityEngine.UI;

public class ChapterTitle : MonoBehaviour
{
	private Text chapter;

	private Text title;

	private float chapterSize;

	private float titleSize;

	private float timer;

	private float maxTime = 3f;

	private float timeBeforeShrink = 3.5f;

	private void Start()
	{
		chapter = GameObject.Find("Chapter_text").GetComponent<Text>();
		title = GameObject.Find("Title_text").GetComponent<Text>();
		chapterSize = chapter.fontSize;
		titleSize = title.fontSize;
		timer = maxTime + timeBeforeShrink;
	}

	private void Update()
	{
		if (timer > 0.1f)
		{
			if (timer < maxTime)
			{
				int num = Mathf.FloorToInt(Mathf.Lerp(0f, chapterSize, timer / maxTime));
				if (chapter.fontSize != num)
				{
					chapter.fontSize = num;
				}
				num = Mathf.FloorToInt(Mathf.Lerp(0f, titleSize, timer / maxTime));
				if (title.fontSize != num)
				{
					title.fontSize = num;
				}
			}
			timer -= 1f * Time.deltaTime;
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
