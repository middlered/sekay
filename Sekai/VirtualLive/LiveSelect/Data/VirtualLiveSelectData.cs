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
        // Generated implementations: 5, 328 bytes total.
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
        if (w8 == 0) goto B22;

    B4:
        if (x21 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x22 != 0) goto B14;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B59;
        // cmp w8, #1
        if (x20 == 0) goto B23;
        if (ArmCondition.LT) goto B27;
        goto B19;

    B18:
        // cmp x23, x8
        if (ArmCondition.GE) goto B27;

    B19:
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.TryCreateVirtualLiveScheduleInfo(/* … */);
        if (w0 == 0) goto B18;
        UnresolvedCall();
        goto B18;

    B21:
        UnresolvedCall();
        VirtualLiveUtility.GetAdmissibleLiveMap(/* … */);
        if (w8 != 0) goto B4;

    B22:
        UnresolvedCall();
        goto B4;

    B23:
        if (ArmCondition.LT) goto B27;

    B25:
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.TryCreateVirtualLiveScheduleInfo(/* … */);
        if (w0 != 0) goto B59;
        // cmp x23, x8
        if (ArmCondition.LT) goto B25;

    B27:
        System.Linq.Enumerable.Except<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x22 != 0) goto B33;
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        System.Linq.Enumerable.GroupBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B59;
        // cmp w8, #1
        if (x20 == 0) goto B40;
        if (ArmCondition.LT) goto B44;
        goto B38;

    B37:
        // cmp x22, x8
        if (ArmCondition.GE) goto B44;

    B38:
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.TryCreateGroupedVirtualLiveScheduleInfo(/* … */);
        if (w0 == 0) goto B37;
        UnresolvedCall();
        goto B37;

    B40:
        if (ArmCondition.LT) goto B44;

    B42:
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.TryCreateGroupedVirtualLiveScheduleInfo(/* … */);
        if (w0 != 0) goto B59;
        // cmp x22, x8
        if (ArmCondition.LT) goto B42;

    B44:
        if (w8 == 0) goto B47;
        if (x21 != 0) goto B51;
        goto B48;

    B47:
        UnresolvedCall();
        if (x21 != 0) goto B51;

    B48:
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B51:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        if (x21 != 0) goto B57;
        if (w9 != 0) goto B56;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B57:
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
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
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
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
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
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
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

    B8:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w24, w8
        if (ArmCondition.GE) goto B20;

    B9:
        if (x21 == 0) goto B27;
        _ = CharacterIconAtlasAssetBundleInfo.AtlasFileName;
        if (w8 != 0) goto B8;
        UnresolvedCall();
        goto B8;

    B12:
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B14:
        if (w8 == 0) goto B23;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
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
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        VirtualLiveUtility.CreateGroupedVirtualLiveSelectData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B25;
        if (w8 != 0) goto B20;
        goto B25;

    B15:
        if (x8 == 0) goto B25;
        // cmp w9, #3
        if (ArmCondition.LO) goto B19;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B24;
        if (w8 != 0) goto B20;

    B19:
        if (x8 == 0) goto B25;

    B20:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.GetUserStreamingLiveTicket(/* … */);
        if (x21 == 0) goto B27;
        // cmp w8, #5
        if (ArmCondition.NE) goto B23;
        if (x0 == 0) goto B26;

    B23:
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.LoadPerformerCharacterIconAssetBundleAtlas(/* … */);
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.CreateLivePerformerIconConfigurations(/* … */);
        UnresolvedCall();
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.CreateAfterEventPerformerIconConfigurations(/* … */);
        UnresolvedCall();
        goto B26;

    B24:
        if (x8 != 0) goto B20;

    B25:

    B26:
        return Result();

    B27:
        UnresolvedCall();
    }

    private bool TryCreateVirtualLiveScheduleInfo(MasterVirtualLive virtualLive, out VirtualLiveSelectData.Setting setting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        VirtualLiveUtility.GetVirtualLiveScheduleInfo(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B13;
        goto B15;

    B8:
        if (x8 == 0) goto B15;
        // cmp w9, #3
        if (ArmCondition.LO) goto B12;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B14;
        if (w8 != 0) goto B13;

    B12:
        if (x8 == 0) goto B15;

    B13:
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.LoadPerformerCharacterIconAssetBundleAtlas(/* … */);
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.CreateLivePerformerIconConfigurations(/* … */);
        UnresolvedCall();
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.CreateAfterEventPerformerIconConfigurations(/* … */);
        UnresolvedCall();
        return Result();

    B14:
        if (x8 != 0) goto B13;

    B15:
        return Result();
    }

}
