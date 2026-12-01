// Sekai.VirtualLive.LiveSelect.Data.VirtualLiveSelectData
namespace Sekai.VirtualLive.LiveSelect.Data;

class VirtualLiveSelectData
{
    public VirtualLiveSelectData()
    {
        TailCall(System.Object..ctor);
    }

    public List<VirtualLiveSelectData.Setting> Create()
    {
        // Generated implementations: 5, 320 bytes total.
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

    B2:
        if (w8 == 0) goto B21;
        VirtualLiveUtility.GetAdmissibleLiveMap(/* … */);
        if (w8 == 0) goto B71;

    B60:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        if (x1 != 0) goto B67;
        if (w9 != 0) goto B66;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B67:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B59;
        // cmp w8, #1
        if (x20 == 0) goto B23;
        if (ArmCondition.LT) goto B27;
        goto B19;

    B70:
        // cmp x25, x8
        if (ArmCondition.GE) goto B27;

    B19:
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.TryCreateVirtualLiveScheduleInfo(/* … */);
        if (w0 == 0) goto B70;
        UnresolvedCall();
        goto B70;

    B21:
        UnresolvedCall();
        VirtualLiveUtility.GetAdmissibleLiveMap(/* … */);
        if (w8 != 0) goto B60;

    B71:
        UnresolvedCall();
        goto B60;

    B23:
        if (ArmCondition.LT) goto B27;

    B25:
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.TryCreateVirtualLiveScheduleInfo(/* … */);
        if (w0 != 0) goto B59;
        // cmp x25, x8
        if (ArmCondition.LT) goto B25;

    B27:
        System.Linq.Enumerable.Except<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        if (x1 != 0) goto B78;
        if (w9 != 0) goto B77;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B78:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B59;
        // cmp w8, #1
        if (x20 == 0) goto B40;
        if (ArmCondition.LT) goto B44;
        goto B38;

    B18:
        // cmp x23, x8
        if (ArmCondition.GE) goto B44;

    B38:
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.TryCreateGroupedVirtualLiveScheduleInfo(/* … */);
        if (w0 == 0) goto B18;
        UnresolvedCall();
        goto B18;

    B40:
        if (ArmCondition.LT) goto B44;

    B42:
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.TryCreateGroupedVirtualLiveScheduleInfo(/* … */);
        if (w0 != 0) goto B59;
        // cmp x23, x8
        if (ArmCondition.LT) goto B42;

    B44:
        if (w8 == 0) goto B83;
        if (x1 != 0) goto B85;
        goto B48;

    B83:
        UnresolvedCall();
        if (x1 != 0) goto B85;

    B48:
        if (w9 != 0) goto B84;
        UnresolvedCall();

    B84:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B85:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B87;
        UnresolvedCall();

    B87:
        if (x1 != 0) goto B90;
        if (w9 != 0) goto B89;
        UnresolvedCall();

    B89:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B90:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B59;
        UnresolvedCall();
        return Result();

    B59:
        UnresolvedCall();
    }

    public IUIPartsCharacterIconConfiguration[] CreateAfterEventPerformerIconConfigurations(VirtualLiveSelectData.Setting setting, IReadOnlyDictionary<string, SpriteAtlas> atlases)
    {
        // Generated implementations: 2, 96 bytes total.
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
        if (x19 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B6:
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0
        if (ArmCondition.LE) goto B20;
        if (x8 == 0) goto B22;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x21 != 0) goto B19;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        goto B21;

    B20:
        UnresolvedCall();

    B21:
        return Result();

    B22:
        UnresolvedCall();
    }

    private IUIPartsCharacterIconConfiguration[] CreateLivePerformerIconConfigurations(VirtualLiveSelectData.Setting setting, IReadOnlyDictionary<string, SpriteAtlas> atlases)
    {
        // Generated implementations: 2, 108 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B6:
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0
        if (ArmCondition.LE) goto B20;
        if (x8 == 0) goto B22;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x21 != 0) goto B19;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        goto B21;

    B20:
        UnresolvedCall();

    B21:
        return Result();

