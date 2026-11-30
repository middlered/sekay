// Sekai.ScreenLayerMasterLessonMaterialExchange
namespace Sekai;

class ScreenLayerMasterLessonMaterialExchange
{
    public ScreenLayerMasterLessonMaterialExchange()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerExchangeBase<object>..ctor);
    }

    private MaterialExchangeMeansSelectDialogViewData CreateExchangeMeansSelectDialogViewData(MasterMaterialExchange materialExchange, MaterialExchangeMeansCostsData[] costsDataArray, MasterResourceBox resourceBox)
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x22 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<MaterialExchangeMeansSelectDialogViewData>(/* … */);
        return Result();
    }

    private void CreateItemList(ScreenLayerMasterLessonMaterialExchange.PageType type)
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
        if (x19 == 0) goto B73;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        ScreenLayerMasterLessonMaterialExchange.GetMasterMaterialExchangeCategory(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        MasterDataManager.GetMasterMaterialExchangeSummaries(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B73;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x22 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B73;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if (x0 == 0) goto B66;
        goto B25;

    B24:
        if (x22 == 0) goto B66;

    B25:
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B54;
        if (x22 == 0) goto B69;
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B71;
        if (x0 == 0) goto B70;
        UserDataManager.GetMaterialExchange(/* … */);
        MaterialExchangeMeansCostsData.CreateMeansCostsDataArray(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B68;
        MasterDataManager.GetMasterResourceBox(/* … */);
        UnresolvedCall();
        CallConstructor<ExchangeShopCell.ViewData>(/* … */);
        if (x24 == 0) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ExchangeShopCell.MultipleExchangeMeansCostViewData>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerMasterLessonMaterialExchange.CreateExchangeMeansSelectDialogViewData(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B50;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if (x23 == 0) goto B24;
        if (w8 == 0) goto B24;

    B47:
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if (x23 == 0) goto B52;
        if (w8 == 0) goto B52;

    B50:
        if (x0 == 0) goto B72;
        UnresolvedCall();
        goto B24;

    B52:
        if (x0 == 0) goto B74;
        UnresolvedCall();
        goto B24;

    B54:
        if (x22 == 0) goto B62;

    B55:
        if (x9 == 0) goto B59;

    B57:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B60;
        if (ArmCondition.NE) goto B57;

    B59:
        UnresolvedCall();
        goto B61;

    B60:

    B61:
        CallIndirect(x8);

    B62:
        if (x21 != 0) goto B76;
        if (x0 == 0) goto B73;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x0 == 0) goto B73;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        return;

    B66:
        UnresolvedCall();
        goto B75;

    B67:
        UnresolvedCall();
        goto B75;

    B68:
        UnresolvedCall();
        goto B75;

    B69:
        UnresolvedCall();
        goto B75;

    B70:
        UnresolvedCall();
        goto B75;

    B71:
        UnresolvedCall();
        goto B75;

    B72:
        UnresolvedCall();
        goto B75;

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();

    B75:

    B76:
        UnresolvedCall();
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;
        goto B100;

    B100:
        // cmp w1, #1
        if (ArmCondition.NE) goto B104;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B55;
        goto B62;

    B104:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private MultipleExchangeDialog.InjectData CreateMultipleExchangeDialogInjectData(MasterMaterialExchange exchange, MasterMaterialExchangeCost cost)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B9;
        if (x0 == 0) goto B9;
        UserDataManager.GetMaterialExchange(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterMaterialExchangeSummary(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x19 == 0) goto B9;
        _ = ApiData.MasterMaterialExchangeCost.ResourceType;
        Utility.UserDataUtility.GetHaveQuantity(/* … */);
        if (x23 == 0) goto B9;
        UnresolvedCall();
        System.String.Format(/* … */);
        ScreenLayerMasterLessonMaterialExchange.GetCostResourceName(/* … */);
        UnresolvedCall();
        // cmp w28, #0
        CallConstructor<MultipleExchangeDialog.InjectData>(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    private List<MasterLessonMaterialExchangeTabCellData> CreateMysekaiSceneTabs()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterLessonMaterialExchange.Data.MasterLessonMaterialExchangeTabCellData>(/* … */);
        if (x19 == 0) goto B6;
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    private List<MasterLessonMaterialExchangeTabCellData> CreateOutGameSceneTabs()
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterLessonMaterialExchange.Data.MasterLessonMaterialExchangeTabCellData>(/* … */);
        if (x19 == 0) goto B6;
        UnresolvedCall();
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterLessonMaterialExchange.Data.MasterLessonMaterialExchangeTabCellData>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListTextCell.TextViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterLessonMaterialExchange.Data.MasterLessonMaterialExchangeTabCellData>(/* … */);
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    private bool ExistsMultipleExchangeMeansItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        _ = ExchangeShopCell.ViewData.IsMultipleExchangeMeans;
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B18;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private ScreenLayerMasterLessonMaterialExchange.BootData GetBootData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B3:
        if (x20 == 0) goto B10;
        // cmp w10, w9
        if (ArmCondition.LO) goto B23;
        // cmp x8, x1
        if (ArmCondition.NE) goto B23;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:
        if (x20 != 0) goto B6;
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
        UnresolvedCall();
        CallConstructor<ScreenLayerMasterLessonMaterialExchange.BootData>(/* … */);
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

    private string GetCostResourceName(MasterMaterialExchangeCost cost)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        if (x0 == 0) goto B6;
        return Result();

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
        return Result();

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

    private int GetItemCount(MasterMaterialExchangeSummary summary)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B21;
        _ = MasterMaterialExchangeSummary.ExchangeCategoryType;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B8;
        // cmp w0, #8
        if (ArmCondition.EQ) goto B7;
        // cmp w0, #2
        if (ArmCondition.NE) goto B9;
        TailCall(Sekai.Utility.UserDataUtility.GetHaveQuantity);

    B7:
        TailCall(Sekai.Utility.UserDataUtility.GetHaveQuantity);

    B8:
        TailCall(Sekai.Utility.UserDataUtility.GetHaveQuantity);

    B9:
        _ = MasterMaterialExchangeSummary.ExchangeCategoryType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();
    }

    protected override List<MasterLessonMaterialExchangeTabCellData> GetLeftTabData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B7;
        TailCall(Sekai.ScreenLayerMasterLessonMaterialExchange.CreateOutGameSceneTabs);

    B6:
        TailCall(Sekai.ScreenLayerMasterLessonMaterialExchange.CreateMysekaiSceneTabs);

    B7:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B9:
        if (w8 == 0) goto B17;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B19:
        UnresolvedCall();
    }

    private MasterMaterialExchangeSummary.Category GetMasterMaterialExchangeCategory(ScreenLayerMasterLessonMaterialExchange.PageType type)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        // cmp w19, #3
        if (ArmCondition.HS) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w19, #3
        if (ArmCondition.LO) goto B2;

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        goto B7;
    }

    private void InitializeHeaderCeilItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterMaterialExchangeSummary(/* … */);
        ScreenLayerMasterLessonMaterialExchange.ExistsMultipleExchangeMeansItem(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (x0 == 0) goto B15;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B9:
        UnresolvedCall();
        CallConstructor<MaterialExchangeHeaderCeilItem.ViewData>(/* … */);
        if (x21 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B15;
        UnresolvedCall();
        ScreenLayerMasterLessonMaterialExchange.GetItemCount(/* … */);
        if (x0 == 0) goto B15;
        MaterialExchangeHeaderCeilItem.Setup(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        UnresolvedCall();
    }

    private void InitializeScreenView(ScreenLayerMasterLessonMaterialExchange.PageType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerMasterLessonMaterialExchange.CreateItemList(/* … */);
        if (x0 == 0) goto B8;
        // cmp w20, #2
        UI.CustomButton.SetActive(/* … */);
        ScreenLayerMasterLessonMaterialExchange.InitializeHeaderCeilItem(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UI.ListView.CreateViewItem(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B8:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MaterialExchangeSelectedMaterialData>(/* … */);
        UnresolvedCall();
        ScreenLayerMasterLessonMaterialExchange.GetBootData(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetCommonEventThumbnailName(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Mysekai.MysekaiUtility.HideMysekaiMultiplayUI(/* … */);

    B9:
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B10:
        UnresolvedCall();
    }

    private void OnCancelExchangeCostSelect(MasterMaterialExchangeCost cost, Vector2 scrollPosition)
    {
        if (x0 == 0) goto B2;
        MaterialExchangeSelectedMaterialData.SelectExchangeCost(/* … */);
        TailCall(Sekai.ScreenLayerMasterLessonMaterialExchange.ShowExchangeMeansSelectDialog);

    B2:
        UnresolvedCall();
    }

    private void OnClickCell(ExchangeShopCell cell)
    {
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = ExchangeShopCell.ViewData.IsMultipleExchangeMeans;
        if (w0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        MaterialExchangeSelectedMaterialData.SelectExchangeItem(/* … */);
        TailCall(Sekai.ScreenLayerMasterLessonMaterialExchange.ShowExchangeMeansSelectDialog);

    B5:
        TailCall(Sekai.ScreenLayerMasterLessonMaterialExchange.ShowMultipleExchangeDialog);

    B6:
        UnresolvedCall();
    }

    private void OnClickDialogOK(MasterMaterialExchangeCost cost)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        if (x9 == 0) goto B8;
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<PutUserMaterialExchangeAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void OnClickWaitingRoom()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void OnDecideExchangeCost(MasterMaterialExchange exchange, MasterMaterialExchangeCost cost, Vector2 scrollPosition)
    {
        // Generated implementations: 2, 120 bytes total.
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
        CallConstructor<ScreenLayerMasterLessonMaterialExchange.<>c__DisplayClass23_0>(/* … */);
        if (x22 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        MaterialExchangeSelectedMaterialData.SelectExchangeCost(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B15;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B9:
        ScreenLayerMasterLessonMaterialExchange.CreateMultipleExchangeDialogInjectData(/* … */);
        if (x0 == 0) goto B15;
        MultipleExchangeDialog.Setup(/* … */);
        if (x0 == 0) goto B15;
        _ = MaterialExchangeSelectedMaterialData.CurrentExchangeCount;
        if (x19 == 0) goto B15;
        TailCall(Sekai.MultipleExchangeDialog.SetSelectedNum);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnDecideExchangeMeans(int selectedMeansIndex)
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B15;
        if (x9 == 0) goto B15;
        // cmp w10, w20
        if (ArmCondition.LS) goto B16;
        MaterialExchangeSelectedMaterialData.SelectExchangeMeans(/* … */);
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B15;
        if (x9 == 0) goto B15;
        // cmp w9, #2
        if (ArmCondition.GE) goto B14;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerMasterLessonMaterialExchange.ShowMultipleExchangeDialog(/* … */);
        if (x0 == 0) goto B15;
        _ = MaterialExchangeSelectedMaterialData.CurrentExchangeCount;
        if (x19 == 0) goto B15;
        TailCall(Sekai.MultipleExchangeDialog.SetSelectedNum);

    B14:
        TailCall(Sekai.ScreenLayerMasterLessonMaterialExchange.ShowMaterialExchangeCostSelectDialog);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    private void OnExecutedMaterialExchangeAPICallBackResponce(APICore<EmptyRequest, UserExchangeResponse> param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B15;
        MaterialExchangeSelectedMaterialData.ClearExchangeItem(/* … */);
        if (x0 == 0) goto B15;
        UI.ListView.GetContentPosition(/* … */);
        if (x20 == 0) goto B15;
        MaterialExchangeSelectedMaterialData.SetExchangeItemListScrollPosition(/* … */);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B15;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UIUtility.ShowRewardDialog(/* … */);
        ScreenLayerMasterLessonMaterialExchange.InitializeScreenView(/* … */);

    B14:
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        ScreenLayerExchangeBase<object>.OnInitComponent(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B8:
        UnresolvedCall();
    }

    protected override void OnSelectTabCell(MasterLessonMaterialExchangeTabCellData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        ScreenLayerExchangeBase<object>.OnSelectTabCell(/* … */);
        if (x0 == 0) goto B5;
        MaterialExchangeSelectedMaterialData.Clear(/* … */);
        if (x8 == 0) goto B5;
        TailCall(Sekai.ScreenLayerMasterLessonMaterialExchange.InitializeScreenView);

    B5:
        UnresolvedCall();
    }

    private void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.HS) goto B5;
        goto B6;

    B5:
        // cmp x9, x8

    B6:
        if (x0 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B9;
        ExchangeShopCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B9:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerExchangeBase<object>.OnWillExit(/* … */);
        if (x8 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (w8 == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI);

    B6:
        return;

    B7:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI);

    B8:
        UnresolvedCall();
    }

    protected override void SetupHeader()
    {
        return;
    }

    private void ShowExchangeMeansSelectDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B9;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B9;
        if (x9 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Sekai.ExchangeMeansSelectDialog.Setup);

    B9:
        UnresolvedCall();
    }

    private void ShowMaterialExchangeCostSelectDialog()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B10;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        MaterialExchangeCostSelectDialog.Setup(/* … */);
        if (x8 == 0) goto B10;
        TailCall(Sekai.MaterialExchangeCostSelectDialog.SetScrollPosition);

    B10:
        UnresolvedCall();
    }

    private void ShowMultipleExchangeDialog(ExchangeShopCell.ViewData cellViewData, Action<int> onClickCancel)
    {
        // Generated implementations: 2, 224 bytes total.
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
        CallConstructor<ScreenLayerMasterLessonMaterialExchange.<>c__DisplayClass19_0>(/* … */);
        if (x23 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B14;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B13;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B10:
        if (x8 == 0) goto B14;
        ExchangeShopUtility.BuildMultiExchangeData(/* … */);
        if (x0 == 0) goto B14;
        MultipleExchangeDialog.Setup(/* … */);

    B13:
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
    }

}
