using System.Collections.Generic;
using UnityEngine;

namespace GAP_ParticleSystemController;

[ExecuteInEditMode]
public class ParticleSystemController : MonoBehaviour
{
	public float size = 1f;

	public float speed = 1f;

	public float duration = 1f;

	public bool loop;

	public bool prewarm;

	public bool lights;

	public bool trails;

	public bool changeColor;

	public Color newMaxColor = new Color(0f, 0f, 0f, 1f);

	public Color newMinColor = new Color(0f, 0f, 0f, 1f);

	public List<GameObject> ParticleSystems = new List<GameObject>();

	public List<bool> ActiveParticleSystems = new List<bool>();

	private List<ParticleSystemOriginalSettings> psOriginalSettingsList = new List<ParticleSystemOriginalSettings>();

	public void UpdateParticleSystem()
	{
		for (int i = 0; i < ParticleSystems.Count; i++)
		{
			if (ActiveParticleSystems.Count == ParticleSystems.Count)
			{
				if (ActiveParticleSystems[i])
				{
					ParticleSystems[i].SetActive(value: true);
				}
				else
				{
					ParticleSystems[i].SetActive(value: false);
				}
				continue;
			}
			Debug.Log("Make sure the ActiveParticleSystems list has the same amount as the ParticleSystems list.");
			return;
		}
		if (ParticleSystems.Count > 0)
		{
			for (int j = 0; j < ParticleSystems.Count; j++)
			{
				ParticleSystem component = ParticleSystems[j].GetComponent<ParticleSystem>();
				if (component != null)
				{
					ParticleSystem.MainModule main = component.main;
					ParticleSystem.ShapeModule shape = component.shape;
					ParticleSystem.LightsModule lightsModule = component.lights;
					ParticleSystem.TrailModule trailModule = component.trails;
					ParticleSystem.ColorOverLifetimeModule colorOverLifetime = component.colorOverLifetime;
					ParticleSystem.MinMaxGradient minMaxGradient = colorOverLifetime.color;
					ParticleSystem.MinMaxGradient minMaxGradient2 = main.startColor;
					ParticleSystem.MinMaxCurve minMaxCurve = main.startSize;
					ParticleSystem.MinMaxCurve minMaxCurve2 = main.startSizeX;
					ParticleSystem.MinMaxCurve minMaxCurve3 = main.startSizeY;
					ParticleSystem.MinMaxCurve minMaxCurve4 = main.startSizeZ;
					ParticleSystem.MinMaxCurve minMaxCurve5 = main.startSpeed;
					ParticleSystem.MinMaxCurve minMaxCurve6 = main.startDelay;
					ParticleSystem.MinMaxCurve minMaxCurve7 = main.startLifetime;
					ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = component.velocityOverLifetime;
					ParticleSystem.MinMaxCurve minMaxCurve8 = velocityOverLifetime.x;
					ParticleSystem.MinMaxCurve minMaxCurve9 = velocityOverLifetime.y;
					ParticleSystem.MinMaxCurve minMaxCurve10 = velocityOverLifetime.z;
					Vector3 localPosition = ParticleSystems[j].transform.localPosition;
					if (!SaveParticleSystemScript.CheckExistingFile(base.gameObject))
					{
						ParticleSystemOriginalSettings item = new ParticleSystemOriginalSettings
						{
							_startColor = new SerializableMinMaxGradient(minMaxGradient2),
							_colorOverLifetimeC = new SerializableMinMaxGradient(minMaxGradient),
							_startSize = new SerializableMinMaxCurve(minMaxCurve),
							_startSizeX = new SerializableMinMaxCurve(minMaxCurve2),
							_startSizeY = new SerializableMinMaxCurve(minMaxCurve3),
							_startSizeZ = new SerializableMinMaxCurve(minMaxCurve4),
							_startSpeed = new SerializableMinMaxCurve(minMaxCurve5),
							_startDelay = new SerializableMinMaxCurve(minMaxCurve6),
							_startLifetime = new SerializableMinMaxCurve(minMaxCurve7),
							_velocityOverLifetimeX = new SerializableMinMaxCurve(minMaxCurve8),
							_velocityOverLifetimeY = new SerializableMinMaxCurve(minMaxCurve9),
							_velocityOverLifetimeZ = new SerializableMinMaxCurve(minMaxCurve10),
							_localPosition = new SerializableVector3(ParticleSystems[j].transform.localPosition),
							_duration = main.duration,
							_shapeRadius = shape.radius,
							_active = component.gameObject.activeSelf,
							_loop = main.loop,
							_prewarm = main.prewarm
						};
						psOriginalSettingsList.Add(item);
					}
					else
					{
						List<ParticleSystemOriginalSettings> list = new List<ParticleSystemOriginalSettings>();
						list = SaveParticleSystemScript.LoadVFX(base.gameObject);
						minMaxGradient2 = list[j]._startColor.GetMinMaxGradient();
						minMaxGradient = list[j]._colorOverLifetimeC.GetMinMaxGradient();
						minMaxCurve = list[j]._startSize.GetMinMaxCurve();
						minMaxCurve2 = list[j]._startSizeX.GetMinMaxCurve();
						minMaxCurve3 = list[j]._startSizeY.GetMinMaxCurve();
						minMaxCurve4 = list[j]._startSizeZ.GetMinMaxCurve();
						minMaxCurve5 = list[j]._startSpeed.GetMinMaxCurve();
						minMaxCurve6 = list[j]._startDelay.GetMinMaxCurve();
						minMaxCurve7 = list[j]._startLifetime.GetMinMaxCurve();
						minMaxCurve8 = list[j]._velocityOverLifetimeX.GetMinMaxCurve();
						minMaxCurve9 = list[j]._velocityOverLifetimeY.GetMinMaxCurve();
						minMaxCurve10 = list[j]._velocityOverLifetimeZ.GetMinMaxCurve();
						localPosition = list[j]._localPosition.GetVector3();
						main.duration = list[j]._duration;
						shape.radius = list[j]._shapeRadius;
						component.gameObject.SetActive(list[j]._active);
						loop = list[j]._loop;
						prewarm = list[j]._prewarm;
					}
					if (!main.loop)
					{
						main.loop = loop;
					}
					main.prewarm = prewarm;
					if (!lights && lightsModule.enabled)
					{
						lightsModule.enabled = false;
					}
					if (!trails && trailModule.enabled)
					{
						trailModule.enabled = false;
					}
					if (j > 0 && (localPosition.x != 0f || localPosition.y != 0f || localPosition.z != 0f))
					{
						localPosition.x *= size;
						localPosition.y *= size;
						localPosition.z *= size;
						ParticleSystems[j].transform.localPosition = localPosition;
					}
					if (duration != 1f)
					{
						main.duration *= duration;
					}
					if (main.startSize3D)
					{
						if (minMaxCurve.mode == ParticleSystemCurveMode.TwoConstants)
						{
							minMaxCurve2.constantMax *= size;
							minMaxCurve2.constantMin *= size;
							minMaxCurve3.constantMax *= size;
							minMaxCurve3.constantMin *= size;
							minMaxCurve4.constantMax *= size;
							minMaxCurve4.constantMin *= size;
						}
						else
						{
							minMaxCurve2.constant *= size;
							minMaxCurve3.constant *= size;
							minMaxCurve4.constant *= size;
						}
						main.startSizeX = minMaxCurve2;
						main.startSizeY = minMaxCurve3;
						main.startSizeZ = minMaxCurve4;
					}
					else
					{
						if (minMaxCurve.mode == ParticleSystemCurveMode.TwoConstants)
						{
							minMaxCurve.constantMax *= size;
							minMaxCurve.constantMin *= size;
						}
						else
						{
							minMaxCurve.constant *= size;
						}
						main.startSize = minMaxCurve;
					}
					if (minMaxCurve5.mode == ParticleSystemCurveMode.TwoConstants)
					{
						minMaxCurve5.constantMax *= size;
						minMaxCurve5.constantMin *= size;
						main.startSpeed = minMaxCurve5;
					}
					else
					{
						minMaxCurve5.constant *= size;
						main.startSpeed = minMaxCurve5;
					}
					if (minMaxCurve5.mode == ParticleSystemCurveMode.TwoConstants)
					{
						minMaxCurve5.constantMax *= speed;
						minMaxCurve5.constantMin *= speed;
						main.startSpeed = minMaxCurve5;
					}
					else
					{
						minMaxCurve5.constant *= speed;
						main.startSpeed = minMaxCurve5;
					}
					if (main.startLifetime.mode == ParticleSystemCurveMode.TwoConstants)
					{
						minMaxCurve7.constantMax *= 1f / speed;
						minMaxCurve7.constantMin *= 1f / speed;
						main.startLifetime = minMaxCurve7;
					}
					else
					{
						minMaxCurve7.constant *= 1f / speed;
						main.startLifetime = minMaxCurve7;
					}
					if (minMaxCurve6.mode == ParticleSystemCurveMode.TwoConstants)
					{
						minMaxCurve6.constantMax *= 1f / speed;
						minMaxCurve6.constantMin *= 1f / speed;
						main.startDelay = minMaxCurve6;
					}
					else
					{
						minMaxCurve6.constant *= 1f / speed;
						main.startDelay = minMaxCurve6;
					}
					if (velocityOverLifetime.enabled)
					{
						float num = 1f;
						if (size != 1f)
						{
							num = size;
						}
						if (speed != 1f)
						{
							num = speed;
						}
						if (size != 1f && speed != 1f)
						{
							num = (size + speed) / 2f;
						}
						if (velocityOverLifetime.x.mode == ParticleSystemCurveMode.TwoConstants)
						{
							minMaxCurve8.constantMax *= num;
							minMaxCurve8.constantMin *= num;
							minMaxCurve9.constantMax *= num;
							minMaxCurve9.constantMin *= num;
							minMaxCurve10.constantMax *= num;
							minMaxCurve10.constantMin *= num;
						}
						else
						{
							minMaxCurve8.constant *= num;
							minMaxCurve9.constant *= num;
							minMaxCurve10.constant *= num;
						}
						velocityOverLifetime.x = minMaxCurve8;
						velocityOverLifetime.y = minMaxCurve9;
						velocityOverLifetime.z = minMaxCurve10;
					}
					if (shape.enabled)
					{
						shape.radius *= size;
					}
					if (!changeColor)
					{
						continue;
					}
					if (main.startColor.mode == ParticleSystemGradientMode.Color)
					{
						minMaxGradient2.color = ChangeHUE(minMaxGradient2.color, newMaxColor);
						main.startColor = minMaxGradient2;
					}
					if (main.startColor.mode == ParticleSystemGradientMode.TwoColors)
					{
						minMaxGradient2.colorMax = ChangeHUE(minMaxGradient2.colorMax, newMaxColor);
						minMaxGradient2.colorMin = ChangeHUE(minMaxGradient2.colorMin, newMinColor);
						main.startColor = minMaxGradient2;
					}
					if (main.startColor.mode == ParticleSystemGradientMode.Gradient)
					{
						minMaxGradient2.gradient = ChangeGradientColor(minMaxGradient2.gradient, newMaxColor, newMinColor);
						main.startColor = minMaxGradient2;
					}
					if (main.startColor.mode == ParticleSystemGradientMode.TwoGradients)
					{
						minMaxGradient2.gradientMax = ChangeGradientColor(minMaxGradient2.gradientMax, newMaxColor, newMinColor);
						minMaxGradient2.gradientMin = ChangeGradientColor(minMaxGradient2.gradientMin, newMinColor, newMaxColor);
						main.startColor = minMaxGradient2;
					}
					if (colorOverLifetime.enabled)
					{
						if (colorOverLifetime.color.mode == ParticleSystemGradientMode.Gradient)
						{
							minMaxGradient.gradient = ChangeGradientColor(minMaxGradient.gradient, newMaxColor, newMinColor);
						}
						if (colorOverLifetime.color.mode == ParticleSystemGradientMode.TwoGradients)
						{
							minMaxGradient.gradientMax = ChangeGradientColor(minMaxGradient.gradientMax, newMaxColor, newMinColor);
							minMaxGradient.gradientMin = ChangeGradientColor(minMaxGradient.gradientMin, newMinColor, newMaxColor);
						}
						colorOverLifetime.color = minMaxGradient;
					}
					continue;
				}
				TrailRenderer component2 = ParticleSystems[j].GetComponent<TrailRenderer>();
				if (component2 != null)
				{
					if (!SaveParticleSystemScript.CheckExistingFile(base.gameObject))
					{
						ParticleSystemOriginalSettings item2 = new ParticleSystemOriginalSettings
						{
							_trailGradient = new SerializableGradient(component2.colorGradient),
							_localPosition = new SerializableVector3(component2.transform.localPosition),
							_trailWidthMultiplier = component2.widthMultiplier,
							_trailTime = component2.time
						};
						psOriginalSettingsList.Add(item2);
					}
					else
					{
						List<ParticleSystemOriginalSettings> list2 = new List<ParticleSystemOriginalSettings>();
						list2 = SaveParticleSystemScript.LoadVFX(base.gameObject);
						component2.colorGradient = list2[j]._trailGradient.GetGradient();
						component2.transform.localPosition = list2[j]._localPosition.GetVector3();
						component2.widthMultiplier = list2[j]._trailWidthMultiplier;
						component2.time = list2[j]._trailTime;
					}
					component2.colorGradient = ChangeGradientColor(component2.colorGradient, newMaxColor, newMinColor);
					component2.widthMultiplier *= size;
					float num2 = 1f;
					if (size != 1f)
					{
						num2 = size;
					}
					if (speed != 1f)
					{
						num2 = speed;
					}
					if (size != 1f && speed != 1f)
					{
						num2 = (size + speed) / 2f;
					}
					if (num2 > 1f)
					{
						component2.time *= 1f / num2;
					}
					else
					{
						component2.time *= num2;
					}
				}
			}
			if (!SaveParticleSystemScript.CheckExistingFile(base.gameObject))
			{
				SaveParticleSystemScript.SaveVFX(base.gameObject, psOriginalSettingsList);
			}
			else
			{
				SaveParticleSystemScript.SaveNestedPrefab(base.gameObject);
			}
		}
		else
		{
			Debug.Log("No Particle Systems added to the Particle Systems list");
		}
	}

