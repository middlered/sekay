// Sekai.ScenarioUtility
namespace Sekai;

class ScenarioUtility
{
    public static bool CanPlayNextStory(ScenarioUtility.EpisodeInfo info, StoryType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B31;
        if (w20 == 0) goto B7;

    B30:

    B5:
        // cmp w21, #0
        return Result();

    B31:
        return Result();

    B7:
        if (x0 == 0) goto B42;
        // cmp w11, w10
        if (ArmCondition.HS) goto B43;

    B42:
        StoryUtility.IsLimitedTimeReleaseEpisode(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        goto B12;

    B43:
        // cmp x9, x8
        StoryUtility.IsLimitedTimeReleaseEpisode(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;

    B12:
        if (x20 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        UserDataManager.GetReleaseCondition(/* … */);
        // cmp x0, #0
        if (w20 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        UserDataManager.GetReleaseCondition(/* … */);
        // cmp x0, #0
        // ccmp x19, #0, #4, ne
        goto B5;

    B21:
        UnresolvedCall();
    }

    public static bool CheckSameCategory(ScenarioUtility.EpisodeInfo episodeInfo, UnitEpisodeCategoryType categoryType = (UnitEpisodeCategoryType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        if (w19 == 0) goto B9;
        if (w8 != 0) goto B9;
        if (x8 == 0) goto B11;
        // cmp w12, w11
        if (ArmCondition.LO) goto B11;
        // cmp x10, x9
        if (ArmCondition.NE) goto B11;
        // cmp w8, w19

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public static List<string> CreateEpisodeMusicVideoPreDownloadAssetBundleNameList(ScenarioSceneData scenarioData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterEpisodeMusicVideoCostume(/* … */);
        if (x0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        if (x0 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<MusicVideoLiveBootData>(/* … */);
        TailCall(Sekai.BootAssetUtility.GetPreDownloadAssetBundleNameList);

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static UniTask<ScenarioMVAnotherCutAssetBundleNamesCreationResult> CreateScenarioAnotherCutAssetBundleNames(ScenarioSceneData scenarioData)
    {
        // Async MoveNext: 2972 bytes, 168 blocks, 59 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.LogUtility.WriteLog x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleManager.InitBundleListDownloadInfo x1
        // Async call: Sekai.AssetBundleManager.StartBundleListDownload x1
        // Async call: Sekai.AssetBundleManager.DownloadEventHandler..ctor x2
        // Async call: Sekai.AssetBundleNames.GetMusicVideoDataBundleName x1
        // Async call: Sekai.BootAssetUtility.GetPreDownloadAssetBundleNameList x1
        // Async call: Sekai.MasterDataManager.GetMasterEpisodeMusicVideoCostume x1
        // Async call: Sekai.MasterDataManager.GetMasterMusicVocal x1
        // Async call: Sekai.MusicVideoLiveBootData..ctor x1
        // Async call: Sekai.ScenarioMVAnotherCutAssetBundleNamesCreationResult..ctor x3
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Int32.ToString x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x3
        // Async call: System.String.Format x1
        // Generated implementations: 5, 3096 bytes total.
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

    private static bool ExistsTalk(MasterCharacter2D chara, ScenarioSceneData scenarioData)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();
        if (x20 == 0) goto B15;
        if (x22 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B7:
        if (x8 == 0) goto B15;
        if (x21 != 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        // cmp w23, w8
        if (ArmCondition.LT) goto B7;
        goto B14;

    B13:

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public static ScenarioUtility.EpisodeInfo GetBookMarkEpisodeInfo(StoryType storyType, UserStoryEpisodeBookmark userStoryEpisodeBookmark)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B39;
        // cmp w21, #6
        if (ArmCondition.EQ) goto B56;
        // cmp w21, #5
        if (ArmCondition.EQ) goto B21;
        if (w21 != 0) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B39;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterUnitStoryEpisode(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B39;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B39;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterUnitStory(/* … */);
        if (x0 == 0) goto B39;
        if (x8 == 0) goto B39;
        if (w9 == 0) goto B40;
        if (x8 == 0) goto B39;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x0 == 0) goto B37;
        _ = UserEpisodeStatus.Status;
        if (w8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        AssetBundleNames.GetUnitStoryScenarioBundleName(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetUnitStoryVoiceBundleName(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B33;

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B39;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterEventStoryEpisode(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B39;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B39;
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        AssetBundleNames.GetEventStoryScenarioName(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        UserDataManager.GetArchiveEventEpisodeStatusByEpisodeId(/* … */);
        if (x0 == 0) goto B64;
        _ = UserArchiveEventEpisodeStatus.Status;
        if (w8 != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        AssetBundleNames.GetEventStoryVoiceBundleName(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B33;

    B56:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B39;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterPairStoryEpisode(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B39;
        if (x0 == 0) goto B39;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B39;
        if (w9 != 0) goto B43;
        UnresolvedCall();

    B43:
        AssetBundleNames.GetEventStoryScenarioName(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        UserDataManager.GetUserPairEpisodeStatus(/* … */);
        if (x0 == 0) goto B63;
        _ = UserPairEpisodeStatus.Status;

    B63:
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        AssetBundleNames.GetEventStoryVoiceBundleName(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();

    B34:
        return Result();

    B64:
        if (w8 != 0) goto B55;
        goto B54;

    B37:
        if (w8 != 0) goto B20;
        goto B19;

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
    }

    public static UniTask<bool> GetDownloadInfo(string scenarioId, string scenarioBundleName, string voiceBundleName, bool existsVoice, Action<long> onFinishedDownloadInfo)
    {
        // Async MoveNext: 3508 bytes, 198 blocks, 67 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x7
        // Async call: CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType> x2
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleManager.InitBundleListDownloadInfo x3
        // Async call: Sekai.AssetBundleManager.StartBundleListDownload x1
        // Async call: Sekai.AssetBundleManager.get_TotalDownloadFileSize x1
        // Async call: Sekai.AssetBundleManager.DownloadEventHandler..ctor x2
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.ScenarioAssetInfo..ctor x1
        // Async call: Sekai.ScenarioAssetInfo.AddVoicePackData x1
        // Async call: Sekai.ScenarioAssetInfo.CreateData x1
        // Async call: Sekai.ScenarioAssetInfo.FinalizeData x1
        // Async call: Sekai.ScenarioUtility.CreateScenarioAnotherCutAssetBundleNames x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x2
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: UnityEngine.WaitUntil..ctor x1
        // Generated implementations: 9, 4404 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static ScenarioUtility.EpisodeInfo GetEpisodeInfo(StoryType storyType, IMasterStoryEpisode episode, int offSetEpisodeNo = 0)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B62;
        // cmp w22, #4
        if (ArmCondition.GT) goto B80;
        if (w22 == 0) goto B87;
        // cmp w22, #4
        if (ArmCondition.NE) goto B59;
        if (x20 == 0) goto B64;
        // cmp w10, w9
        if (ArmCondition.LO) goto B63;
        // cmp x8, x1
        if (ArmCondition.NE) goto B63;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B62;
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        AssetBundleNames.GetEventStoryScenarioName(/* … */);
        UnresolvedCall();
        MasterEventStory.GetEpisodeFromEpisodeNo(/* … */);
        if (x0 == 0) goto B58;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        UserDataManager.GetUserEventEpisodeStatus(/* … */);
        if (x0 == 0) goto B92;
        _ = UserEventEpisodeStatus.Status;
        if (w8 != 0) goto B47;
        goto B46;

    B80:
        // cmp w22, #5
        if (ArmCondition.EQ) goto B88;
        // cmp w22, #6
        if (ArmCondition.NE) goto B59;
        if (w21 != 0) goto B58;
        if (x20 == 0) goto B98;
        // cmp w11, w10
        if (ArmCondition.LO) goto B86;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B106;

    B86:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B99;

    B87:
        if (x20 == 0) goto B64;
        // cmp w10, w9
        if (ArmCondition.LO) goto B63;
        // cmp x8, x1
        if (ArmCondition.NE) goto B63;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        MasterDataManager.GetMasterUnitStoryEpisodeGroup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B62;
        if (x0 == 0) goto B62;
        MasterDataManager.GetMasterUnitStory(/* … */);
        if (x0 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (w9 == 0) goto B65;
        if (x8 == 0) goto B62;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B49;

    B88:
        if (x20 == 0) goto B64;
        // cmp w10, w9
        if (ArmCondition.LO) goto B63;
        // cmp x8, x1
        if (ArmCondition.NE) goto B63;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B62;
        if (w9 != 0) goto B91;
        UnresolvedCall();

    B91:
        AssetBundleNames.GetEventStoryScenarioName(/* … */);
        UnresolvedCall();
        MasterEventStory.GetEpisodeFromEpisodeNo(/* … */);
        if (x0 == 0) goto B58;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        UserDataManager.GetArchiveEventEpisodeStatusByEpisodeId(/* … */);
        if (x0 == 0) goto B94;
        _ = UserArchiveEventEpisodeStatus.Status;
        if (w8 != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        AssetBundleNames.GetEventStoryVoiceBundleName(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B57;

    B48:

    B49:
        CallIndirect(x8);
        _ = MasterUnitStoryEpisodeGroup.UnitType;
        _ = MasterUnitStoryEpisodeGroup.UnitEpisodeCategoryType;
        if (x24 == 0) goto B62;
        MasterDataManager.GetMasterUnitStoryEpisode(/* … */);
        if (x0 == 0) goto B58;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        if (x0 == 0) goto B62;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (x0 == 0) goto B96;
        _ = UserEpisodeStatus.Status;
        if (w8 != 0) goto B56;

    B55:
        UnresolvedCall();

    B56:
        AssetBundleNames.GetUnitStoryScenarioBundleName(/* … */);
        UnresolvedCall();
        AssetBundleNames.GetUnitStoryVoiceBundleName(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B57:
        UnresolvedCall();
        goto B59;

    B92:
        if (w8 != 0) goto B47;
        goto B46;

    B94:
        if (w8 != 0) goto B47;
        goto B46;

    B96:
        if (w8 != 0) goto B56;
        goto B55;

    B98:
        UnresolvedCall();

    B99:
        UnresolvedCall();
        if (x19 == 0) goto B62;
        if (x0 == 0) goto B102;
        UnresolvedCall();
        if (x0 == 0) goto B116;

    B102:
        if (w8 == 0) goto B65;
        UnresolvedCall();
        if (w8 != 0) goto B105;
        UnresolvedCall();

    B105:
        CP.LogUtility.LogError(/* … */);
        goto B59;

    B106:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        MasterDataManager.GetMasterEventStory(/* … */);
        if (x0 == 0) goto B58;
        if (w8 != 0) goto B110;
        UnresolvedCall();

    B110:
        AssetBundleNames.GetEventStoryScenarioName(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        UserDataManager.GetUserPairEpisodeStatus(/* … */);
        if (x0 == 0) goto B113;
        _ = UserPairEpisodeStatus.Status;

    B113:
        if (w8 != 0) goto B115;
        UnresolvedCall();

    B115:
        AssetBundleNames.GetEventStoryVoiceBundleName(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B57;

    B58:

    B59:
        return Result();

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();

    B64:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();

    B65:
        UnresolvedCall();

    B116:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<MasterCharacter2D> GetScenarioCharacters(ScenarioSceneData scenarioData, IEnumerable<MasterCharacter2D> allCharacter2Ds)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B28;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;

    B6:
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        if (x21 == 0) goto B33;
        if (w8 == 0) goto B29;
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B29;
        UnresolvedCall();
        if (x22 == 0) goto B33;
        if (x26 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B14;

    B31:
        UnresolvedCall();

    B13:
        // cmp x27, x8
        if (ArmCondition.GE) goto B28;

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x27, x8
        if (ArmCondition.HS) goto B29;
        if (x23 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        // cmp w9, #1
        if (ArmCondition.GT) goto B13;
        if (w9 == 0) goto B29;
        if (x22 == 0) goto B33;
        UnresolvedCall();
        if (x8 == 0) goto B33;
        if (w8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B13;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;
        if (x20 != 0) goto B31;

    B33:
        UnresolvedCall();

    B28:
        return Result();

    B29:
        UnresolvedCall();
    }

    public static UniTask<List<EpisodeCharacterCell.ViewData>> GetScenarioCharacters(StoryType storyType, IMasterStoryEpisode[] masterStoryEpisodes, string scenarioBundleName)
    {
        // Async MoveNext: 2340 bytes, 109 blocks, 36 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterGameCharacter x1
        // Async call: Sekai.ScenarioUtility.GetScenarioCharacters x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x2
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
        UnresolvedCall();
        return Result();
    }

    public static UniTask<List<MasterCharacter2D>> GetScenarioCharacters(StoryType storyType, List<ScenarioUtility.ScenarioEpisodeSet> scenarioSets, string scenarioBundleName)
    {
        // Async MoveNext: 4536 bytes, 257 blocks, 98 conditional branches.
        // Async call: CP.IEnumerableExtensions.Distinct<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.AssetManager.DisposeImmediate x1
        // Async call: Sekai.MasterDataManager.GetMasterCharacter2D x2
        // Async call: Sekai.MasterDataManager.GetMasterEpisodeCharacters x1
        // Async call: Sekai.ScenarioUtility.ExistsTalk x1
        // Async call: Sekai.ScenarioUtility.GetScenarioData x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x3
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x3
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x3
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x4
        // Async call: System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.op_Inequality x1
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
        UnresolvedCall();
        return Result();
    }

    public static UniTask<List<MasterCharacter2D>> GetScenarioCharacters(StoryType storyType, int episodeId, string scenarioId, string scenarioBundleName)
    {
        // Async MoveNext: 3776 bytes, 190 blocks, 67 conditional branches.
        // Async call: CP.IEnumerableExtensions.Distinct<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.AssetManager.DisposeImmediate x1
        // Async call: Sekai.MasterDataManager.GetAllMasterCharacter2D x1
        // Async call: Sekai.MasterDataManager.GetMasterCharacter2D x1
        // Async call: Sekai.MasterDataManager.GetMasterEpisodeCharacters x1
        // Async call: Sekai.ScenarioUtility.GetScenarioCharacters x1
        // Async call: Sekai.ScenarioUtility.GetScenarioData x1
        // Async call: Sekai.ScenarioUtility.<>c__DisplayClass7_0..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange x1
        // Async call: System.Enum.ToString x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x8
        // Async call: System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x3
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x2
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
        UnresolvedCall();
        return Result();
    }

    public static UniTask<List<ScenarioSceneData>> GetScenarioData(List<ScenarioUtility.ScenarioEpisodeSet> scenarioSets, string scenarioBundleName)
    {
        // Async MoveNext: 2432 bytes, 125 blocks, 47 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.AssetBundleManager.InitBundleListDownloadInfo x1
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.ScenarioUtility.<>c__DisplayClass6_0..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.WaitUntil..ctor x1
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
        UnresolvedCall();
        return Result();
    }

    public static UniTask<ScenarioSceneData> GetScenarioData(string scenarioId, string scenarioBundleName)
    {
        // Async MoveNext: 1708 bytes, 83 blocks, 30 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.AssetBundleManager.InitBundleListDownloadInfo x1
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.ScenarioUtility.<>c__DisplayClass5_0..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.WaitUntil..ctor x1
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
        UnresolvedCall();
        return Result();
    }

    public static bool IsStillBg(string fileName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        System.Text.RegularExpressions.Regex.IsMatch(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        System.Text.RegularExpressions.Regex.IsMatch(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(System.Text.RegularExpressions.Regex.IsMatch);
    }

    public static bool NeedsDownloadMusicVideo(string scenarioId, string scenarioBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (w0 == 0) goto B7;
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B8;
        System.String.IsNullOrEmpty(/* … */);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private static void OnExitStartScenario(Action onFinished)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B8:
        if (w8 == 0) goto B14;

    B9:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B15;
        goto B20;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B12:
        if (x20 == 0) goto B20;
        ScreenLayerHeader.ShowScreen(/* … */);
        if (w8 != 0) goto B9;

    B14:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;

    B15:
        ScreenManager.PlayArea(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.FadeInLayer(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.FadeInLayer(/* … */);
        if (x19 == 0) goto B19;
        TailJumpIndirect(x2);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public static ScreenLayerScenario PlayScenario(string scenarioAssetBundleName, string voiceAssetBundleName, string scenarioId, Action onFinished, Action<UserStoryLogSetting> onStoryEndLog, BookMarkService bookMarkService, int episodeId = 0, int bookmarkSeaquenceId = 0, Action onDownloadErrorEvent)
    {
        // Generated implementations: 1, 8 bytes total.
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
        if (x26 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B39;
        if (w8 == 0) goto B40;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B40;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B40;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B40;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B40;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B40;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B41:
        if (w8 == 0) goto B27;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        CP.LogUtility.WriteLog(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;

    B22:
        if (w8 == 0) goto B31;

    B23:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B32;
        goto B39;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B44:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B27:
        UnresolvedCall();
        goto B13;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B29:
        if (x27 == 0) goto B39;
        ScreenLayerHeader.HideScreen(/* … */);
        if (w8 != 0) goto B23;

    B31:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;

    B32:
        ScreenManager.HideBackground(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        ScreenManager.ActiveArea(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        ScreenManager.FadeOutLayer(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        ScreenManager.FadeOutLayer(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        ScreenManager.AddScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B39;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerScenario.SetupScenario(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        return Result();

    B39:
        UnresolvedCall();

    B40:
        UnresolvedCall();
    }

    public static void PlaySpecialStoryEpisode(MasterSpecialStoryEpisode masterSpecialStoryEpisode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<HomeBootData>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.GetCurrentUIScreenType(/* … */);
        // cmp w8, #2
        if (ArmCondition.NE) goto B11;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        TailCall(Sekai.ScreenManager.RebuildScreen);

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        TailCall(Sekai.ScreenManager.ChangeUIScreen);

    B15:
        UnresolvedCall();
    }

    public static bool get_IsMemoryLeakFixEnabled()
    {
        TailCall(Sekai.ClientConfig.Scenario.get_IsMemoryLeakFixEnabled);
    }

    // Generated implementations without a unique parent method: 33.
}
