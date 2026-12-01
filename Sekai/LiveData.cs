// Sekai.LiveData
namespace Sekai;

class LiveData
{
    static LiveData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B6;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B6;
        UnresolvedCall();
        TailCall(Unresolved);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public LiveData(MasterVirtualLiveSetlist setlist)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public override List<string> GetDownloadAssetBundleNameList()
    {
        // Generated implementations: 6, 852 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B62;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetLiveMusicName(/* … */);
        if (x20 == 0) goto B62;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B63:
        if ((w8 & (1UL << 0)) == 0) goto B73;
        goto B75;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B63;

    B11:
        if (x8 == 0) goto B62;
        if (w8 == 0) goto B65;
        if (x1 != 0) goto B67;
        goto B16;

    B65:
        UnresolvedCall();
        if (x1 != 0) goto B67;

    B16:
        if (w9 != 0) goto B66;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B67:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B69;
        if (x1 != 0) goto B72;
        goto B70;

    B69:
        UnresolvedCall();
        if (x1 != 0) goto B72;

    B70:
        if (w9 != 0) goto B71;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B72:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B75;

    B73:
        if (w9 == 0) goto B77;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B33;

    B75:
        if (w9 == 0) goto B96;

    B76:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B57;
        goto B61;

    B77:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B75;

    B33:
        if (x0 == 0) goto B62;
        Core.VirtualLive.LivePerformanceData.GetPerformanceArray(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B80;
        if (x1 != 0) goto B84;
        goto B81;

    B80:
        UnresolvedCall();
        if (x1 != 0) goto B84;

    B81:
        if (w10 != 0) goto B83;
        UnresolvedCall();

    B83:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B84:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B87;
        if (x1 != 0) goto B90;
        goto B88;

    B87:
        UnresolvedCall();
        if (x1 != 0) goto B90;

    B88:
        if (w9 != 0) goto B89;
        UnresolvedCall();

    B89:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B90:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B92;
        if (x1 != 0) goto B95;
        goto B93;

    B92:
        UnresolvedCall();
        if (x1 != 0) goto B95;

    B93:
        if (w9 != 0) goto B94;
        UnresolvedCall();

    B94:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B95:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        if (w9 != 0) goto B76;

    B96:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B61;

    B57:
        if (x8 == 0) goto B62;
        if (w9 != 0) goto B99;
        UnresolvedCall();

    B99:
        AssetBundleNames.GetVirtualLiveMusicExtensionModelBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B61:
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B62:
        UnresolvedCall();
    }

    public override void Setup()
    {
        // Generated implementations: 2, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B101;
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
        UnresolvedCall();
        UnresolvedCall();

    B101:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.StageModelData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B70;
        _ = MasterVirtualLiveSetlist.Character3dIds;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B70;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x21 == 0) goto B70;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B103;
        if (x8 == 0) goto B70;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnresolvedCall();
        System.String.Format(/* … */);
        BaseVirtualLiveData.LogError(/* … */);

    B103:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B106;
        UnresolvedCall();

    B106:
        VirtualLiveUtility.GetMusicVideoDataId(/* … */);
        if (w9 != 0) goto B75;
        UnresolvedCall();

    B75:
        AssetBundleNames.GetMusicVideoDataBundleName(/* … */);
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnresolvedCall();
        if (w9 == 0) goto B81;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B82;

    B78:
        if (w9 == 0) goto B83;

    B79:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B18:
        if (x8 == 0) goto B70;
        goto B107;

    B81:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B78;

    B82:
        System.String.Concat(/* … */);
        BaseVirtualLiveData.LogError(/* … */);
        if (w9 != 0) goto B79;

    B83:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B25:

    B107:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B70;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B70;
        if (w9 != 0) goto B111;
        UnresolvedCall();

    B111:
        AssetBundleNames.GetVirtualLiveTimelinelName(/* … */);
        if (x22 == 0) goto B70;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if (w0 == 0) goto B38;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B70;
        if (w9 != 0) goto B114;
        UnresolvedCall();

    B114:
        AssetBundleNames.GetVirtualLiveTimelinelName(/* … */);
        if (x20 == 0) goto B70;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        goto B94;

    B38:
        if (x8 == 0) goto B70;
        if (w9 != 0) goto B90;
        UnresolvedCall();

    B90:
        AssetBundleNames.GetVirtualLivePerformanceDataBundleName(/* … */);
        if (x8 == 0) goto B70;
        if (w9 != 0) goto B93;
        UnresolvedCall();

    B93:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);

    B94:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B50;
        if (x0 != 0) goto B51;
        goto B70;

    B50:
        if (x0 == 0) goto B70;

    B51:
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B57;
        if (x8 == 0) goto B54;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B54:
        if ((w9 & (1UL << 0)) != 0) goto B95;

    B55:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B59;
        goto B60;

    B57:
        if ((w9 & (1UL << 0)) == 0) goto B55;

    B95:
        if ((w9 & (1UL << 0)) != 0) goto B60;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B70;
        if (w8 != 0) goto B116;
        UnresolvedCall();

    B116:
        AssetBundleNames.GetVirtualLiveAddonSettingsBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B70;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if (w0 == 0) goto B117;
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        AssetBundleUtility.LoadAsset<object>(/* … */);

    B117:
        UnresolvedCall();
        return;

    B70:
        UnresolvedCall();
    }

    public bool get_IsExistsLivePerformanceTimeline()
    {
        return Result();
    }

    public LivePerformanceData get_LivePerformanceData()
    {
        return Result();
    }

    public MusicVideoData get_MusicVideoData()
    {
        return Result();
    }

    public float get_MusicVideoStartTime()
    {
        return Result();
    }

    public string[] get_TimelineBundleNames()
    {
        return Result();
    }

    public MasterMusicVocal get_Vocal()
    {
        return Result();
    }

    private void set_IsExistsLivePerformanceTimeline(bool value)
    {
        return;
    }

    private void set_LivePerformanceData(LivePerformanceData value)
    {
        TailCall(Unresolved);
    }

    private void set_MusicVideoData(MusicVideoData value)
    {
        TailCall(Unresolved);
    }

    private void set_MusicVideoStartTime(float value)
    {
        return;
    }

    private void set_TimelineBundleNames(string[] value)
    {
        TailCall(Unresolved);
    }

    private void set_Vocal(MasterMusicVocal value)
    {
        TailCall(Unresolved);
    }

}
