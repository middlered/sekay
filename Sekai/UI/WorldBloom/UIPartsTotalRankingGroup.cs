// Sekai.UI.WorldBloom.UIPartsTotalRankingGroup
namespace Sekai.UI.WorldBloom;

class UIPartsTotalRankingGroup
{
    public UIPartsTotalRankingGroup()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private string GetRankingText(long totalRank, bool isAggregate, UserRankingStatus rankingStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        // cmp w21, #2
        if (ArmCondition.NE) goto B6;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(Sekai.WordingManager.Get);

    B6:
        if (w20 == 0) goto B10;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Sekai.WordingManager.Get);

    B10:
        TailCall(Sekai.Utility.WorldBloomUtility.GetRankingValueText);
    }

    private string GetUnitIconSpriteName(UnitType unitType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.UnitUtility.GetUnitNonLineIconSpriteName);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.UnitUtility.GetUnitNonLineIconSpriteName);
    }

    public void Setup(UIPartsTotalRankingGroup.ViewData viewData)
    {
        UI.WorldBloom.UIPartsTotalRankingGroup.SetupHeader(/* … */);
        if (x19 == 0) goto B8;
        UI.WorldBloom.UIPartsTotalRankingGroup.GetRankingText(/* … */);
        if (x21 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
    }

    private void SetupHeader(UIPartsTotalRankingGroup.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B30;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B30;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B30;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B30;
        TailJumpIndirect(x3);

    B11:
        if (x0 == 0) goto B30;
        // cmp w22, #0
        UI.CustomImage.SetActive(/* … */);
        if (w22 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B15:
        UnitUtility.GetUnitNonLineIconSpriteName(/* … */);
        if (x21 != 0) goto B19;
        goto B30;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B18:
        UnresolvedCall();
        UnitUtility.GetUnitNonLineIconSpriteName(/* … */);
        if (x21 == 0) goto B30;

    B19:
        AtlasImage.set_SpriteName(/* … */);

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        WordingManager.Get(/* … */);
        if (w22 == 0) goto B26;
        if (x0 == 0) goto B30;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 != 0) goto B28;
        goto B30;

    B26:
        if (x0 == 0) goto B30;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B30;

    B28:
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B30;
        TailJumpIndirect(x3);

    B30:
        UnresolvedCall();
    }

    public Action get_OnRankingButton()
    {
        return Result();
    }

    public void set_OnRankingButton(Action value)
    {
        TailCall(Unresolved);
    }

}
