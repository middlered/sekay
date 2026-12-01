// Sekai.DialogUtility
namespace Sekai;

class DialogUtility
{
    public static UniTask CheckRankUp(int characterId, int beforeRank, int currentRank)
    {
        // Async MoveNext: 1056 bytes, 64 blocks, 27 conditional branches.
        // Async call: Sekai.CharacterRankUpSubWindowDialog.ShowRankUpDialog x1
        // Async call: Sekai.ScreenLayerInsertNoti.Execute x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Generated implementations: 2, 1068 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UserResource[] GetRewardResources(int[] rewardResourceBoxIds)
    {
        // Generated implementations: 4, 548 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        if (x20 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x20 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x20 != 0) goto B22;
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    public static Common1ButtonDialog ShowApiError1ButtonDialog(string messageBodyKey = "", string okButtonLabelKey = "WORD_RETRY", Action onClickOK, DialogSize dialogSize = (DialogSize)3)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        // cmp w19, #1
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return Result();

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

    public static Common2ButtonDialog ShowApiError2ButtonDialog(string messageBodyKey = "", string okButtonLabelKey = "WORD_RETRY", Action onClickOK, Action onClickCancel, DialogSize dialogSize = (DialogSize)3)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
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

    public static UniTask ShowChallengeLivePlayDayRewardDialogIfNeeded()
    {
        // Async MoveNext: 2044 bytes, 112 blocks, 42 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.DialogUtility.ShowRewardSelectDialog x1
        // Async call: Sekai.MasterDataManager.GetCurrentMasterChallengeLivePlayDayRewardPeriod x1
        // Async call: Sekai.Service.ChallengeLiveDataService..ctor x1
        // Async call: Sekai.Service.ChallengeLiveDataService.SelectReward x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: Sekai.UserDataManager.GetChallengeLivePlayDay x1
        // Async call: System.String.op_Inequality x1
        // Generated implementations: 2, 2056 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void ShowCommon1ButtonDialog(string messageBodyKey, string okButtonLabelKey = "WORD_OK", Action onClickOK, DialogSize dialogSize = (DialogSize)3)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B8:
        // cmp w22, #1
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;

    B6:
        UnresolvedCall();
    }

    public static void ShowCommon2ButtonDialog(string messageBodyKey, string okButtonLabelKey = "WORD_OK", string cancelButtonLabelKey = "WORD_CANCEL", Action onClickOk, Action onClickCancel, DialogSize dialogSize = (DialogSize)3)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B8:
        // cmp w24, #1
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;

    B6:
        UnresolvedCall();
    }

    public static void ShowCommonSubWindowDialog(string messageBody, Action onClose)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B4:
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

    public static UniTask ShowGetCostumeDialog(IEnumerable<IEnumerable<UserResource>> userResourcesList)
    {
        // Async MoveNext: 2524 bytes, 136 blocks, 56 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.CommonRewardSubWindowDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask ShowGetCostumeDialog(UserResource[] userResourcesList, CancellationToken ct)
    {
        // Async MoveNext: 1616 bytes, 81 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.CommonRewardSubWindowDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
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

    public static UniTask ShowGetResourceDialogAsync(UserResource[] userResourcesList, string mainText, DialogBase.OpenSE se = (DialogBase.OpenSE)0, CancellationToken ct)
    {
        // Async MoveNext: 1380 bytes, 71 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.CommonRewardSubWindowDialog.Setup x1
        // Async call: Sekai.CommonRewardSubWindowDialog.UpdateMessageText x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1412 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask ShowGetResourceScrollDialogAsync(UserResource[] userResources, string mainText, HashSet<int> cautionMusicVocalIds, string cautionText, CancellationToken ct)
    {
        // Async MoveNext: 1892 bytes, 104 blocks, 42 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Common1ButtonDialog.SetMessageBodyText x1
        // Async call: Sekai.PresentRewardDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1924 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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

    public static void ShowLiveResultEventMaintenanceDialog()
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

    public static void ShowMenu()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.MenuDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private static void ShowMissionRewardDialog(UserCharacterMissionV2Status[] missionV2Statuses, Action onComplete)
    {
        // Generated implementations: 4, 340 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x21 != 0) goto B9;
        goto B6;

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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        if (x21 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x21 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B19;
        if (x21 != 0) goto B23;
        goto B20;

    B19:
        UnresolvedCall();
        if (x21 != 0) goto B23;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x21 != 0) goto B29;
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B32;
        if (x19 == 0) goto B36;
        TailJumpIndirect(x2);

    B32:
        if (x20 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        TailCall(Sekai.UIUtility.ShowRewardDialog);

    B36:
        return;

    B37:
        UnresolvedCall();
    }

    public static UniTask ShowMysekaiMenu(Action onChangeSite)
    {
        // Async MoveNext: 2364 bytes, 157 blocks, 59 conditional branches.
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.MysekaiMenuDialog.Setup x2
        // Async call: Sekai.Mysekai.MysekaiMenuDialog.ViewData..ctor x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayController.IsVisiting x2
        // Async call: Sekai.ScreenLayerMysekaiMultiplayUI.CloseAllSelectorAndShowButtonList x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.InstantiateDialog<object> x1
        // Async call: Sekai.ScreenManager.TryGetActiveDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 2376 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void ShowReceivedMissionDialog(Action onFinish, UserCharacterMissionV2Status[] reportedMissions)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B5;
        if (x20 == 0) goto B10;
        TailJumpIndirect(x2);

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.CharacterMissionReceivedMissionDialog.Setup);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public static void ShowReturnToTitleDialogByDayChange()
    {
        // Generated implementations: 1, 88 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    private static void ShowRewardDialog(int characterId, int beforeRank, int currentRank, Action onFinish)
    {
        // Generated implementations: 3, 124 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterChallengeLiveSlotReleaseLevels(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        MasterDataManager.GetMasterCharacterRanks(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x1 != 0) goto B39;
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B34;
        // cmp w8, #1
        if (x21 == 0) goto B28;
        if (ArmCondition.LT) goto B29;
        goto B17;

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        // cmp w28, w8
        if (ArmCondition.GE) goto B29;

    B17:
        if (x24 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 == 0) goto B34;
        UnresolvedCall();
        DialogUtility.GetRewardResources(/* … */);
        goto B22;

    B21:
        DialogUtility.GetRewardResources(/* … */);
        if (x20 == 0) goto B34;

    B22:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (w8 == 0) goto B45;
        if (x1 != 0) goto B43;
        goto B26;

    B45:
        UnresolvedCall();
        if (x1 != 0) goto B43;

    B26:
        if (w9 != 0) goto B42;
        UnresolvedCall();
        goto B42;

    B28:
        if (ArmCondition.GE) goto B33;

    B29:
        if (x20 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UIUtility.ShowRewardDialog(/* … */);
        return;

    B33:

    B34:
        UnresolvedCall();
    }

    public static UniTask ShowRewardDialogs(int characterId, int beforeRank, int currentRank, UserCharacterMissionV2Status[] prevStatusMissions)
    {
        // Async MoveNext: 2880 bytes, 151 blocks, 58 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x3
        // Async call: Sekai.DialogUtility.ShowMissionRewardDialog x1
        // Async call: Sekai.DialogUtility.ShowReceivedMissionDialog x1
        // Async call: Sekai.DialogUtility.ShowRewardDialog x1
        // Async call: Sekai.UserDataManager.GetCharacterMissionStatusAllEnumerable x1
        // Async call: System.Action..ctor x3
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 10, 3292 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask<MasterChallengeLivePlayDayReward> ShowRewardSelectDialog(MasterChallengeLivePlayDayRewardPeriod currentChallengeLivePlayDayRewardPeriod)
    {
        // Async MoveNext: 2140 bytes, 107 blocks, 37 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ChallengeLivePlayDayRewardSelectDialog.Setup x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 7, 2372 bytes total.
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

    public static void ShowToTitleDialog()
    {
        // Generated implementations: 1, 88 bytes total.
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
        if (x22 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B8:
        UnresolvedCall();
        if (x22 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 10.
}
