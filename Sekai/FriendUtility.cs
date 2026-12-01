// Sekai.FriendUtility
namespace Sekai;

class FriendUtility
{
    public static UniTask<ValueTuple<APICore<EmptyRequest, SuiteUserCommonResponse>, bool>> ApprovalRequestAsync(long id)
    {
        // Async MoveNext: 2040 bytes, 101 blocks, 35 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.FriendUtility.ExecuteAchivedMissionNotice x1
        // Async call: Sekai.PutUserFriendApprovalAPI..ctor x1
        // Async call: Sekai.UserFriendAPI.GetErrorFrom<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: UnityEngine.Application.get_internetReachability x1
        // Generated implementations: 6, 2196 bytes total.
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
        return Result();
    }

    public static bool CheckExistUpdateFriendRequestList()
    {
        // Generated implementations: 2, 260 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<FriendUtility.<>c__DisplayClass9_0>(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (w8 == 0) goto B7;
        if (x22 == 0) goto B8;

    B5:
        if (x21 != 0) goto B11;
        goto B27;

    B7:
        UnresolvedCall();
        if (x22 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B27;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();
        if (x20 == 0) goto B27;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B27;

    B31:
        // cmp w9, w8
        if (ArmCondition.GE) goto B26;
        if (x22 != 0) goto B33;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B33:
        if (x21 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x8 == 0) goto B25;
        if (x8 != 0) goto B31;

    B27:
        UnresolvedCall();

    B23:
        if (x8 == 0) goto B27;
        // cmp w8, #0
        goto B26;

    B25:

    B26:
        return Result();
    }

    public static void DateSort(ref List<FriendViewData> target, SortOrderBy type)
    {
        // Generated implementations: 2, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B7;
        if (w8 == 0) goto B11;
        if (x20 == 0) goto B12;

    B5:
        if (x19 == 0) goto B10;

    B6:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort);

    B7:
        if (w8 == 0) goto B16;
        if (x20 == 0) goto B17;

    B9:
        if (x19 != 0) goto B6;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B5;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B6;
        goto B10;

    B16:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B6;
        goto B10;
    }

    private static void ExecuteAchivedMissionNotice()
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
        ScreenManager.GetCurrentUIScreenType(/* … */);
        // cmp w0, #0x34
        if (ArmCondition.EQ) goto B19;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.GetCurrentUIScreenType(/* … */);
        // cmp w0, #0x7a
        if (ArmCondition.EQ) goto B19;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B16:
        if (x19 == 0) goto B20;
        TailCall(Sekai.ScreenLayerInsertNoti.ExecuteArchivedMissionNotice);

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public static UniTask ExecuteForApprovalStatus(long targetUserId, FriendUtility.ApprovalStatusType status, string location)
    {
        // Async MoveNext: 4596 bytes, 257 blocks, 101 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x3
        // Async call: Sekai.FriendUtility.OnCancelFriendRequestAsync x1
        // Async call: Sekai.FriendUtility.OnReleaseFriendAsync x1
        // Async call: Sekai.FriendUtility.RequestAsync x1
        // Async call: Sekai.FriendUtility.ShowBlockUserDialog x1
        // Async call: Sekai.FriendUtility.ShowRequestFriendDialog x1
        // Async call: Sekai.FriendUtility.ShowSelectableDialog x1
        // Async call: Sekai.FriendUtility.ShowSimpleDialog x1
        // Async call: Sekai.FriendUtility.TryFriendAPIErrorProcessAsync<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.RequestFriendDialog.Setup x1
        // Async call: Sekai.Utility.UserDataUtility.IsOwnBlockedUser x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Object..ctor x3
        // Generated implementations: 8, 4760 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<ValueTuple<APICore<PutUserFriendFavoriteRequest, SuiteUserCommonResponse>, bool>> FavoriteAsync(List<long> ids)
    {
        // Async MoveNext: 1752 bytes, 82 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.FriendUtility.ExecuteAchivedMissionNotice x1
        // Async call: Sekai.PutUserFriendFavoriteAPI..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: UnityEngine.Application.get_internetReachability x1
        // Generated implementations: 5, 1872 bytes total.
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

    public static UniTask<ValueTuple<APICore<EmptyRequest, GetAnotherProfileResponse>, bool>> FindIdAsync(long id)
    {
        // Async MoveNext: 1744 bytes, 82 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.GetUserProfileAPI..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: UnityEngine.Application.get_internetReachability x1
        // Generated implementations: 5, 1864 bytes total.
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
        return Result();
    }

    public static FriendUtility.ApprovalStatusType GetApprovalStatusTypeOf(long targetUserId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return Result();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x20 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B9:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B17;
        // cmp x8, x19
        if (ArmCondition.EQ) goto B13;
        // cmp w21, w8
        if (ArmCondition.LT) goto B9;

    B12:
        return Result();

    B13:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B17;
        _ = UserFriend.FriendStatus;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B17;
        _ = UserFriend.FriendStatus;
        // cmp w0, #0
        return Result();

    B17:
        UnresolvedCall();
    }

    public static int GetValidateFriendCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        FriendUtility.GetValidateFriends(/* … */);
        if (x0 == 0) goto B4;

    B4:
        return Result();
    }

    public static List<UserFriend> GetValidateFriendRequests()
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
        if (x19 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B7;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B17;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B18;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = System.DateTime.Ticks;
        TimeUtility.GetCurrentTime(/* … */);
        _ = System.DateTime.Ticks;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B18;
        _ = UserFriend.FriendStatus;
        // cmp x22, #1
        if (ArmCondition.LT) goto B6;
        // cmp w0, #1
        if (ArmCondition.NE) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B18;
        UnresolvedCall();
        goto B6;

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    public static List<UserFriend> GetValidateFriends()
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (w8 == 0) goto B7;
        if (x20 == 0) goto B8;

    B5:
        if (x19 == 0) goto B11;

    B6:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll);

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B6;

    B11:
        UnresolvedCall();
    }

