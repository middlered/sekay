// Sekai.RankLive.SeasonResultCell
namespace Sekai.RankLive;

class SeasonResultCell
{
    public SeasonResultCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(MasterRankMatchSeason season, MasterRankMatchTier tier)
    {
        RankMatchUtility.IsBestGrade(/* … */);
        if (x0 == 0) goto B21;
        RankLive.UIPartsRankLiveTierIcon.Refresh(/* … */);
        if (x21 == 0) goto B4;
        if (x0 != 0) goto B5;
        goto B21;

    B4:
        if (x0 == 0) goto B21;

    B5:
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        RankMatchUtility.GetMasterRankMatchGrade(/* … */);
        if (x0 == 0) goto B21;
        if (w22 == 0) goto B12;
        if (x0 != 0) goto B16;
        goto B21;

    B12:
        if (x0 == 0) goto B21;
        UI.CustomTextMesh.SetText(/* … */);
        RankMatchUtility.GetMasterRankMatchClass(/* … */);
        if (x0 == 0) goto B21;
        if (x22 == 0) goto B21;

    B16:
        UI.CustomTextMesh.SetText(/* … */);
        RankMatchUtility.GetClassCountOf(/* … */);
        if (x8 == 0) goto B21;

    B18:
        // cmp w22, w9
        if (ArmCondition.GE) goto B22;
        if (x0 == 0) goto B21;
        // cmp w22, w20
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B18;

    B21:
        UnresolvedCall();

    B22:
        return;
    }

}
