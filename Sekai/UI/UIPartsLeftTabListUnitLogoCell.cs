// Sekai.UI.UIPartsLeftTabListUnitLogoCell
namespace Sekai.UI;

class UIPartsLeftTabListUnitLogoCell
{
    public UIPartsLeftTabListUnitLogoCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void OnClick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B20;
        // cmp w12, w11
        if (ArmCondition.LO) goto B20;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B22;

    B20:
        if (x0 == 0) goto B16;

    B21:
        TailCall(Sekai.ReleaseConditionsDialog.Setup);

    B14:
        TailCall(Sekai.UI.UIPartsLeftTabListCellBase.OnClick);

    B22:
        if (x0 != 0) goto B21;

    B16:
        UnresolvedCall();
    }

    private void OnClickLockedTab()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    protected override void SetView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        // cmp w8, #7
        // ccmp w8, #0, #4, ne
        if (ArmCondition.NE) goto B15;
        if (x8 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.UI.UIPartsLeftTabListTextCell.SetView);

    B15:
        if (x8 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UnitLogoLoader.Load(/* … */);
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.UI.UIPartsLeftTabListTextCell.SetView);

    B22:
        UnresolvedCall();
    }

    private Action<UIPartsLeftTabListCellBase> get_OnClickLockedTabEvent()
    {
        return Result();
    }

    private UIPartsLeftTabListUnitLogoCell.LogoViewData get_ViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w12, w11
        if (ArmCondition.HS) goto B5;

    B4:
        return Result();

    B5:
        // cmp x10, x9
        return Result();
    }

}
