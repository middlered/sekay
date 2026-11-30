// Sekai.Live.RankLive.RnakLiveScoreLeadViewState
namespace Sekai.Live.RankLive;

class RnakLiveScoreLeadViewState
{
    public RnakLiveScoreLeadViewState(RankLiveFrontView owner, ScoreLeadType leadType)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.RankLive.LiveSuperLeadEffectRatio;
        return Result();
    }

    public void OnEnter()
    {
        if (x8 == 0) goto B2;
        TailCall(Sekai.Live.RankLive.RankLiveFrontView.PlayChangeStateEffect);

    B2:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Live.RankLive.RankLiveFrontView.StopDominantEffect);

    B2:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if (x0 == 0) goto B15;
        Live.RankLive.RankLiveFrontView.UpdateGauge(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (x0 != 0) goto B8;
        goto B15;

    B6:
        if (x0 == 0) goto B15;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B14;

    B8:
        if (x0 == 0) goto B15;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B15;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B13;
        TailCall(Sekai.Live.RankLive.RankLiveFrontView.StopDominantEffect);

    B13:
        return;

    B14:
        TailCall(Sekai.Live.RankLive.RankLiveFrontView.PlayDominantEffect);

    B15:
        UnresolvedCall();
    }

}
