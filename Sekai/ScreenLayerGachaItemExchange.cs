// Sekai.ScreenLayerGachaItemExchange
namespace Sekai;

class ScreenLayerGachaItemExchange
{
    public ScreenLayerGachaItemExchange()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerExchangeBase<object>..ctor);
    }

    private static MultipleExchangeDialog.InjectData BuildMultiExchangeData(MasterGachaCeilExchange exchangeData)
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
        UserDataManager.GetGachaCeilExchange(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterGachaCeilExchangeSummary(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterGachaCeilItem(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B18;
        if (x0 == 0) goto B18;
        UserDataManager.GetGachaCeilItem(/* … */);
        if (x0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B13;
        goto B18;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;

    B13:
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x8 == 0) goto B18;
        if (x20 == 0) goto B18;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        AssetBundleNames.GetGachaItemThumbnailName(/* … */);
        UnresolvedCall();
        // cmp w27, #0
        CallConstructor<MultipleExchangeDialog.InjectData>(/* … */);
        return Result();

    B18:
        UnresolvedCall();
    }

    private bool CanPlayAreaBGM()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B3:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x1b
        if (ArmCondition.HI) goto B9;
        // tst w9, w10
        if (ArmCondition.EQ) goto B9;
        return Result();

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B8:
        UnresolvedCall();

    B9:
        // cmp w0, #0x102
        return Result();
    }

    private UniTask CheckUpdateSuiteUser()
    {
        // Async MoveNext: 2280 bytes, 121 blocks, 47 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.GachaUtility.GetOpenedMasterCeilExchangeSummaryMap x1
        // Async call: Sekai.GetSuiteUserAPI..ctor x1
        // Async call: System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Values x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 6, 2564 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void CreateItemList(MasterGachaCeilExchangeSummary masterSummary)
    {
        // Generated implementations: 3, 148 bytes total.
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

    B2:
        if (x21 == 0) goto B47;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x20 == 0) goto B47;
        if (w8 == 0) goto B11;
        if (x21 != 0) goto B15;
        goto B12;

    B11:
        UnresolvedCall();
        if (x21 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        if (x20 != 0) goto B21;
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B47;
        // cmp w8, #1
        if (ArmCondition.LT) goto B40;
        goto B25;

    B24:
        CP.LogUtility.LogError(/* … */);
        // cmp w25, w8
        if (ArmCondition.GE) goto B40;

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B47;
        if (x0 == 0) goto B47;
        MasterDataManager.GetMasterGachaCeilExchangeSummary(/* … */);
        if (x0 == 0) goto B31;
        ScreenLayerGachaItemExchange.CreateViewData(/* … */);
        if (x0 == 0) goto B47;
        UnresolvedCall();
        // cmp w25, w8
        if (ArmCondition.LT) goto B25;
        goto B40;

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B47;
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B34:
        if (w8 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B37:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B48;
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();
        goto B24;

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x21 != 0) goto B46;
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B46:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
    }

    private GachaItemExchangeCell.ViewData CreateViewData(MasterGachaCeilExchange exchange, MasterGachaCeilExchangeSummary summary)
    {
        // Generated implementations: 8, 700 bytes total.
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
        if (x19 == 0) goto B88;
        if (w8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B88;
        UserDataManager.GetGachaCeilExchange(/* … */);
        if (x0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B9;
        goto B88;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B88;

    B9:
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B88;
        if (x8 == 0) goto B88;
        if (w9 == 0) goto B89;
        if (x22 == 0) goto B88;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B88;
        MasterDataManager.GetMasterCard(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B88;
        if (x0 == 0) goto B88;
        MasterDataManager.GetAnother3DMVCutInsByCardId(/* … */);
        if (x0 == 0) goto B22;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B88;
        UserDataManager.GetCard(/* … */);
        // cmp x0, #0
        goto B23;

    B21:
        UnresolvedCall();
        CallConstructor<GachaItemExchangeCell.ViewData>(/* … */);
        goto B87;

    B22:

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B88;
        MasterDataManager.GetCardExtraByCardId(/* … */);
        System.Enum.ToString(/* … */);
        if (x27 == 0) goto B88;
        UnresolvedCall();
        if (x24 == 0) goto B30;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B88;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B31;
        if (x24 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        goto B35;

    B30:
        goto B32;

    B31:

    B32:
        UnresolvedCall();
        if (x0 != 0) goto B36;
        goto B49;

    B34:

    B35:
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B36:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B49;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B88;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B50;

    B39:
        if (x28 == 0) goto B52;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x24 != 0) goto B46;
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B46:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B54;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B55;
        goto B88;

    B49:
        if ((w21 & (1UL << 0)) == 0) goto B39;

    B50:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B55;
        goto B88;

    B52:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B55;
        goto B88;

    B54:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B88;

    B55:
        UserDataManager.GetStamps(/* … */);
        UnresolvedCall();
        if (w28 == 0) goto B58;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B67;
        goto B59;

    B58:
        if ((w21 & (1UL << 0)) != 0) goto B67;

    B59:
        if (x24 == 0) goto B67;
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        if (x25 != 0) goto B66;
        if (w9 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B66:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B68;

    B67:

    B68:
        if ((w9 & (1UL << 0)) != 0) goto B90;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B72;
        goto B73;

    B90:
        if ((w9 & (1UL << 0)) != 0) goto B73;

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();
        UnresolvedCall();
        if ((w21 & (1UL << 0)) != 0) goto B84;
        if (x26 == 0) goto B84;
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        if (x24 != 0) goto B81;
        if (w9 != 0) goto B80;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B81:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B85;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B88;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        // cmp x0, #0
        goto B91;

    B84:

    B85:

    B91:
        UnresolvedCall();
        CallConstructor<GachaItemExchangeCell.ViewData>(/* … */);

    B87:
        return Result();

    B88:
        UnresolvedCall();

    B89:
        UnresolvedCall();
    }

    private List<UserResource> GetCardExtraReward()
    {
        // Generated implementations: 3, 336 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B21;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B19;
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B8;
        if (x22 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x22 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetCardExtraByCardId(/* … */);
        if (x0 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        goto B20;

    B19:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    protected override List<GachaExchangeTabCellData> GetLeftTabData()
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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B29;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B33;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B30;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        AssetBundleNames.GetGachaLogoName(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListThumbnailCell.ThumbnailViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<ExchangeShop.Data.GachaExchangeTabCellData>(/* … */);
        if (x19 == 0) goto B31;
        UnresolvedCall();
        goto B9;

    B20:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        if (w8 == 0) goto B24;
        if (x20 != 0) goto B28;
        goto B25;

    B24:
        UnresolvedCall();
        if (x20 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);

    B29:
        return Result();

    B30:
        UnresolvedCall();
        goto B32;

    B31:
        UnresolvedCall();

    B32:

    B33:
        UnresolvedCall();
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsNullOpenedItemExchange()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        // Async MoveNext: 2616 bytes, 173 blocks, 65 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource..ctor x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource.TrySetResult x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCompletionSource.get_Task x2
        // Async call: Sekai.AssetBundleManager.InitBundleListDownloadInfo x1
        // Async call: Sekai.ScreenLayerExchangeBase<object>.OnBoot x1
        // Async call: Sekai.ScreenLayerGachaItemExchange.PostProcessDownload x1
        // Async call: Sekai.ScreenLayerGachaItemExchange.SetUserAssetBundleNames x1
        // Async call: Sekai.ScreenLayerLoading.SetupFileListDownload x1
        // Async call: Sekai.ScreenLayerLoading.StartDownload x1
        // Async call: Sekai.ScreenManager.ShowLoadingScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 2744 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickCell(GachaItemExchangeCell cell)
    {
        // Async MoveNext: 1712 bytes, 116 blocks, 42 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.GachaItemExchangeConfirmDialog.Setup x1
        // Async call: Sekai.MasterDataManager.GetMasterResourceBox x1
        // Async call: Sekai.MasterResourceBox.IsExistDetails x1
        // Async call: Sekai.MultipleExchangeDialog.Setup x1
        // Async call: Sekai.ScreenLayerGachaItemExchange.BuildMultiExchangeData x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Action..ctor x2
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 1724 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnClickDialogOK()
    {
        // Async MoveNext: 3104 bytes, 211 blocks, 74 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.GachaItemExchangeConfirmDialog.get_SubstituteCostCount x1
        // Async call: Sekai.GachaItemExchangeConfirmDialog.get_SubstituteCostId x1
        // Async call: Sekai.GachaUtility.TransitionSpinAnimationAsync x1
        // Async call: Sekai.MasterDataManager.GetMasterCard x1
        // Async call: Sekai.MasterDataManager.GetMasterResourceBox x1
        // Async call: Sekai.ScreenLayerGachaItemExchange.UpdateSelectTabCellDataRelation x1
        // Async call: Sekai.ScreenLayerHeader.ShowScreen x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.Service.GachaItemExchangeDataService.Exchange x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: Sekai.UserDataManager.GetCard x1
        // Async call: Sekai.UserGachaCeilExchangeRequest..ctor x1
        // Async call: Sekai.UserGachaCeilItemExchangeRequest..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.String.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 3, 3288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnDownloadError(AssetBundleManager.DownloadInfo downloadInfo)
    {
        // Generated implementations: 1, 168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.UIUtility.ShowDownloadErrorDialog);
    }

    private void OnDownloadFinished(AssetBundleManager.DownloadInfo downloadInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        ScreenLayerGachaItemExchange.PostProcessDownload(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.ScreenManager.ReleaseLoadingScreen);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;
        goto B16;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B16;

    B8:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x1b
        if (ArmCondition.HI) goto B10;
        // tst w8, w9
        if (ArmCondition.NE) goto B15;

    B10:
        // cmp w0, #0x102
        if (ArmCondition.EQ) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B16;
        OutGameController.PlayBgm(/* … */);

    B15:
        TailCall(Sekai.ScreenLayerExchangeBase<object>.OnExited);

    B16:
        UnresolvedCall();
    }

    private UniTask OnFinishedExchangeResultDialog()
    {
        // Async MoveNext: 1704 bytes, 99 blocks, 42 conditional branches.
        // Generated implementations: 2, 1716 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerExchangeBase<object>.OnInitComponent(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        ScreenLayerGachaItemExchange.UpdateSelectTabCellDataRelation(/* … */);
        TutorialUtility.ShowTutorialSlideByType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        UserDataManager.add_OnUpdateGachaCeilItem(/* … */);
        UnresolvedCall();
        CallConstructor<Service.GachaItemExchangeDataService>(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    private void OnInitializeExchangeHeader(HeaderExtensionBase extention)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x19 == 0) goto B7;
        // cmp w12, w11
        if (ArmCondition.LO) goto B7;
        // cmp x10, x9
        if (ArmCondition.NE) goto B7;
        TailCall(Sekai.GachaItemExchangeHeaderExtension.Setup);

    B7:
        UnresolvedCall();
    }

    protected override void OnSelectTabCell(GachaExchangeTabCellData tabCellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        ScreenLayerExchangeBase<object>.OnSelectTabCell(/* … */);
        TailCall(Sekai.ScreenLayerGachaItemExchange.UpdateSelectTabCellDataRelation);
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
        GachaItemExchangeCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B9:
        UnresolvedCall();
    }

    private void OnSetupCellTabList(UIPartsTabListCellBase cell, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        // cmp w11, w10
        if (ArmCondition.LO) goto B16;
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        // cmp x9, x8
        if (x8 == 0) goto B16;
        if (x19 == 0) goto B16;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        TailCall(UnityEngine.Transform.set_localScale);

    B14:
        if (x8 == 0) goto B16;

    B16:
        UnresolvedCall();
    }

    private void OnUpdateCeilItem(UserGachaCeilItem[] update)
    {
        TailCall(Sekai.ScreenLayerGachaItemExchange.UpdateSelectTabCellDataRelation);
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        UserDataManager.remove_OnUpdateGachaCeilItem(/* … */);
        TailCall(Sekai.ScreenLayerExchangeBase<object>.OnWillExit);

    B4:
        UnresolvedCall();
    }

    private void PostProcessDownload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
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
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        AssetManager.LoadAssetBundle(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B19;
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetUserAssetBundleNames()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B26;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleNames.GetGachaLogoName(/* … */);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        goto B10;

    B21:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void SetupHeader()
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
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(Sekai.ScreenLayerHeader.UpdateExtensionHeader);

    B8:
        UnresolvedCall();
    }

    protected override void SetupLeftTab()
    {
        // Generated implementations: 4, 384 bytes total.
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
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x1 != 0) goto B8;
        if (x8 == 0) goto B20;
        if (w9 == 0) goto B21;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        if (w8 == 0) goto B24;
        if (x1 != 0) goto B26;
        goto B13;

    B24:
        UnresolvedCall();
        if (x1 != 0) goto B26;

    B13:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B20;
        if (x21 == 0) goto B20;
        CallIndirect(x9);
        CallIndirect(x9);

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    private UniTask ShowGetAvatarAccessoryDialog()
    {
        // Async MoveNext: 3368 bytes, 206 blocks, 82 conditional branches.
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x3
        // Async call: Sekai.DialogUtility.ShowGetResourceDialogAsync x3
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ScreenLayerGachaItemExchange.GetCardExtraReward x1
        // Async call: Sekai.UserResource.get_ResourceType x1
        // Async call: Sekai.WordingManager.Get x3
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x3
        // Generated implementations: 2, 3380 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowGetCostumeDialog()
    {
        // Async MoveNext: 1360 bytes, 81 blocks, 33 conditional branches.
        // Async call: Sekai.CostumeUtility.SortCostumeReward x1
        // Async call: Sekai.DialogUtility.ShowGetCostumeDialog x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 3, 1460 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UpdateSelectTabCellDataRelation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        if ((w9 & (1UL << 0)) != 0) goto B4;
        ScreenLayerGachaItemExchange.CreateItemList(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B37;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x20 == 0) goto B38;
        UI.ListView.SetContentPosition(/* … */);
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B40;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TimeUtility.TimestampToDateTime(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = System.DateTime.Year;
        UnresolvedCall();
        if (x21 == 0) goto B41;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B48;

    B19:
        if (w8 == 0) goto B42;
        UnresolvedCall();
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B49;

    B22:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B43;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B50;

    B25:
        // cmp w8, #2
        if (ArmCondition.LS) goto B44;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B51;

    B28:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B45;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B52;

    B31:
        // cmp w8, #4
        if (ArmCondition.LS) goto B46;
        UnresolvedCall();
        if (x20 == 0) goto B47;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x0 == 0) goto B4;
        ScreenLayerHeader.InitializeExtension(/* … */);

    B4:
        return;

    B36:
        UnresolvedCall();
        goto B83;

    B37:
        UnresolvedCall();
        goto B83;

    B38:
        UnresolvedCall();
        goto B83;

    B39:
        UnresolvedCall();
        goto B83;

    B40:
        UnresolvedCall();
        goto B83;

    B41:
        UnresolvedCall();
        goto B83;

    B42:
        UnresolvedCall();
        goto B83;

    B43:
        UnresolvedCall();
        goto B83;

    B44:
        UnresolvedCall();
        goto B83;

    B45:
        UnresolvedCall();
        goto B83;

    B46:
        UnresolvedCall();
        goto B83;

    B47:
        UnresolvedCall();
        goto B83;

    B48:
        UnresolvedCall();
        UnresolvedCall();
        goto B83;

    B49:
        UnresolvedCall();
        UnresolvedCall();
        goto B83;

    B50:
        UnresolvedCall();
        UnresolvedCall();
        goto B83;

    B51:
        UnresolvedCall();
        UnresolvedCall();
        goto B83;

    B52:
        UnresolvedCall();
        UnresolvedCall();
        goto B83;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B84;
        ScreenManager.BackUIScreen(/* … */);
        return;

    B82:
        UnresolvedCall();
        UnresolvedCall();

    B83:

    B84:
        UnresolvedCall();
        UnresolvedCall();

    B85:
        UnresolvedCall();
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
