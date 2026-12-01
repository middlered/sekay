// Sekai.Mysekai.Timeline.EnableIKTalkBehaviour
namespace Sekai.Mysekai.Timeline;

class EnableIKTalkBehaviour
{
    public EnableIKTalkBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private NPCAvatarView GetNPCAvatarView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B2:
        if (w8 == 0) goto B27;

    B22:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B25;
        if (x0 == 0) goto B21;
        Mysekai.Timeline.EnableIKTalkTrack.GetBindingCharacter(/* … */);

    B25:
        if (w9 == 0) goto B28;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B16;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B27:
        UnresolvedCall();
        goto B22;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B15:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;

    B16:
        return Result();

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B19:
        if (x0 == 0) goto B21;
        TailCall(Sekai.Mysekai.Timeline.EnableIKTalkTrack.GetBindingCharacter);

    B21:
        UnresolvedCall();
    }

    public void Initialize(EnableIKTalkTrack track)
    {
        TailCall(Unresolved);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        Mysekai.Timeline.EnableIKTalkBehaviour.GetNPCAvatarView(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetTalkIKEnabled);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        Mysekai.Timeline.EnableIKTalkBehaviour.GetNPCAvatarView(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetTalkIKEnabled);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private NPCAvatarView get_NPCAvatarViewReference()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.Timeline.EnableIKTalkTrack.GetBindingCharacter);

    B8:
        UnresolvedCall();
    }

}
