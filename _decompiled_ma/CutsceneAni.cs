using Spine;
using Spine.Unity;

public class CutsceneAni
{
	public SkeletonAnimation skeletonani;

	public void StandAni(TrackEntry trackEntry)
	{
		skeletonani.AnimationName = "standing";
		skeletonani.loop = true;
	}
}
