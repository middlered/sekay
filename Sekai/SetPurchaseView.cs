// Sekai.SetPurchaseView
namespace Sekai;

class SetPurchaseView
{
    public SetPurchaseView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(LiveMissionPassItemDataSettings data, Action<ShopBaseItemData.Setting> onClickButton)
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        // cmp w24, #0
        // ccmp w24, #3, #4, ne
        UIPartsDiscountableBuyButton.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x9 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x10 == 0) goto B15;
        if (x9 == 0) goto B15;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B15;
        UIPartsDiscountableBuyButton.Initialize(/* … */);
        if (x8 == 0) goto B15;
        SetPurchaseView.SetupSetPurchaseImage(/* … */);
        if (x0 == 0) goto B15;
        // cmp w24, #0
        TailCall(Sekai.UIPartsDiscountableBuyButton.SetEnable);

    B15:
        UnresolvedCall();
    }

    public void SetActive(bool isActive)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void SetupSetPurchaseImage(UserLiveMissionModel.LiveMissionPurchaseStatusDefine purchaseStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        CP.SerializableDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, object>.TryGet(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B18;
        UnityEngine.UI.Image.set_sprite(/* … */);
        return;

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B18:
        UnresolvedCall();
    }

}
