// Sekai.LivePerformance.PenlightBehaviour
namespace Sekai.LivePerformance;

class PenlightBehaviour
{
    public PenlightBehaviour()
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

    public void Setup(Action<PenlightBehaviour.EventData> onBegin)
    {
        TailCall(Unresolved);
    }

}
