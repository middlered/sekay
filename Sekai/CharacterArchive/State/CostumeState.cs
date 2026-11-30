// Sekai.CharacterArchive.State.CostumeState
namespace Sekai.CharacterArchive.State;

class CostumeState
{
    public CostumeState(ScreenLayerCharacterArchive owner, CharacterArchivePageBase targetPage, CharacterArchivePageBase costumeViewerPage, CharacterArchivePageBase costumeCostumeColorPage, CharacterArchiveTabController categoryTabController, Action<bool> setActiveInfoButton, Action<SortFilterDisplayStatus> onSwitchCostumeViewer, Action<SortFilterDisplayStatus> onSwitchCostumeList)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<CharacterArchive.State.BaseCharacterArchivePageState>(/* … */);
        if (x24 == 0) goto B7;
        // cmp w11, w9
        if (ArmCondition.HS) goto B12;
        // cmp w11, w9
        if (ArmCondition.LO) goto B13;

    B5:
        // cmp x9, x8
        UnresolvedCall();
        if (x23 != 0) goto B8;
        goto B14;

    B7:
        UnresolvedCall();
        if (x23 == 0) goto B14;

    B8:
        // cmp w11, w9
        if (ArmCondition.HS) goto B18;
        // cmp w11, w9
        if (ArmCondition.LO) goto B19;

    B10:
        // cmp x9, x8
        UnresolvedCall();
        if (x22 != 0) goto B15;
        goto B20;

    B12:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B5;

    B13:
        UnresolvedCall();
        if (x23 != 0) goto B8;

    B14:
        UnresolvedCall();
        if (x22 == 0) goto B20;

    B15:
        // cmp w11, w9
        if (ArmCondition.HS) goto B21;
        // cmp w11, w9
        if (ArmCondition.LO) goto B22;

    B17:
        // cmp x9, x8
        goto B23;

    B18:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B10;

    B19:
        UnresolvedCall();
        if (x22 != 0) goto B15;

    B20:
        goto B23;

    B21:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B17;

    B22:

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        WordingManager.Get(/* … */);
        if (x23 == 0) goto B33;
        if (w8 == 0) goto B34;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B34;
        UnresolvedCall();
        WordingManager.Get(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B33;
        CharacterArchive.CharacterArchiveTabController.Initialize(/* … */);
        if (x0 == 0) goto B33;
        CharacterArchive.CharacterArchiveTabController.Hide(/* … */);
        CallConstructor<CharacterArchive.SortFilterDisplayStatus>(/* … */);
        CharacterArchive.State.BaseCharacterArchivePageState.LoadLocalData(/* … */);
        if (x0 == 0) goto B33;
        // cmp w8, #0
        CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler(/* … */);
        // cmp w8, #0
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CharacterArchive.SortFilterDisplayStatus>(/* … */);
        UnresolvedCall();
        return Result();

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
    }

