// Sekai.StreamingLive.Utility.StreamingLiveUtility
namespace Sekai.StreamingLive.Utility;

class StreamingLiveUtility
{
    static StreamingLiveUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static int CalcShopItemBuyRemainCount(int virtualShopItemId)
    {
        // Generated implementations: 2, 284 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<StreamingLive.Utility.StreamingLiveUtility.<>c__DisplayClass19_0>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterVirtualShopItem(/* … */);
        if (x20 == 0) goto B39;
        UnresolvedCall();
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B9:
        UnresolvedCall();
        goto B26;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B22;
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        if (w9 == 0) goto B24;
        if (x8 == 0) goto B39;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        goto B34;

    B20:
        if (x8 == 0) goto B39;
        UnresolvedCall();
        goto B26;

    B22:
        if (x8 == 0) goto B39;
        UnresolvedCall();
        goto B26;

    B24:
        if (x8 == 0) goto B39;
        UnresolvedCall();

    B26:
        System.String.Format(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B28:
        if (w8 == 0) goto B37;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        CP.LogUtility.LogError(/* … */);

    B34:
        return Result();

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B39:
        UnresolvedCall();
    }

    public static void ClearOperationMessageCache()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        TailCall(Sekai.UserDataManager.RemoveTemporaryCache);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private static void DownloadAssetBundles(List<string> assetBundleList, bool showIndicator = false, Action<bool> onFinish, Action<float> onProgress)
    {
        // Generated implementations: 5, 804 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<StreamingLive.Utility.StreamingLiveUtility.<>c__DisplayClass39_0>(/* … */);
        if (x23 == 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B15;
        // cmp w8, #0
        if (ArmCondition.LE) goto B9;
        if ((w20 & (1UL << 0)) == 0) goto B12;
        UnresolvedCall();
        CallConstructor<StreamingLive.Utility.StreamingLiveUtility.<>c__DisplayClass39_1>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        UnresolvedCall();
        CallConstructor<AssetBundleManager.DownloadEventHandler>(/* … */);
        if (x21 == 0) goto B15;
        TailCall(Sekai.AssetBundleManager.StartBundleListDownload);

    B9:
        if (x8 == 0) goto B11;
        CallIndirect(x9);

    B11:
        return;

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(Sekai.AssetBundleUtility.DownLoadAssetBundle);

    B15:
        UnresolvedCall();
    }

    public static void DownloadStreamingLiveArchiveAssets(List<string> downloadAssetBundleList, bool showIndicator = false, Action<bool> onFinish, Action<float> onProgress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.StreamingLive.Utility.StreamingLiveUtility.DownloadAssetBundles);
    }

    public static APIErrorHandleActionAssign ErrorHandledScheduleStatus(UnityWebRequestClient httpInfo, ClientErrorInfomation clientErrorInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w8, #0x194
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        CallConstructor<APIErrorHandleActionAssign>(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static long GetDownloadSizeStreamingLiveArchiveAssets(List<string> downloadAssetBundleList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetBundleManager.InitBundleListDownloadInfo(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.AssetBundleManager.get_TotalDownloadFileSize);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static List<string> GetDownloadStreamingLiveAssetBundleList(int virtualLiveId, string archiveAssetBundleName)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        if (x0 == 0) goto B18;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetStreamingLiveDataName(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B10:
        return Result();

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B12:
        if (w8 == 0) goto B16;
        StreamingLive.Utility.StreamingLiveUtility.GetDownloadStreamingLiveCommonAssetBundleList(/* … */);
        if (w8 == 0) goto B17;

    B14:
        AssetBundleNames.GetStreamingLiveArchiveName(/* … */);
        if (x20 == 0) goto B18;

    B15:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B16:
        UnresolvedCall();
        StreamingLive.Utility.StreamingLiveUtility.GetDownloadStreamingLiveCommonAssetBundleList(/* … */);
        if (w8 != 0) goto B14;

    B17:
        UnresolvedCall();
        AssetBundleNames.GetStreamingLiveArchiveName(/* … */);
        if (x20 != 0) goto B15;

    B18:
        UnresolvedCall();
    }

    public static HashSet<string> GetDownloadStreamingLiveCommonAssetBundleList(StreamingLiveData streamingLiveData, MasterVirtualLive masterVirtualLive)
    {
        // Generated implementations: 5, 40 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B252;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B252;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetVirtualLiveAvatarBundleName(/* … */);
        if (x19 == 0) goto B258;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetVirtualLiveAvatarMotionBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetAvatarName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetMobAvatarMotionName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetAvatarName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetMobAvatarMotionName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B258;
        if (x22 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B266;

    B12:
        if (w8 == 0) goto B265;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<StreamingLive.Utility.CharacterAssetBundleNameBuilderCollaboE>(/* … */);
        if (x22 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B266;

    B15:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B265;
        UnresolvedCall();
        if (x27 == 0) goto B258;
        if (w8 == 0) goto B20;
        if (x23 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x23 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B258;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        goto B34;

    B32:
        UnresolvedCall();

    B33:
        CallIndirect(x8);

    B34:
        if (x22 == 0) goto B253;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B58;
        if (x22 == 0) goto B256;
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B49;

    B48:

    B49:
        CallIndirect(x8);
        if (x0 == 0) goto B257;
        // cmp w8, w9
        if (ArmCondition.HS) goto B254;
        if (x23 == 0) goto B255;
        if (x9 == 0) goto B32;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;
        goto B32;

    B57:
        goto B33;

    B58:
        if (x22 == 0) goto B66;

    B59:
        if (x9 == 0) goto B63;

    B61:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B64;
        if (ArmCondition.NE) goto B61;

    B63:
        UnresolvedCall();
        goto B65;

    B64:

    B65:
        CallIndirect(x8);

    B66:
        if (x21 != 0) goto B264;
        // cmp w23, #6
        if (ArmCondition.EQ) goto B69;
        if (w23 != 0) goto B252;

    B69:
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        AssetBundleNames.GetStreamingLiveStageModelName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        AssetBundleNames.GetVirtualLiveNavMeshName(/* … */);
        AssetBundleNames.GetVirtualLiveAvatarMapName(/* … */);
        _ = UnityEngine.Object.name;
        AssetBundleNames.GetVirtualLiveNavMeshName(/* … */);
        _ = UnityEngine.Object.name;
        AssetBundleNames.GetVirtualLiveAvatarMapName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B258;
        AssetBundleManager.ExistsBundleFile(/* … */);
        // cmp w0, #0
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B258;
        AssetBundleManager.ExistsBundleFile(/* … */);
        // cmp w0, #0
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        _ = Streaming.StreamingLiveData.StageDecorations;
        if (x0 == 0) goto B258;
        // cmp w8, #1
        if (ArmCondition.LT) goto B79;
        goto B77;

    B76:
        AssetBundleNames.GetStreamingLiveStagePropModelName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp x23, x8
        if (ArmCondition.GE) goto B79;

    B77:
        if (w8 != 0) goto B76;
        UnresolvedCall();
        goto B76;

    B79:
        if (x22 == 0) goto B258;
        // cmp w8, #1
        if (ArmCondition.LT) goto B91;
        goto B83;

    B82:
        // cmp x23, x8
        if (ArmCondition.GE) goto B91;

    B83:
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        AssetBundleNames.GetStreamingLiveMusicName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x28 == 0) goto B82;
        // cmp w8, #1
        if (ArmCondition.LT) goto B82;
        goto B89;

    B88:
        AssetBundleNames.GetStreamingLiveMusicName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp x20, x8
        if (ArmCondition.GE) goto B82;

    B89:
        if (w8 != 0) goto B88;
        UnresolvedCall();
        goto B88;

    B91:
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        AssetBundleNames.GetStreamingLiveSeName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x22 == 0) goto B258;
        // cmp w8, #1
        if (ArmCondition.LT) goto B113;
        goto B99;

    B96:
        if (w8 == 0) goto B107;
        AssetBundleNames.Get2DModeOriginalMVAssetBundleName(/* … */);
        if (x0 == 0) goto B258;

    B98:
        System.String.ToLower(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp x23, x8
        if (ArmCondition.GE) goto B113;

    B99:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B104;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B96;
        if (w8 == 0) goto B111;
        AssetBundleNames.GetStreamingLiveVideoName(/* … */);
        if (x0 != 0) goto B98;
        goto B258;

    B104:
        if (w8 == 0) goto B109;
        AssetBundleNames.Get2DModeSekaiMVAssetBundleName(/* … */);
        if (x0 != 0) goto B98;
        goto B258;

    B107:
        UnresolvedCall();
        AssetBundleNames.Get2DModeOriginalMVAssetBundleName(/* … */);
        if (x0 != 0) goto B98;
        goto B258;

    B109:
        UnresolvedCall();
        AssetBundleNames.Get2DModeSekaiMVAssetBundleName(/* … */);
        if (x0 != 0) goto B98;
        goto B258;

    B111:
        UnresolvedCall();
        AssetBundleNames.GetStreamingLiveVideoName(/* … */);
        if (x0 != 0) goto B98;
        goto B258;

    B113:
        if (w8 == 0) goto B116;
        if (x22 != 0) goto B120;
        goto B117;

    B116:
        UnresolvedCall();
        if (x22 != 0) goto B120;

    B117:
        if (w9 != 0) goto B119;
        UnresolvedCall();

    B119:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B120:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B258;
        if (x9 == 0) goto B125;

    B123:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B126;
        if (ArmCondition.NE) goto B123;

    B125:
        UnresolvedCall();
        goto B127;

    B126:

    B127:
        CallIndirect(x8);

    B128:
        if (x21 == 0) goto B259;
        if (x9 == 0) goto B133;

    B131:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B134;
        if (ArmCondition.NE) goto B131;

    B133:
        UnresolvedCall();
        goto B135;

    B134:

    B135:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B146;
        if (x21 == 0) goto B260;
        if (x9 == 0) goto B141;

    B139:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B142;
        if (ArmCondition.NE) goto B139;

    B141:
        UnresolvedCall();
        goto B143;

    B142:

    B143:
        CallIndirect(x8);
        if (w8 != 0) goto B145;
        UnresolvedCall();

    B145:
        AssetBundleNames.GetStreamingLiveTimelineName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B128;

    B146:
        if (x22 == 0) goto B154;

    B147:
        if (x9 == 0) goto B151;

    B149:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B152;
        if (ArmCondition.NE) goto B149;

    B151:
        UnresolvedCall();
        goto B153;

    B152:

    B153:
        CallIndirect(x8);

    B154:
        if (x21 != 0) goto B264;
        // cmp w23, #0x1c
        if (ArmCondition.EQ) goto B157;
        if (w23 != 0) goto B252;

    B157:
        if (w8 != 0) goto B159;
        UnresolvedCall();

    B159:
        if (x22 != 0) goto B163;
        if (w9 != 0) goto B162;
        UnresolvedCall();

    B162:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B163:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B258;
        if (x9 == 0) goto B168;

    B166:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B169;
        if (ArmCondition.NE) goto B166;

    B168:
        UnresolvedCall();
        goto B170;

    B169:

    B170:
        CallIndirect(x8);
        if (x0 == 0) goto B189;

    B172:
        if (x9 == 0) goto B176;

    B174:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B177;
        if (ArmCondition.NE) goto B174;

    B176:
        UnresolvedCall();
        goto B178;

    B177:

    B178:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B190;
        if (x21 == 0) goto B261;
        if (x9 == 0) goto B184;

    B182:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B185;
        if (ArmCondition.NE) goto B182;

    B184:
        UnresolvedCall();
        goto B186;

    B185:

    B186:
        CallIndirect(x8);
        if (w8 != 0) goto B188;
        UnresolvedCall();

    B188:
        AssetBundleNames.GetStreamingLiveShortTimelineName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x21 != 0) goto B172;

    B189:
        UnresolvedCall();
        goto B263;

    B190:
        if (x22 == 0) goto B198;

    B191:
        if (x9 == 0) goto B195;

    B193:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B196;
        if (ArmCondition.NE) goto B193;

    B195:
        UnresolvedCall();
        goto B197;

    B196:

    B197:
        CallIndirect(x8);

    B198:
        if (x21 != 0) goto B264;
        if (w8 == 0) goto B202;
        if (x21 != 0) goto B206;
        goto B203;

    B202:
        UnresolvedCall();
        if (x21 != 0) goto B206;

    B203:
        if (w9 != 0) goto B205;
        UnresolvedCall();

    B205:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B206:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B209;
        if (x21 != 0) goto B213;
        goto B210;

    B209:
        UnresolvedCall();
        if (x21 != 0) goto B213;

    B210:
        if (w9 != 0) goto B212;
        UnresolvedCall();

    B212:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B213:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B258;
        if (x9 == 0) goto B218;

    B216:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B219;
        if (ArmCondition.NE) goto B216;

    B218:
        UnresolvedCall();
        goto B220;

    B219:

    B220:
        CallIndirect(x8);
        if (x0 == 0) goto B239;

    B222:
        if (x9 == 0) goto B226;

    B224:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B227;
        if (ArmCondition.NE) goto B224;

    B226:
        UnresolvedCall();
        goto B228;

    B227:

    B228:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B240;
        if (x20 == 0) goto B262;
        if (x9 == 0) goto B234;

    B232:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B235;
        if (ArmCondition.NE) goto B232;

    B234:
        UnresolvedCall();
        goto B236;

    B235:

    B236:
        CallIndirect(x8);
        if (w8 != 0) goto B238;
        UnresolvedCall();

    B238:
        AssetBundleNames.GetStreamingLiveMusicName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x20 != 0) goto B222;

    B239:
        UnresolvedCall();
        goto B263;

    B240:
        if (x21 == 0) goto B248;

    B241:
        if (x9 == 0) goto B245;

    B243:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B246;
        if (ArmCondition.NE) goto B243;

    B245:
        UnresolvedCall();
        goto B247;

    B246:

    B247:
        CallIndirect(x8);

    B248:
        if (x20 != 0) goto B267;
        // cmp w22, #0x25
        if (ArmCondition.EQ) goto B251;
        if (w22 != 0) goto B252;

    B251:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B252:
        return Result();

    B253:
        UnresolvedCall();
        goto B263;

    B254:
        UnresolvedCall();
        goto B263;

    B255:
        UnresolvedCall();
        goto B263;

    B256:
        UnresolvedCall();
        goto B263;

    B257:
        UnresolvedCall();
        goto B263;

    B258:
        UnresolvedCall();

    B259:
        UnresolvedCall();
        goto B263;

    B260:
        UnresolvedCall();
        goto B263;

    B261:
        UnresolvedCall();
        goto B263;

    B262:
        UnresolvedCall();

    B263:

    B264:
        UnresolvedCall();

    B265:
        UnresolvedCall();

    B266:
        UnresolvedCall();
        UnresolvedCall();

    B267:
        UnresolvedCall();
        goto B284;
        goto B289;
        goto B300;
        goto B284;
        goto B284;
        goto B284;
        goto B289;
        goto B289;
        goto B289;
        goto B284;
        goto B289;
        goto B300;
        goto B300;
        goto B300;
        goto B300;
        goto B284;
        goto B289;

    B284:
        // cmp w1, #1
        if (ArmCondition.NE) goto B288;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B241;
        goto B248;

    B288:
        UnresolvedCall();
        goto B312;

    B289:
        // cmp w1, #1
        if (ArmCondition.NE) goto B293;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B191;
        goto B198;

    B293:
        UnresolvedCall();
        goto B312;
        goto B307;
        goto B307;
        goto B307;
        goto B307;
        goto B307;
        goto B300;

    B300:
        // cmp w1, #1
        if (ArmCondition.NE) goto B304;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B147;
        goto B154;

    B304:
        UnresolvedCall();
        goto B312;
        goto B307;
        goto B307;

    B307:
        // cmp w1, #1
        if (ArmCondition.NE) goto B311;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B59;
        goto B66;

    B311:
        UnresolvedCall();

    B312:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static StreamingLiveScheduleStatusResponse GetScheduleStatus(int virtualLiveId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        StreamingLive.Utility.StreamingLiveUtility.GetScheduleStatusFromCache(/* … */);
        if (x0 == 0) goto B7;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        StreamingLive.Utility.StreamingLiveUtility.GetScheduleStatusFromCache(/* … */);
        if (x0 != 0) goto B3;

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private static StreamingLiveScheduleStatusResponse GetScheduleStatusFromCache(int virtualLiveId)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 == 0) goto B15;
        UserDataManager.TryGetTemporaryCache<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x20 == 0) goto B15;
        UserDataManager.AddTemporaryCache(/* … */);

    B10:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public static NoticeGroup.StageState GetStageState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = StreamingLive.LobbyMultiplayController.Exsits;
        if (w0 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x9 == 0) goto B9;
        // cmp w13, w12
        if (ArmCondition.HS) goto B12;

    B9:
        if (w8 == 0) goto B13;

    B10:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B18;

    B12:
        // cmp x11, x10
        if (w8 != 0) goto B10;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B14:
        if (x19 == 0) goto B19;
        _ = StreamingLive.LobbyMultiplayController.InNoiceGroup;
        if (w0 == 0) goto B18;
        if (x8 == 0) goto B19;
        return Result();

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public static float GetStreamingLiveArchivePlaySeconds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Streaming.SubscribeReplayPlayer.RealTimeLiveReplayTimer.get_ElapsedSeconds);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static int GetStreamingLiveChapterFromSeconds(float archivePlaySeconds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x19 == 0) goto B17;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        goto B12;

    B11:
        // cmp w8, w0
        if (ArmCondition.EQ) goto B16;

    B12:
        if (x10 == 0) goto B17;
        // fcmp s0, s8
        if (ArmCondition.HI) goto B11;
        // fcmp s0, s8
        if (ArmCondition.LE) goto B11;
        return Result();

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    public static MasterStreamingLiveTicket GetStreamingLiveTicketMaster(MasterVirtualLive masterVirtualLive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetStreamingLiveTicketByVirtualLiveId(/* … */);
        if (x0 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B18:
        UnresolvedCall();
    }

    public static MasterStreamingLiveTicket GetStreamingLiveTicketMaster(MasterVirtualLiveSchedule schedule)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w19 == 0) goto B7;
        if (x0 == 0) goto B21;
        MasterDataManager.GetStreamingLiveTicketByScheduleId(/* … */);
        if (x0 == 0) goto B9;

    B6:
        return Result();

    B7:
        if (x0 == 0) goto B21;
        MasterDataManager.GetStreamingLiveTicketByVirtualLiveId(/* … */);
        if (x0 != 0) goto B6;

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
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
        return Result();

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

    private static StreamingLiveUtility.EnteringState GetTicketStatusByVirtualLiveId(int virtualLiveId, int scheduleId)
    {
        // Generated implementations: 4, 108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<StreamingLive.Utility.StreamingLiveUtility.<>c__DisplayClass31_0>(/* … */);
        if (x19 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (w8 == 0) goto B10;
        if (x21 != 0) goto B14;
        goto B11;

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterVirtualLiveSchedule(/* … */);
        if (x0 == 0) goto B28;
        if (w8 == 0) goto B22;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<StreamingLive.Utility.StreamingLiveUtility.<TicketsToVirtualLiveScheduleIds>d__35>(/* … */);
        if (x21 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        goto B27;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<StreamingLive.Utility.StreamingLiveUtility.<TicketsToVirtualLiveIds>d__34>(/* … */);
        if (x21 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();

    B27:
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B28:
        UnresolvedCall();
    }

    public static bool HasLiveTicket(int virtualLiveId, int scheduleId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        StreamingLive.Utility.StreamingLiveUtility.GetTicketStatusByVirtualLiveId(/* … */);
        // cmp w0, #3
        if (ArmCondition.HS) goto B6;

    B3:
        // cmp w0, #0
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        StreamingLive.Utility.StreamingLiveUtility.GetTicketStatusByVirtualLiveId(/* … */);
        // cmp w0, #3
        if (ArmCondition.LO) goto B3;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsActiveLobbyEntranceView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = StreamingLive.LobbyMultiplayController.Exsits;
        if (w0 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x9 == 0) goto B9;
        // cmp w13, w12
        if (ArmCondition.HS) goto B12;

    B9:
        if (w8 == 0) goto B13;

    B10:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B30:

    B25:
        return Result();

    B12:
        // cmp x11, x10
        if (w8 != 0) goto B10;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;

    B14:
        if (x19 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = CP.Realtime.MultiplayCore<object>.InRoom;
        if ((w0 & (1UL << 0)) != 0) goto B32;
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x8 == 0) goto B28;
        // cmp w12, w11
        if (ArmCondition.LO) goto B28;
        // cmp x10, x9
        if (ArmCondition.NE) goto B28;
        // cmn w8, #5
        if (ArmCondition.LO) goto B42;

    B32:
        if (x19 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (w8 == 0) goto B38;

    B37:
        return Result();

    B38:
        // cmp w8, #1
        if (ArmCondition.HI) goto B42;
        if (w8 == 0) goto B37;
        // cmp w8, #0x63
        if (ArmCondition.EQ) goto B37;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B37;

    B42:
        return Result();

    B28:
        UnresolvedCall();
    }

    public static bool IsReadEnterCutscene(int virtualLiveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        StreamingLiveLocalCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B6;
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static UniTask<StreamingLiveScheduleStatusResponse> LoadScheduleStatus(int virtualLiveId, bool showIndicator = true)
    {
        // Async MoveNext: 1472 bytes, 70 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APICoreParam.set_ErrorHandlingMessageChange x1
        // Async call: Sekai.APICoreParam.ApiErrorHandlingMessageChangeHandler..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.StreamingLive.GetStreamingLiveScheduleStateAPI..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void LoadScheduleStatus(int virtualLiveId, Action<StreamingLiveScheduleStatusResponse> callback)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<StreamingLive.Utility.StreamingLiveUtility.<>c__DisplayClass14_0>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CallConstructor<APICaller<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B6;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<APICoreParam.ApiErrorHandlingMessageChangeHandler>(/* … */);
        if (x19 == 0) goto B6;
        TailCall(Sekai.APICoreParam.set_ErrorHandlingMessageChange);

    B6:
        UnresolvedCall();
    }

    private static void OnDownloadError(AssetBundleManager.DownloadInfo info)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.AssetBundleManager.StopDownloadCoroutine);

    B5:
        UnresolvedCall();
    }

    private static IEnumerator OnDownloadRetry(AssetBundleManager.DownloadInfo info)
    {
        // Generated implementations: 6, 348 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<StreamingLive.Utility.StreamingLiveUtility.<OnDownloadRetry>d__40>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public static void PlayStreamingLiveArchive(int virtualLiveId, int streamingLiveArchiveId, string archiveAssetBundleName, int archiveStartChapterIndex = -1, float archiveStartSeconds = 0)
    {
        // Async MoveNext: 1672 bytes, 84 blocks, 26 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.MasterDataManager.GetMasterStreamingLiveArchive x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.PushUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.VirtualLiveBootData..ctor x1
        // Async call: Sekai.VirtualLiveBootData.Setup x1
        // Async call: System.Action..ctor x2
        // Async call: System.Object..ctor x1
        // Generated implementations: 6, 3024 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public static void SetReadEnterCutscene(int virtualLiveId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        StreamingLiveLocalCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B8;
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B8;
        UnresolvedCall();

    B7:
        StreamingLiveLocalCacheData.SaveToStorage(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public static DialogBase ShowAfterEventRecommendTicketDialog(string titleKey = "WORD_NEWS", string bodyKey = "MSG_ADMISSION_LIMIT_PAID_FOR_AFTER_EVENT")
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x24 == 0) goto B9;

    B6:
        if (x21 == 0) goto B12;

    B7:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
        if (x24 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x21 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    public static void ShowEnterStreamingLiveDialog(MasterVirtualLive virtualLiveMaster, int scheduleId, bool isOnlyPaid, Action<StreamingLiveUtility.EnteringState> goToLive, Action onCancel)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<StreamingLive.Utility.StreamingLiveUtility.<>c__DisplayClass6_0>(/* … */);
        if (x24 == 0) goto B41;
        UnresolvedCall();
        if (x20 == 0) goto B41;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        StreamingLive.Utility.StreamingLiveUtility.GetTicketStatusByVirtualLiveId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterVirtualLiveSchedule(/* … */);
        StreamingLive.Utility.StreamingLiveUtility.GetStreamingLiveTicketMaster(/* … */);
        // cmp w27, #2
        if (ArmCondition.EQ) goto B15;
        // cmp w27, #1
        if (ArmCondition.EQ) goto B19;
        if (w27 != 0) goto B42;
        if (x25 == 0) goto B41;
        if (w8 == 0) goto B23;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(Sekai.StreamingLive.Utility.StreamingLiveUtility.ShowAfterEventRecommendTicketDialog);

    B15:
        if (x26 == 0) goto B41;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TailCall(Sekai.StreamingLive.Utility.StreamingLiveUtility.ShowReEnterStreamingLiveDialog);

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x26 == 0) goto B41;
        if (x0 == 0) goto B41;
        UserDataManager.GetUserStreamingLiveTicket(/* … */);
        if (x0 == 0) goto B28;
        goto B29;

    B23:
        // cmp w8, #0x162
        if (ArmCondition.NE) goto B38;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B41;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B28:

    B29:
        UnresolvedCall();
        CallConstructor<PostUserUsedVirtualLiveTicketAPI>(/* … */);
        if (w24 == 0) goto B34;
        if (x25 == 0) goto B41;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        // cmp w19, #0
        TailCall(Sekai.StreamingLive.Utility.StreamingLiveUtility.ShowEnterStreamingLiveWithTicketDialog);

    B34:
        if (x25 == 0) goto B41;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        // cmp w19, #0
        TailCall(Sekai.StreamingLive.Utility.StreamingLiveUtility.ShowEnterStreamingLiveWithTicketOrWithoutTicketDialog);

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        TailCall(Sekai.StreamingLive.Utility.StreamingLiveUtility.ShowEnterStreamingLiveWithoutTicketDialog);

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void ShowEnterStreamingLiveWithTicketDialog(Action<StreamingLiveUtility.EnteringState> goToLive, Action onCancel, int virtualLiveId, string ticketName, int ownTicketCount, PostUserUsedVirtualLiveTicketAPI api, bool isAfterEvent = false)
    {
        // Generated implementations: 2, 336 bytes total.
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

    B23:
        UnresolvedCall();
        CallConstructor<StreamingLive.Utility.StreamingLiveUtility.<>c__DisplayClass33_0>(/* … */);
        if (x24 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.IsActiveDialog<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B20;
        UnresolvedCall();
        StreamingLiveEnterWithTicketDialog.Setup(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        if (x19 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B14:
        if (w8 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B22;

    B17:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B21;
        UnresolvedCall();
        Common2ButtonDialog.SetWordingText(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void ShowEnterStreamingLiveWithTicketOrWithoutTicketDialog(Action<StreamingLiveUtility.EnteringState> goToLive, Action onCancel, int virtualLiveId, int ownTicketCount, PostUserUsedVirtualLiveTicketAPI api, bool isAfterEvent = false)
    {
        // Generated implementations: 2, 416 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<StreamingLive.Utility.StreamingLiveUtility.<>c__DisplayClass32_0>(/* … */);
        if (x23 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.IsActiveDialog<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x25 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        TailCall(Sekai.StreamingLiveEnterWithTicketOrWithoutTicketDialog.Setup);

    B14:
        UnresolvedCall();
    }

    private static void ShowEnterStreamingLiveWithoutTicketDialog(Action<StreamingLiveUtility.EnteringState> goToLive, Action onCancel)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<StreamingLive.Utility.StreamingLiveUtility.<>c__DisplayClass29_0>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.IsActiveDialog<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B13;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.StreamingLiveEnterWithoutTicketDialog.Setup);

    B13:
        UnresolvedCall();
    }

    public static DialogBase ShowKickoutMessage()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x19 == 0) goto B21;
        UserDataManager.TryGetTemporaryCache<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B10;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        StreamingLive.Utility.StreamingLiveUtility.ShowRecommendTicketDialog(/* … */);
        goto B17;

    B10:
        return Result();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x20 == 0) goto B21;
        UserDataManager.RemoveTemporaryCache(/* … */);
        return Result();

    B21:
        UnresolvedCall();
    }

    public static void ShowOperationMessage(string message, int count, byte userType, int virtualLiveId, int scheduleId, ScreenLayerOperationMessage.ViewType viewType)
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallConstructor<StreamingLive.Utility.StreamingLiveUtility.<>c__DisplayClass8_0>(/* … */);
        if (x19 == 0) goto B46;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        StreamingLive.Utility.StreamingLiveUtility.GetTicketStatusByVirtualLiveId(/* … */);
        StreamingLive.Utility.StreamingLiveUtility.HasLiveTicket(/* … */);
        // cmp w22, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w22, #1
        if (ArmCondition.NE) goto B15;
        // cmp w8, #0
        if ((w9 & (1UL << 0)) != 0) goto B18;
        // cmp w8, #1
        // ccmp w25, #2, #0, eq
        if (ArmCondition.NE) goto B15;
        goto B18;

    B13:
        // cmp w8, #0
        // cmp w9, #1
        if (ArmCondition.NE) goto B18;
        // cmp w8, #1
        // ccmp w25, #2, #4, eq
        if (ArmCondition.NE) goto B18;

    B15:
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B20;
        goto B25;

    B18:
        return;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B25;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B46;
        ScreenManager.GetLayerComponent<object>(/* … */);
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B46;
        UnityEngine.Transform.SetAsFirstSibling(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if ((w8 & (1UL << 0)) == 0) goto B42;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B43;

    B32:
        if (x19 != 0) goto B44;
        goto B46;

    B34:
        if (x0 == 0) goto B46;
        _ = ScreenLayerOperationMessage.IsActive;
        if (w0 == 0) goto B40;
        if (x0 == 0) goto B46;
        _ = ScreenLayerOperationMessage.Message;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B40;
        if (x0 == 0) goto B46;
        ScreenLayerOperationMessage.Finish(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        _ = ClientConfig.StreamingLive.OperationMessageSwitchDelay;
        TailCall(CP.SystemUtility.DelayCall);

    B40:
        if (x0 == 0) goto B46;
        TailCall(Sekai.ScreenLayerOperationMessage.Setup);

    B42:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B32;

    B43:
        UnresolvedCall();
        if (x19 == 0) goto B46;

    B44:
        UserDataManager.RemoveTemporaryCache(/* … */);
        if (x0 == 0) goto B46;
        TailCall(Sekai.ScreenLayerOperationMessage.Finish);

    B46:
        UnresolvedCall();
    }

    private static void ShowReEnterStreamingLiveDialog(Action<StreamingLiveUtility.EnteringState> goToLive, string ticketName, Action onCancel)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<StreamingLive.Utility.StreamingLiveUtility.<>c__DisplayClass30_0>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.IsActiveDialog<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B13;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.StreamingLiveReEnterWithTicketDialog.Setup);

    B13:
        UnresolvedCall();
    }

    public static DialogBase ShowRecommendTicketDialog(string titleKey = "WORD_NEWS", string bodyKey = "MSG_ADMISSION_LIMIT_PAID_FOR_CONNECT_LIVE")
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x24 == 0) goto B9;

    B6:
        if (x21 == 0) goto B12;

    B7:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return Result();

    B8:
        UnresolvedCall();
        if (x24 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x21 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    private static IEnumerable<int> TicketsToVirtualLiveIds(IEnumerable<UserStreamingLiveTicket> tickets, int scheduleId)
    {
        // Generated implementations: 9, 2200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<StreamingLive.Utility.StreamingLiveUtility.<TicketsToVirtualLiveIds>d__34>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private static IEnumerable<int> TicketsToVirtualLiveScheduleIds(IEnumerable<UserStreamingLiveTicket> tickets)
    {
        // Generated implementations: 9, 1896 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<StreamingLive.Utility.StreamingLiveUtility.<TicketsToVirtualLiveScheduleIds>d__35>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public static string get_StreamingLiveUseGuideLinePath()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (w8 == 0) goto B12;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = EnvironmentConfig.SekaiWebDomain;
        System.String.Concat(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        return Result();
    }

    // Generated implementations without a unique parent method: 5.
}
