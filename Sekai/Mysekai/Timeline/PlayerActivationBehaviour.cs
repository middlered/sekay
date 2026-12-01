// Sekai.Mysekai.Timeline.PlayerActivationBehaviour
namespace Sekai.Mysekai.Timeline;

class PlayerActivationBehaviour
{
    public PlayerActivationBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x21 == 0) goto B15;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B15;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B8:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Playables.PlayableDirector.duration;
        // fcmp d8, d0
        if (ArmCondition.GE) goto B15;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B16;
        Mysekai.PlayerAvatarView.SetVisible(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x21 == 0) goto B14;
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B14;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B9:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Playables.PlayableDirector.duration;
        // fcmp d8, d0
        if (ArmCondition.GE) goto B14;
        if (x0 == 0) goto B15;
        Mysekai.PlayerAvatarView.SetVisible(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void Setup(PlayableDirector playableDirector)
    {
        TailCall(Unresolved);
    }

}
