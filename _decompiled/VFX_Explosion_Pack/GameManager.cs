using UnityEngine;

namespace VFX_Explosion_Pack;

public class GameManager : MonoBehaviour
{
	public TextMesh text_fx_name;

	public GameObject[] fx_prefabs;

	public int index_fx;

	private bool FOLLOW;

	private Transform Trail;

	private Ray ray;

	private RaycastHit2D ray_cast_hit;

	private void Start()
	{
		text_fx_name.text = "[" + (index_fx + 1) + "] " + fx_prefabs[index_fx].name;
	}

	private void Update()
	{
		TrailFollowMouse();
		if (Input.GetMouseButtonDown(0))
		{
			ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			ray_cast_hit = Physics2D.Raycast(new Vector2(ray.origin.x, ray.origin.y), new Vector2(0f, 0f));
			if ((bool)ray_cast_hit)
			{
				switch (ray_cast_hit.transform.name)
				{
				case "BG":
					if (index_fx != 21)
					{
						Object.Instantiate(fx_prefabs[index_fx], new Vector3(ray.origin.x, ray.origin.y, 0f), Quaternion.identity);
					}
					break;
				case "UI-arrow-right":
					ray_cast_hit.transform.SendMessage("Go");
					index_fx++;
					if (index_fx >= fx_prefabs.Length)
					{
						index_fx = 0;
					}
					text_fx_name.text = "[" + (index_fx + 1) + "] " + fx_prefabs[index_fx].name;
					if (index_fx == 21)
					{
						text_fx_name.text = "[21] Trail (Move mouse)";
						ray = Camera.main.ScreenPointToRay(Input.mousePosition);
						if (Trail == null)
						{
							GameObject gameObject2 = Object.Instantiate(fx_prefabs[21], new Vector3(ray.origin.x, ray.origin.y, 0f), Quaternion.identity);
							Trail = gameObject2.transform;
						}
						FOLLOW = true;
					}
					else
					{
						if (Trail != null)
						{
							Object.Destroy(Trail.gameObject);
							Trail = null;
						}
						FOLLOW = false;
					}
					break;
				case "UI-arrow-left":
					ray_cast_hit.transform.SendMessage("Go");
					index_fx--;
					if (index_fx <= -1)
					{
						index_fx = fx_prefabs.Length - 1;
					}
					text_fx_name.text = "[" + (index_fx + 1) + "] " + fx_prefabs[index_fx].name;
					if (index_fx == 21)
					{
						text_fx_name.text = "[21] Trail (Move mouse)";
						ray = Camera.main.ScreenPointToRay(Input.mousePosition);
						if (Trail == null)
						{
							GameObject gameObject = Object.Instantiate(fx_prefabs[21], new Vector3(ray.origin.x, ray.origin.y, 0f), Quaternion.identity);
							Trail = gameObject.transform;
						}
						FOLLOW = true;
					}
					else
					{
						if (Trail != null)
						{
							Object.Destroy(Trail.gameObject);
							Trail = null;
						}
						FOLLOW = false;
					}
					break;
				case "Instructions":
					Object.Destroy(ray_cast_hit.transform.gameObject);
					break;
				}
			}
		}
		if (Input.GetKeyDown("z") || Input.GetKeyDown("left"))
		{
			GameObject.Find("UI-arrow-left").SendMessage("Go");
			index_fx--;
			if (index_fx <= -1)
			{
				index_fx = fx_prefabs.Length - 1;
			}
			text_fx_name.text = "[" + (index_fx + 1) + "] " + fx_prefabs[index_fx].name;
			if (index_fx == 21)
			{
				text_fx_name.text = "[21] Trail (Move mouse)";
				ray = Camera.main.ScreenPointToRay(Input.mousePosition);
				if (Trail == null)
				{
					GameObject gameObject3 = Object.Instantiate(fx_prefabs[21], new Vector3(ray.origin.x, ray.origin.y, 0f), Quaternion.identity);
					Trail = gameObject3.transform;
				}
				FOLLOW = true;
			}
			else
			{
				if (Trail != null)
				{
					Object.Destroy(Trail.gameObject);
					Trail = null;
				}
				FOLLOW = false;
			}
		}
		if (Input.GetKeyDown("x") || Input.GetKeyDown("right"))
		{
			GameObject.Find("UI-arrow-right").SendMessage("Go");
			index_fx++;
			if (index_fx >= fx_prefabs.Length)
			{
				index_fx = 0;
			}
			text_fx_name.text = "[" + (index_fx + 1) + "] " + fx_prefabs[index_fx].name;
			if (index_fx == 21)
			{
				text_fx_name.text = "[21] Trail (Move mouse)";
				ray = Camera.main.ScreenPointToRay(Input.mousePosition);
				if (Trail == null)
				{
					GameObject gameObject4 = Object.Instantiate(fx_prefabs[21], new Vector3(ray.origin.x, ray.origin.y, 0f), Quaternion.identity);
					Trail = gameObject4.transform;
				}
				FOLLOW = true;
			}
			else
			{
				if (Trail != null)
				{
					Object.Destroy(Trail.gameObject);
					Trail = null;
				}
				FOLLOW = false;
			}
		}
		if (Input.GetKeyDown("space") && index_fx != 21)
		{
			Object.Instantiate(fx_prefabs[index_fx], new Vector3(0f, 0f, 0f), Quaternion.identity);
		}
	}

	private void TrailFollowMouse()
	{
		if (FOLLOW)
		{
			ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			Trail.position = new Vector3(ray.origin.x, ray.origin.y, 0f);
		}
	}
}
