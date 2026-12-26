using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;

namespace Mewlist;

public class AbstractMassiveCloudsEffectRenderer<T> : PostProcessEffectRenderer<T> where T : AbstractMassiveCloudsEffectSettings
{
	private MassiveClouds currentMassiveClouds;

	public override DepthTextureMode GetCameraFlags()
	{
		return DepthTextureMode.Depth;
	}

	public override void Render(PostProcessRenderContext context)
	{
		if (currentMassiveClouds == null)
		{
			MassiveClouds component = context.camera.GetComponent<MassiveClouds>();
			if (component == null)
			{
				component = GameObject.FindWithTag("MainCamera").GetComponent<MassiveClouds>();
			}
			currentMassiveClouds = component;
		}
		CommandBuffer command = context.command;
		if (currentMassiveClouds == null || !currentMassiveClouds.enabled)
		{
			command.Blit(context.source, context.destination);
		}
		else
		{
			currentMassiveClouds.BuildCommandBuffer(command, context.source, context.destination);
		}
	}
}
