// Sekai.Mysekai.ContentList.UserResourceContentList
namespace Sekai.Mysekai.ContentList;

class UserResourceContentList
{
    public UserResourceContentList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.ContentList.ContentListBase..ctor);
    }

    private bool CheckFilter(UserResource sort)
    {
        if (x8 == 0) goto B18;
        // cmp w8, #0xa
        if (ArmCondition.GT) goto B16;
        // cmp w8, #6
        if (ArmCondition.GT) goto B19;
        // cmp w9, #4
        // ccmp w8, #0, #4, hs
        if (ArmCondition.EQ) goto B18;
        goto B32;

    B16:
        // cmp w8, #0xc
        if (ArmCondition.LE) goto B23;
        // cmp w9, #6
        // ccmp w8, #0x14, #4, hs
        if (ArmCondition.NE) goto B32;

    B18:
        return Result();

    B19:
        // cmp w8, #8
        if (ArmCondition.GT) goto B26;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B30;
        // cmp w8, #8
        if (ArmCondition.NE) goto B32;
        TailCall(Sekai.Mysekai.ContentList.UserResourceContentList.CheckFilterItem);

    B23:
        // cmp w8, #0xb
        if (ArmCondition.EQ) goto B29;
        // cmp w8, #0xc
        if (ArmCondition.NE) goto B32;
        TailCall(Sekai.Mysekai.ContentList.UserResourceContentList.CheckFilterRecordJacket);

    B26:
        // cmp w8, #9
        if (ArmCondition.EQ) goto B31;
        // cmp w8, #0xa
        if (ArmCondition.NE) goto B32;
        TailCall(Sekai.Mysekai.ContentList.UserResourceContentList.CheckFilterCollection);

    B29:
        TailCall(Sekai.Mysekai.ContentList.UserResourceContentList.CheckFilterPenlight);

    B30:
        TailCall(Sekai.Mysekai.ContentList.UserResourceContentList.CheckFilterMaterial);

    B31:
        TailCall(Sekai.Mysekai.ContentList.UserResourceContentList.CheckFilterTool);

    B32:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool CheckFilterCollection(UserResource sort)
    {
        // Generated implementations: 3, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B26;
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

    B26:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMysekaiCustomProfileCollectionResourceUnit(/* … */);
        if (x0 == 0) goto B15;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B25;
        if (w8 == 0) goto B29;
        if (x1 == 0) goto B17;

    B28:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;

    B21:
        goto B15;

    B14:

    B15:
        return Result();

    B29:
        UnresolvedCall();
        if (x1 != 0) goto B28;

    B17:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        MasterDataManager.GetUnitProfileTabs(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B25;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, w25
        goto B15;

    B25:
        UnresolvedCall();
    }

    private bool CheckFilterItem(UserResource sort)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B12;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMysekaiItem(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B12;
        if (x19 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B10:
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private bool CheckFilterMaterial(UserResource sort)
    {
        // Generated implementations: 5, 304 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B28;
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

    B28:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B27;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B27;
        if (w8 == 0) goto B31;
        if (x1 == 0) goto B13;

    B30:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B10:
        return Result();

    B11:
        return Result();

    B31:
        UnresolvedCall();
        if (x1 != 0) goto B30;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B16:
        if (x8 == 0) goto B27;
        if (w8 == 0) goto B34;
        if (x1 == 0) goto B22;

    B33:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B25;

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B34:
        UnresolvedCall();
        if (x1 != 0) goto B33;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B20;

    B25:
        if (x8 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B27:
        UnresolvedCall();
    }

    private bool CheckFilterPenlight(UserResource sort)
    {
        // Generated implementations: 2, 56 bytes total.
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMysekaiPenlightUnit(/* … */);
        if (x0 == 0) goto B17;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B21;
        if (x1 == 0) goto B11;

    B20:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B9:
        goto B17;

    B21:
        UnresolvedCall();
        if (x1 != 0) goto B20;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetUnitProfileTabs(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B18;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, w25

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    private bool CheckFilterRecordJacket(UserResource sort)
    {
        // Generated implementations: 3, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B23;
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

    B23:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B22;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B26;
        if (x1 == 0) goto B12;

    B25:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;

    B10:
        goto B21;

    B26:
        UnresolvedCall();
        if (x1 != 0) goto B25;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetUnitProfileTabs(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B22;
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        MusicUtility.GetCategoryTypeByUnitType(/* … */);
        MusicUtility.GetMusicTagByCategoryType(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterMusicTags(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();
    }

    private bool CheckFilterTool(UserResource sort)
    {
        // Generated implementations: 2, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B22;
        if (x1 == 0) goto B13;

    B21:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B10:
        return Result();

    B11:
        return Result();

    B22:
        UnresolvedCall();
        if (x1 != 0) goto B21;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B16:
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B18:
        UnresolvedCall();
    }

    protected virtual List<UserResource> GetFilteredCellDataList(List<UserResource> cellDatas)
    {
        // Generated implementations: 1, 32 bytes total.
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

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B15;
        if (x20 != 0) goto B16;
        goto B8;

    B15:
        UnresolvedCall();
        if (x20 != 0) goto B16;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    public UserResourceSelectData GetSelected(UIPartsLeftTabListCellBase.ViewData next)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private object GetSelectedCellData(int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w19 & (1UL << 31)) != 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B9;
        // cmp w8, w19
        if (ArmCondition.LE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B7:
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private string GetSortTypeAlphabeticalOrderOrderValue(UserResource sort)
    {
        // Generated implementations: 3, 612 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B75;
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

    B75:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B64;
        UnresolvedCall();
        if (x8 == 0) goto B62;
        // cmp w8, #8
        if (ArmCondition.GT) goto B81;
        // cmp w8, #5
        if (ArmCondition.GT) goto B88;
        // cmp w9, #2
        if (ArmCondition.LO) goto B6;
        if (w8 == 0) goto B6;
        goto B44;

    B81:
        // cmp w8, #0xb
        if (ArmCondition.GT) goto B94;
        // cmp w8, #9
        if (ArmCondition.EQ) goto B97;
        // cmp w8, #0xa
        if (ArmCondition.EQ) goto B35;
        // cmp w8, #0xb
        if (ArmCondition.NE) goto B44;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        MasterDataManager.GetMasterPenlight(/* … */);
        if (x0 != 0) goto B110;
        goto B33;

    B88:
        // cmp w8, #6
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #8
        if (ArmCondition.NE) goto B44;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        MasterDataManager.GetMysekaiItem(/* … */);
        if (x0 != 0) goto B9;
        goto B33;

    B94:
        // cmp w8, #0xc
        if (ArmCondition.EQ) goto B10;
        // cmp w8, #0xf
        if (ArmCondition.EQ) goto B16;
        // cmp w8, #0x14
        if (ArmCondition.NE) goto B44;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;

    B8:
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        if (x0 == 0) goto B33;

    B9:
        goto B34;

    B97:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x0 != 0) goto B110;
        goto B33;

    B10:
        if (x8 == 0) goto B65;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMusicRecordModel>(/* … */);
        if (x19 == 0) goto B33;
        goto B34;

    B35:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (w9 != 0) goto B104;
        UnresolvedCall();

    B104:
        if (x20 != 0) goto B108;
        if (w10 != 0) goto B107;
        UnresolvedCall();

    B107:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B108:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B34;
        goto B34;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B64;
        if (x0 != 0) goto B8;
        goto B64;

    B16:
        if (x0 == 0) goto B64;
        _ = UserResource.ResourceType;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w19, #0x20
        if (ArmCondition.NE) goto B49;
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        MasterDataManager.GetMasterBondsHonor(/* … */);
        if (x0 == 0) goto B33;
        goto B34;

    B44:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B55;
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B46:
        UnresolvedCall();
        if (w8 != 0) goto B57;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B58;
        goto B59;

    B49:
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B64;
        MasterDataManager.GetMasterHonor(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B64;
        if (x0 == 0) goto B64;
        MasterDataManager.GetMasterHonorGroup(/* … */);
        if (x0 == 0) goto B33;

    B110:
        goto B34;

    B33:

    B34:
        // cmp x8, #0
        return Result();

    B55:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B56:
        if (w8 == 0) goto B47;

    B57:
        if ((w8 & (1UL << 0)) != 0) goto B59;

    B58:
        UnresolvedCall();

    B59:
        if (w8 != 0) goto B112;
        UnresolvedCall();

    B112:
        CP.LogUtility.LogError(/* … */);

    B62:

    B63:
        return Result();

    B64:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        goto B73;
        goto B67;

    B67:
        // cmp w1, #1
        if (ArmCondition.NE) goto B74;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        goto B63;

    B72:
        UnresolvedCall();
        UnresolvedCall();

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
    }

    private int GetSortTypeCountOrderValue(UserResource sort)
    {
        // Generated implementations: 5, 240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B26;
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

    B26:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        // cmp w8, #9
        if (ArmCondition.LE) goto B29;
        // cmp w9, #8
        if (ArmCondition.HS) goto B39;

    B7:
        return Result();

    B29:
        // cmp w8, #6
        if (ArmCondition.GT) goto B34;
        // cmp w9, #2
        if (ArmCondition.LO) goto B8;
        if (w8 == 0) goto B8;
        // cmp w8, #6
        if (ArmCondition.EQ) goto B8;
        goto B25;

    B34:
        // cmp w8, #7
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #8
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #9
        if (ArmCondition.NE) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B43;

    B39:
        // cmp w8, #0xa
        if (ArmCondition.EQ) goto B20;
        // cmp w8, #0x14
        if (ArmCondition.NE) goto B25;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B23;
        return Result();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B43;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B43:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B23;
        return Result();

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B23;
        return Result();

    B23:
        return Result();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private int GetSortTypeDefaultOrderValue(UserResource sort)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B39;
        UnresolvedCall();
        if (x8 == 0) goto B35;
        // cmp w8, #0x14
        if (ArmCondition.HI) goto B42;
        TailJumpIndirect(x10);
        return Result();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMysekaiItem(/* … */);
        if (x0 == 0) goto B35;
        return Result();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMysekaiTool(/* … */);
        if (x0 == 0) goto B35;
        return Result();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        if (x0 == 0) goto B35;
        return Result();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CustomProfile.CustomProfileUtility.GetAllCollectionMasterData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B35;
        return Result();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterHonor(/* … */);
        if (x0 == 0) goto B35;
        return Result();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterPenlight(/* … */);
        if (x0 == 0) goto B35;
        return Result();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B39;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B35;
        return Result();

    B35:
        return Result();
        if (x8 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMusicRecordModel>(/* … */);
        if (x19 == 0) goto B41;
        return Result();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
        goto B49;

    B41:
        UnresolvedCall();
        goto B49;

    B42:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B43;

    B43:
        // cmp w1, #1
        if (ArmCondition.NE) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B48:
        UnresolvedCall();
        UnresolvedCall();

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
    }

    private long GetSortTypeGetOrderValue(UserResource sort)
    {
        // Generated implementations: 4, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B22;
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

    B22:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B17;
        // cmp w8, #8
        if (ArmCondition.LE) goto B28;
        // cmp w9, #9
        if (ArmCondition.LO) goto B17;
        // cmp w8, #9
        if (ArmCondition.EQ) goto B18;
        // cmp w8, #0x14
        if (ArmCondition.EQ) goto B7;
        goto B21;

    B28:
        // cmp w8, #5
        if (ArmCondition.GT) goto B32;
        // cmp w9, #2
        if (ArmCondition.LO) goto B7;
        if (w8 == 0) goto B7;
        goto B21;

    B32:
        // cmp w8, #6
        if (ArmCondition.EQ) goto B7;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B11;
        // cmp w8, #8
        if (ArmCondition.NE) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B16;
        return Result();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B9:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B17;
        return Result();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B17;

    B16:
        return Result();

    B17:
        return Result();

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B9;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool HasCellDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        // cmp w8, #1
        return Result();

    B4:
        UnresolvedCall();
    }

    private void InitListTab()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.ContentList.ContentListBase.GenerateTabCellDataList(/* … */);
        UnresolvedCall();
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B7;
        UI.UIPartsLeftTabListController.Initialize(/* … */);
        if (x0 == 0) goto B7;
        UI.UIPartsLeftTabListController.SetDisplayingSubTab(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void InitListView()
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

    B2:
        UserResourceFactory.GetUserResources(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if (x21 != 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B7:
        if (x20 == 0) goto B16;
        UnresolvedCall();
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UI.ListView.CreateViewItem(/* … */);
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x19 == 0) goto B16;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B16:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        Mysekai.ContentList.ContentListBase.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        if (x20 == 0) goto B9;
        Mysekai.ContentList.ContentListSortDropDown.Initialize(/* … */);
        Mysekai.ContentList.UserResourceContentList.InitListTab(/* … */);
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public override void OnClickCell(object obj, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        Mysekai.ContentList.ContentListBase.OnClickCell(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        if (x21 == 0) goto B8;
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B21;
        CallIndirect(x8);

    B8:
        return;

    B9:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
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
        return;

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

    protected virtual void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        // cmp w10, w9
        if (ArmCondition.LO) goto B15;
        // cmp x8, x1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        Mysekai.ContentList.UserResourceContentList.SetupCellInPlaceable(/* … */);
        goto B19;

    B9:
        Mysekai.ContentList.UserResourceContentList.SetupCellInPlaced(/* … */);
        goto B19;

    B10:
        Mysekai.ContentList.UserResourceContentList.SetupCellInDefault(/* … */);

    B19:
        if (x0 == 0) goto B14;
        UIPartsItemThumbnail.SetSeName(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, w9
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.ContentList.ContentListBase.OnCreateCell(/* … */);
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        return;
    }

    protected virtual void OnSelectCellTabList(UIPartsLeftTabListCellBase.ViewData data)
    {
        // Generated implementations: 2, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B57;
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

    B57:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x8 != 0) goto B14;
        goto B54;

    B6:
        if (x1 == 0) goto B13;
        // cmp w11, w9
        if (ArmCondition.LO) goto B56;
        // cmp x10, x8
        if (ArmCondition.NE) goto B56;
        // cmp w11, w9
        if (ArmCondition.LO) goto B56;
        // cmp x9, x8
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        if (x8 != 0) goto B14;
        goto B54;

    B13:
        UnresolvedCall();
        if (x8 == 0) goto B54;

    B14:
        if (x9 == 0) goto B69;
        // cmp w8, #1
        if (ArmCondition.LT) goto B69;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B22;
        if (x0 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x8 == 0) goto B55;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnresolvedCall();
        CallConstructor<Mysekai.UserResourceSelectData>(/* … */);
        if (x23 == 0) goto B55;
        goto B68;

    B22:
        if (x8 == 0) goto B55;
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnresolvedCall();
        CallConstructor<Mysekai.UserResourceSelectData>(/* … */);
        if (x26 == 0) goto B55;

    B68:
        UnresolvedCall();

    B69:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x23 == 0) goto B55;
        UI.ListView.SetContentPosition(/* … */);
        if (x1 == 0) goto B37;
        // cmp w11, w9
        if (ArmCondition.LO) goto B56;
        // cmp x10, x8
        if (ArmCondition.NE) goto B56;
        // cmp w11, w9
        if (ArmCondition.LO) goto B56;
        // cmp x9, x8
        if (ArmCondition.NE) goto B56;
        UnresolvedCall();
        if (x0 != 0) goto B38;
        goto B55;

    B37:
        UnresolvedCall();
        if (x0 == 0) goto B55;

    B38:
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B55;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        CallIndirect(x9);
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B55;
        UI.ListView.CreateViewItem(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B48;
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B44;
        // fcmp s1, #0.0
        if (ArmCondition.EQ) goto B46;

    B44:
        if (x0 == 0) goto B55;
        UI.ListView.SetContentPosition(/* … */);

    B46:
        if (x0 == 0) goto B55;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B51;

    B48:
        if (x0 == 0) goto B55;
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);

    B51:
        Mysekai.ContentList.ContentListBase.SetSelectedObjectAndIndex(/* … */);

    B52:
        if (x8 == 0) goto B54;
        CallIndirect(x9);

    B54:
        return;

    B55:
        UnresolvedCall();

    B56:
        UnresolvedCall();
    }

    private void ResetListViewContentPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B4:
        UnresolvedCall();
    }

    public void SelectUserResourceFirstItem()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.ListView.SetContentFirstIndex);

    B5:
        UnresolvedCall();
    }

    public void SetIsCanRecycle(Action<bool, int> siCanRecycle)
    {
        TailCall(Unresolved);
    }

    private void SetNothingMessage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        // cmp w20, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B7;
        // cmp w20, #1
        TailCall(UnityEngine.Behaviour.set_enabled);

    B7:
        UnresolvedCall();
    }

    public void SetOnSelectGenreTab(Action<UIPartsLeftTabListCellBase.ViewData, UIPartsLeftTabListCellBase.ViewData> onSelect)
    {
        TailCall(Unresolved);
    }

    public override void SetOnSortDropDown(Action sortDropDown)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ContentList.ContentListSortDropDown.SetDropDownAction);

    B5:
        UnresolvedCall();
    }

    public override void SetOnSortOrder(Action action)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ContentList.ContentListSortDropDown.SetSortOrderAction);

    B5:
        UnresolvedCall();
    }

    public void SetViewType(UserResourceContentList.ViewType viewType)
    {
        return;
    }

    private void SetupCell(int index, UIPartsItemThumbnailListViewItem cell, UserResource userResource)
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.Mysekai.ContentList.UserResourceContentList.SetupCellInPlaceable);

    B3:
        TailCall(Sekai.Mysekai.ContentList.UserResourceContentList.SetupCellInPlaced);

    B4:
        TailCall(Sekai.Mysekai.ContentList.UserResourceContentList.SetupCellInDefault);
    }

    private void SetupCellInDefault(int index, UIPartsItemThumbnailListViewItem cell, UserResource userResource)
    {
        // Generated implementations: 2, 112 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B12;
        _ = UserResource.ResourceType;
        UnresolvedCall();
        // cmp w24, #0x1c
        if (ArmCondition.NE) goto B23;
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        Mysekai.ContentList.UIPartsItemThumbnailListViewItem.Setup(/* … */);
        if (x22 == 0) goto B12;
        if (x0 == 0) goto B12;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.UIPartsThumbnail.set_VisibleInnerText);

    B23:
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        TailCall(Sekai.Mysekai.ContentList.UIPartsItemThumbnailListViewItem.Setup);

    B12:
        UnresolvedCall();
    }

    private void SetupCellInPlaceable(int index, UIPartsItemThumbnailListViewItem cell, UserResource userResource)
    {
        // Generated implementations: 2, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = UserResource.ResourceType;
        // cmp w0, #0x1c
        if (ArmCondition.NE) goto B20;
        if (x22 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = UserResource.ResourceType;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        Mysekai.FixtureSiteLayoutedManager.GetCustomProfileCollectionResourcePlaceableCount(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        Mysekai.ContentList.UIPartsItemThumbnailListViewItem.Setup(/* … */);
        if (x22 == 0) goto B23;
        if (x0 == 0) goto B23;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x0 == 0) goto B23;
        TailCall(Sekai.UIPartsThumbnail.set_VisibleInnerText);

    B20:
        if (x22 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        TailCall(Sekai.Mysekai.ContentList.UIPartsItemThumbnailListViewItem.Setup);

    B23:
        UnresolvedCall();
    }

    private void SetupCellInPlaced(int index, UIPartsItemThumbnailListViewItem cell, UserResource userResource)
    {
        // Generated implementations: 2, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = UserResource.ResourceType;
        // cmp w0, #0x1c
        if (ArmCondition.NE) goto B20;
        if (x22 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = UserResource.ResourceType;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        Mysekai.FixtureSiteLayoutedManager.GetCustomProfileCollectionResourcePlacedCount(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        Mysekai.ContentList.UIPartsItemThumbnailListViewItem.Setup(/* … */);
        if (x22 == 0) goto B23;
        if (x0 == 0) goto B23;
        UIPartsThumbnail.SetQuantity(/* … */);
        if (x0 == 0) goto B23;
        TailCall(Sekai.UIPartsThumbnail.set_VisibleInnerText);

    B20:
        if (x22 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        TailCall(Sekai.Mysekai.ContentList.UIPartsItemThumbnailListViewItem.Setup);

    B23:
        UnresolvedCall();
    }

    protected virtual List<UserResource> SortCellDataList(List<UserResource> sortList, SortType sortType, SortOrderBy sortOrder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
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

    B23:
        // cmp w22, #2
        if (ArmCondition.GT) goto B26;
        if (ArmCondition.LO) goto B32;
        // cmp w22, #2
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B28;

    B26:
        // cmp w22, #3
        if (ArmCondition.EQ) goto B29;
        // cmp w22, #4
        if (ArmCondition.NE) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B28:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        goto B30;

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w19 == 0) goto B18;

    B13:
        System.Linq.Enumerable.Reverse<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B5:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B7:
        if (w8 == 0) goto B21;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CP.LogUtility.LogError(/* … */);

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w19 != 0) goto B13;

    B18:
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;
    }

    protected override void UpdateCellDataList(SortType sortType, SortOrderBy sortOrder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B7;

    B5:
        UI.ListView.CreateViewItem(/* … */);
        TailCall(Sekai.Mysekai.ContentList.UserResourceContentList.SetNothingMessage);

    B6:
        if (x0 != 0) goto B5;

    B7:
        UnresolvedCall();
    }

    public override void UpdateCellDataList()
    {
        if (x0 == 0) goto B3;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B3;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        TailJumpIndirect(x4);

    B3:
        UnresolvedCall();
    }

    public void UpdateCells()
    {
        Mysekai.ContentList.UserResourceContentList.InitListView(/* … */);
        if (x0 == 0) goto B3;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B3;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        TailJumpIndirect(x4);

    B3:
        UnresolvedCall();
    }

    public void UpdateSelectIndex(int selectedIndex)
    {
        return;
    }

    public override void UpdateView()
    {
        Mysekai.ContentList.ContentListBase.UpdateView(/* … */);
        Mysekai.ContentList.UserResourceContentList.InitListView(/* … */);
        if (x0 == 0) goto B3;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortType;
        if (x0 == 0) goto B3;
        _ = Mysekai.ContentList.ContentListSortDropDown.SortOrderBy;
        TailJumpIndirect(x4);

    B3:
        UnresolvedCall();
    }

    public IReadOnlyList<UserResource> get_CellDataList()
    {
        return Result();
    }

}
