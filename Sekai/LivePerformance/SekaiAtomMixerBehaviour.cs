// Sekai.LivePerformance.SekaiAtomMixerBehaviour
namespace Sekai.LivePerformance;

class SekaiAtomMixerBehaviour
{
    public SekaiAtomMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public override void OnGraphStop(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Playables.PlayableBehaviour.OnGraphStop(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        if (x0 == 0) goto B8;
        CriWare.CriAtomSourceBase.Stop(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public override void OnPlayableCreate(Playable playable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnityEngine.Playables.PlayableBehaviour.OnPlayableCreate(/* … */);
        System.Guid.NewGuid(/* … */);
        return;
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B69;
        if (x0 == 0) goto B70;
        _ = UnityEngine.Playables.PlayableDirector.time;
        // fcmp d0, d1
        if (ArmCondition.EQ) goto B69;
        if (x0 == 0) goto B70;
        _ = UnityEngine.Playables.PlayableDirector.state;
        // cmp w0, #1
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B70;
        _ = UnityEngine.Playables.PlayableDirector.time;
        // fcmp d0, d1
        if (ArmCondition.PL) goto B11;
        if (x0 != 0) goto B71;
        goto B70;

    B11:
        if (x0 == 0) goto B70;

    B71:
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x28 == 0) goto B70;
        // cmp w8, #1
        if (ArmCondition.LT) goto B69;
        goto B74;

    B73:
        CriWare.CriAtomExPlayback.StopWithoutReleaseTime(/* … */);

    B16:

    B17:
        // cmp w22, w8
        if (ArmCondition.GE) goto B69;

    B74:
        UnityEngine.Playables.PlayableExtensions.GetInput<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w9 != 0) goto B76;
        UnresolvedCall();

    B76:
        UnityEngine.Playables.ScriptPlayable<object>.op_Explicit(/* … */);
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        if (x24 == 0) goto B70;
        if (x27 == 0) goto B70;
        // cmp w11, w10
        if (ArmCondition.LO) goto B70;
        // cmp x9, x8
        if (ArmCondition.NE) goto B70;
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);

    B80:
        if (x23 == 0) goto B17;
        // tst w26, w8
        if (ArmCondition.EQ) goto B34;
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        // cmp w8, #1
        if (ArmCondition.NE) goto B85;
        CriWare.CriAtomExPlayback.StopWithoutReleaseTime(/* … */);
        goto B33;

    B85:
        CriWare.CriAtomExPlayback.Stop(/* … */);

    B33:

    B34:
        if (x0 == 0) goto B70;
        _ = UnityEngine.Playables.PlayableDirector.time;
        _ = UnityEngine.Timeline.TimelineClip.end;
        // fcmp d9, d0
        if (ArmCondition.GE) goto B92;
        if (x0 == 0) goto B70;
        _ = UnityEngine.Playables.PlayableDirector.time;
        // fcmp d0, d1
        if (ArmCondition.LS) goto B92;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B70;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x0 == 0) goto B70;
        // fcmp d0, d1
        _ = UnityEngine.Playables.PlayableDirector.state;
        _ = UnityEngine.Timeline.TimelineClip.timeScale;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B95;
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        _ = System.DateTime.Now;
        if (x24 == 0) goto B53;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B57;

    B92:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B73;
        CriWare.CriAtomExPlayback.Stop(/* … */);
        goto B16;

    B95:
        LivePerformance.SekaiAtomBehaviour.Play(/* … */);
        if (x24 != 0) goto B44;

    B53:
        goto B58;

    B56:

    B57:
        CallIndirect(x8);

    B58:
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        CriWare.CriAtomExPlayer.SetVolume(/* … */);
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        CriWare.CriAtomExPlayer.SetPitch(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        CriWare.CriAtomExPlayer.SetAisacControl(/* … */);

    B66:
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        CriWare.CriAtomExPlayer.Update(/* … */);
        goto B17;

    B69:
        return;

    B70:
        UnresolvedCall();
    }

    private static bool get_IsEditor()
    {
        return Result();
    }

    public Guid get_m_Guid()
    {
        return Result();
    }

    private void set_m_Guid(Guid value)
    {
        return;
    }

}
