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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #2
        if (ArmCondition.NE) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B27;
        if (w8 == 0) goto B11;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B27;
        goto B24;

    B11:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B15:
        UnitUtility.GetUnitNonLineIconSpriteName(/* … */);
        if (x21 != 0) goto B19;
        goto B27;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B18:
        UnresolvedCall();
        UnitUtility.GetUnitNonLineIconSpriteName(/* … */);
        if (x21 == 0) goto B27;

    B19:
        AtlasImage.set_SpriteName(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B27;
        CallIndirect(x9);
        if (x0 == 0) goto B27;

    B24:
        CallIndirect(x9);
        UI.WorldBloom.UIPartsTotalRankingGroup.GetRankingText(/* … */);
        if (x21 == 0) goto B27;
        CallIndirect(x9);
        if (x0 == 0) goto B27;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B27:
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
