// Sekai.LivePerformance.SoundEffectBehaviour
namespace Sekai.LivePerformance;

class SoundEffectBehaviour
{
    public SoundEffectBehaviour()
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

    public void Setup(Action<SoundEffectBehaviour.EventData> onBegin)
    {
        TailCall(Unresolved);
    }

}
