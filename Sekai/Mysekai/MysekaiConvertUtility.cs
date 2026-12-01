// Sekai.Mysekai.MysekaiConvertUtility
namespace Sekai.Mysekai;

class MysekaiConvertUtility
{
    public MysekaiConvertUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static MysekaiConvertFurnitureSlotModel[] CreateConvertFurnitureSlotModels()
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        _ = MasterDataManager.MasterMysekaiConvertFixtureSlot;
        if (x0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        _ = MasterDataManager.MasterMysekaiConvertFixtureSlot;
        if (x0 == 0) goto B33;
        // cmp w22, #1
        if (ArmCondition.LT) goto B10;
        if (x19 == 0) goto B34;

    B35:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiConvertFurnitureSlotModel>(/* … */);
        UnresolvedCall();
        if (ArmCondition.NE) goto B35;

    B10:
        if (x19 == 0) goto B33;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B12:
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B14:
        if (w8 == 0) goto B27;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B21:
        if (w8 == 0) goto B31;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        return Result();

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiConvertFurnitureSlotModel>(/* … */);
        UnresolvedCall();
    }

    public static MysekaiConvertFurnitureItemSelectDetailViewModel CreateItemSelectDetailViewModel(int convertSlotId, IMysekaiConvertItemModel convertItemModel, Action onConvertStart)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiConvertFurnitureItemSelectDetailViewModel>(/* … */);
        if (x22 == 0) goto B4;
        Mysekai.MysekaiConvertFurnitureItemSelectDetailViewModel.Setup(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private static MysekaiConvertFurnitureItemSelectListCellData CreateItemSelectListCellData(IMysekaiConvertItemModel mysekaiConvertItemModel, IMysekaiConvertItemModel selectedConvertItem, Action<IMysekaiConvertItemModel> onSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiConvertFurnitureItemSelectListCellData>(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public static MysekaiConvertFurnitureItemSelectListCellData[] CreateItemSelectListCellDataList(IEnumerable<IMysekaiConvertItemModel> convertItemModelList, IMysekaiConvertItemModel selectedConvertItem, Action<IMysekaiConvertItemModel> onSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B66:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B52;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B47;
        goto B12;

    B11:
        if (x22 == 0) goto B47;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (x22 == 0) goto B49;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B48;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        Mysekai.MysekaiConvertUtility.CreateItemSelectListCellData(/* … */);
        if (x19 == 0) goto B50;
        UnresolvedCall();
        goto B11;

    B36:
        if (x21 == 0) goto B44;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);

    B44:
        if (x20 != 0) goto B53;
        if (x19 == 0) goto B52;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B47:
        UnresolvedCall();
        goto B51;

    B48:
        UnresolvedCall();
        goto B51;

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;

    B67:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B37;
        goto B44;

    B69:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static MysekaiConvertFixtureItemSelectTab.ConvertFixtureItemSelectTabViewData CreateItemSelectTabListCellData(MasterMysekaiConvertItemTab masterMysekaiConvertItemTab)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiConvertFixtureItemSelectTab.ConvertFixtureItemSelectTabViewData>(/* … */);
        return Result();

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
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
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    public static MysekaiConvertFixtureItemSelectTab.ConvertFixtureItemSelectTabViewData[] CreateItemSelectTabListCellDataList()
    {
        // Generated implementations: 2, 36 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        _ = MasterDataManager.MasterMysekaiConvertItemTabs;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B17:
        UnresolvedCall();
    }

    public static IEnumerable<MysekaiConvertBlueprintItemModel> CreateMysekaiConvertBlueprintItemModels(MasterMysekaiConvertItem masterMysekaiConvertItem)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B69;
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

    B69:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiConvertUtility.<>c__DisplayClass14_0>(/* … */);
        if (x19 == 0) goto B31;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterMysekaiConvertItemObtainMysekaiBlueprint(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B19;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;
        if (w8 != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiConvertBlueprintItemModel>(/* … */);
        if (x19 == 0) goto B38;
        if (w8 == 0) goto B40;
        UnresolvedCall();

    B12:
        return Result();

    B13:
        if (x8 == 0) goto B34;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        _ = MasterDataManager.MasterMysekaiConvertItemObtainMysekaiBlueprintChoices;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiConvertBlueprintItemModel>(/* … */);
        if (x19 == 0) goto B37;
        if (w8 == 0) goto B39;
        UnresolvedCall();
        goto B12;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B12;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        goto B66;

    B33:
        UnresolvedCall();
        goto B66;

    B34:
        UnresolvedCall();
        goto B66;

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B66;

    B36:
        UnresolvedCall();
        goto B66;

    B37:
        UnresolvedCall();
        goto B66;

    B38:
        UnresolvedCall();
        goto B66;

    B39:
        UnresolvedCall();
        goto B66;

    B40:
        UnresolvedCall();
        goto B66;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;

    B60:
        // cmp w1, #1
        if (ArmCondition.NE) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B65:
        UnresolvedCall();
        UnresolvedCall();

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static IMysekaiConvertItemModel CreateMysekaiConvertItemModel(int mysekaiConvertItemId, int choiceId = 0)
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
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterMysekaiConvertItem(/* … */);
        Mysekai.MysekaiConvertUtility.CreateMysekaiConvertItemModels(/* … */);
        if (x0 == 0) goto B50;
        if (x9 == 0) goto B62;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B62:
        UnresolvedCall();
        goto B63;

    B9:

    B63:
        CallIndirect(x9);

    B11:
        if (x20 == 0) goto B46;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (x20 == 0) goto B47;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B48;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        // cmp w0, w19
        if (ArmCondition.NE) goto B11;
        if (x21 != 0) goto B37;
        goto B44;

    B36:
        if (x21 == 0) goto B44;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);

    B44:
        if (x19 != 0) goto B51;
        return Result();

    B46:
        UnresolvedCall();
        goto B49;

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B37;
        goto B44;

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static IEnumerable<IMysekaiConvertItemModel> CreateMysekaiConvertItemModels()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        _ = MasterDataManager.MasterMysekaiConvertItems;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public static IEnumerable<IMysekaiConvertItemModel> CreateMysekaiConvertItemModels(MasterMysekaiConvertItem masterMysekaiConvertItem)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        if (w8 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B15;
        Mysekai.MysekaiConvertUtility.CreateMysekaiConvertRecordItemModels(/* … */);

    B7:
        return Result();

    B8:
        Mysekai.MysekaiConvertUtility.CreateMysekaiConvertBlueprintItemModels(/* … */);
        return Result();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiConvertNormalItemModel>(/* … */);
        if (x19 == 0) goto B16;
        if (x21 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B12:
        if (w8 == 0) goto B17;
        UnresolvedCall();
        goto B7;

    B14:
        UnresolvedCall();
        goto B32;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B32;

    B16:
        UnresolvedCall();
        goto B32;

    B17:
        UnresolvedCall();
        goto B32;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        goto B32;
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B31:
        UnresolvedCall();
        UnresolvedCall();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static IEnumerable<MysekaiConvertRecordItemModel> CreateMysekaiConvertRecordItemModels(MasterMysekaiConvertItem masterMysekaiConvertItem)
    {
        // Generated implementations: 2, 156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B69;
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

    B69:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiConvertUtility.<>c__DisplayClass15_0>(/* … */);
        if (x19 == 0) goto B33;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterMysekaiConvertItemObtainMysekaiMusicRecord(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B15;
        if (w8 != 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiConvertRecordItemModel>(/* … */);
        if (x19 == 0) goto B38;
        if (w8 == 0) goto B39;
        UnresolvedCall();
        goto B32;

    B11:
        if (x8 == 0) goto B36;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B15:
        Mysekai.MysekaiConvertUtility.GetValidMusicRecordCategories(/* … */);
        if (w8 == 0) goto B27;
        if (x21 != 0) goto B31;
        goto B28;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B32;

    B27:
        UnresolvedCall();
        if (x21 != 0) goto B31;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B32:
        return Result();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        goto B66;

    B35:
        UnresolvedCall();
        goto B66;

    B36:
        UnresolvedCall();
        goto B66;

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B66;

    B38:
        UnresolvedCall();
        goto B66;

    B39:
        UnresolvedCall();
        goto B66;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;

    B60:
        // cmp w1, #1
        if (ArmCondition.NE) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        CP.LogUtility.LogException(/* … */);
        goto B32;

    B65:
        UnresolvedCall();
        UnresolvedCall();

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MysekaiConvertRandomBlueprintSelectCellData[] CreateRandomBlueprintSelectCellDataList(Action<int> onSelected)
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiConvertUtility.<>c__DisplayClass18_0>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        _ = MasterDataManager.MasterMysekaiConvertItemObtainMysekaiBlueprintChoices;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static MysekaiConvertRandomRecordSelectCellData[] CreateRandomRecordSelectCellDataList(Action<int> onSelected)
    {
        // Generated implementations: 2, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiConvertUtility.<>c__DisplayClass19_0>(/* … */);
        if (x19 == 0) goto B10;
        UnresolvedCall();
        Mysekai.MysekaiConvertUtility.GetValidMusicRecordCategories(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
    }

    public static UniTask<UserResource[]> ExecuteMysekaiConvertReceiveAPIAsync(int slotId, int receiveConvertCount)
    {
        // Async MoveNext: 936 bytes, 37 blocks, 11 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.Service.MysekaiConvertReceiveAPIService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiConvertReceiveAPIService.Execute x1
        // Generated implementations: 2, 1028 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<bool> ExecuteMysekaiConvertShortenAPIAsync(MysekaiConvertFurnitureSlotModel slotModel)
    {
        // Async MoveNext: 1104 bytes, 60 blocks, 22 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.Service.MysekaiConvertShortenAPIService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiConvertShortenAPIService.Execute x1
        // Generated implementations: 2, 1196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<bool> ExecuteMysekaiConvertStartAPIAsync(int slotId, IMysekaiConvertItemModel convertItemModel)
    {
        // Async MoveNext: 1108 bytes, 60 blocks, 22 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.Service.MysekaiConvertStartAPIService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiConvertStartAPIService.Execute x1
        // Generated implementations: 2, 1200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static int GetConvertReceivableCount(MysekaiConvertFurnitureSlotModel slotModel)
    {
        // Generated implementations: 2, 536 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B42;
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

    B42:
        if (x0 == 0) goto B35;
        Mysekai.MysekaiConvertFurnitureSlotModel.GetObtainResourcesDictionary(/* … */);
        if (x0 == 0) goto B47;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiConvertUtility.<>c__DisplayClass21_0>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B15;
        if (x22 != 0) goto B19;
        goto B16;

    B15:
        UnresolvedCall();
        if (x22 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Mysekai.MysekaiConvertUtility.IsConvertReceivable(/* … */);
        goto B5;

    B46:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B21;

    B35:

    B21:
        return Result();

    B22:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B21;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static float GetConvertTimeDecreaseRate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMysekaiColorfulPass(/* … */);
        if (x0 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public static int GetCurrentConvertFixtureLevel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x8 == 0) goto B5;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static int GetOnceConvertibleCount(int slotId, IMysekaiConvertItemModel convertItemModel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B41;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;

    B6:
        _ = MasterDataManager.MasterMysekaiConvertFixtureSlot;
        if (x0 == 0) goto B41;
        // cmp w8, w20
        if (ArmCondition.GE) goto B9;
        // cmp w8, w20
        if (ArmCondition.GE) goto B15;

    B9:
        if (x19 == 0) goto B41;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B19;

    B15:
        if (w8 == 0) goto B20;
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (w0 != 0) goto B21;

    B17:
        return Result();

    B18:

    B19:
        TailJumpIndirect(x2);

    B20:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if (w0 == 0) goto B17;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        Mysekai.MysekaiUtility.GetRemainingTimeValidMysekaiColorfulPass(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = System.TimeSpan.TotalMinutes;
        if (x19 == 0) goto B41;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B42;

    B31:

    B42:
        CallIndirect(x8);
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        // fcmp d0, d1
        System.Math.Max(/* … */);
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);
        System.Math.Min(/* … */);
        return Result();

    B41:
        UnresolvedCall();
    }

    public static int GetReleasedShortenFixtureLevel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterMysekaiConvertFixtureLevelRelease(/* … */);
        if (x0 == 0) goto B5;

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static IEnumerable<MasterMysekaiMusicRecordCategory> GetValidMusicRecordCategories()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        _ = MasterDataManager.MasterMysekaiMusicRecordCategories;
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        TailCall(System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    public static bool IsConvertReceivable(UserResource[] obtainResources)
    {
        // Generated implementations: 6, 224 bytes total.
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
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        if (w8 == 0) goto B55;
        if (x20 == 0) goto B8;

    B54:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B12;
        goto B28;

    B55:
        UnresolvedCall();
        if (x20 != 0) goto B54;

    B8:
        if (w9 != 0) goto B56;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B28;

    B12:
        if (w8 == 0) goto B15;
        if (x20 != 0) goto B19;
        goto B16;

    B15:
        UnresolvedCall();
        if (x20 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B22;
        if (x21 != 0) goto B26;
        goto B23;

    B22:
        UnresolvedCall();
        if (x21 != 0) goto B26;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        MysekaiUserDataUtility.GetFixtureTotalCount(/* … */);
        MysekaiUserDataUtility.GetFixtureMaxCount(/* … */);
        // cmp w8, w0
        if (ArmCondition.LE) goto B28;
        return Result();

    B28:
        if (w8 == 0) goto B32;
        if (x20 == 0) goto B33;

    B30:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B36;
        goto B52;

    B32:
        UnresolvedCall();
        if (x20 != 0) goto B30;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B52;

    B36:
        if (w8 == 0) goto B39;
        if (x20 != 0) goto B43;
        goto B40;

    B39:
        UnresolvedCall();
        if (x20 != 0) goto B43;

    B40:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B46;
        if (x20 != 0) goto B50;
        goto B47;

    B46:
        UnresolvedCall();
        if (x20 != 0) goto B50;

    B47:
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B50:
        System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>(/* … */);
        MysekaiUserDataUtility.GetTotalMaterialPossession(/* … */);
        MysekaiUserDataUtility.GetMaterialMaxCount(/* … */);
        // cmp w8, w0
        if (ArmCondition.LE) goto B52;
        return Result();

    B52:
        return Result();
    }

    public static bool IsExtendedSlotByMysekaiColorfulPass(int slotNo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        _ = MasterDataManager.MasterMysekaiConvertFixtureSlot;
        if (x0 == 0) goto B7;
        // cmp w8, w19
        if (ArmCondition.GE) goto B6;
        // cmp w8, w19
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static bool IsReleasedShorten()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMysekaiConvertFixtureLevelRelease(/* … */);
        if (x0 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B9;

    B9:
        // cmp w19, w8
        return Result();

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B6;

    B12:
        UnresolvedCall();
    }

    public static void MoveScreenLayerMysekaiConvert()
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

    public static void ShowPossessionOverLimitDialog()
    {
        // Generated implementations: 1, 132 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

}
