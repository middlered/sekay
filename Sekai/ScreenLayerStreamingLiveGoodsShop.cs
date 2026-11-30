// Sekai.ScreenLayerStreamingLiveGoodsShop
namespace Sekai;

class ScreenLayerStreamingLiveGoodsShop
{
    public ScreenLayerStreamingLiveGoodsShop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private ScreenLayerStreamingLiveGoodsShop.TabCellData CreateCollectionGachaTabData()
    {
        // Generated implementations: 3, 124 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B66;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        MasterDataManager.GetMasterCustomProfileGachaTabParents(/* … */);
        if (x8 == 0) goto B9;
        // cmp w12, w10
        if (ArmCondition.HS) goto B11;
        // cmp w12, w10
        if (ArmCondition.LO) goto B12;

    B7:
        // cmp x10, x9
        UnresolvedCall();
        VirtualShopUtility.GetBoothShopInCurrentVirtualLive(/* … */);
        if (x0 != 0) goto B13;
        goto B66;

    B9:
        UnresolvedCall();
        VirtualShopUtility.GetBoothShopInCurrentVirtualLive(/* … */);
        if (x0 != 0) goto B13;
        goto B66;

    B11:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B7;

    B12:
        UnresolvedCall();
        VirtualShopUtility.GetBoothShopInCurrentVirtualLive(/* … */);
        if (x0 == 0) goto B66;

    B13:
        Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachaById(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B19;
        if (x24 == 0) goto B66;
        if (x8 == 0) goto B66;
        if (w8 != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        goto B65;

    B19:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B66;
        // cmp w8, #1
        if (ArmCondition.LT) goto B40;
        goto B24;

    B22:

    B23:
        // cmp w19, w8
        if (ArmCondition.GE) goto B40;

    B24:
        if ((w21 & (1UL << 0)) != 0) goto B40;
        if (x8 == 0) goto B66;
        if (x23 == 0) goto B66;
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B30;

    B29:
        // cmp x22, x8
        if (ArmCondition.GE) goto B23;

    B30:
        Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachaById(/* … */);
        if (x0 == 0) goto B66;
        _ = CustomProfile.MasterCustomProfileCollectionGacha.CustomProfileGachaCategory;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B29;
        if (w8 == 0) goto B35;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (w0 == 0) goto B29;
        goto B36;

    B35:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (w0 == 0) goto B29;

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        AssetBundleNames.GetCollectionGachaLogoName(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListThumbnailCell.ThumbnailViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B66;
        UnresolvedCall();
        goto B29;

    B40:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B48;
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B66;
        if (w8 != 0) goto B18;
        goto B17;

    B45:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnityEngine.Debug.LogError(/* … */);

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        goto B53;

    B50:
        if (x20 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B66;

    B53:
        if (x19 == 0) goto B66;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        WordingManager.Get(/* … */);
        if (w8 == 0) goto B59;
        if (x21 != 0) goto B63;
        goto B60;

    B59:
        UnresolvedCall();
        if (x21 != 0) goto B63;

    B60:
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B63:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        if (x20 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();

    B65:
        UnresolvedCall();
        return Result();

    B66:
        UnresolvedCall();
    }

    private void InitializePage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    private void InitializeTab()
    {
        // Generated implementations: 1, 28 bytes total.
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

    B2:
        if (x8 == 0) goto B5;
        if (x8 != 0) goto B14;
        goto B15;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        if (w8 == 0) goto B29;
        UnresolvedCall();
        ScreenLayerStreamingLiveGoodsShop.CreateCollectionGachaTabData(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B30;

    B12:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B15;

    B14:
        if (w8 != 0) goto B18;

    B15:
        if (x8 == 0) goto B28;
        // cmp w9, w10
        if (ArmCondition.HS) goto B29;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B28;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x21 != 0) goto B25;
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        TailCall(Sekai.UI.UIPartsLeftTabListController.Initialize);

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;

    B6:
        if (x8 == 0) goto B14;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        if (x0 == 0) goto B15;
        // cmp w10, w9
        if (ArmCondition.LO) goto B16;
        // cmp x8, x1
        if (ArmCondition.NE) goto B16;

    B14:
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<VirtualBoothShop.State.GoodsState>(/* … */);
        if (x20 == 0) goto B29;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<VirtualBoothShop.State.CollectionGachaState>(/* … */);
        if (x20 == 0) goto B29;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B29;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.AddScreen(/* … */);

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;

    B21:
        ScreenLayerStreamingLiveGoodsShop.InitializeTab(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B29;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B26:
        if (x0 == 0) goto B29;
        SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.ChangeUseVirtualCoinHeader(/* … */);
        ScreenLayerStreamingLiveGoodsShop.InitializeTab(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B29:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnSelectTab(UIPartsLeftTabListCellBase.ViewData viewData)
    {
        // Generated implementations: 2, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (x9 == 0) goto B18;
        if (w9 == 0) goto B13;
        if (x21 == 0) goto B18;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        if (x9 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        if (x9 == 0) goto B18;
        // cmp w13, w12
        if (ArmCondition.LO) goto B18;
        // cmp x11, x10
        if (ArmCondition.NE) goto B18;
        goto B15;

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B18;

    B15:
        if (x0 == 0) goto B18;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    private void OnSetupCellTabList(UIPartsTabListCellBase cell, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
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
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        // cmp x9, x8
        if (ArmCondition.NE) goto B15;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        TailCall(UnityEngine.Transform.set_localScale);

    B15:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayer.ScreenWillExitDone(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B4:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.SuperVirtualLive.ScreenLayerSuperVirtualLiveLobbyHeader.ChangeToNormalHeader);

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

}
