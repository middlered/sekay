// Sekai.Mysekai.ContentList.UIPartsLeftTabListMysekaiContentCell
namespace Sekai.Mysekai.ContentList;

class UIPartsLeftTabListMysekaiContentCell
{
    public UIPartsLeftTabListMysekaiContentCell()
    {
        TailCall(Sekai.UI.UIPartsLeftTabListCellBase..ctor);
    }

    private Color GetNameTextColor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B15;
        if (w9 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        goto B14;

    B7:
        if (w9 == 0) goto B11;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        goto B14;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    protected override void OnClick()
    {
        if (x8 == 0) goto B4;
        if (w8 == 0) goto B3;
        TailCall(Sekai.Mysekai.ContentList.UIPartsLeftTabListMysekaiContentCell.ShowsLockedBalloon);

    B3:
        TailCall(Sekai.UI.UIPartsLeftTabListCellBase.OnClick);

    B4:
        UnresolvedCall();
    }

    public void Refresh(ContentTabViewData data)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B14;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetMysekaiCategoryIconName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B14;
        UI.UITextureLoader.Load(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        Mysekai.ContentList.UIPartsLeftTabListMysekaiContentCell.GetNameTextColor(/* … */);
        if (x21 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B14:
        UnresolvedCall();
    }

    private void RefreshNameText(ContentTabViewData data)
    {
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B4;
        UI.CustomTextMesh.SetText(/* … */);
        Mysekai.ContentList.UIPartsLeftTabListMysekaiContentCell.GetNameTextColor(/* … */);
        if (x20 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    private void RefreshTapEffect(bool isSelect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B37;
        CallIndirect(x9);

    B5:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if ((w19 & (1UL << 0)) == 0) goto B10;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        goto B13;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:

    B13:
        if (x21 == 0) goto B37;
        UI.GraphicButtonTapEffect.SetDefaultColor(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x21 == 0) goto B37;
        UI.GraphicButtonTapEffect.SetEffectColor(/* … */);

    B18:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        return;

    B20:
        if ((w19 & (1UL << 0)) == 0) goto B24;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        goto B27;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:

    B27:
        if (x21 == 0) goto B37;
        UI.GraphicButtonTapEffect.SetDefaultColor(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B32;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        goto B35;

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:

    B35:
        if (x20 == 0) goto B37;
        TailCall(Sekai.UI.GraphicButtonTapEffect.SetEffectColor);

    B37:
        UnresolvedCall();
    }

    protected override void SetSelected(bool isSelect)
    {
        // cmp w1, #0
        PaletteUtility.GetColor(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        // cmp w19, #0
        PaletteUtility.GetColor(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B5;
        UI.CustomImage.SetActive(/* … */);
        TailCall(Sekai.Mysekai.ContentList.UIPartsLeftTabListMysekaiContentCell.RefreshTapEffect);

    B5:
        UnresolvedCall();
    }

    private void SetSubTabObject(bool hasSubData, bool isSelected, bool isDisplayingSubTab)
    {
        if ((w1 & (1UL << 0)) == 0) goto B8;
        if (x20 == 0) goto B14;
        if (w8 == 0) goto B15;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B14;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B15;
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        if (x20 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B11:
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w19, w8
        if (ArmCondition.LT) goto B11;

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    protected override void SetSubTabObject()
    {
        if (x0 == 0) goto B3;
        _ = UI.UIPartsLeftTabListCellBase.ViewData.HasSubData;
        if (x8 == 0) goto B3;
        TailCall(Sekai.Mysekai.ContentList.UIPartsLeftTabListMysekaiContentCell.SetSubTabObject);

    B3:
        UnresolvedCall();
    }

    protected override void SetView()
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B8;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        if (x20 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.ContentList.UIPartsLeftTabListMysekaiContentCell.Refresh);

    B8:
        UnresolvedCall();
    }

    private void ShowsLockedBalloon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B12;
        if (w9 == 0) goto B10;
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Setup);

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Hide);

    B12:
        UnresolvedCall();
    }

}
