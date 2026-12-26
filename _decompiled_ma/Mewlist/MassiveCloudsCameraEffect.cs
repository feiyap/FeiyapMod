using UnityEngine;
using UnityEngine.Rendering;

namespace Mewlist;

[ExecuteInEditMode]
[RequireComponent(typeof(MassiveClouds))]
public class MassiveCloudsCameraEffect : MonoBehaviour
{
	[SerializeField]
	private CameraEvent cameraEvent = CameraEvent.AfterSkybox;

	private CommandBuffer commandBuffer;

	private CameraEvent currentCameraEvent = CameraEvent.AfterSkybox;

	private Camera TargetCamera => GetComponent<Camera>();

	private MassiveClouds MassiveClouds => GetComponent<MassiveClouds>();

	private void SetupCamera()
	{
		currentCameraEvent = cameraEvent;
		TargetCamera.forceIntoRenderTexture = true;
		if ((TargetCamera.depthTextureMode & DepthTextureMode.Depth) == 0)
		{
			TargetCamera.depthTextureMode |= DepthTextureMode.Depth;
		}
	}

	private void Create()
	{
		Clear();
		SetupCamera();
		if (commandBuffer == null)
		{
			commandBuffer = new CommandBuffer
			{
				name = "MassiveClouds"
			};
		}
		TargetCamera.AddCommandBuffer(currentCameraEvent, commandBuffer);
	}

	private void OnPreRender()
	{
		if (commandBuffer != null)
		{
			commandBuffer.Clear();
			MassiveClouds.BuildCommandBuffer(commandBuffer, BuiltinRenderTextureType.CameraTarget, BuiltinRenderTextureType.CameraTarget);
		}
	}

	private void Clear()
	{
		if (commandBuffer != null)
		{
			TargetCamera.RemoveCommandBuffer(currentCameraEvent, commandBuffer);
		}
		commandBuffer = null;
	}

	private void Update()
	{
		if (!MassiveClouds.enabled)
		{
			Clear();
		}
		else if (commandBuffer == null)
		{
			Create();
		}
	}

	private void OnDisable()
	{
		Clear();
	}
}
