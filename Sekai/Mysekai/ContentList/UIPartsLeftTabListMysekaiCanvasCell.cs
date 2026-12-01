// Sekai.Mysekai.ContentList.UIPartsLeftTabListMysekaiCanvasCell
namespace Sekai.Mysekai.ContentList;

class UIPartsLeftTabListMysekaiCanvasCell
{
    public UIPartsLeftTabListMysekaiCanvasCell()
    {
        TailCall(Sekai.UI.UIPartsLeftTabListCellBase..ctor);
    }

    private void Refresh(ContentTabViewData data)
    {
        // Generated implementations: 2, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x19 == 0) goto B18;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x1 != 0) goto B21;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #0
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        AssetBundleNames.GetMysekaiCategoryIconName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B18;
        UI.UITextureLoader.Load(/* … */);
        CallIndirect(x9);
        _ = UI.UIPartsLeftTabListCellBase.ViewData.HasSubData;
        if (x21 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.GameObject.transform;
        // cmp w8, #0
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x20 == 0) goto B18;
        TailCall(UnityEngine.Transform.set_localRotation);

    B18:
        UnresolvedCall();
    }

    protected override void SetSelected(bool isSelect)
    {
        if (x0 == 0) goto B11;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B11;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.transform;
        // cmp w19, #0
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x21 == 0) goto B11;
        UnityEngine.Transform.set_localRotation(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (w19 == 0) goto B8;
        PaletteUtility.GetColor(/* … */);
        goto B9;

    B7:
        return;

    B8:

    B9:
        if (x20 == 0) goto B11;
        TailJumpIndirect(x2);

    B11:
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
        if (x1 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        TailCall(Sekai.Mysekai.ContentList.UIPartsLeftTabListMysekaiCanvasCell.Refresh);
    }

}