    public static bool IsFriend(long targetUserId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        FriendUtility.GetValidateFriends(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B22:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;
        // cmp x8, x19
        if (ArmCondition.NE) goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B20;
        goto B13;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void MathFriendRequestListLocalAndServer()
    {
        // Generated implementations: 1, 44 bytes total.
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
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (w8 == 0) goto B7;
        if (x21 == 0) goto B8;

    B5:
        if (x20 != 0) goto B11;
        goto B21;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B21;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x0 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;

    B15:
        UnresolvedCall();
        CallConstructor<UserFriendRequestCacheData>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B21;
        if (x23 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B21;
        if (x22 == 0) goto B21;
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B15;

    B27:
        ApplicationLocalSettings.SaveToStorage(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    public static void NameSort(ref List<FriendViewData> target, SortOrderBy type)
    {
        // Generated implementations: 2, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B7;
        if (w8 == 0) goto B11;
        if (x20 == 0) goto B12;

    B5:
        if (x19 == 0) goto B10;

    B6:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort);

    B7:
        if (w8 == 0) goto B16;
        if (x20 == 0) goto B17;

    B9:
        if (x19 != 0) goto B6;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B5;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B6;
        goto B10;

    B16:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B6;
        goto B10;
    }

    private static UniTask OnCancelFriendRequestAsync(long targetUserId)
    {
        // Async MoveNext: 1092 bytes, 45 blocks, 16 conditional branches.
        // Async call: Sekai.FriendUtility.RejectRequestAsync x1
        // Async call: Sekai.FriendUtility.TryFriendAPIErrorProcessAsync<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 1104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask OnReleaseFriendAsync(long targetUserId)
    {
        // Async MoveNext: 1092 bytes, 45 blocks, 16 conditional branches.
        // Async call: Sekai.FriendUtility.RejectRequestAsync x1
        // Async call: Sekai.FriendUtility.TryFriendAPIErrorProcessAsync<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 1104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void RefreshFriend(APICoreParam.AfterErrorDetectionType detectionType, APICore<A, B>.OnAPIEventHandler onFinish, Action onInterruption)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<GetUserFriendAPI>(/* … */);
        _ = APIExecutor.Instance;
        if (x0 == 0) goto B4;
        // cmp w20, #2
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public static UniTask<ValueTuple<APICore<EmptyRequest, SuiteUserCommonResponse>, bool>> RejectRequestAsync(long id, DeleteFriendRejectAPI.UseCase useCase)
    {
        // Async MoveNext: 2048 bytes, 101 blocks, 35 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.DeleteFriendRejectAPI..ctor x1
        // Async call: Sekai.FriendUtility.ExecuteAchivedMissionNotice x1
        // Async call: Sekai.UserFriendAPI.GetErrorFrom<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Predicate<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: UnityEngine.Application.get_internetReachability x1
        // Generated implementations: 6, 2204 bytes total.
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
        return Result();
    }

    public static UniTask<ValueTuple<APICore<PostUserFriendRequest, SuiteUserCommonResponse>, bool>> RequestAsync(long id, string message, string location)
    {
        // Async MoveNext: 1764 bytes, 82 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.FriendUtility.ExecuteAchivedMissionNotice x1
        // Async call: Sekai.PostUserFriendRequestAPI..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: UnityEngine.Application.get_internetReachability x1
        // Generated implementations: 5, 1884 bytes total.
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

    private static void ShowBlockUserDialog()
    {
        // Generated implementations: 1, 4 bytes total.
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

    public static FindPlayerIdDialog ShowFindPlayerIdDialog(Action<GetAnotherProfileResponse> onFoundPlayerId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<FriendUtility.<>c__DisplayClass7_0>(/* … */);
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    public static RequestFriendDialog ShowRequestFriendDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.Show2ButtonDialog<object>);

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

    public static Common2ButtonDialog ShowSelectableDialog(FriendUtility.SelectableDialogype type, Action onClickDecide, Action onClickCancel)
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

    B2:
        if (w21 == 0) goto B5;
        // cmp w21, #1
        if (ArmCondition.NE) goto B10;
        goto B6;

    B5:

    B6:
        if (w8 != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return Result();

    B10:
        if (w8 != 0) goto B8;
        goto B7;

    B12:
        UnresolvedCall();
    }

    public static SubWindowDialog ShowSimpleDialog(FriendUtility.SimpleDialogType type)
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

    B2:
        // cmp w19, #7
        if (ArmCondition.HI) goto B5;
        if (w8 != 0) goto B7;
        goto B6;

    B5:
        if (w8 != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B11:
        UnresolvedCall();
    }

    public static UniTask<bool> TryFriendAPIErrorProcessAsync<T1, T2>(ValueTuple<APICore<T1, T2>, bool> friendAPIResult)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    // Generated implementations without a unique parent method: 3.
}
