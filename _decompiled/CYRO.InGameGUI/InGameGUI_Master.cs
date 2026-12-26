using UnityEngine;

namespace CYRO.InGameGUI;

public class InGameGUI_Master : MonoBehaviour
{
	public TimeToSpawn timeToSpawn;

	public MonoBehaviour _child;

	private MonoBehaviour selectedPrefab;

	public KeyCode openKey = KeyCode.T;

	private void Awake()
	{
		if (timeToSpawn == TimeToSpawn.Awake)
		{
			selectedPrefab = _child;
			selectedPrefab.enabled = true;
		}
	}

	private void Start()
	{
		if (timeToSpawn == TimeToSpawn.Start)
		{
			selectedPrefab = _child;
			selectedPrefab.enabled = true;
		}
	}

	private void OnEnable()
	{
		if (timeToSpawn == TimeToSpawn.OnEnable)
		{
			selectedPrefab = _child;
			selectedPrefab.enabled = true;
		}
	}

	private void Update()
	{
		if (Input.GetKeyUp(openKey))
		{
			selectedPrefab.enabled = !selectedPrefab.enabled;
		}
	}
}
