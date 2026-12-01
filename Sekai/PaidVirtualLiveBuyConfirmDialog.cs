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
        // Generated implementations: 1, 144 bytes total.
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
        if (w8 != 0) goto B22;
        if (x21 == 0) goto B67;
        if ((w8 & (1UL << 0)) != 0) goto B116;
        UnresolvedCall();

    B116:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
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
        if (x21 != 0) goto B111;
        goto B67;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B67;
        System.String.Format(/* … */);
        if (x21 == 0) goto B67;

    B111:
        UI.CustomTextMesh.SetText(/* … */);
        PaidVirtualLiveBuyConfirmDialog.SetupReward(/* … */);
        if (x0 == 0) goto B67;
        _ = CrystalShop.ShopConfirmDialogPriceParts.IsPaidJewel;
        if ((w0 & (1UL << 0)) == 0) goto B44;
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
        goto B130;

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

    B130:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B67;

    B131:
        // cmp w9, w8
        if (ArmCondition.GE) goto B112;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x8 == 0) goto B67;
        // cmp w9, w10
        if (ArmCondition.HS) goto B104;
        if (x0 == 0) goto B67;
        UIPartsCharacterIcon.Setup(/* … */);
        if (x8 != 0) goto B131;

    B67:
        UnresolvedCall();

    B112:
        return;

    B104:
        UnresolvedCall();
    }

    private void SetupReward(PaidVirtualLiveBuyConfirmDialogSetting setting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B29;
        if (x0 == 0) goto B29;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B26;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B14;
        PaidVirtualLiveBuyConfirmDialogSetting.GetArchiveReward(/* … */);
        if (x0 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if (x23 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        goto B19;

    B14:
        if (x0 == 0) goto B29;

    B16:
        TailCall(UnityEngine.GameObject.SetActive);

    B17:

    B30:
        PaidVirtualLiveBuyRewardCellItem.SetGetIconActive(/* … */);
        // cmp x24, x8
        if (ArmCondition.GE) goto B27;

    B19:
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B29;
        UIPartsRewardConfirmDialogCellItem.Setup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        UserDataManager.GetVirtualLiveReward(/* … */);
        if (x0 != 0) goto B17;
        goto B30;

    B26:
        return;

    B27:
        if (x0 == 0) goto B29;
        goto B16;

    B29:
        UnresolvedCall();
    }

}
