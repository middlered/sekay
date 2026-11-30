// Sekai.UIPartsCharacterSmallIcon
namespace Sekai;

class UIPartsCharacterSmallIcon
{
    public UIPartsCharacterSmallIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<UI.ListViewItem>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void HideAssetBundleIconImage()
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
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B8:
        UnresolvedCall();
    }

    private void SetAssetBundleIcon(SpriteAtlas atlas, string spriteName)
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
        if (x8 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B9:
        UnresolvedCall();
    }

    public void Setup(IUIPartsSmallCharacterIconConfiguration configuration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B47;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B14;

    B8:
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B21;

    B13:
        CallIndirect(x8);
        if (w0 != 0) goto B8;

    B14:
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B27;
        goto B47;

    B20:

    B21:
        CallIndirect(x8);
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B37;

    B26:
        CallIndirect(x8);
        if (x21 == 0) goto B47;

    B27:
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B47;
        UI.CustomImage.SetActive(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B32;
        if (w8 == 0) goto B33;

    B30:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;

    B31:
        return;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;

    B34:
        if (x0 != 0) goto B46;
        goto B47;

    B36:

    B37:
        CallIndirect(x8);
        UIPartsCharacterSmallIcon.SetAssetBundleIcon(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B41;
        if (w8 == 0) goto B42;

    B39:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        goto B45;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B39;

    B42:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;

    B43:
        if (x0 == 0) goto B47;
        UI.CustomImage.SetActive(/* … */);

    B45:
        if (x0 == 0) goto B47;

    B46:
        TailCall(Sekai.UI.CustomImage.SetActive);

    B47:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void ShowAssetBundleIconImage()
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
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B8:
        UnresolvedCall();
    }

    private void UpdateIcon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B10;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B8:
        if (x0 == 0) goto B14;
        UI.CustomImage.SetActive(/* … */);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        GameCharacterSmallIconConfiguration.GetSmallCharacterIconSpriteName(/* … */);
        if (x20 == 0) goto B14;
        TailCall(Sekai.AtlasImage.set_SpriteName);

    B14:
        UnresolvedCall();
    }

    public int get_CharacterId()
    {
        return Result();
    }

    public void set_CharacterId(int value)
    {
        TailCall(Sekai.UIPartsCharacterSmallIcon.UpdateIcon);
    }

}