	public void ChangeColorOnly()
	{
		if (ParticleSystems.Count == 0)
		{
			FillLists();
		}
		if (ParticleSystems.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < ParticleSystems.Count; i++)
		{
			ParticleSystem component = ParticleSystems[i].GetComponent<ParticleSystem>();
			if (component != null)
			{
				ParticleSystem.MainModule main = component.main;
				ParticleSystem.ColorOverLifetimeModule colorOverLifetime = component.colorOverLifetime;
				ParticleSystem.MinMaxGradient color = colorOverLifetime.color;
				ParticleSystem.MinMaxGradient startColor = main.startColor;
				if (!changeColor)
				{
					continue;
				}
				if (main.startColor.mode == ParticleSystemGradientMode.Color)
				{
					startColor.color = ChangeHUE(startColor.color, newMaxColor);
					main.startColor = startColor;
				}
				if (main.startColor.mode == ParticleSystemGradientMode.TwoColors)
				{
					startColor.colorMax = ChangeHUE(startColor.colorMax, newMaxColor);
					startColor.colorMin = ChangeHUE(startColor.colorMin, newMinColor);
					main.startColor = startColor;
				}
				if (main.startColor.mode == ParticleSystemGradientMode.Gradient)
				{
					startColor.gradient = ChangeGradientColor(startColor.gradient, newMaxColor, newMinColor);
					main.startColor = startColor;
				}
				if (main.startColor.mode == ParticleSystemGradientMode.TwoGradients)
				{
					startColor.gradientMax = ChangeGradientColor(startColor.gradientMax, newMaxColor, newMinColor);
					startColor.gradientMin = ChangeGradientColor(startColor.gradientMin, newMinColor, newMaxColor);
					main.startColor = startColor;
				}
				if (colorOverLifetime.enabled)
				{
					if (colorOverLifetime.color.mode == ParticleSystemGradientMode.Gradient)
					{
						color.gradient = ChangeGradientColor(color.gradient, newMaxColor, newMinColor);
					}
					if (colorOverLifetime.color.mode == ParticleSystemGradientMode.TwoGradients)
					{
						color.gradientMax = ChangeGradientColor(color.gradientMax, newMaxColor, newMinColor);
						color.gradientMin = ChangeGradientColor(color.gradientMin, newMinColor, newMaxColor);
					}
					colorOverLifetime.color = color;
				}
				continue;
			}
			TrailRenderer component2 = ParticleSystems[i].GetComponent<TrailRenderer>();
			if (component2 != null)
			{
				if (!SaveParticleSystemScript.CheckExistingFile(base.gameObject))
				{
					ParticleSystemOriginalSettings item = new ParticleSystemOriginalSettings
					{
						_trailGradient = new SerializableGradient(component2.colorGradient),
						_localPosition = new SerializableVector3(component2.transform.localPosition),
						_trailWidthMultiplier = component2.widthMultiplier,
						_trailTime = component2.time
					};
					psOriginalSettingsList.Add(item);
				}
				else
				{
					List<ParticleSystemOriginalSettings> list = new List<ParticleSystemOriginalSettings>();
					list = SaveParticleSystemScript.LoadVFX(base.gameObject);
					component2.colorGradient = list[i]._trailGradient.GetGradient();
					component2.transform.localPosition = list[i]._localPosition.GetVector3();
					component2.widthMultiplier = list[i]._trailWidthMultiplier;
					component2.time = list[i]._trailTime;
				}
				component2.colorGradient = ChangeGradientColor(component2.colorGradient, newMaxColor, newMinColor);
			}
		}
	}