    B22:
        UnresolvedCall();
    }

    private MasterResourceBox GetPaidVirtualLiveResourceBox(int paidVirtualLiveId)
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
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterResourceBoxes(/* … */);
        if (x0 == 0) goto B24;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B25;
        if (x9 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B16:
        if (x10 == 0) goto B23;
        // cmp w10, w19
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B16;
        goto B6;

    B20:

    B21:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return Result();

    B23:
        UnresolvedCall();
        goto B27;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B27;

    B26:
        UnresolvedCall();

    B27:
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B34;
        goto B22;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UserStreamingLiveTicket GetUserStreamingLiveTicket(MasterVirtualLive live)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B17;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterPaidVirtualLivesByVirtualLiveId(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x19 == 0) goto B17;
        if (w8 == 0) goto B18;
        if (x8 == 0) goto B17;
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.GetPaidVirtualLiveResourceBox(/* … */);
        if (x0 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterPaidVirtualLiveShopItem(/* … */);
        if (x0 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (w9 == 0) goto B18;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        TailCall(Sekai.UserDataManager.GetUserStreamingLiveTicket);

    B16:
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    private IReadOnlyDictionary<string, SpriteAtlas> LoadPerformerCharacterIconAssetBundleAtlas(VirtualLiveSelectData.Setting setting)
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
        if (x0 == 0) goto B12;
        // cmp w8, #0
        if (ArmCondition.LE) goto B12;
        CharacterIconAtlasAssetBundleInfo.CreateCharacterIconAtlasAssetBundleInfos(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B27;
        // cmp w8, #1
        if (x19 == 0) goto B24;
        if (ArmCondition.LT) goto B20;
        goto B9;

    B33:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w25, w8
        if (ArmCondition.GE) goto B20;

    B9:
        if (x21 == 0) goto B27;
        _ = CharacterIconAtlasAssetBundleInfo.AtlasFileName;
        if (w8 != 0) goto B33;
        UnresolvedCall();
        goto B33;

    B12:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B14:
        if (w8 == 0) goto B23;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B23:
        UnresolvedCall();
        goto B15;

    B24:
        if (ArmCondition.GE) goto B26;
        goto B20;

    B26:
        if (x0 != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        _ = CharacterIconAtlasAssetBundleInfo.AtlasFileName;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnresolvedCall();
    }

    private bool TryCreateGroupedVirtualLiveScheduleInfo(IGrouping<int, MasterVirtualLive> groupingLive, out VirtualLiveSelectData.Setting setting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B27;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B30;

    B8:

    B30:
        CallIndirect(x8);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        VirtualLiveUtility.CreateGroupedVirtualLiveSelectData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B26;
        if (w8 != 0) goto B20;
        goto B26;

    B15:
        if (x8 == 0) goto B26;
        // cmp w9, #3
        if (ArmCondition.LO) goto B19;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B24;
        if (w8 != 0) goto B20;

    B19:
        if (x8 == 0) goto B26;

    B20:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.GetUserStreamingLiveTicket(/* … */);
        if (x21 == 0) goto B27;
        // cmp w8, #6
        if (ArmCondition.NE) goto B33;
        if (x0 != 0) goto B33;
        return Result();

    B33:
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.LoadPerformerCharacterIconAssetBundleAtlas(/* … */);
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.CreateLivePerformerIconConfigurations(/* … */);
        UnresolvedCall();
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.CreateAfterEventPerformerIconConfigurations(/* … */);
        UnresolvedCall();
        return Result();

    B24:
        if (x8 != 0) goto B20;

    B26:
        return Result();

    B27:
        UnresolvedCall();
    }

    private bool TryCreateVirtualLiveScheduleInfo(MasterVirtualLive virtualLive, out VirtualLiveSelectData.Setting setting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        VirtualLiveUtility.GetVirtualLiveScheduleInfo(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B18;
        goto B19;

    B8:
        if (x8 == 0) goto B19;
        // cmp w9, #3
        if (ArmCondition.LO) goto B12;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B14;
        if (w8 != 0) goto B18;

    B12:
        if (x8 == 0) goto B19;

    B18:
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.LoadPerformerCharacterIconAssetBundleAtlas(/* … */);
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.CreateLivePerformerIconConfigurations(/* … */);
        UnresolvedCall();
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.CreateAfterEventPerformerIconConfigurations(/* … */);
        UnresolvedCall();
        return Result();

    B14:
        if (x8 != 0) goto B18;

    B19:
        return Result();
    }

}
