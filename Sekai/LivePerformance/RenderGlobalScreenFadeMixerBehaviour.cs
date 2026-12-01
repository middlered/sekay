// Sekai.LivePerformance.RenderGlobalScreenFadeMixerBehaviour
namespace Sekai.LivePerformance;

class RenderGlobalScreenFadeMixerBehaviour
{
    public RenderGlobalScreenFadeMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPause(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x0 == 0) goto B8;
        Core.Streaming.StageManager.UpdateScreenFadeFromTimeline(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Playables.PlayableBehaviour.OnBehaviourPlay(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x8 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x22 != 0) goto B6;
        goto B7;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x22 == 0) goto B7;

    B6:
        // cmp w11, w10
        if (ArmCondition.HS) goto B9;

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;
        goto B10;

    B9:
        // cmp x9, x8
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;

    B10:
        if (x0 == 0) goto B33;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x8 == 0) goto B33;
        goto B14;

    B13:
        if (x8 == 0) goto B33;

    B14:
        // cmp w22, w9
        if (ArmCondition.GE) goto B26;
        if (x27 == 0) goto B33;
        if (x8 == 0) goto B18;
        // cmp w12, w11
        if (ArmCondition.HS) goto B24;

    B18:
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x23 == 0) goto B33;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        // fcmp s1, #0.0
        if (ArmCondition.HI) goto B13;
        goto B13;

    B24:
        // cmp x10, x9
        if (w8 != 0) goto B20;
        goto B19;

    B26:
        if (w8 == 0) goto B29;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        goto B39;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;

    B30:
        if (x0 == 0) goto B33;
        Core.Streaming.StageManager.UpdateScreenFadeFromTimeline(/* … */);

    B39:
        return;

    B33:
        UnresolvedCall();
    }

    public TimelineClip[] get_Clips()
    {
        return Result();
    }

    public PlayableDirector get_Director()
    {
        return Result();
    }

    public RenderGlobalSettings get_RenderGlobalSettings()
    {
        return Result();
    }

    public StageManager get_StageManager()
    {
        return Result();
    }

    public void set_Clips(TimelineClip[] value)
    {
        TailCall(Unresolved);
    }

    public void set_Director(PlayableDirector value)
    {
        TailCall(Unresolved);
    }

    public void set_RenderGlobalSettings(RenderGlobalSettings value)
    {
        TailCall(Unresolved);
    }

    public void set_StageManager(StageManager value)
    {
        TailCall(Unresolved);
    }

}
