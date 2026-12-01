// Sekai.Core.Live.PostEffectMixerBehaviourBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericStructType>
namespace Sekai.Core.Live;

class PostEffectMixerBehaviourBase<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericStructType>
{
    protected PostEffectMixerBehaviourBase()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private void OnChangeTrack(TrackAsset track)
    {
        return;
    }

    private void OnDestroyClip(PlayableAsset clip)
    {
        return;
    }

    public override void OnPlayableCreate(Playable playable)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Playables.PlayableBehaviour.OnPlayableCreate);

    B2:
        UnresolvedCall();
    }

    public override void OnPlayableDestroy(Playable playable)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Playables.PlayableBehaviour.OnPlayableDestroy);

    B2:
        UnresolvedCall();
    }

    public override void PrepareFrame(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w9 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        goto B5;

    B4:

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w0 & (1UL << 0)) == 0) goto B15;
        Timeline.Common.PlayableUtil.GetCurrentClipIndex(/* … */);
        if ((w0 & (1UL << 31)) == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        goto B18;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        // cmp x9, x8
        if (ArmCondition.NE) goto B20;
        TailCall(UnityEngine.Debug.LogError);

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Debug.LogError(/* … */);

    B18:
        // cmp x9, x8
        if (ArmCondition.NE) goto B20;
        return;

    B20:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        goto B5;

    B4:

    B5:
        UnresolvedCall();
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B16;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B9:
        UnresolvedCall();
        if (x8 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B16;
        Timeline.Common.PlayableUtil.GetCurrentClipIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = UnityEngine.Playables.PlayableDirector.time;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallIndirect(x8);

    B16:
        // cmp x9, x8
        if (ArmCondition.NE) goto B18;
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public void Setup(PlayableDirector director, TimelineClip[] clips, IPostEffect target, TTrack track)
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w26, #0
        UnresolvedCall();
        if ((w26 & (1UL << 31)) != 0) goto B2;
        goto B3;

    B2:
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallIndirect(x9);
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    protected PlayableDirector get_Director()
    {
        UnresolvedCall();
        return Result();
    }

    protected IPostEffect get_Target()
    {
        UnresolvedCall();
        return Result();
    }

    protected TimelineClip[] get_TimelineClips()
    {
        UnresolvedCall();
        return Result();
    }

    protected TTrack get_Track()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void set_Director(PlayableDirector value)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void set_Target(IPostEffect value)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void set_TimelineClips(TimelineClip[] value)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void set_Track(TTrack value)
    {
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

}