	public void ResizeOnly()
	{
		if (ParticleSystems.Count == 0)
		{
			FillLists();
		}
		if (ParticleSystems.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < ParticleSystems.Count; i++)
		{
			ParticleSystem component = ParticleSystems[i].GetComponent<ParticleSystem>();
			if (component != null)
			{
				ParticleSystem.MainModule main = component.main;
				ParticleSystem.ShapeModule shape = component.shape;
				ParticleSystem.MinMaxCurve startSize = main.startSize;
				ParticleSystem.MinMaxCurve startSizeX = main.startSizeX;
				ParticleSystem.MinMaxCurve startSizeY = main.startSizeY;
				ParticleSystem.MinMaxCurve startSizeZ = main.startSizeZ;
				ParticleSystem.MinMaxCurve startSpeed = main.startSpeed;
				ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = component.velocityOverLifetime;
				ParticleSystem.MinMaxCurve x = velocityOverLifetime.x;
				ParticleSystem.MinMaxCurve y = velocityOverLifetime.y;
				ParticleSystem.MinMaxCurve z = velocityOverLifetime.z;
				Vector3 localPosition = ParticleSystems[i].transform.localPosition;
				if (i > 0 && (localPosition.x != 0f || localPosition.y != 0f || localPosition.z != 0f))
				{
					localPosition.x *= size;
					localPosition.y *= size;
					localPosition.z *= size;
					ParticleSystems[i].transform.localPosition = localPosition;
				}
				if (main.startSize3D)
				{
					if (startSize.mode == ParticleSystemCurveMode.TwoConstants)
					{
						startSizeX.constantMax *= size;
						startSizeX.constantMin *= size;
						startSizeY.constantMax *= size;
						startSizeY.constantMin *= size;
						startSizeZ.constantMax *= size;
						startSizeZ.constantMin *= size;
					}
					else
					{
						startSizeX.constant *= size;
						startSizeY.constant *= size;
						startSizeZ.constant *= size;
					}
					main.startSizeX = startSizeX;
					main.startSizeY = startSizeY;
					main.startSizeZ = startSizeZ;
				}
				else
				{
					if (startSize.mode == ParticleSystemCurveMode.TwoConstants)
					{
						startSize.constantMax *= size;
						startSize.constantMin *= size;
					}
					else
					{
						startSize.constant *= size;
					}
					main.startSize = startSize;
				}
				if (startSpeed.mode == ParticleSystemCurveMode.TwoConstants)
				{
					startSpeed.constantMax *= size;
					startSpeed.constantMin *= size;
					main.startSpeed = startSpeed;
				}
				else
				{
					startSpeed.constant *= size;
					main.startSpeed = startSpeed;
				}
				if (velocityOverLifetime.enabled)
				{
					float num = 1f;
					if (size != 1f)
					{
						num = size;
					}
					if (speed != 1f)
					{
						num = speed;
					}
					if (size != 1f && speed != 1f)
					{
						num = (size + speed) / 2f;
					}
					if (velocityOverLifetime.x.mode == ParticleSystemCurveMode.TwoConstants)
					{
						x.constantMax *= num;
						x.constantMin *= num;
						y.constantMax *= num;
						y.constantMin *= num;
						z.constantMax *= num;
						z.constantMin *= num;
					}
					else
					{
						x.constant *= num;
						y.constant *= num;
						z.constant *= num;
					}
					velocityOverLifetime.x = x;
					velocityOverLifetime.y = y;
					velocityOverLifetime.z = z;
				}
				if (shape.enabled)
				{
					shape.radius *= size;
				}
				continue;
			}
			TrailRenderer component2 = ParticleSystems[i].GetComponent<TrailRenderer>();
			if (component2 != null)
			{
				component2.widthMultiplier *= size;
				float num2 = 1f;
				if (size != 1f)
				{
					num2 = size;
				}
				if (speed != 1f)
				{
					num2 = speed;
				}
				if (size != 1f && speed != 1f)
				{
					num2 = (size + speed) / 2f;
				}
				if (num2 > 1f)
				{
					component2.time *= 1f / num2;
				}
				else
				{
					component2.time *= num2;
				}
			}
		}
	}

