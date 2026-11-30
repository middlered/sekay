// Sekai.SelectPaidVirtualLiveShopItemCell
namespace Sekai;

class SelectPaidVirtualLiveShopItemCell
{
    public SelectPaidVirtualLiveShopItemCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MasterPaidVirtualLiveShopItem master, int index, bool isSelected, bool isSoldOut)
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B47;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x25 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        _ = ChargedCurrency.Total;
        if (w24 == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B47;
        goto B18;

    B17:

    B18:
        if (x0 == 0) goto B47;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        _ = MasterPaidVirtualLiveShopItem.PurchaseType;
        if (w8 == 0) goto B24;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        if (x22 != 0) goto B27;
        goto B47;

    B24:
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B47;

    B27:
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B47;
        if (w9 == 0) goto B48;
        if (x8 == 0) goto B47;
        // cmp w25, w8
        if (ArmCondition.GE) goto B32;
        PaletteUtility.GetColorCode(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B33;

    B32:
        System.Int32.ToString(/* … */);

    B33:
        System.Int32.ToString(/* … */);
        if (x23 == 0) goto B47;
        CrystalShop.ShopConfirmDialogPriceParts.Setup(/* … */);
        if (x0 == 0) goto B47;
        CrystalShop.ShopConfirmDialogPriceParts.Setup(/* … */);
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B47;
        UnityEngine.Behaviour.set_enabled(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B41;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B46;

    B41:
        if (x0 == 0) goto B47;
        UI.CustomTextMesh.SetText(/* … */);
        if (x20 == 0) goto B47;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B47;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B47;
        CallIndirect(x9);
        UnityEngine.RectTransform.set_sizeDelta(/* … */);

    B46:
        return;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
    }

    public int get_Index()
    {
        return Result();
    }

    public CustomToggle get_Toggle()
    {
        return Result();
    }

}
