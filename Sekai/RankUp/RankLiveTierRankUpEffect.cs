// Sekai.RankUp.RankLiveTierRankUpEffect
namespace Sekai.RankUp;

class RankLiveTierRankUpEffect
{
    public RankLiveTierRankUpEffect()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetUp(MasterRankMatchSeason season, MasterRankMatchTier beforeTier, int beforeMaxCount, MasterRankMatchTier afterTier, int afterMaxCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        RankLive.RankIconView.Refresh(/* … */);
        if (x0 == 0) goto B29;
        RankLive.RankIconView.Refresh(/* … */);
        RankMatchUtility.IsBestGrade(/* … */);
        if (x21 == 0) goto B29;
        if (x21 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        RankMatchUtility.GetMasterRankMatchGrade(/* … */);
        if (x0 == 0) goto B29;
        if (x22 == 0) goto B29;
        if (x23 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B11:
        if (w8 == 0) goto B30;
        UnresolvedCall();
        RankMatchUtility.GetMasterRankMatchClass(/* … */);
        if (x0 == 0) goto B29;
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B31;

    B15:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B30;
        UnresolvedCall();
        UI.CustomTextMesh.SetWordingText(/* … */);
        goto B38;

    B18:
        RankMatchUtility.GetMasterRankMatchGrade(/* … */);
        if (x0 == 0) goto B29;
        CallIndirect(x9);

    B38:
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetUp(MasterRankMatchSeason season, MasterRankMatchTier startTier, int startMaxCount)
    {
        if (x0 == 0) goto B22;
        RankLive.RankIconView.Refresh(/* … */);
        RankMatchUtility.IsBestGrade(/* … */);
        if (x21 == 0) goto B22;
        if (x8 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        RankMatchUtility.GetMasterRankMatchGrade(/* … */);
        if (x0 == 0) goto B22;
        if (x21 == 0) goto B22;
        CallIndirect(x9);
        RankMatchUtility.GetMasterRankMatchClass(/* … */);
        if (x0 != 0) goto B11;
        goto B22;

    B9:
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        RankMatchUtility.GetMasterRankMatchGrade(/* … */);
        if (x0 == 0) goto B22;

    B11:
        if (x21 == 0) goto B22;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B22:
        UnresolvedCall();
    }

}
