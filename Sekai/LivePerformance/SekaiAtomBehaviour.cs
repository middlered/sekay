// Sekai.LivePerformance.SekaiAtomBehaviour
namespace Sekai.LivePerformance;

class SekaiAtomBehaviour
{
    static SekaiAtomBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public SekaiAtomBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    private double GetCueLengthSec(CriAtomExAcb acb, string cueName)
    {
        if (x1 == 0) goto B3;
        CriWare.CriAtomExAcb.GetWaveFormInfo(/* … */);
        if (w0 == 0) goto B3;

    B3:
        return Result();
    }

    public override void OnGraphStop(Playable playable)
    {
        UnityEngine.Playables.PlayableBehaviour.OnGraphStop(/* … */);
        CriWare.CriAtomExPlayback.StopWithoutReleaseTime(/* … */);
        return;
    }

    public void Play(CriAtomSource atomSource, CriAtomClipPlayConfig config)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B21;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B6:
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        CriWare.CriAtom.GetAcb(/* … */);
        UnresolvedCall();

    B8:
        if (x1 == 0) goto B21;
        if (x20 == 0) goto B22;
        if (x0 == 0) goto B22;
        CriWare.CriAtomExPlayer.SetCue(/* … */);
        if (x0 == 0) goto B14;
        CriWare.CriAtomExAcb.GetWaveFormInfo(/* … */);
        if (w0 == 0) goto B14;

    B14:
        UnresolvedCall();
        _ = CriWare.CriAtomExPlayback.status;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B16;
        CriWare.CriAtomExPlayback.Stop(/* … */);

    B16:
        // fcmp d0, #0.0
        if (ArmCondition.LE) goto B21;
        if (x0 == 0) goto B22;
        CriWare.CriAtomExPlayer.SetStartTime(/* … */);
        if (x0 == 0) goto B22;
        CriWare.CriAtomExPlayer.Loop(/* … */);
        if (x0 == 0) goto B22;
        CriWare.CriAtomExPlayer.Start(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    public void PreviewPlay(Guid trackId, bool instantStop, CriAtomClipPlayConfig config, IAtomResolver resolver)
    {
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x0 != 0) goto B5;
        UnresolvedCall();
        CallConstructor<LivePerformance.CriAtomTimelinePreviewer>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B5:
        LivePerformance.CriAtomTimelinePreviewer.GetAcb(/* … */);
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 != 0) goto B11;
        UnresolvedCall();
        CallConstructor<LivePerformance.CriAtomTimelinePreviewer>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B11:
        LivePerformance.CriAtomTimelinePreviewer.SetCue(/* … */);
        if (x0 == 0) goto B14;
        CriWare.CriAtomExAcb.GetWaveFormInfo(/* … */);
        if (w0 == 0) goto B14;

    B14:
        UnresolvedCall();
        _ = CriWare.CriAtomExPlayback.status;
        // cmp w0, #3
        if (ArmCondition.EQ) goto B16;
        CriWare.CriAtomExPlayback.Stop(/* … */);

    B16:
        // fcmp d0, #0.0
        if (ArmCondition.LE) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 != 0) goto B21;
        UnresolvedCall();
        CallConstructor<LivePerformance.CriAtomTimelinePreviewer>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B21:
        LivePerformance.CriAtomTimelinePreviewer.GetPlayer(/* … */);
        if (x0 == 0) goto B35;
        CriWare.CriAtomExPlayer.SetStartTime(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x0 != 0) goto B26;
        UnresolvedCall();
        CallConstructor<LivePerformance.CriAtomTimelinePreviewer>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B26:
        LivePerformance.CriAtomTimelinePreviewer.GetPlayer(/* … */);
        if (x0 == 0) goto B35;
        CriWare.CriAtomExPlayer.Loop(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x0 != 0) goto B31;
        UnresolvedCall();
        CallConstructor<LivePerformance.CriAtomTimelinePreviewer>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B35;

    B31:
        LivePerformance.CriAtomTimelinePreviewer.GetPlayer(/* … */);
        if (x0 == 0) goto B35;
        CriWare.CriAtomExPlayer.Start(/* … */);
        if (w20 == 0) goto B34;
        LivePerformance.SekaiAtomBehaviour.WaitAndStop(/* … */);

    B34:
        return;

    B35:
        UnresolvedCall();
    }

    public void Stop(bool noReleaseTime = false)
    {
        if (w1 == 0) goto B2;
        CriWare.CriAtomExPlayback.StopWithoutReleaseTime(/* … */);
        return;

    B2:
        CriWare.CriAtomExPlayback.Stop(/* … */);
        return;
    }

    private void WaitAndStop()
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.ThreadStart>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.Thread>(/* … */);
        if (x19 == 0) goto B4;
        TailCall(System.Threading.Thread.Start);

    B4:
        UnresolvedCall();
    }

    public double get_CueLength()
    {
        return Result();
    }

    public bool get_IsClipPlaying()
    {
        return Result();
    }

    public CriAtomExPlayback get_playback()
    {
        return Result();
    }

    private void set_CueLength(double value)
    {
        return;
    }

    private void set_IsClipPlaying(bool value)
    {
        return;
    }

    private void set_playback(CriAtomExPlayback value)
    {
        return;
    }

}
