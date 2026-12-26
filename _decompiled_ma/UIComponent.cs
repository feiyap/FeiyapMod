using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIComponent : MonoBehaviour
{
	public GameObject HP;

	public GameObject Barrier;

	public TextMeshProUGUI HPText;

	public GameObject BarrierTextObj;

	public TextMeshProUGUI BarrierText;

	public BattleChar MybChar;

	public GameObject CharImage;

	public Animator CharAni;

	public Shake CharShake;

	public CharShader Charshader;

	public GameObject EnemyUIObject;

	public GameObject BuffLayOut;

	public Image MyTurn;

	public Image MyTurnLine;

	public Animator BasicSkillCanvas;

	public GameObject ImpossibleHeal;

	public Image CharImage_Image;

	public Image HP_Image;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
