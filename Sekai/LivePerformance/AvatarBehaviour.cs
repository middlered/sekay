// Sekai.LivePerformance.AvatarBehaviour
namespace Sekai.LivePerformance;

class AvatarBehaviour
{
    public AvatarBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        return;
    }

    public void Setup(Action<AvatarBehaviour.EventData> onBegin)
    {
        TailCall(Unresolved);
    }

}
