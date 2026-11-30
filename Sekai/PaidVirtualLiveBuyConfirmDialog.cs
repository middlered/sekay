// Sekai.PaidVirtualLiveBuyConfirmDialog
namespace Sekai;

class PaidVirtualLiveBuyConfirmDialog
{
    public PaidVirtualLiveBuyConfirmDialog()
    {
        TailCall(Sekai.CommonMultiButtonDialog..ctor);
    }

    private void OnClickGuideline()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = PaidVirtualLiveUtility.PaidVirtualLiveUseGuideLinePath;
        if (x19 == 0) goto B10;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    private void OnClickSpecifiedCommercialTransactionLawArticle12()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(PaidVirtualLiveBuyConfirmDialogSetting setting)
    {
        // Generated implementations: 2, 188 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B67;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x21 == 0) goto B67;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x19 == 0) goto B67;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B67;
        CrystalShop.ShopConfirmDialogPriceParts.Setup(/* … */);
        if (x0 == 0) goto B67;
        UIPartsCheckBox.set_Check(/* … */);
        if (w8 == 0) goto B22;
        if (x8 == 0) goto B67;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if (w8 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B67;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B67;
        MasterDataManager.GetMasterPaidVirtualLiveShopItemGroup(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B67;
        if (x8 == 0) goto B67;
        System.String.Format(/* … */);
        if (x21 != 0) goto B26;
        goto B67;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B67;
        System.String.Format(/* … */);
        if (x21 == 0) goto B67;

    B26:
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 == 0) goto B69;
        if (x0 == 0) goto B67;
        UnityEngine.GameObject.SetActive(/* … */);

    B29:
        if (x0 == 0) goto B67;
        _ = CrystalShop.ShopConfirmDialogPriceParts.IsPaidJewel;
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if (x0 == 0) goto B67;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, w9
        if (ArmCondition.LT) goto B50;

    B33:
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B67;
        CrystalShop.ShopConfirmDialogPriceParts.Setup(/* … */);
        if (x0 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B67;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B67;
        UnresolvedCall();
        if (x0 == 0) goto B67;
        goto B60;

    B44:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B67;
        if (x8 == 0) goto B67;
        if (x8 == 0) goto B67;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B67;
        CallIndirect(x9);
        if (x0 == 0) goto B67;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, w9
        if (ArmCondition.GE) goto B33;

    B50:
        PaletteUtility.GetColorCode(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x21 == 0) goto B67;
        CrystalShop.ShopConfirmDialogPriceParts.Setup(/* … */);
        if (x0 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B67;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B67;

    B60:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x9 == 0) goto B67;

    B62:
        // cmp w8, w9
        if (ArmCondition.GE) goto B68;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x8 == 0) goto B67;
        // cmp w9, w10
        if (ArmCondition.HS) goto B104;
        if (x0 == 0) goto B67;
        UIPartsCharacterIcon.Setup(/* … */);
        if (x9 != 0) goto B62;

    B67:
        UnresolvedCall();

    B68:
        return;

    B69:
        if (x0 == 0) goto B67;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B67;
        if (w8 == 0) goto B74;
        if (x22 != 0) goto B78;
        goto B75;

    B74:
        UnresolvedCall();
        if (x22 != 0) goto B78;

    B75:
        if (w9 != 0) goto B77;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B78:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B81;
        if (x8 == 0) goto B67;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B67;

    B81:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B67;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B67;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x21 == 0) goto B67;
        if (x23 == 0) goto B67;
        // cmp w9, #1
        if (ArmCondition.LT) goto B29;
        goto B88;

    B87:
        // cmp w8, w9
        if (ArmCondition.GE) goto B29;

    B88:
        // cmp w8, w9
        if (ArmCondition.HS) goto B104;
        if (x21 == 0) goto B67;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B92;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B87;

    B92:
        if (x0 == 0) goto B67;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B67;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B67;
        UIPartsRewardConfirmDialogCellItem.Setup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        UserDataManager.GetVirtualLiveReward(/* … */);
        if (x0 == 0) goto B99;
        goto B100;

    B99:

    B100:
        // cmp w8, #0
        PaidVirtualLiveBuyRewardCellItem.SetGetIconActive(/* … */);
        if (x0 == 0) goto B67;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B87;
        if (x0 == 0) goto B67;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B87;

    B104:
        UnresolvedCall();
    }

}
