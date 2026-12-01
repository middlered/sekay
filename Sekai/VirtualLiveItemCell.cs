// Sekai.VirtualLiveItemCell
namespace Sekai;

class VirtualLiveItemCell
{
    public VirtualLiveItemCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    protected virtual void LoadThumbnail()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        AssetBundleNames.GetVirtualLiveItemThumbnailName(/* … */);
        if (x8 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        AssetBundleNames.GetVirtualLiveItemThumbnailName(/* … */);
        if (x8 == 0) goto B9;

    B6:
        if (x8 == 0) goto B9;
        if (x19 == 0) goto B9;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B9:
        UnresolvedCall();
    }

    public void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void SetCellActive(bool isActive)
    {
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w19 == 0) goto B4;
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.CustomButton.HideCover);

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.CustomButton.ShowCover);

    B6:
        UnresolvedCall();
    }

    protected void SetCostIconActive(VirtualLiveCurrencyType currencyType)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        // cmp w20, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, #3
        TailCall(Sekai.VirtualLiveItemCell.SetupOverrideCostIcon);

    B5:
        UnresolvedCall();
    }

    public void Setup(VirtualLiveItemCellViewData viewData, VirtualLiveCurrencyType currencyType, VirtualLiveController controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = MasterVirtualItem.VirtualItemLabelType;
        if (x22 == 0) goto B11;
        // cmp w0, #2
        UnityEngine.GameObject.SetActive(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B11:
        UnresolvedCall();
    }

    private void SetupOverrideCostIcon(bool isActive)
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
        if (w20 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        _ = Core.VirtualLive.VirtualLiveOverrideCostData.IconAssetbundleName;
        if (x19 != 0) goto B12;

    B10:
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B10;

    B12:
        TailCall(Sekai.UIPartsVirtualLiveOverrideCostIcon.Setup);
    }

    public void UnloadOverrideCostIcon()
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
        TailCall(Sekai.UIPartsVirtualLiveOverrideCostIcon.Unload);

    B8:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B34;
        // cmp w8, #0xa
        if (ArmCondition.LT) goto B18;
        if (x8 == 0) goto B34;
        if (x21 == 0) goto B19;
        _ = ClientConfig.VirtualLive.VirtualLiveItemSendTempLimitTime;
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        TimeUtility.SecToTimestamp(/* … */);
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        if (ArmCondition.GT) goto B18;
        if (x0 == 0) goto B34;
        VirtualLiveItemCellViewData.RemoveStartTempLimitTimestamp(/* … */);
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B34;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B34;
        UI.CustomButton.HideCover(/* … */);
        if (x8 == 0) goto B34;

    B18:
        return;

    B19:
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        TimeUtility.GetCurrentTimestamp(/* … */);
        _ = ClientConfig.VirtualLive.VirtualLiveItemSendIntervalTime;
        TimeUtility.SecToTimestamp(/* … */);
        // cmp x22, x8
        if (ArmCondition.GE) goto B25;
        if (x20 == 0) goto B34;
        VirtualLiveItemCellViewData.RemoveStartTempLimitTimestamp(/* … */);
        return;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x20 == 0) goto B34;
        if (x0 == 0) goto B34;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B34;
        UI.CustomButton.ShowCover(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B34:
        UnresolvedCall();
    }

    public virtual void UpdateCell(VirtualLiveCurrencyType currencyType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #2
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B53;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B53;
        UI.CustomButton.HideCover(/* … */);
        if (x0 == 0) goto B53;
        CallIndirect(x9);
        VirtualLiveItemCell.SetCostIconActive(/* … */);
        if (x0 == 0) goto B53;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x20 == 0) goto B53;
        CallIndirect(x9);
        if (x8 == 0) goto B31;
        if (x21 == 0) goto B31;
        _ = ClientConfig.VirtualLive.VirtualLiveItemSendTempLimitTime;
        if (w9 != 0) goto B56;
        UnresolvedCall();

    B56:
        TimeUtility.SecToTimestamp(/* … */);
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x8, x0
        if (x0 != 0) goto B32;
        goto B53;

    B20:
        if (x0 == 0) goto B53;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x21 == 0) goto B53;
        CallIndirect(x9);
        if (x0 == 0) goto B53;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B53;
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        VirtualLiveUtility.GetVirtualItemQuantity(/* … */);
        if (x0 == 0) goto B53;
        Core.VirtualLive.VirtualLiveController.GetCurrencyCache(/* … */);
        if (x0 == 0) goto B53;
        // cmp w22, w21
        UnityEngine.Behaviour.set_enabled(/* … */);
        // cmp w22, w21
        if (ArmCondition.GT) goto B36;
        if (x0 == 0) goto B53;
        UI.CustomButton.HideCover(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B47;

    B31:
        if (x0 == 0) goto B53;

    B32:
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B53;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B67;
        if (x0 == 0) goto B53;
        TailCall(Sekai.UI.CustomButton.ShowCover);

    B36:
        if (x0 == 0) goto B53;
        UI.CustomButton.ShowCover(/* … */);
        PaletteUtility.GetColorCode(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);

    B47:
        if (x21 == 0) goto B53;
        CallIndirect(x9);
        VirtualLiveItemCell.SetCostIconActive(/* … */);
        return;

    B67:
        if (x0 == 0) goto B53;
        TailCall(Sekai.UI.CustomButton.HideCover);

    B53:
        UnresolvedCall();
    }

    public bool get_IsActive()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B5:
        UnresolvedCall();
    }

    public VirtualLiveItemCellViewData get_ViewData()
    {
        return Result();
    }

}