	public void ResetParticleSystem()
	{
		List<ParticleSystemOriginalSettings> list = new List<ParticleSystemOriginalSettings>();
		list = SaveParticleSystemScript.LoadVFX(base.gameObject);
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < ParticleSystems.Count; i++)
		{
			ParticleSystem component = ParticleSystems[i].GetComponent<ParticleSystem>();
			if (component != null)
			{
				ParticleSystem.MainModule main = component.main;
				ParticleSystem.ShapeModule shape = component.shape;
				ParticleSystem.ColorOverLifetimeModule colorOverLifetime = component.colorOverLifetime;
				ParticleSystem.VelocityOverLifetimeModule velocityOverLifetime = component.velocityOverLifetime;
				main.startColor = list[i]._startColor.GetMinMaxGradient();
				colorOverLifetime.color = list[i]._colorOverLifetimeC.GetMinMaxGradient();
				main.startSize = list[i]._startSize.GetMinMaxCurve();
				main.startSizeX = list[i]._startSizeX.GetMinMaxCurve();
				main.startSizeY = list[i]._startSizeY.GetMinMaxCurve();
				main.startSizeZ = list[i]._startSizeZ.GetMinMaxCurve();
				main.startSpeed = list[i]._startSpeed.GetMinMaxCurve();
				main.startDelay = list[i]._startDelay.GetMinMaxCurve();
				main.startLifetime = list[i]._startLifetime.GetMinMaxCurve();
				velocityOverLifetime.x = list[i]._velocityOverLifetimeX.GetMinMaxCurve();
				velocityOverLifetime.y = list[i]._velocityOverLifetimeY.GetMinMaxCurve();
				velocityOverLifetime.z = list[i]._velocityOverLifetimeZ.GetMinMaxCurve();
				ParticleSystems[i].transform.localPosition = list[i]._localPosition.GetVector3();
				main.duration = list[i]._duration;
				shape.radius = list[i]._shapeRadius;
				component.gameObject.SetActive(list[i]._active);
				main.loop = list[i]._loop;
				main.prewarm = list[i]._prewarm;
			}
			else
			{
				TrailRenderer component2 = ParticleSystems[i].GetComponent<TrailRenderer>();
				if (component2 != null)
				{
					component2.colorGradient = list[i]._trailGradient.GetGradient();
					component2.widthMultiplier = list[i]._trailWidthMultiplier;
					component2.time = list[i]._trailTime;
					ParticleSystems[i].transform.localPosition = list[i]._localPosition.GetVector3();
				}
			}
		}
		SaveParticleSystemScript.SaveNestedPrefab(base.gameObject);
		Debug.Log(base.gameObject.name + " reseted to default.");
	}

	public Color ChangeHUE(Color oldColor, Color newColor)
	{
		float a = oldColor.a;
		Color.RGBToHSV(newColor, out var H, out var _, out var _);
		Color.RGBToHSV(oldColor, out var _, out var S2, out var V2);
		Color result = Color.HSVToRGB(H, S2, V2);
		result.a = a;
		return result;
	}

	public Gradient ChangeGradientColor(Gradient oldGradient, Color newMaxColor, Color newMinColor)
	{
		GradientColorKey[] array = new GradientColorKey[oldGradient.colorKeys.Length];
		for (int i = 0; i < oldGradient.colorKeys.Length; i++)
		{
			array[i].time = oldGradient.colorKeys[i].time;
			if (i % 2 == 0)
			{
				array[i].color = ChangeHUE(oldGradient.colorKeys[i].color, newMaxColor);
			}
			if (i % 2 == 1)
			{
				array[i].color = ChangeHUE(oldGradient.colorKeys[i].color, newMinColor);
			}
		}
		oldGradient.SetKeys(array, oldGradient.alphaKeys);
		return oldGradient;
	}

	public void FillLists()
	{
		if (ParticleSystems.Count == 0)
		{
			ParticleSystem component = GetComponent<ParticleSystem>();
			TrailRenderer component2 = GetComponent<TrailRenderer>();
			if (component != null || component2 != null)
			{
				ParticleSystems.Add(base.gameObject);
			}
			AddChildRecurvsively(base.transform);
			for (int i = 0; i < ParticleSystems.Count; i++)
			{
				ActiveParticleSystems.Add(item: true);
			}
		}
		else
		{
			Debug.Log("Lists already have GameObjects. For automatic filling consider emptying the lists and try again.");
		}
	}

	public void EmptyLists()
	{
		ParticleSystems.Clear();
		ActiveParticleSystems.Clear();
	}

	private void AddChildRecurvsively(Transform transf)
	{
		foreach (Transform item in transf)
		{
			GameObject gameObject = item.gameObject;
			ParticleSystem component = gameObject.GetComponent<ParticleSystem>();
			TrailRenderer component2 = gameObject.GetComponent<TrailRenderer>();
			if (component != null || component2 != null)
			{
				ParticleSystems.Add(gameObject);
			}
			if (gameObject.transform.childCount > 0)
			{
				AddChildRecurvsively(gameObject.transform);
			}
		}
	}
}
