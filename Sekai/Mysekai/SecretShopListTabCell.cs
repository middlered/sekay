// Sekai.Mysekai.SecretShopListTabCell
namespace Sekai.Mysekai;

class SecretShopListTabCell
{
    public SecretShopListTabCell()
    {
        TailCall(Sekai.UIPartsTabListCellBase..ctor);
    }

    public override void ChangeNotSelectedDisplay()
    {
        Mysekai.SecretShopListTabCell.RefreshTapEffect(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public override void ChangeSelectDisplay()
    {
        Mysekai.SecretShopListTabCell.RefreshTapEffect(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B2:
        return;
    }

    private void RefreshTapEffect(bool isSelect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        // cmp w19, #0
        if (w9 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B16;
        UI.GraphicButtonTapEffect.SetDefaultColor(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x21 == 0) goto B16;
        UI.GraphicButtonTapEffect.SetEffectColor(/* … */);
        // cmp w19, #0
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x21 == 0) goto B16;
        UI.GraphicButtonTapEffect.SetDefaultColor(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x20 == 0) goto B16;
        // cmp w19, #0
        TailCall(Sekai.UI.GraphicButtonTapEffect.SetEffectColor);

    B16:
        UnresolvedCall();
    }

    public override void Setup(UIPartsTabListCellBase.ViewData data, Action<UIPartsTabListCellBase.ViewData> onSelect)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UIPartsTabListCellBase.Setup(/* … */);
        if (x20 == 0) goto B11;
        // cmp w11, w10
        if (ArmCondition.LO) goto B11;
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B11;
        System.String.ToLowerInvariant(/* … */);
        System.String.Concat(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetMysekaiCategoryIconName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B11;
        UI.UITextureLoader.Load(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

}