    private CharacterArchiveCostumeColorCell.ViewData CreateColorViewData(MasterCostume3D master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterArchiveCostumeColorCell.ViewData>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private List<CharacterArchiveCostumeColorCell.ViewData> CreateColorViewDataList(MasterCostume3DDataModel master)
    {
        // Generated implementations: 3, 376 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B67;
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

    B67:
        UnresolvedCall();
        CallConstructor<CharacterArchive.State.CostumeState.<>c__DisplayClass40_0>(/* … */);
        if (x21 == 0) goto B42;
        UnresolvedCall();
        if (x20 == 0) goto B42;
        _ = MasterCostume3DDataModel.Costume3dGroupId;
        _ = MasterCostume3DDataModel.CostumePartType;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        MasterDataManager.GetMasterCostume3DDictionary(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x23 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = MasterCostume3DDataModel.Id;
        if (x22 == 0) goto B42;
        MasterDataManager.GetMasterCostume3DModels(/* … */);
        if (x21 == 0) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B47;
        if (x0 == 0) goto B48;
        MasterDataManager.GetMasterCostume3DModels(/* … */);
        if (x20 == 0) goto B44;
        if (w8 == 0) goto B45;
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B49;
        if (w9 == 0) goto B50;
        if (x9 == 0) goto B46;
        // cmp w8, w9
        if (ArmCondition.NE) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterArchiveCostumeColorCell.ViewData>(/* … */);
        if (x19 == 0) goto B51;
        UnresolvedCall();
        goto B14;

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B34:
        if (w8 == 0) goto B38;
        if (x20 == 0) goto B39;

    B36:
        if (x19 == 0) goto B42;

    B37:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        return Result();

    B38:
        UnresolvedCall();
        if (x20 != 0) goto B36;

    B39:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B37;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        goto B52;

    B44:
        UnresolvedCall();
        goto B52;

    B45:
        UnresolvedCall();
        goto B52;

    B46:
        UnresolvedCall();
        goto B52;

    B47:
        UnresolvedCall();
        goto B52;

    B48:
        UnresolvedCall();
        goto B52;

    B49:
        UnresolvedCall();
        goto B52;

    B50:
        UnresolvedCall();
        goto B52;

    B51:
        UnresolvedCall();

    B52:
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;

    B63:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B34;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<CharacterArchiveCostumeCell.ViewData> CreateShowCostumeViewData(CharacterArchiveSortFilterData setting)
    {
        // Generated implementations: 6, 272 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B44;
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

    B44:
        UnresolvedCall();
        CallConstructor<CharacterArchive.State.CostumeState.<>c__DisplayClass39_0>(/* … */);
        if (x21 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B30;
        if (w9 == 0) goto B8;
        if (w8 == 0) goto B11;
        if (x20 != 0) goto B15;
        goto B12;

    B8:
        if (w8 == 0) goto B31;
        if (x20 != 0) goto B35;
        goto B32;

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B18;
        if (x20 != 0) goto B22;
        goto B19;

    B18:
        UnresolvedCall();
        if (x20 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (x20 == 0) goto B27;
        if (x19 == 0) goto B30;

    B26:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);
        return Result();

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B26;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        if (x20 != 0) goto B35;

    B32:
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B35:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B38;
        if (x20 != 0) goto B42;
        goto B39;

    B38:
        UnresolvedCall();
        if (x20 != 0) goto B42;

    B39:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        System.Linq.Enumerable.ThenByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B24;
        goto B23;
    }

    private SortFilterDisplayStatus CreateSortFilterDisplayStatus()
    {
        CallConstructor<CharacterArchive.SortFilterDisplayStatus>(/* … */);
        CharacterArchive.State.BaseCharacterArchivePageState.LoadLocalData(/* … */);
        if (x0 == 0) goto B2;
        // cmp w8, #0
        CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler(/* … */);
        // cmp w8, #0
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    private List<CharacterArchiveCostumeCell.ViewData> CreateViewData(CostumePartType partType)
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        _ = CharacterArchive.ScreenLayerCharacterArchive.CharacterId;
        if (x20 == 0) goto B91;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        MasterDataManager.GetMasterCostume3DDictionary(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B91;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B91;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B86;
        if (x0 == 0) goto B87;
        _ = CharacterArchive.ScreenLayerCharacterArchive.CharacterId;
        // cmp w25, w0
        if (ArmCondition.NE) goto B8;
        // cmp w8, w9
        if (ArmCondition.NE) goto B8;
        if (x23 == 0) goto B90;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        if (x25 == 0) goto B92;
        UnresolvedCall();
        goto B8;

    B22:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        if (x25 == 0) goto B93;
        UnresolvedCall();
        goto B8;

    B24:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        if (x23 == 0) goto B91;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B27:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B83;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B37;
        goto B38;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B89;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x20 == 0) goto B55;

    B40:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B64;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B69;
        _ = MasterCostume3DDataModel.ColorId;
        // cmp w0, #1
        if (ArmCondition.NE) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B52;
        goto B53;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B53;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CharacterArchive.CharacterArchiveCostumeCell.ViewData>(/* … */);
        if (x19 == 0) goto B70;
        UnresolvedCall();
        goto B40;

    B55:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B64;
        if ((w9 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B60;
        goto B61;

    B59:
        if ((w9 & (1UL << 0)) != 0) goto B61;

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B69;
        _ = MasterCostume3DDataModel.ColorId;
        // cmp w0, #1
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        goto B94;

    B64:

    B65:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B88;
        // cmp w22, #6
        if (ArmCondition.EQ) goto B27;
        if (w22 == 0) goto B27;
        goto B83;

    B69:
        UnresolvedCall();
        goto B94;

    B70:
        UnresolvedCall();
        goto B94;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;

    B81:
        // cmp w22, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        goto B65;

    B83:

    B84:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B95;
        return Result();

    B86:
        UnresolvedCall();
        goto B94;

    B87:
        UnresolvedCall();
        goto B94;

    B88:
        UnresolvedCall();
        goto B94;

    B89:
        UnresolvedCall();
        goto B94;

    B90:
        UnresolvedCall();
        goto B94;

    B91:
        UnresolvedCall();

    B92:
        UnresolvedCall();
        goto B94;

    B93:
        UnresolvedCall();

    B94:

    B95:
        UnresolvedCall();

    B96:
        UnresolvedCall();
        goto B117;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B116;
        goto B116;
        goto B116;
        goto B116;
        goto B116;
        goto B121;
        goto B121;
        goto B121;
        goto B121;
        goto B116;

    B116:

    B117:
        // cmp w22, #1
        if (ArmCondition.NE) goto B120;
        UnresolvedCall();
        UnresolvedCall();
        goto B84;

    B120:
        UnresolvedCall();
        goto B125;

    B121:
        // cmp w1, #1
        if (ArmCondition.NE) goto B124;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();

    B124:
        UnresolvedCall();

    B125:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Dispose()
    {
        return;
    }

    private bool IsEnabledFilter(CharacterArchiveSortFilterData sortFilterData)
    {
        if (x1 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        UnresolvedCall();
    }

    public override void OnChangeSortDropdown(int selectedIndex)
    {
        return;
    }

    private void OnChangeSortFilter(CharacterArchiveSortFilterData setting)
    {
        TailCall(Sekai.CharacterArchive.State.CostumeState.RefreshViewData);
    }

    private void OnCloseFilterDialog()
    {
        if (x8 == 0) goto B3;
        CharacterArchive.State.BaseCharacterArchivePageState.SaveLocalData(/* … */);
        CharacterArchive.State.CostumeState.RefreshViewData(/* … */);
        if (x20 == 0) goto B3;
        // cmp w8, #0
        TailCall(Sekai.CharacterArchive.SortFilterDisplayStatus.SetEnabledFiler);

    B3:
        UnresolvedCall();
    }

    public override void OnEnter()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        if (x0 == 0) goto B9;
        _ = CharacterArchive.ScreenLayerCharacterArchive.CharacterId;
        if (x20 == 0) goto B9;
        CharacterArchive.MissionNotice.Setup(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        CharacterArchive.MissionNotice.ShowRoutine(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B9;
        CharacterArchive.CharacterArchiveTabController.SetEnableTap(/* … */);
        if (x0 == 0) goto B9;
        CharacterArchive.CharacterArchiveTabController.Show(/* … */);
        CharacterArchive.State.CostumeState.RefreshViewData(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CharacterArchive.State.BaseCharacterArchivePageState.OnExit(/* … */);
        if (x0 == 0) goto B11;
        CharacterArchive.ScreenLayerCharacterArchive.ArchiveBackButtonSetActive(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        // cmp w11, w10
        if (ArmCondition.LO) goto B11;
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        CharacterArchive.CostumeViewerPage.ReleaseCostumeViewer(/* … */);

    B9:
        if (x0 == 0) goto B11;
        CharacterArchive.CharacterArchiveTabController.Hide(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void OnSelectTab(int index)
    {
        // cmp w1, #1
        // cmp w1, #2
        // cmp w8, w20
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        CharacterArchive.State.BaseCharacterArchivePageState.ClearRefreshCoroutine(/* … */);
        TailCall(Sekai.CharacterArchive.State.CostumeState.RefreshViewData);
    }

    private void OnSelectedColor(int pageIndex, int dataIndex)
    {
        // Async MoveNext: 1304 bytes, 80 blocks, 25 conditional branches.
        // Async call: CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.CharacterArchive.CostumeViewerPage.ChangeColor x1
        // Async call: Sekai.CharacterArchive.ScreenLayerCharacterArchive.get_CharacterId x1
        // Async call: Sekai.CostumeSelectCell.ViewData..ctor x1
        // Async call: Sekai.CostumeSelectReleaseConditionsSubWindowDialog.Setup x1
        // Async call: Sekai.MasterCostume3DDataModel.get_Id x2
        // Async call: Sekai.MasterDataManager.GetMasterGameCharacter x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: Sekai.UserDataManager.GetCostume3DStatus x1
        // Async call: Sekai.UserResource..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x3
        // Generated implementations: 2, 1316 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnSelectedItem(int pageIndex, int dataIndex)
    {
        // Async MoveNext: 1872 bytes, 110 blocks, 37 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.CharacterArchive.CharacterArchiveTabController.Hide x1
        // Async call: Sekai.CharacterArchive.PageController.RefreshPage x1
        // Async call: Sekai.CharacterArchive.ScreenLayerCharacterArchive.ArchiveBackButtonAddAction x1
        // Async call: Sekai.CharacterArchive.ScreenLayerCharacterArchive.ArchiveBackButtonSetActive x1
        // Async call: Sekai.CharacterArchive.State.CostumeState.CreateColorViewDataList x1
        // Async call: Sekai.CostumeSelectCell.ViewData..ctor x1
        // Async call: Sekai.CostumeSelectReleaseConditionsSubWindowDialog.Setup x1
        // Async call: Sekai.MasterCostume3DDataModel.get_Id x2
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: Sekai.UserDataManager.GetCostume3DStatus x1
        // Async call: Sekai.UserResource..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Array.Clear x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 3492 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public override void OnSwitchSortOrder(SortOrderBy orderBy)
    {
        CharacterArchive.State.BaseCharacterArchivePageState.LoadLocalData(/* … */);
        if (x0 == 0) goto B2;
        // cmp w20, #1
        CharacterArchive.State.BaseCharacterArchivePageState.SaveLocalData(/* … */);
        CharacterArchive.SortFilterDisplayStatus.SetSortOrder(/* … */);
        TailCall(Sekai.CharacterArchive.State.CostumeState.RefreshViewData);

    B2:
        UnresolvedCall();
    }

    public override void OnUpdate()
    {
        return;
    }

    public override void OpenFilerDialog(Action<SortFilterDisplayStatus> onUpdateSortFilter)
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<CharacterArchive.State.CostumeState.<>c__DisplayClass27_0>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CharacterArchive.State.BaseCharacterArchivePageState.LoadLocalData(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B9;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        _ = CharacterArchive.ScreenLayerCharacterArchive.CharacterId;
        if (x19 == 0) goto B9;
        TailCall(Sekai.CharacterArchive.CharacterArchiveCommonFilterDialog.Setup);

    B9:
        UnresolvedCall();
    }

    private void RefreshViewData(CostumePartType partType)
    {
        // Generated implementations: 1, 416 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B26;
        // cmp w11, w10
        if (ArmCondition.LO) goto B26;
        // cmp x9, x8
        if (ArmCondition.NE) goto B26;
        CharacterArchive.CostumeViewerPage.ReleaseCostumeViewer(/* … */);

    B8:
        // cmp w8, w20
        if (ArmCondition.EQ) goto B10;

    B10:
        if (x0 == 0) goto B26;
        CharacterArchive.ScreenLayerCharacterArchive.ArchiveBackButtonSetActive(/* … */);
        CharacterArchive.State.CostumeState.CreateViewData(/* … */);
        UnresolvedCall();
        CharacterArchive.State.BaseCharacterArchivePageState.LoadLocalData(/* … */);
        CharacterArchive.State.CostumeState.CreateShowCostumeViewData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        // cmp w8, #0
        CharacterArchive.ScreenLayerCharacterArchive.SetActiveNoContentsMessage(/* … */);
        if (x8 == 0) goto B26;
        if (w8 == 0) goto B24;
        if (w8 == 0) goto B25;

    B16:
        // fcmp s0, s1
        // cmp w8, #0
        // cmp w8, #2
        if (x20 == 0) goto B26;
        UnresolvedCall();
        if (w0 == 0) goto B20;
        // cmp w2, #1
        if (ArmCondition.LT) goto B21;
        System.Array.Clear(/* … */);
        goto B21;

    B20:

    B21:
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B26;
        CharacterArchive.PageController.RefreshPage(/* … */);
        return;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B25:
        UnresolvedCall();
        goto B16;

    B26:
        UnresolvedCall();
    }

    public override SortFilterDisplayStatus get_CurrentSortFilterDisplayStatus()
    {
        return Result();
    }

}
