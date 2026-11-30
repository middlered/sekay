// Sekai.ScreenLayerTicketExchange
namespace Sekai;

class ScreenLayerTicketExchange
{
    public ScreenLayerTicketExchange()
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
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerExchangeBase<object>..ctor);
    }

    private MasterMaterialExchangeSummary GetCurrentMasterMaterialExchangeSummary()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        MaterialExchangeUtility.TryGetMaterialExchangeSummaryWithInCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);

    B7:
        if (x0 == 0) goto B10;
        return Result();

    B9:
        return Result();

    B10:
        if (x8 == 0) goto B23;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B13:
        if (w8 == 0) goto B21;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B23:
        UnresolvedCall();
    }

    protected override List<TicketExchangeShopTabCellData> GetLeftTabData()
    {
        // Generated implementations: 2, 172 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        MaterialExchangeUtility.GetAlivableExchangeSummries(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x21 == 0) goto B7;

    B4:
        System.Array.Sort<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B10;
        goto B23;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B4;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Array.Sort<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B23;

    B10:
        // cmp w8, #1
        if (x19 == 0) goto B17;
        if (ArmCondition.LT) goto B22;
        goto B14;

    B13:
        // cmp w24, w8
        if (ArmCondition.GE) goto B22;

    B14:
        if (x23 == 0) goto B23;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<CharaTicketExchange.Data.TicketExchangeShopTabCellData>(/* … */);
        UnresolvedCall();
        goto B13;

    B17:
        if (ArmCondition.LT) goto B22;

    B19:
        if (x21 == 0) goto B23;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        // cmp w22, w8
        if (ArmCondition.LT) goto B19;

    B22:
        return Result();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<CharaTicketExchange.Data.TicketExchangeShopTabCellData>(/* … */);
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerExchangeBase<object>.OnFinishStartAnimation(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        ScreenLayerTicketExchange.GetCurrentMasterMaterialExchangeSummary(/* … */);
        if (x0 == 0) goto B7;
        _ = MasterMaterialExchangeSummary.ExchangeCategoryType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B6;
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        ExchangeTabPageBase.Initialize(/* … */);
        if (x0 == 0) goto B9;
        ExchangeTabPageBase.Initialize(/* … */);
        if (x0 == 0) goto B9;
        ExchangeTabPageBase.Initialize(/* … */);
        if (x0 == 0) goto B9;
        ExchangeTabPageBase.Initialize(/* … */);
        ScreenLayerExchangeBase<object>.OnInitComponent(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;
        TailCall(Sekai.ExchangeTabPageBase.ShowErrorDialog);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerExchangeBase<object>.OnScreenStart(/* … */);
        ReadHistoryData.LoadFromStorage(/* … */);
        ScreenLayerTicketExchange.GetCurrentMasterMaterialExchangeSummary(/* … */);
        if (x0 == 0) goto B10;
        _ = MasterMaterialExchangeSummary.ExchangeCategoryType;
        // cmn w8, #3
        if (ArmCondition.HI) goto B8;
        // cmp w0, #5
        if (ArmCondition.NE) goto B7;
        _ = MasterMaterialExchangeSummary.ExchangeCategoryType;
        MaterialExchangeUtility.GetExchangeItemNum(/* … */);
        if (x19 == 0) goto B10;

    B7:
        TailCall(Sekai.ReadHistoryData.SaveToStorage);

    B8:
        MaterialExchangeUtility.GetExchangeItemNum(/* … */);
        MaterialExchangeUtility.GetExchangeItemNum(/* … */);
        if (x19 == 0) goto B10;
        TailCall(Sekai.ReadHistoryData.SaveToStorage);

    B10:
        UnresolvedCall();
    }

    protected override void OnSelectTabCell(TicketExchangeShopTabCellData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerExchangeBase<object>.OnSelectTabCell(/* … */);
        ScreenLayerTicketExchange.SetTabPage(/* … */);
        TailJumpIndirect(x2);
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        TailCall(Sekai.ScreenLayerExchangeBase<object>.OnWillExit);

    B7:
        UnresolvedCall();
    }

    private void SetTabPage(TicketExchangeShopTabCellData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerTicketExchange.GetCurrentMasterMaterialExchangeSummary(/* … */);
        if (x0 == 0) goto B23;
        _ = MasterMaterialExchangeSummary.ExchangeCategoryType;
        // cmp w8, #3
        if (ArmCondition.HI) goto B6;
        TailJumpIndirect(x10);
        goto B10;

    B6:
        goto B11;
        goto B10;
        goto B10;

    B10:

    B11:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if (x23 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        UnityEngine.Object.op_Equality(/* … */);
        if (x23 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        UnityEngine.Object.op_Equality(/* … */);
        if (x23 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        UnityEngine.Object.op_Equality(/* … */);
        if (x23 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x22 == 0) goto B23;
        TailCall(Sekai.ExchangeTabPageBase.UpdateSelectTabCellData);

    B23:
        UnresolvedCall();
    }

    protected override void SetupHeader()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        ScreenLayerTicketExchange.GetCurrentMasterMaterialExchangeSummary(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerTicketExchange.GetCurrentMasterMaterialExchangeSummary(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x21 == 0) goto B20;
        _ = MasterMaterialExchangeSummary.ExchangeCategoryType;
        // cmp w8, #3
        if (ArmCondition.HI) goto B11;
        TailJumpIndirect(x10);
        if (x19 == 0) goto B20;
        ScreenLayerHeader.SetScreenSubName(/* … */);
        goto B16;

    B11:
        return;
        if (x19 == 0) goto B20;
        TailCall(Sekai.ScreenLayerHeader.HidePlayerInfo);
        if (x19 == 0) goto B20;
        ScreenLayerHeader.SetScreenSubName(/* … */);

    B16:
        UnresolvedCall();
        goto B19;
        if (x19 == 0) goto B20;
        ScreenLayerHeader.SetScreenSubName(/* … */);
        UnresolvedCall();

    B19:
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerHeader.UpdateExtensionHeader(/* … */);
        ScreenLayerHeader.ShowPlayerInfo(/* … */);
        TailCall(Sekai.ScreenLayerHeader.InitializeExtension);

    B20:
        UnresolvedCall();
    }

    public Dictionary<int, MasterMaterialExchangeSummary> get_CacheMaterialExchangeSummaries()
    {
        return Result();
    }

    public MasterMaterialExchangeSummary.Category[] get_DisplayTypes()
    {
        return Result();
    }

    public void set_CacheMaterialExchangeSummaries(Dictionary<int, MasterMaterialExchangeSummary> value)
    {
        TailCall(Unresolved);
    }

    public void set_DisplayTypes(MasterMaterialExchangeSummary.Category[] value)
    {
        TailCall(Unresolved);
    }

}
