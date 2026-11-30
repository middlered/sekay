// Sekai.MCTimeline.SEBehaviour
namespace Sekai.MCTimeline;

class SEBehaviour
{
    public SEBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #1
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.PlayVirtualLiveSEOneShot);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public float get_Offset()
    {
        return Result();
    }

    public string get_SoundKey()
    {
        return Result();
    }

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

    public void set_Offset(float value)
    {
        return;
    }

    public void set_SoundKey(string value)
    {
        TailCall(Unresolved);
    }

}
