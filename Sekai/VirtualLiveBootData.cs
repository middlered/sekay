// Sekai.VirtualLiveBootData
namespace Sekai;

class VirtualLiveBootData
{
    public VirtualLiveBootData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        TailCall(Unresolved);
    }

    private List<BaseVirtualLiveData> CreateLiveDataList(MasterVirtualLiveSetlist[] setLists)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        goto B7;

    B5:
        UnresolvedCall();
        CallConstructor<MCData>(/* … */);
        if (x20 == 0) goto B26;

    B6:
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.GE) goto B27;

    B7:
        if (x21 == 0) goto B26;
        _ = MasterVirtualLiveSetlist.VirtualLiveSetlistType;
        // cmp w0, #2
        if (ArmCondition.GT) goto B34;
        if (w0 == 0) goto B5;
        // cmp w0, #1
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        CallConstructor<LiveData>(/* … */);
        if (x20 != 0) goto B6;
        goto B26;

    B34:
        // cmp w0, #3
        if (ArmCondition.EQ) goto B36;
        // cmp w0, #4
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        CallConstructor<VirtualMessageData>(/* … */);
        if (x20 != 0) goto B6;
        goto B26;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B26;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B15:
        if (w8 == 0) goto B28;
        UnresolvedCall();
        if (x21 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B18:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B28;
        UnresolvedCall();
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B7;
        goto B27;

    B36:
        UnresolvedCall();
        CallConstructor<MCTimelineData>(/* … */);
        if (x20 != 0) goto B6;

    B26:
        UnresolvedCall();

    B27:
        return Result();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    private IReadOnlyList<MasterMusicVocal> CreateLiveMusicVocals()
    {
        // Generated implementations: 3, 184 bytes total.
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
        if (x8 == 0) goto B4;
        // cmp w8, #4
        if (ArmCondition.NE) goto B6;

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B5:
        return Result();

    B6:
        if (x19 == 0) goto B5;
        if (w8 == 0) goto B10;
        if (x20 != 0) goto B29;
        goto B11;

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B29;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B44;
        if (w9 == 0) goto B40;
        if (x19 == 0) goto B41;

    B32:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B44;

    B33:
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x19 != 0) goto B39;
        if (w10 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        CP.IEnumerableExtensions.Distinct<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B40:
        UnresolvedCall();
        if (x19 != 0) goto B32;

    B41:
        if (w10 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B33;

    B44:
        return Result();
    }

    private IReadOnlyList<MasterMusicVocal> CreateLobbyMonitorMusicVocals()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B6;
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B7;
        UnresolvedCall();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private IReadOnlyList<MasterMusicVocal> CreateMusicVocals()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        VirtualLiveBootData.CreateLobbyMonitorMusicVocals(/* … */);
        if (x20 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        VirtualLiveBootData.CreateLiveMusicVocals(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private UniTask<bool> DownloadAssetBundle(List<string> assetBundleList, bool showIndicator = false)
    {
        // Async MoveNext: 1968 bytes, 100 blocks, 36 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleUtility.DownLoadAssetBundle x1
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x2
        // Generated implementations: 5, 2164 bytes total.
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

    public List<string> GetDownloadAssetBundleNameList()
    {
        if (x8 == 0) goto B3;
        // cmp w8, #4
        if (ArmCondition.NE) goto B3;
        TailCall(Sekai.VirtualLiveBootData.GetDownloadAssetNameListStreaming);

    B3:
        TailCall(Sekai.VirtualLiveBootData.GetDownloadAssetBundleNameListVirtualLive);
    }

    public List<string> GetDownloadAssetBundleNameListVirtualLive()
    {
        // Generated implementations: 1, 104 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetVirtualLiveAvatarBundleName(/* … */);
        if (x19 == 0) goto B132;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetVirtualLiveAvatarBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetVirtualLiveAvatarBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetVirtualLiveAvatarBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetVirtualLiveAvatarMotionBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B132;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B132;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B238;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B238:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B121;
        if (x8 == 0) goto B122;
        // cmp w9, #1
        if (ArmCondition.NE) goto B22;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleNames.GetLiveCharacterFaceModelName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.String.Concat(/* … */);
        if (x22 == 0) goto B129;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        System.String.Concat(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B39;

    B22:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        if (x8 == 0) goto B135;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        AssetBundleNames.GetLiveHeadOptionalModelName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B134;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B32;
        if (x8 == 0) goto B136;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        AssetBundleNames.GetLiveHeadOptionalColorTextureName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B32:
        if (x8 == 0) goto B131;
        if (x9 == 0) goto B130;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        AssetBundleNames.GetLiveCharacterFaceModelName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        System.String.Concat(/* … */);
        if (x22 == 0) goto B127;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        System.String.Concat(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B39:
        if (x8 == 0) goto B120;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        AssetBundleNames.GetLiveCharacterBodyModelName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B123;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x8 == 0) goto B128;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        AssetBundleNames.GetLiveCharacterColorTextureName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B8;

    B48:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B49:
        if (x0 == 0) goto B132;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B51:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B79;
        if ((w9 & (1UL << 0)) != 0) goto B239;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B56;
        goto B57;

    B239:
        if ((w9 & (1UL << 0)) != 0) goto B57;

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
        if (x26 == 0) goto B124;
        System.Int32.ToString(/* … */);
        if (w8 != 0) goto B240;
        UnresolvedCall();

    B240:
        AssetBundleNames.GetLiveStageModelName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetVirtualLiveAvatarMapName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetVirtualLiveNavMeshName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B64;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        AssetBundleNames.GetLiveStageOverrideTextureName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B64:
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        AssetBundleNames.GetVirtualLiveMcExtensionBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B125;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B69;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B69:
        if (w8 == 0) goto B72;
        if (x22 != 0) goto B76;
        goto B73;

    B72:
        UnresolvedCall();
        if (x22 != 0) goto B76;

    B73:
        if (w9 != 0) goto B75;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B76:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        System.Int32.ToString(/* … */);
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        AssetBundleNames.GetVirtualLiveExtensionModelBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        System.Int32.ToString(/* … */);
        AssetBundleNames.GetVirtualLiveStageSettingsBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B51;

    B79:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B80:
        if (w8 != 0) goto B82;
        UnresolvedCall();

    B82:
        AssetBundleNames.GetLiveCharacterWaterEyePresetTableName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B132;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B84:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B92;
        if ((w9 & (1UL << 0)) != 0) goto B241;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B89;
        goto B90;

    B241:
        if ((w9 & (1UL << 0)) != 0) goto B90;

    B89:
        UnresolvedCall();

    B90:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B119;
        CallIndirect(x9);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        goto B84;

    B92:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B93:
        VirtualLiveBootData.GetLobbyDownloadAssetNameList(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        if (x8 == 0) goto B118;
        if (w8 != 0) goto B96;
        UnresolvedCall();

    B96:
        TimeUtility.GetCurrentTimestamp(/* … */);
        Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachasByDate(/* … */);
        if (x0 == 0) goto B132;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B98:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B108;
        if ((w9 & (1UL << 0)) != 0) goto B242;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B103;
        goto B104;

    B242:
        if ((w9 & (1UL << 0)) != 0) goto B104;

    B103:
        UnresolvedCall();

    B104:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B126;
        if (w8 != 0) goto B107;
        UnresolvedCall();

    B107:
        AssetBundleNames.GetCustomProfileCollectionGachaTopName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetCustomProfileCollectionGachaSpinAnimationName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B98;

    B108:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B109:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B132;
        MasterDataManager.GetMasterCustomProfileGachaShops(/* … */);
        if (x0 == 0) goto B118;
        // cmp w9, #1
        if (ArmCondition.LT) goto B118;
        goto B246;

    B245:
        AssetBundleNames.GetCustomProfileCollectionGachaResaleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w8, w9
        if (ArmCondition.GE) goto B118;

    B246:
        // cmp w8, w9
        if (ArmCondition.HS) goto B133;
        if (x8 == 0) goto B132;
        if (w8 != 0) goto B245;
        UnresolvedCall();
        goto B245;

    B118:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B119:
        UnresolvedCall();
        goto B137;

    B120:
        UnresolvedCall();
        goto B137;

    B121:
        UnresolvedCall();
        goto B137;

    B122:
        UnresolvedCall();
        goto B137;

    B123:
        UnresolvedCall();
        goto B137;

    B124:
        UnresolvedCall();
        goto B137;

    B125:
        UnresolvedCall();
        goto B137;

    B126:
        UnresolvedCall();
        goto B137;

    B127:
        UnresolvedCall();
        goto B137;

    B128:
        UnresolvedCall();
        goto B137;

    B129:
        UnresolvedCall();
        goto B137;

    B130:
        UnresolvedCall();
        goto B137;

    B131:
        UnresolvedCall();
        goto B137;

    B132:
        UnresolvedCall();

    B133:
        UnresolvedCall();

    B134:
        UnresolvedCall();
        goto B137;

    B135:
        UnresolvedCall();
        goto B137;

    B136:
        UnresolvedCall();

    B137:
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B224;
        goto B228;
        goto B228;
        goto B228;
        goto B218;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B224;
        goto B224;
        goto B224;
        goto B224;
        goto B228;
        goto B224;
        goto B224;
        goto B224;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B224;
        goto B224;
        goto B224;
        goto B224;
        goto B224;
        goto B224;
        goto B224;
        goto B224;
        goto B224;
        goto B224;
        goto B224;
        goto B248;

    B248:
        goto B224;
        goto B224;
        goto B224;
        goto B224;
        goto B224;
        goto B224;
        goto B224;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B228;
        goto B233;
        goto B224;
        goto B228;
        goto B233;

    B218:
        // cmp w1, #1
        if (ArmCondition.NE) goto B221;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B109;
        UnresolvedCall();

    B221:
        UnresolvedCall();
        goto B237;
        goto B224;
        goto B224;

    B224:
        // cmp w1, #1
        if (ArmCondition.NE) goto B227;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B80;
        goto B235;

    B227:
        UnresolvedCall();
        goto B237;

    B228:
        // cmp w1, #1
        if (ArmCondition.NE) goto B231;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B49;
        goto B235;

    B231:
        UnresolvedCall();
        goto B237;
        goto B233;

    B233:
        // cmp w1, #1
        if (ArmCondition.NE) goto B236;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B93;

    B235:
        UnresolvedCall();

    B236:
        UnresolvedCall();

    B237:
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<string> GetDownloadAssetNameListStreaming()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        StreamingLive.Utility.StreamingLiveUtility.GetDownloadStreamingLiveCommonAssetBundleList(/* … */);
        VirtualLiveBootData.GetLobbyDownloadAssetNameList(/* … */);
        if (x19 == 0) goto B33;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        if (x0 == 0) goto B33;
        _ = UnityEngine.Object.name;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetStreamingLiveLobbyCutsceneBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetStreamingLiveLobbyCutsceneBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetStreamingLiveLobbyCutsceneBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetStreamingLiveLobbySeName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TimeUtility.GetCurrentTimestamp(/* … */);
        Utility.CollectionGachaUtility.FindMasterCustomProfileCollectionGachasByDate(/* … */);
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        AssetBundleNames.GetCustomProfileCollectionGachaTopName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetCustomProfileCollectionGachaSpinAnimationName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B12;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        MasterDataManager.GetMasterCustomProfileGachaShops(/* … */);
        if (x0 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        goto B28;

    B45:
        AssetBundleNames.GetCustomProfileCollectionGachaResaleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w24, w8
        if (ArmCondition.GE) goto B31;

    B28:
        if (x8 == 0) goto B33;
        if (w9 != 0) goto B45;
        UnresolvedCall();
        goto B45;

    B31:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private HashSet<string> GetLobbyDownloadAssetNameList()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B107;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetVirtualLiveLobbyBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B96;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if (w0 == 0) goto B9;
        if (x19 != 0) goto B13;
        goto B96;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetVirtualLiveLobbyBundleName(/* … */);
        if (x19 == 0) goto B96;

    B13:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B96;
        // cmp w9, #1
        if (ArmCondition.NE) goto B68;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        AssetBundleNames.GetSuperVirtualLiveLobbyBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B96;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        AssetBundleNames.GetSuperVirtualLiveLobbyBundleName(/* … */);

    B22:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B96;
        if (x8 == 0) goto B96;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;
        if (x8 == 0) goto B96;
        if (x8 == 0) goto B96;
        if (w9 != 0) goto B112;
        UnresolvedCall();

    B112:
        AssetBundleNames.GetSuperVirtualLiveLobbyBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B96;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if (w0 == 0) goto B49;
        if (x8 == 0) goto B96;
        if (x8 == 0) goto B96;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        AssetBundleNames.GetSuperVirtualLiveLobbyBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B36:
        if (w8 != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        AssetBundleNames.GetSuperVirtualLiveLobbyBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B68;
        if (x8 == 0) goto B96;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        AssetBundleNames.GetLiveMusicName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B96;
        // cmp w9, #4
        if (ArmCondition.EQ) goto B63;
        // cmp w9, #1
        if (ArmCondition.NE) goto B68;
        if (x8 == 0) goto B96;
        System.Int32.ToString(/* … */);
        if (w9 != 0) goto B115;
        UnresolvedCall();

    B115:
        AssetBundleNames.Get2DModeSekaiMVAssetBundleName(/* … */);
        goto B67;

    B49:
        if (x8 == 0) goto B96;
        UnresolvedCall();
        if (x8 == 0) goto B96;
        if (x8 == 0) goto B96;
        UnresolvedCall();
        if (x8 == 0) goto B96;
        if (x8 == 0) goto B96;
        System.String.Format(/* … */);
        if (x8 == 0) goto B92;
        if ((w8 & (1UL << 0)) == 0) goto B93;

    B56:
        if (w8 == 0) goto B94;

    B57:
        if ((w8 & (1UL << 0)) != 0) goto B59;

    B58:
        UnresolvedCall();

    B59:
        if (w8 != 0) goto B117;
        UnresolvedCall();

    B117:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B38;
        goto B37;

    B63:
        if (x8 == 0) goto B96;
        System.Int32.ToString(/* … */);
        if (w9 != 0) goto B120;
        UnresolvedCall();

    B120:
        AssetBundleNames.Get2DModeOriginalMVAssetBundleName(/* … */);

    B67:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B68:
        if (x8 == 0) goto B96;
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        AssetBundleNames.GetLobbyBGMName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B96;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B76;
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        AssetBundleNames.GetMenuBGMName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetLobbyBGMName(/* … */);

    B76:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B96;
        // cmp w8, #3
        if (ArmCondition.NE) goto B107;
        EventUtility.TryCheerfulCarnivalEventFromVirtualLive(/* … */);
        if (w0 == 0) goto B107;
        EventUtility.TryGetCheerfulCarnivalTeams(/* … */);
        if (w0 == 0) goto B107;
        if (x0 == 0) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B82:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B106;
        if ((w9 & (1UL << 0)) != 0) goto B121;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B87;
        goto B88;

    B121:
        if ((w9 & (1UL << 0)) != 0) goto B88;

    B87:
        UnresolvedCall();

    B88:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B97;
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        AssetBundleNames.GetVirtualLiveEventTeamFlagBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetVirtualLiveEventWinObjectBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B82;

    B92:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B93:
        UnresolvedCall();
        if (w8 != 0) goto B57;

    B94:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B58;
        goto B59;

    B96:
        UnresolvedCall();

    B97:
        UnresolvedCall();
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;
        goto B104;

    B104:
        // cmp w1, #1
        if (ArmCondition.NE) goto B109;
        UnresolvedCall();
        UnresolvedCall();

    B106:
        UnresolvedCall();

    B107:
        return Result();

    B109:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<string> GetPreDownloadAssetBundleNameList()
    {
        // Generated implementations: 10, 1980 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B5;
        if (x22 != 0) goto B9;
        goto B6;

    B5:
        UnresolvedCall();
        if (x22 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B15;
        if (x22 == 0) goto B16;

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B19;

    B12:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        if (w8 == 0) goto B20;
        if (x22 != 0) goto B24;
        goto B21;

    B15:
        UnresolvedCall();
        if (x22 != 0) goto B11;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B12;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if (x22 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B27;
        if (x22 != 0) goto B31;
        goto B28;

    B27:
        UnresolvedCall();
        if (x22 != 0) goto B31;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        if (w8 == 0) goto B34;
        if (x22 != 0) goto B38;
        goto B35;

    B34:
        UnresolvedCall();
        if (x22 != 0) goto B38;

    B35:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B41;
        if (x22 != 0) goto B45;
        goto B42;

    B41:
        UnresolvedCall();
        if (x22 != 0) goto B45;

    B42:
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        if (w8 == 0) goto B48;
        if (x22 != 0) goto B52;
        goto B49;

    B48:
        UnresolvedCall();
        if (x22 != 0) goto B52;

    B49:
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B52:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B55;
        if (x22 != 0) goto B59;
        goto B56;

    B55:
        UnresolvedCall();
        if (x22 != 0) goto B59;

    B56:
        if (w9 != 0) goto B58;
        UnresolvedCall();

    B58:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B59:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        if (w8 == 0) goto B62;
        if (x21 != 0) goto B66;
        goto B63;

    B62:
        UnresolvedCall();
        if (x21 != 0) goto B66;

    B63:
        if (w9 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B66:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B69;
        if (x21 != 0) goto B73;
        goto B70;

    B69:
        UnresolvedCall();
        if (x21 != 0) goto B73;

    B70:
        if (w9 != 0) goto B72;
        UnresolvedCall();

    B72:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B73:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.UnionWith(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    private List<string> GetPreDownloadAssetBundleNameListForStreamingLive()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        BootAssetUtility.GetPreDownloadAssetBundleNameList(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);
    }

    public void SetUpColorfulPassItemMaster()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ColorfulPassUtility.HasColorfulPass(/* … */);
        if (w0 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x20 == 0) goto B11;
        MasterDataManager.GetMasterColorfulPassV2(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetVirtualLiveCheerMessageRelationByGroupId(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetVirtualItemRelationsByGroupId(/* … */);
        TailCall(Unresolved);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public UniTask<bool> Setup(int virtualLiveId, int startSequenceId = 0, bool showIndicator = false)
    {
        // Async MoveNext: 1100 bytes, 55 blocks, 16 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterVirtualLive x1
        // Async call: Sekai.VirtualLiveBootData.CreateMusicVocals x1
        // Async call: Sekai.VirtualLiveBootData.SetUpColorfulPassItemMaster x1
        // Async call: Sekai.VirtualLiveBootData.SetupForStreamingLive x1
        // Async call: Sekai.VirtualLiveBootData.SetupForVirtualLive x1
        // Generated implementations: 2, 1192 bytes total.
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

    private UniTask<bool> SetupForStreamingLive(bool showIndicator = false)
    {
        // Async MoveNext: 1260 bytes, 55 blocks, 17 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetStreamingLiveDataName x1
        // Async call: Sekai.AssetBundleUtility.LoadAsset<object> x1
        // Async call: Sekai.BootAssetUtility.GetPreDownloadAssetBundleNameList x1
        // Async call: Sekai.MasterDataManager.GetMasterMusicVocal x1
        // Async call: Sekai.VirtualLiveBootData.DownloadAssetBundle x1
        // Async call: System.Guid.NewGuid x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1352 bytes total.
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

    private UniTask<bool> SetupForVirtualLive(bool showIndicator = false)
    {
        // Async MoveNext: 2532 bytes, 119 blocks, 41 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterMusicVocal x1
        // Async call: Sekai.VirtualLiveBootData.CreateLiveDataList x1
        // Async call: Sekai.VirtualLiveBootData.DownloadAssetBundle x1
        // Async call: Sekai.VirtualLiveBootData.GetPreDownloadAssetBundleNameList x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x5
        // Async call: System.Guid.NewGuid x1
        // Async call: System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x1
        // Generated implementations: 8, 3512 bytes total.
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

    public string get_ArchiveAssetBundleName()
    {
        return Result();
    }

    public int get_ArchiveStartChapterIndex()
    {
        return Result();
    }

    public float get_ArchiveStartSeconds()
    {
        return Result();
    }

    public Dictionary<int, LiveCharacterModelData> get_CharacterModelDataDict()
    {
        return Result();
    }

    public Nullable<int> get_CheerfulCarnivalWinnerTeamId()
    {
        return Result();
    }

    public VirtualLiveFromEnter get_FromEnter()
    {
        return Result();
    }

    public MenuScreenType get_FromMenuScreenType()
    {
        return Result();
    }

    public bool get_HasColorfulPass()
    {
        return Result();
    }

    public bool get_IsAlreadyParticipated()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B32;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B31;
        // cmp w9, #1
        if (ArmCondition.NE) goto B32;

    B31:
        return Result();

    B32:
        return Result();

    B15:
        UnresolvedCall();
    }

    public bool get_IsArchivePlay()
    {
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        return Result();
    }

    public bool get_IsForceAfterEvent()
    {
        return Result();
    }

    public LobbyMonitorData get_LobbyMonitorData()
    {
        return Result();
    }

    public MasterStreamingLiveArchive get_MasterStreamingLiveArchive()
    {
        return Result();
    }

    public MasterVirtualItemRelation[] get_MasterVirtualItemRelations()
    {
        return Result();
    }

    public MasterVirtualLive get_MasterVirtualLive()
    {
        return Result();
    }

    public MasterVirtualLiveCheerMessageRelation[] get_MasterVirtualLiveCheerMessageRelations()
    {
        return Result();
    }

    public IReadOnlyList<MasterMusicVocal> get_MusicVocals()
    {
        return Result();
    }

    public bool get_ParticipationFlg()
    {
        return Result();
    }

    public VirtualLvePlayMode get_PlayMode()
    {
        return Result();
    }

    public MasterVirtualLiveSetlist[] get_Setlists()
    {
        return Result();
    }

    public bool get_ShowsPaidLiveScreen()
    {
        return Result();
    }

    public List<StageModelData> get_StageModelDataList()
    {
        return Result();
    }

    public int get_StartSequenceId()
    {
        return Result();
    }

    public int get_StartTimelineTime()
    {
        return Result();
    }

    public string get_StreamingDataId()
    {
        return Result();
    }

    public StreamingLiveData get_StreamingLiveData()
    {
        return Result();
    }

    public string get_TransactionId()
    {
        return Result();
    }

    public List<BaseVirtualLiveData> get_VirtualLiveDataList()
    {
        return Result();
    }

    public VirtualLiveSetting get_VirtualLiveSettingData()
    {
        return Result();
    }

    public void set_ArchiveAssetBundleName(string value)
    {
        TailCall(Unresolved);
    }

    public void set_ArchiveStartChapterIndex(int value)
    {
        return;
    }

    public void set_ArchiveStartSeconds(float value)
    {
        return;
    }

    public void set_CharacterModelDataDict(Dictionary<int, LiveCharacterModelData> value)
    {
        TailCall(Unresolved);
    }

    public void set_CheerfulCarnivalWinnerTeamId(Nullable<int> value)
    {
        return;
    }

    public void set_FromEnter(VirtualLiveFromEnter value)
    {
        return;
    }

    public void set_FromMenuScreenType(MenuScreenType value)
    {
        return;
    }

    public void set_HasColorfulPass(bool value)
    {
        return;
    }

    public void set_IsForceAfterEvent(bool value)
    {
        return;
    }

    public void set_LobbyMonitorData(LobbyMonitorData value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterStreamingLiveArchive(MasterStreamingLiveArchive value)
    {
        TailCall(Unresolved);
    }

    private void set_MasterVirtualItemRelations(MasterVirtualItemRelation[] value)
    {
        TailCall(Unresolved);
    }

    public void set_MasterVirtualLive(MasterVirtualLive value)
    {
        TailCall(Unresolved);
    }

    private void set_MasterVirtualLiveCheerMessageRelations(MasterVirtualLiveCheerMessageRelation[] value)
    {
        TailCall(Unresolved);
    }

    private void set_MusicVocals(IReadOnlyList<MasterMusicVocal> value)
    {
        TailCall(Unresolved);
    }

    public void set_ParticipationFlg(bool value)
    {
        return;
    }

    public void set_PlayMode(VirtualLvePlayMode value)
    {
        return;
    }

    public void set_Setlists(MasterVirtualLiveSetlist[] value)
    {
        TailCall(Unresolved);
    }

    public void set_ShowsPaidLiveScreen(bool value)
    {
        return;
    }

    public void set_StageModelDataList(List<StageModelData> value)
    {
        TailCall(Unresolved);
    }

    public void set_StartSequenceId(int value)
    {
        return;
    }

    public void set_StartTimelineTime(int value)
    {
        return;
    }

    private void set_StreamingDataId(string value)
    {
        TailCall(Unresolved);
    }

    private void set_StreamingLiveData(StreamingLiveData value)
    {
        TailCall(Unresolved);
    }

    public void set_TransactionId(string value)
    {
        TailCall(Unresolved);
    }

    public void set_VirtualLiveDataList(List<BaseVirtualLiveData> value)
    {
        TailCall(Unresolved);
    }

    public void set_VirtualLiveSettingData(VirtualLiveSetting value)
    {
        TailCall(Unresolved);
    }

}
