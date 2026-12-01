// Sekai.Mysekai.Timeline.EmoticonBehaviour
namespace Sekai.Mysekai.Timeline;

class EmoticonBehaviour
{
    public EmoticonBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        if (w8 == 0) goto B5;
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B4;

    B6:
        if (x0 == 0) goto B18;
        Mysekai.Timeline.EmoticonTrack.GetBindingCharacter(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.NPCAvatarPresenter.HideEmoticonAsync(/* … */);
        goto B17;

    B15:
        if (x0 == 0) goto B4;
        Mysekai.NPCAvatarEmoticonPresenter.HideEmoticon(/* … */);

    B17:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (w8 == 0) goto B5;
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B4;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x0 == 0) goto B28;
        Mysekai.Timeline.EmoticonTrack.GetBindingCharacter(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B28;
        // cmp w10, w11
        if (ArmCondition.HS) goto B29;
        Mysekai.NPCAvatarPresenter.ShowEmoticonAsync(/* … */);
        goto B27;

    B21:
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarEmoticonPresenter>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B28;
        // cmp w10, w11
        if (ArmCondition.HS) goto B29;
        if (x0 == 0) goto B28;
        Mysekai.NPCAvatarEmoticonPresenter.ShowEmoticonAsync(/* … */);

    B27:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    public void SetClip(EmoticonClip emoticonClip)
    {
        TailCall(Unresolved);
    }

    public void SetTrack(EmoticonTrack track)
    {
        TailCall(Unresolved);
    }

}
