// Sekai.VirtualBoothShop.CollectionGachaPageSet
namespace Sekai.VirtualBoothShop;

class CollectionGachaPageSet
{
    public CollectionGachaPageSet()
    {
        TailCall(System.Object..ctor);
    }

    public void Load(int virtualLiveId, int gachaId)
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

    B2:
        VirtualBoothShop.CollectionGachaPageSet.LoadRelatedMaster(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B58;
        _ = MasterDataManager.CustomProfileResourcesTable;
        if (x19 == 0) goto B58;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B58;
        // cmp w8, #1
        if (x22 == 0) goto B54;
        if (ArmCondition.LT) goto B55;
        goto B65;

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B64:
        // cmp w27, w8
        if (ArmCondition.GE) goto B55;

    B65:
        if (x23 == 0) goto B58;
        _ = CustomProfile.MasterCustomProfileCollectionGachaDetail.CustomProfileResourceType;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        _ = CustomProfile.MasterCustomProfileCollectionGachaDetail.CustomProfileResourceType;
        if ((w24 & (1UL << 0)) == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B58;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x21 == 0) goto B23;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B66:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x1 == 0) goto B44;
        // cmp w8, w9
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();
        goto B14;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 == 0) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B67:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B44;
        // cmp w8, w9
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        goto B71;

    B32:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B40;
        if ((w8 & (1UL << 0)) == 0) goto B41;

    B34:
        if (w8 == 0) goto B42;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        CP.LogUtility.LogError(/* … */);
        goto B64;

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B44:
        UnresolvedCall();
        goto B71;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B64;
        UnresolvedCall();

    B54:
        if (ArmCondition.GE) goto B57;

    B55:
        if (x8 == 0) goto B58;
        UnresolvedCall();
        CallConstructor<VirtualBoothShop.CollectionGachaPageSet.CollectionGachaResult>(/* … */);
        UnresolvedCall();
        return;

    B57:
        if (x0 != 0) goto B59;

    B58:
        UnresolvedCall();

    B59:
        _ = CustomProfile.MasterCustomProfileCollectionGachaDetail.CustomProfileResourceType;
        UnresolvedCall();

    B71:

    B72:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private ValueTuple<MasterCustomProfileCollectionGacha, MasterCustomProfileCollectionGachaDetail[], MasterCustomProfileCollectionGachaBehavior[]> LoadRelatedMaster(int gachaId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        VirtualShopUtility.GetBoothShopInCurrentVirtualLive(/* … */);
        if (w20 == 0) goto B7;
        Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachaById(/* … */);
        if (x0 == 0) goto B9;

    B23:
        Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachaDetailByGachaId(/* … */);
        if (x0 == 0) goto B10;
        Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachaBehaviourByGachaId(/* … */);
        if (x0 == 0) goto B11;
        TailCall(System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor);

    B7:
        if (x0 == 0) goto B13;
        Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachaById(/* … */);
        if (x0 != 0) goto B23;

    B9:
        goto B12;

    B10:
        goto B12;

    B11:

    B12:
        VirtualBoothShop.CollectionGachaPageSet.MasterNotFoundException(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    private static void MasterNotFoundException(string masterName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B4:
        if (w8 == 0) goto B12;

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(CP.LogUtility.LogError);

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B12:
        UnresolvedCall();
        goto B5;
    }

    public long get_EndAt()
    {
        return Result();
    }

    public MasterCustomProfileCollectionGacha get_Gacha()
    {
        return Result();
    }

    public string get_GachaAssetBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.AssetBundleNames.GetCustomProfileCollectionGachaTopName);

    B5:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetCustomProfileCollectionGachaTopName);

    B6:
        UnresolvedCall();
    }

    public MasterCustomProfileCollectionGachaBehavior[] get_GachaBehaviours()
    {
        return Result();
    }

    public int get_GachaId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_GachaTitle()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public CollectionGachaPageSet.CollectionGachaResult get_Result()
    {
        return Result();
    }

    public int get_VirtualLiveId()
    {
        return Result();
    }

    private void set_EndAt(long value)
    {
        return;
    }

    private void set_Result(CollectionGachaPageSet.CollectionGachaResult value)
    {
        TailCall(Unresolved);
    }

    private void set_VirtualLiveId(int value)
    {
        return;
    }

}
