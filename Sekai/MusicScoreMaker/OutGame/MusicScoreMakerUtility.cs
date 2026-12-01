// Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScoreMakerUtility
{
    public static UniTask<bool> ConfirmMusicScoreDeleteAsync(CancellationToken ct)
    {
        // Async MoveNext: 1632 bytes, 71 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 1756 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    public static UserCustomMusicScorePublishedResponse ConvertToUserCustomMusicScorePublishedResponse(MusicScoreData musicScoreData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<ApiData.UserCustomMusicScorePublishedResponse>(/* … */);
        if (x19 == 0) goto B17;
        if (x20 == 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B6;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B7;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B7:
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (x1 != 0) goto B22;

    B22:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ApiData.UserCustomMusicScoreInfo>(/* … */);
        if (x1 != 0) goto B11;

    B11:
        if (x21 == 0) goto B17;
        UnresolvedCall();
        if (x1 == 0) goto B15;
        UnresolvedCall();
        if (x1 == 0) goto B16;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B15:
        UnresolvedCall();
        if (x1 != 0) goto B14;

    B16:
        goto B14;

    B17:
        UnresolvedCall();
    }

    public static void CopyCustomMusicScoreIdToClipboard(string customMusicScoreId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B5:
        if (w8 == 0) goto B17;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B11:
        if (w8 == 0) goto B18;
        UnityEngine.GUIUtility.set_systemCopyBuffer(/* … */);
        if (w8 == 0) goto B19;

    B13:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B20;
        goto B22;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B17:
        UnresolvedCall();
        goto B6;

    B18:
        UnresolvedCall();
        UnityEngine.GUIUtility.set_systemCopyBuffer(/* … */);
        if (w8 != 0) goto B13;

    B19:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;

    B20:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B22;
        if (x0 == 0) goto B22;
        TailJumpIndirect(x3);

    B22:
        UnresolvedCall();
    }

    public static string CreateCompressedMusicScoreData(MusicScoreMakerData musicScoreMakerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        MusicScoreMaker.Ingame.Utilities.DeepCopyHelper.ToJsonString<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Sekai.MusicScoreMaker.Common.GZipJsonHelper.CompressJsonToString);
    }

    public static Dictionary<int, MusicSelectMusicCustomScoreData> CreateMusicCustomScoreDataDic()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B43;
        UserDataManager.GetUserCustomMusicScoreBookmarksAsPublished(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B43;
        if (x1 != 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B6:
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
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
        if (x20 == 0) goto B33;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x19 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        CallConstructor<MusicSelectMusicCustomScoreData>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B21:
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (x8 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B27:
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B37;
        UnresolvedCall();
        goto B8;

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B32:
        return Result();

    B33:
        UnresolvedCall();
        goto B42;

    B34:
        UnresolvedCall();
        goto B42;

    B35:
        UnresolvedCall();
        goto B42;

    B36:
        UnresolvedCall();
        goto B42;

    B37:
        UnresolvedCall();
        goto B42;

    B38:
        UnresolvedCall();
        goto B42;

    B39:
        UnresolvedCall();
        goto B42;

    B40:
        UnresolvedCall();
        goto B42;

    B41:
        UnresolvedCall();

    B42:

    B43:
        UnresolvedCall();
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B65;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ExecuteWithPublishLimitConfirmation(Action onConfirmed)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.IsPublishedMusicScoreCountLimitReached(/* … */);
        if (w0 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B7:
        if (x19 == 0) goto B9;
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public static bool IsBookmarkCountLimitReached()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        UserDataManager.GetAllCustomMusicScoreBookmarks(/* … */);
        if (x0 == 0) goto B13;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x9);
        if (w9 != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        // cmp w0, w8
        return Result();

    B11:
        CallIndirect(x9);
        if (w9 != 0) goto B10;
        goto B9;

    B13:
        UnresolvedCall();
    }

    public static bool IsMusicScoreInfoReturnScreen(Nullable<MenuScreenType> screenType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B8:
        return Result();

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #7
        return Result();
    }

    public static bool IsPublishedMusicScoreCountLimitReached()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;

    B6:
        if (x8 == 0) goto B8;
        // cmp w19, w8
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool IsValidMusicForCreate(MasterMusicAll target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (w8 == 0) goto B9;
        MusicUtility.HasSpecifiedMusic(/* … */);
        if (w0 == 0) goto B10;

    B5:
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B11;
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 == 0) goto B12;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        MusicUtility.HasSpecifiedMusic(/* … */);
        if (w0 != 0) goto B5;

    B10:
        return Result();

    B11:
        UnresolvedCall();
        TimeUtility.IsPassedCurrentTime(/* … */);
        if (w0 != 0) goto B8;

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public static bool IsValidMusicForCreate(MasterMusicAllModel target)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.IsValidMusicForCreate);

    B2:
        UnresolvedCall();
    }

    public static void RemoveDeletedMusicScoreFromLocalCache(string userCustomMusicScoreId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        UserDataManager.RemoveCustomMusicScorePublished(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UserDataManager.RemoveCustomMusicScoreBookmark);

    B5:
        UnresolvedCall();
    }

    private static LiveTransitioner RequestTransitionToInGame(int musicId, MusicDifficulty difficulty, MusicScoreMakerData musicScoreMakerData, MenuScreenType fromScreenType)
    {
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.RequestTransitionToInGame(/* … */);
        return Result();
    }

    private static LiveTransitioner RequestTransitionToInGame(int musicId, MusicDifficulty difficulty, string baseMusicScoreId, int baseMusicDifficultyId, MusicScoreMakerData musicScoreMakerData, MenuScreenType fromScreenType, int lastSavedDraftSlotNo = -1, UserCustomMusicScoreDraft lastSavedDraft)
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
        if (x27 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.UIUtility.PlayLiveTransition);

    B6:
        UnresolvedCall();
    }

    public static LiveTransitioner RequestTransitionToInGame(int musicId, MenuScreenType fromScreenType)
    {
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.RequestTransitionToInGame(/* … */);
        return Result();
    }

    public static LiveTransitioner RequestTransitionToInGame(int musicId, MusicDifficulty difficulty, MenuScreenType fromScreenType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x23 == 0) goto B10;
        MasterMusicAllModel.GetMasterMusicDifficulty(/* … */);
        if (x0 == 0) goto B8;
        _ = MasterMusicDifficultyModel.Id;
        goto B9;

    B8:

    B9:
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.RequestTransitionToInGame(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public static LiveTransitioner RequestTransitionToInGame(string baseMusicScoreId, MusicScoreMakerData musicScoreMakerData, MenuScreenType fromScreenType, int baseMusicDifficultyId = -1, int lastSavedDraftSlotNo = -1, UserCustomMusicScoreDraft lastSavedDraft)
    {
        if (x1 == 0) goto B2;
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.RequestTransitionToInGame(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    private static void SetupBootDataAndRequestScene(int musicId, MusicDifficulty difficulty, string baseMusicScoreId, int baseMusicDifficultyId, MusicScoreMakerData musicScoreMakerData, MenuScreenType fromScreenType, int lastSavedDraftSlotNo, UserCustomMusicScoreDraft lastSavedDraft)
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

    B2:
        if (x22 == 0) goto B7;
        // cmp w20, #0
        if (ArmCondition.GT) goto B7;
        // cmp w21, #0xbc5
        if (ArmCondition.EQ) goto B6;
        // cmp w21, #0xbbb
        if (ArmCondition.NE) goto B7;

    B6:
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.ScreenLayerMusicScoreMaker.BootArg>(/* … */);
        if (x27 == 0) goto B16;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        MusicUtility.GetCurrentVocalId(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Presenters.MusicScoreMakerEntryPoint.MusicScoreMakerBootData>(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        SceneManager.RequestScene(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public static void ShowMusicScoreDeleteCompleted()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
    }

    public static void ShowMusicScoreDeletedError(string wordingKey = "MSG_MUSIC_SCORE_DELETED")
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B7;

    B3:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B8;

    B4:
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x20 != 0) goto B4;

    B8:
        UnresolvedCall();
    }

    public static void ShowMusicScoreDeletedError(string wordingKey, Action onClickOK)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static UniTask ShowSaveDraftCompletedAsync(UserCustomMusicScoreDraft userDraftData, CancellationToken ct)
    {
        // Async MoveNext: 1652 bytes, 111 blocks, 41 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x2
        // Async call: Sekai.Extensions.DateTimeExtenstions.ToDisplayString x1
        // Async call: Sekai.MasterDataManager.GetMasterMusicAll x1
        // Async call: Sekai.MasterMusicAllModel..ctor x1
        // Async call: Sekai.MusicScoreMaker.OutGame.SaveDraft.MusicScoreSaveDraftCompletedDialog.ShowAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.SaveDraft.SaveDraftCompletedViewData..ctor x1
        // Async call: Sekai.MusicUtility.GetJacketResourceInfo x1
        // Async call: Sekai.TimeUtility.TimestampToDateTime x1
        // Async call: Sekai.WordingManager.Get x2
        // Generated implementations: 2, 1664 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static MusicScoreData[] SyncBookmarkStatus(MusicScoreData[] dataArray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateBookmarkedIdSet(/* … */);
        if (x19 == 0) goto B12;
        // cmp w8, #1
        if (x0 == 0) goto B9;
        if (ArmCondition.LT) goto B10;

    B14:
        if (x21 == 0) goto B12;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        MusicScoreMaker.OutGame.MusicScoreData.SetIsBookmarked(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B14;
        goto B10;

    B9:
        if (ArmCondition.GE) goto B11;

    B10:
        return Result();

    B11:

    B12:
        UnresolvedCall();
    }

    public static void TransitionForPlay(MusicScoreData musicScoreData, Nullable<MenuScreenType> fromScreenType)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B41;
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (x21 == 0) goto B10;
        if (x8 == 0) goto B10;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B41;
        _ = ApplicationLocalSettings.DefaultMusicType;
        UnresolvedCall();
        CallConstructor<MusicViewDataBase>(/* … */);
        if (x22 == 0) goto B41;
        if (x0 == 0) goto B22;
        _ = MasterMusicVocalModel.Id;
        goto B23;

    B10:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B12:
        if (w8 == 0) goto B21;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B21:
        UnresolvedCall();
        goto B13;

    B22:

    B23:
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.ConvertToUserCustomMusicScorePublishedResponse(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B41;
        UnresolvedCall();
        if (x22 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ScreenLayerFreeLiveFinalConfirmation.BootData>(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B30;
        ScreenManager.PushUIScreen(/* … */);
        goto B18;

    B30:
        UnresolvedCall();
        goto B43;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B41;
        ScreenManager.ForceBackUIScreen(/* … */);
        return;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool TryNavigateToMusicScoreInfo(Nullable<MenuScreenType> returnScreenType, string customMusicScoreId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        MusicScoreMaker.OutGame.MusicScoreMakerUtility.IsMusicScoreInfoReturnScreen(/* … */);
        if (w0 == 0) goto B29;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;
        ScreenManager.ClearScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;
        ScreenManager.PushScreenStack(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;
        ScreenManager.PushScreenStack(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp w8, #0xbc1
        if (ArmCondition.EQ) goto B22;
        // cmp w8, #0xbbc
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #0xbba
        if (ArmCondition.NE) goto B28;
        if ((w20 & (1UL << 0)) == 0) goto B44;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;
        goto B27;

    B17:
        if ((w20 & (1UL << 0)) == 0) goto B30;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;
        goto B27;

    B22:
        if ((w20 & (1UL << 0)) == 0) goto B34;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;

    B27:
        ScreenManager.ChangeUIScreen(/* … */);
        return Result();

    B28:

    B29:
        return Result();

    B30:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Created.ScreenLayerMusicScoreMakerCreatedBootArg>(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;
        goto B42;

    B34:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkBootArg>(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;
        goto B42;

    B44:
        UnresolvedCall();
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;

    B42:
        ScreenManager.ChangeUIScreen(/* … */);
        return Result();

    B43:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 1.
}
