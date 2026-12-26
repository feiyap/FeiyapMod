using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class randomselfie : MonoBehaviour
{
	public SpriteRenderer Mainsprite;

	public List<Sprite> Randomsprite = new List<Sprite>();

	private void Start()
	{
		Mainsprite.sprite = Randomsprite.Random();
	}

	private void Update()
	{
	}
}
