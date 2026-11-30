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
        // Generated implementations: 6, 848 bytes total.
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

    B8:
        if (w8 != 0) goto B29;
        goto B27;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B11:
        if (x8 == 0) goto B62;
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
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B22;
        if (x22 != 0) goto B26;
        goto B23;

    B22:
        UnresolvedCall();
        if (x22 != 0) goto B26;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        if (w8 != 0) goto B29;

    B27:
        if (w8 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B33;

    B29:
        if (w8 == 0) goto B56;

    B30:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B57;
        goto B61;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B33:
        if (x0 == 0) goto B62;
        Core.VirtualLive.LivePerformanceData.GetPerformanceArray(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B37;
        if (x23 != 0) goto B41;
        goto B38;

    B37:
        UnresolvedCall();
        if (x23 != 0) goto B41;

    B38:
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B41:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B44;
        if (x23 != 0) goto B48;
        goto B45;

    B44:
        UnresolvedCall();
        if (x23 != 0) goto B48;

    B45:
        if (w9 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B48:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        System.Linq.Enumerable.OfType<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B51;
        if (x22 != 0) goto B55;
        goto B52;

    B51:
        UnresolvedCall();
        if (x22 != 0) goto B55;

    B52:
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B55:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        if (w8 != 0) goto B30;

    B56:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B61;

    B57:
        if (x8 == 0) goto B62;
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        AssetBundleNames.GetVirtualLiveMusicExtensionModelBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B61:
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B62:
        UnresolvedCall();
    }

    public override void Setup()
    {
        // Generated implementations: 2, 272 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Core.VirtualLive.StageModelData>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B70;
        _ = MasterVirtualLiveSetlist.Character3dIds;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B70;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B70;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B8;
        if (x8 == 0) goto B70;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        UnresolvedCall();
        System.String.Format(/* … */);
        BaseVirtualLiveData.LogError(/* … */);

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (w8 != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        AssetBundleNames.GetMusicVideoDataBundleName(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B18:
        if (x8 == 0) goto B70;
        goto B26;

    B20:
        if (w8 != 0) goto B12;
        goto B11;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B23:
        System.String.Concat(/* … */);
        BaseVirtualLiveData.LogError(/* … */);
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B25:

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B70;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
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
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        AssetBundleNames.GetVirtualLiveTimelinelName(/* … */);
        if (x22 == 0) goto B70;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        goto B47;

    B38:
        if (x8 == 0) goto B70;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        AssetBundleNames.GetVirtualLivePerformanceDataBundleName(/* … */);
        if (x8 == 0) goto B70;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);

    B47:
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
        if ((w9 & (1UL << 0)) != 0) goto B58;

    B55:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B59;
        goto B60;

    B57:
        if ((w9 & (1UL << 0)) == 0) goto B55;

    B58:
        if ((w9 & (1UL << 0)) != 0) goto B60;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B70;
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        AssetBundleNames.GetVirtualLiveAddonSettingsBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B70;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if (w0 == 0) goto B68;
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        goto B69;

    B68:

    B69:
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
