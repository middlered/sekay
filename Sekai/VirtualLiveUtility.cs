// Sekai.VirtualLiveUtility
namespace Sekai;

class VirtualLiveUtility
{
    static VirtualLiveUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public static UniTask CheckFinishedPaidVirtualLiveReward()
    {
        // Async MoveNext: 2520 bytes, 137 blocks, 50 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterPaidVirtualLive x1
        // Async call: Sekai.PaidVirtualLiveUtility.GetPaidVirtualLiveChapterId x1
        // Async call: Sekai.Service.PaidVirtualLiveFinishAPIService..ctor x1
        // Async call: Sekai.Service.PaidVirtualLiveFinishAPIService.ExecuteFinishAPI x1
        // Async call: Sekai.VirtualLiveRewardData..ctor x1
        // Async call: Sekai.VirtualLiveUtility.GetNotFinishedPaidLives x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 2532 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask CheckFinishedStreamingLiveReward(List<UserVirtualLiveScheduleStatus> finishedSchedules)
    {
        // Async MoveNext: 3348 bytes, 183 blocks, 72 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterVirtualLive x1
        // Async call: Sekai.MasterDataManager.GetMasterVirtualLiveSchedule x1
        // Async call: Sekai.Service.VirtualLiveFinishAPIService..ctor x1
        // Async call: Sekai.Service.VirtualLiveFinishAPIService.ExecuteFinishAPI x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.String.Format x3
        // Generated implementations: 2, 3360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask CheckFinishedVirtualLiveReward()
    {
        // Async MoveNext: 7560 bytes, 423 blocks, 167 conditional branches.
        // Async call: CP.LogUtility.LogError x6
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x3
        // Async call: Sekai.MasterDataManager.GetMasterPaidVirtualLive x1
        // Async call: Sekai.MasterDataManager.GetMasterVirtualLive x3
        // Async call: Sekai.PaidVirtualLiveUtility.GetPaidVirtualLiveChapterId x1
        // Async call: Sekai.Service.ArchiveVirtualLiveFinishAPIService..ctor x1
        // Async call: Sekai.Service.ArchiveVirtualLiveFinishAPIService.ExecuteFinishAPI x1
        // Async call: Sekai.Service.PaidVirtualLiveFinishAPIService..ctor x1
        // Async call: Sekai.Service.PaidVirtualLiveFinishAPIService.ExecuteFinishAPI x1
        // Async call: Sekai.Service.VirtualLiveFinishAPIService..ctor x1
        // Async call: Sekai.Service.VirtualLiveFinishAPIService.ExecuteFinishAPI x1
        // Async call: Sekai.VirtualLiveUtility.GetFinishedScheduleStatuses x1
        // Async call: Sekai.VirtualLiveUtility.GetNotFinishedArchiveLives x1
        // Async call: Sekai.VirtualLiveUtility.GetNotFinishedPaidLives x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x2
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x2
        // Async call: System.String.Format x4
        // Generated implementations: 2, 7572 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask CheckMaintenanceAsync(float interval, Action onFinish, CancellationToken token)
    {
        // Async MoveNext: 3068 bytes, 177 blocks, 72 conditional branches.
        // Async call: CP.API.APIUtility.ExecuteGetModuleMaintenance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Common1ButtonDialog.SetMessageBodyText x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.VirtualLiveUtility.<>c__DisplayClass52_0..ctor x1
        // Async call: Sekai.VirtualLiveUtility.<>c__DisplayClass52_1..ctor x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.IsNullOrEmpty x1
        // Generated implementations: 6, 3500 bytes total.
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

    public static bool CheckNeedsToRevertMenuBgm()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x6e
        // ccmp w0, w8, #4, ne
        // cmp w0, #0x5f
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public static VirtualLiveSelectData.Setting CreateGroupedVirtualLiveSelectData(MasterVirtualLive[] lives, int groupId)
    {
        // Generated implementations: 2, 56 bytes total.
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
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.Setting.Initialize(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x22 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        MasterDataManager.GetMasterVirtualLiveGroup(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x1 != 0) goto B12;

    B11:

    B12:
        UnresolvedCall();
        if (w8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B14:
        if (x20 != 0) goto B18;
        goto B24;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B17:
        UnresolvedCall();
        if (x20 == 0) goto B24;

    B18:
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x25 == 0) goto B54;
        if (x0 == 0) goto B54;
        UserDataManager.GetVirtualLiveReward(/* … */);
        if (x0 != 0) goto B50;
        // cmp x21, x8
        if (ArmCondition.LT) goto B20;

    B24:
        UnresolvedCall();
        if (x8 == 0) goto B26;

    B25:
        // cmp w8, #0

    B26:
        if (x8 == 0) goto B34;
        if (w8 == 0) goto B47;
        if ((w8 & (1UL << 0)) == 0) goto B48;

    B29:
        if (w8 == 0) goto B49;

    B30:
        TimeUtility.GetCurrentTimestamp(/* … */);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B36;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        // cmp x8, x20
        if (w8 != 0) goto B39;
        goto B38;

    B34:
        if (w8 != 0) goto B39;
        goto B38;

    B36:
        // cmp x20, x21
        if (ArmCondition.GE) goto B52;

    B37:
        if (w8 != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        if (x21 != 0) goto B43;
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B45;
        goto B46;

    B45:

    B46:
        return Result();

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B48:
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B49:
        UnresolvedCall();
        goto B30;

    B50:
        UnresolvedCall();
        if (x8 != 0) goto B25;
        goto B26;

    B52:
        // cmp x8, x20
        if (w8 != 0) goto B39;
        goto B38;

    B54:
        UnresolvedCall();
    }

    private static string GetAPIErrorMessage<A, B>(APICore<A, B> apiCore)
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
        if (x19 == 0) goto B21;
        if (x8 == 0) goto B21;
        // cmp w8, #4
        if (ArmCondition.LE) goto B8;
        // cmp w8, #0x10
        if (ArmCondition.HI) goto B12;
        TailJumpIndirect(x10);
        return Result();

    B8:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B15;
        // cmp w8, #4
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B14;
        goto B13;

    B12:
        if (w8 != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        WordingManager.Get(/* … */);
        TailCall(System.String.Concat);

    B15:
        if (w8 != 0) goto B14;
        goto B13;
        if (w8 != 0) goto B14;
        goto B13;
        if (w8 != 0) goto B14;
        goto B13;

    B21:
        UnresolvedCall();
    }

    public static Dictionary<int, MasterVirtualLive> GetAdmissibleLiveMap()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterVirtualLiveMap(/* … */);
        if (x0 == 0) goto B29;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B7;
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TimeUtility.GetCurrentTimestamp(/* … */);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B25;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        // cmp x8, x22
        if (ArmCondition.GT) goto B7;
        goto B27;

    B25:
        // cmp x22, x28
        if (ArmCondition.LT) goto B7;
        // cmp x8, x22
        if (ArmCondition.LE) goto B7;

    B27:
        if (x19 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B7;

    B29:
        goto B31;

    B30:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        return Result();

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:

    B35:
        UnresolvedCall();
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<Tuple<long, long>> GetBeginnerLiveSchedules(MasterVirtualLiveBeginnerSchedule schedule)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 != 0) goto B6;
        goto B38;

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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 == 0) goto B38;

    B6:
        if (x0 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B38;
        UnresolvedCall();
        if (w0 == 0) goto B19;
        // cmp w2, #1
        if (ArmCondition.LT) goto B20;
        System.Array.Clear(/* … */);
        goto B20;

    B19:

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (w8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B24:
        if (w8 == 0) goto B37;

    B25:
        TimeUtility.UnixTimeToDateTime(/* … */);
        goto B27;

    B26:

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        // cmp w27, w8
        if (ArmCondition.GE) goto B34;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        System.DateTime.AddDays(/* … */);
        _ = System.DateTime.DayOfWeek;
        _ = MasterVirtualLiveBeginnerSchedule.DayOfWeek;
        // cmp w21, w0
        if (ArmCondition.NE) goto B26;
        _ = MasterVirtualLiveBeginnerSchedule.FirstLiveStartTimeStamp;
        _ = MasterVirtualLiveBeginnerSchedule.FirstLiveEndTimeStamp;
        UnresolvedCall();
        CallConstructor<System.Tuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B26;

    B34:
        return Result();

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B37:
        UnresolvedCall();
        goto B25;

    B38:
        UnresolvedCall();
    }

    public static MasterVirtualLiveBeginnerSchedule GetDisplayedBeginnerSchedule(MasterVirtualLive master)
    {
        // Generated implementations: 1, 28 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (x19 == 0) goto B42;
        // cmp x9, x8
        if (ArmCondition.GT) goto B39;
        if (w8 == 0) goto B9;
        if (x20 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;
        goto B19;

    B16:
        if (w8 == 0) goto B35;
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        VirtualLiveUtility.GetLiveScheduleStatus(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B40;

    B18:
        // cmp x25, x8
        if (ArmCondition.GE) goto B40;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B23:
        if (w8 == 0) goto B28;

    B24:
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (x23 != 0) goto B29;
        goto B42;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B28:
        UnresolvedCall();
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (x23 == 0) goto B42;

    B29:
        if (w8 == 0) goto B41;
        TimeUtility.GetCurrentTime(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B41;
        TimeUtility.IsSameDay(/* … */);
        if (w0 == 0) goto B18;
        if (w8 == 0) goto B37;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        goto B38;

    B35:
        UnresolvedCall();
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        VirtualLiveUtility.GetLiveScheduleStatus(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B18;
        goto B40;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B38:
        UnresolvedCall();
        goto B16;

    B39:

    B40:
        return Result();

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
    }

    public static MasterVirtualLiveSchedule GetDisplayedSchedule(MasterVirtualLive master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (x21 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        VirtualLiveUtility.GetLiveScheduleStatus(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B12;
        // cmp x22, x9
        if (ArmCondition.EQ) goto B12;
        // cmp x22, w8, sxtw
        if (ArmCondition.LT) goto B6;

    B11:

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public static string GetEventPeriodSchedule(DateTime startAt, DateTime endAt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x19 == 0) goto B43;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B7:
        if (w8 == 0) goto B41;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B10:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B41;
        UnresolvedCall();
        _ = System.DateTime.DayOfWeek;
        if (w8 == 0) goto B14;
        TimeUtility.GetDayOfWeekString(/* … */);
        if (x0 != 0) goto B15;
        goto B16;

    B14:
        UnresolvedCall();
        TimeUtility.GetDayOfWeekString(/* … */);
        if (x0 == 0) goto B16;

    B15:
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B16:
        // cmp w8, #2
        if (ArmCondition.LS) goto B41;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B19:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B41;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B22:
        // cmp w8, #4
        if (ArmCondition.LS) goto B41;
        UnresolvedCall();
        _ = System.DateTime.Month;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B25:
        // cmp w8, #5
        if (ArmCondition.LS) goto B41;
        UnresolvedCall();
        _ = System.DateTime.Day;
        UnresolvedCall();
        if (x0 == 0) goto B28;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B28:
        // cmp w8, #6
        if (ArmCondition.LS) goto B41;
        UnresolvedCall();
        _ = System.DateTime.DayOfWeek;
        TimeUtility.GetDayOfWeekString(/* … */);
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B31:
        // tst w8, #0xfffffff8
        if (ArmCondition.EQ) goto B41;
        UnresolvedCall();
        _ = System.DateTime.Hour;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B34:
        // cmp w8, #8
        if (ArmCondition.LS) goto B41;
        UnresolvedCall();
        _ = System.DateTime.Minute;
        UnresolvedCall();
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B37:
        // cmp w8, #9
        if (ArmCondition.LS) goto B41;
        UnresolvedCall();
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        WordingManager.GetFormat(/* … */);
        return Result();

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();

    B43:
        UnresolvedCall();
    }

    private static LiveSchedule[] GetFinishedScheduleStatuses()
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
        UnresolvedCall();
        UnresolvedCall();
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
        if (x0 == 0) goto B77;
        if (x0 == 0) goto B6;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B7;
        goto B77;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B29;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B67;
        if (x0 == 0) goto B68;
        MasterDataManager.GetMasterVirtualLiveSchedule(/* … */);
        _ = UserVirtualLiveScheduleStatus.LiveScheduleStatus;
        if (w0 != 0) goto B9;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x22 == 0) goto B73;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        VirtualLiveUtility.GetLiveScheduleStatus(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B9;
        if (x19 == 0) goto B74;
        UnresolvedCall();
        goto B9;

    B28:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B29:
        if (x21 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B64;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B72;
        MasterDataManager.GetMasterVirtualLiveBeginnerSchedule(/* … */);
        if (x0 == 0) goto B70;
        _ = UserVirtualLiveBeginnerScheduleStatus.LiveScheduleStatus;
        if (w0 != 0) goto B31;
        if (x21 == 0) goto B75;
        _ = MasterVirtualLiveBeginnerSchedule.FirstLiveEndTime;
        if (x8 == 0) goto B76;
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        _ = System.DateTime.Day;
        _ = System.DateTime.Day;
        System.DateTime.AddDays(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        TimeUtility.DateTimeToUnixTime(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x0, x22
        if (ArmCondition.LT) goto B31;
        if (x19 == 0) goto B78;
        UnresolvedCall();
        goto B31;

    B64:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B65:
        if (x19 == 0) goto B77;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B67:
        UnresolvedCall();
        goto B79;

    B68:
        UnresolvedCall();
        goto B79;

    B69:
        UnresolvedCall();
        goto B79;

    B70:
        UnresolvedCall();
        goto B79;

    B71:
        UnresolvedCall();
        goto B79;

    B72:
        UnresolvedCall();
        goto B79;

    B73:
        UnresolvedCall();
        goto B79;

    B74:
        UnresolvedCall();
        goto B79;

    B75:
        UnresolvedCall();
        goto B79;

    B76:
        UnresolvedCall();
        goto B79;

    B77:
        UnresolvedCall();

    B78:
        UnresolvedCall();

    B79:
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B114;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B114;
        goto B114;
        goto B119;
        goto B119;
        goto B119;
        goto B114;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B114;
        goto B119;
        goto B119;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B114;
        goto B119;
        goto B114;
        goto B119;
        goto B119;

    B114:
        // cmp w1, #1
        if (ArmCondition.NE) goto B118;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B29;
        goto B121;

    B118:
        UnresolvedCall();
        goto B123;

    B119:
        // cmp w1, #1
        if (ArmCondition.NE) goto B122;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B65;

    B121:
        UnresolvedCall();

    B122:
        UnresolvedCall();

    B123:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ValueTuple<long, long> GetLatestBeginnerLiveSchedule(MasterVirtualLiveBeginnerSchedule schedule)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        VirtualLiveUtility.GetBeginnerLiveSchedules(/* … */);
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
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
        if (x22 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        VirtualLiveUtility.GetLiveScheduleStatus(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (x23 == 0) goto B32;
        if (w8 == 0) goto B29;
        TimeUtility.GetCurrentTime(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B30;
        TimeUtility.IsSameDay(/* … */);
        // cmp w22, #1
        if ((w8 & (1UL << 0)) == 0) goto B6;
        goto B27;

    B26:

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B29:
        UnresolvedCall();
        goto B33;

    B30:
        UnresolvedCall();
        goto B33;

    B31:
        UnresolvedCall();
        goto B33;

    B32:
        UnresolvedCall();

    B33:

    B34:
        UnresolvedCall();
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B47;
        goto B46;
        goto B47;
        goto B46;
        goto B46;
        goto B46;
        goto B47;

    B46:
        goto B48;

    B47:

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static ValueTuple<DateTime, DateTime> GetLatestBeginnerLiveScheduleTime(MasterVirtualLiveBeginnerSchedule schedule)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        if (w8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B6:
        if (w8 == 0) goto B12;

    B7:
        TimeUtility.UnixTimeToDateTime(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B8:
        if (w8 == 0) goto B14;

    B9:
        TimeUtility.UnixTimeToDateTime(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        TimeUtility.UnixTimeToDateTime(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B14:
        UnresolvedCall();
        goto B9;
    }

    public static Dictionary<int, MasterVirtualLive> GetLatestLiveMap()
    {
        // Generated implementations: 2, 220 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        VirtualLiveUtility.GetPublishedLiveMap(/* … */);
        if (x0 != 0) goto B6;
        goto B7;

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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        VirtualLiveUtility.GetPublishedLiveMap(/* … */);
        if (x0 == 0) goto B7;

    B6:
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #0
        if (ArmCondition.GT) goto B39;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMasterVirtualLiveMap(/* … */);
        if (x0 == 0) goto B38;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #1
        if (ArmCondition.LT) goto B38;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B13;
        if (x21 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B20;
        if (x21 != 0) goto B24;
        goto B21;

    B20:
        UnresolvedCall();
        if (x21 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B38;
        if (x20 == 0) goto B40;
        // cmp w8, #1
        if (x19 == 0) goto B33;
        if (ArmCondition.LT) goto B39;
        goto B30;

    B29:
        // cmp w22, w8
        if (ArmCondition.GE) goto B39;

    B30:
        if (x2 == 0) goto B40;
        // cmp x9, x21
        if (ArmCondition.NE) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B29;

    B33:
        if (ArmCondition.LT) goto B38;

    B35:
        if (x10 == 0) goto B40;
        // cmp x10, x21
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B35;

    B38:

    B39:
        return Result();

    B40:
        UnresolvedCall();
    }

    public static LiveScheduleStatus GetLiveScheduleStatus(MasterVirtualLive live, MasterVirtualLiveSchedule schedule)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        // cmp w8, #4
        if (ArmCondition.NE) goto B6;
        if (w8 == 0) goto B9;
        TailCall(Sekai.VirtualLiveUtility.GetStreamingLiveScheduleStatus);

    B6:
        if (x19 == 0) goto B11;
        if (w8 == 0) goto B10;
        TailCall(Sekai.VirtualLiveUtility.GetLiveScheduleStatus);

    B9:
        UnresolvedCall();
        TailCall(Sekai.VirtualLiveUtility.GetStreamingLiveScheduleStatus);

    B10:
        UnresolvedCall();
        TailCall(Sekai.VirtualLiveUtility.GetLiveScheduleStatus);

    B11:
        UnresolvedCall();
    }

    public static LiveScheduleStatus GetLiveScheduleStatus(MasterVirtualLiveBeginnerSchedule schedule)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        TailCall(Sekai.VirtualLiveUtility.GetLiveScheduleStatus);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        TailCall(Sekai.VirtualLiveUtility.GetLiveScheduleStatus);
    }

    public static LiveScheduleStatus GetLiveScheduleStatus(MasterVirtualLiveSchedule schedule)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.VirtualLiveUtility.GetLiveScheduleStatus);

    B5:
        UnresolvedCall();
        TailCall(Sekai.VirtualLiveUtility.GetLiveScheduleStatus);

    B6:
        UnresolvedCall();
    }

    public static LiveScheduleStatus GetLiveScheduleStatus(long startAt, long endAt)
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x0, x20
        if (ArmCondition.GE) goto B12;

    B3:
        if (w8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B5:
        if (w8 == 0) goto B26;

    B6:
        TimeUtility.GetCurrentTimestamp(/* … */);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B13;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        // cmp x8, x21
        if (ArmCondition.GT) goto B16;
        goto B15;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x0, x20
        if (ArmCondition.LT) goto B3;

    B12:
        return Result();

    B13:
        // cmp x21, x19
        if (ArmCondition.LT) goto B16;
        // cmp x8, x21
        if (ArmCondition.LE) goto B16;

    B15:
        return Result();

    B16:
        if (w8 == 0) goto B31;
        if (w8 == 0) goto B32;

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B19:
        if (w8 == 0) goto B34;

    B20:
        TimeUtility.GetCurrentTimestamp(/* … */);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B27;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        // cmp x8, x20
        if (ArmCondition.LE) goto B29;
        goto B30;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B26:
        UnresolvedCall();
        goto B6;

    B27:
        // cmp x20, x21
        if (ArmCondition.LT) goto B30;
        // cmp x8, x20
        if (ArmCondition.LE) goto B30;

    B29:
        return Result();

    B30:
        return Result();

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B34:
        UnresolvedCall();
        goto B20;
    }

    public static UniTask<ValueTuple<VirtualLiveState, string>> GetNearVirtualLiveState()
    {
        // Async MoveNext: 3092 bytes, 189 blocks, 64 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterVirtualLive.GetAppealText x1
        // Async call: Sekai.StreamingLive.StreamingLiveScheduleStatusResponse.GetStatus x1
        // Async call: Sekai.StreamingLive.Utility.StreamingLiveUtility.GetScheduleStatus x1
        // Async call: Sekai.StreamingLive.Utility.StreamingLiveUtility.LoadScheduleStatus x1
        // Async call: Sekai.TimeUtility.GetCurrentTime x1
        // Async call: Sekai.UserDataManager.GetVirtualLiveBeginnerScheduleStatus x1
        // Async call: Sekai.UserDataManager.GetVirtualLiveScheduleStatus x1
        // Async call: Sekai.VirtualLiveUtility.GetLatestBeginnerLiveScheduleTime x1
        // Async call: Sekai.VirtualLiveUtility.GetPublishedLiveMap x1
        // Async call: System.DateTime.AddMinutes x2
        // Async call: System.DateTime.op_LessThan x8
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.op_Equality x4
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x6
        // Generated implementations: 4, 3416 bytes total.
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

    public static MasterVirtualLiveSchedule GetNewestSchedule(MasterVirtualLive master)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x19 != 0) goto B6;
        goto B32;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x19 == 0) goto B32;

    B6:
        if (x20 == 0) goto B32;
        // cmp w9, #1
        if (ArmCondition.LT) goto B19;
        goto B10;

    B9:
        if (ArmCondition.EQ) goto B14;

    B10:
        if (x8 == 0) goto B32;
        // cmp x12, x0
        if (ArmCondition.GE) goto B9;
        // cmp x0, x12
        if (ArmCondition.GE) goto B9;

    B13:
        return Result();

    B14:
        // cmp w9, #1
        if (ArmCondition.LT) goto B19;

    B16:
        if (x8 == 0) goto B32;
        // cmp x12, x0
        if (ArmCondition.GE) goto B13;
        if (ArmCondition.NE) goto B16;

    B19:
        if (x9 == 0) goto B23;
        if (w8 == 0) goto B24;
        if (x21 != 0) goto B28;
        goto B25;

    B23:
        return Result();

    B24:
        UnresolvedCall();
        if (x21 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        // cmp w8, w9
        if (ArmCondition.HS) goto B33;
        return Result();

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

    public static MasterVirtualLive GetNewestVirtualLive()
    {
        // Generated implementations: 2, 232 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        VirtualLiveUtility.GetAdmissibleLiveMap(/* … */);
        if (w8 == 0) goto B7;

    B3:
        if (x20 != 0) goto B11;
        goto B8;

    B5:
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

    B6:
        UnresolvedCall();
        VirtualLiveUtility.GetAdmissibleLiveMap(/* … */);
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        if (x20 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x20 != 0) goto B17;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public static VirtualLiveSelectData.Setting GetNewestVirtualLiveScheduleInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        VirtualLiveUtility.GetNewestVirtualLive(/* … */);
        VirtualLiveUtility.GetVirtualLiveScheduleInfo(/* … */);
        return Result();
    }

    public static List<int> GetNotFinishedArchiveLives()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        if (x0 == 0) goto B25;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B23;

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (w9 != 0) goto B7;
        UnresolvedCall();
        goto B7;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (w8 == 0) goto B28;

    B23:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B16;

    B24:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B26;

    B25:

    B26:
        return Result();

    B27:
        UnresolvedCall();
        goto B29;

    B28:
        UnresolvedCall();

    B29:

    B30:
        UnresolvedCall();
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static List<int> GetNotFinishedPaidLives()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        if (x20 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;
        if (x19 == 0) goto B11;
        goto B8;

    B7:
        // cmp w21, w8
        if (ArmCondition.GE) goto B16;

    B8:
        if (x9 == 0) goto B17;
        if (w10 != 0) goto B7;
        UnresolvedCall();
        goto B7;

    B11:

    B12:
        if (x11 == 0) goto B17;
        if (w11 == 0) goto B17;
        // cmp w9, w8
        if (ArmCondition.LT) goto B12;

    B15:

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    public static Nullable<long> GetOwnCheerPoint(MasterVirtualLive virtualLive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B18;
        if (x20 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B8;

    B6:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B7:
        // cmp w21, w8
        if (ArmCondition.GE) goto B17;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B18;
        UserDataManager.GetVirtualLiveScheduleStatus(/* … */);
        if (x0 == 0) goto B7;
        _ = UserVirtualLiveScheduleStatus.LiveScheduleStatus;
        // cmp w0, #1
        if (ArmCondition.NE) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if (w8 == 0) goto B6;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        // cmp x27, x8
        if (ArmCondition.GT) goto B6;
        goto B7;

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    public static Dictionary<int, MasterVirtualLive> GetPastLiveMap(int intervalDay, int offset = 0)
    {
        // Generated implementations: 3, 444 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x20 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = System.DateTime.Hour;
        _ = System.DateTime.Minute;
        _ = System.DateTime.Second;
        _ = System.DateTime.Millisecond;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CallConstructor<System.TimeSpan>(/* … */);
        System.DateTime.op_Subtraction(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (w8 == 0) goto B22;

    B15:
        TimeUtility.DateTimeToUnixTime(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;

    B16:
        MasterDataManager.GetMasterVirtualLiveMap(/* … */);
        if (x0 == 0) goto B30;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, w19
        if (ArmCondition.LE) goto B24;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (w8 == 0) goto B25;
        if (x22 != 0) goto B29;
        goto B26;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B22:
        UnresolvedCall();
        TimeUtility.DateTimeToUnixTime(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B16;

    B23:
        UnresolvedCall();

    B24:
        goto B30;

    B25:
        UnresolvedCall();
        if (x22 != 0) goto B29;

    B26:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Skip<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);

    B30:
        return Result();
    }

    public static ValueTuple<bool, string> GetPlayerHUDIconStatus(PlayerPropertyConst.LobbyStatus lobbyStatus)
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

    B2:
        // cmp w19, #0xb
        if (ArmCondition.HI) goto B6;
        TailJumpIndirect(x10);
        goto B21;
        goto B20;

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B8:
        if (w8 == 0) goto B24;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
        goto B20;
        goto B20;
        goto B20;
        goto B20;
        goto B20;

    B20:

    B21:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;
    }

    public static Dictionary<int, MasterVirtualLive> GetPublishedLiveMap()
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
        if (x0 == 0) goto B41;
        MasterDataManager.GetMasterVirtualLiveMap(/* … */);
        if (x0 == 0) goto B37;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B37;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B7;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        TimeUtility.GetCurrentTimestamp(/* … */);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B24;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        // cmp x8, x22
        if (ArmCondition.GT) goto B7;
        goto B26;

    B24:
        // cmp x22, x26
        if (ArmCondition.LT) goto B7;
        // cmp x8, x22
        if (ArmCondition.LE) goto B7;

    B26:
        // cmp w8, #1
        if (ArmCondition.NE) goto B35;
        if (x8 == 0) goto B43;
        if (w9 == 0) goto B44;
        if (x0 == 0) goto B42;
        _ = MasterVirtualLiveBeginnerSchedule.DayOfWeek;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = System.DateTime.DayOfWeek;
        // cmp w22, w0
        if (ArmCondition.NE) goto B7;

    B35:
        if (x19 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B7;

    B37:
        goto B39;

    B38:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B39:
        return Result();

    B40:
        UnresolvedCall();
        goto B45;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        goto B45;

    B43:
        UnresolvedCall();
        goto B45;

    B44:
        UnresolvedCall();

    B45:
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;
        goto B56;

    B56:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B39;
        UnresolvedCall();

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static Room.RoomSyncType GetRoomSyncType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterConfigToString(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        System.String.op_Equality(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static LiveScheduleStatus GetStreamingLiveScheduleStatus(MasterVirtualLiveSchedule schedule)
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
        if (x19 == 0) goto B17;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        StreamingLive.Utility.StreamingLiveUtility.GetScheduleStatus(/* … */);
        if (x0 == 0) goto B17;
        StreamingLive.StreamingLiveScheduleStatusResponse.GetStatus(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B8:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return Result();

    B10:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        return Result();

    B12:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        return Result();

    B14:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        System.String.op_Equality(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    public static string GetTopAppealText(VirtualLiveSelectData.Setting setting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        // cmp w9, #4
        if (ArmCondition.NE) goto B10;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        StreamingLive.Utility.StreamingLiveUtility.GetScheduleStatus(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        StreamingLive.StreamingLiveScheduleStatusResponse.GetStatus(/* … */);
        if (x19 == 0) goto B13;
        TailCall(Sekai.MasterVirtualLive.GetAppealText);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        VirtualLiveUtility.GetUntilTimeText(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    public static TimeSpan GetUntilLiveTimeSpan(MasterVirtualLiveBeginnerSchedule schedule)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        if (w8 == 0) goto B10;

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B4:
        if (w8 == 0) goto B12;

    B5:
        TimeUtility.UnixTimeToDateTime(/* … */);
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(System.DateTime.op_Subtraction);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        if (w8 != 0) goto B3;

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

    public static TimeSpan GetUntilLiveTimeSpan(MasterVirtualLiveSchedule schedule)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (w8 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B10;

    B5:
        if (w8 == 0) goto B11;

    B6:
        TimeUtility.UnixTimeToDateTime(/* … */);
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(System.DateTime.op_Subtraction);

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B11:
        UnresolvedCall();
        goto B6;

    B12:
        UnresolvedCall();
    }

    public static long GetUntilLiveTimestamp(MasterVirtualLiveBeginnerSchedule schedule)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        if (w8 == 0) goto B6;

    B3:
        TimeUtility.GetCurrentTimestamp(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        return Result();
    }

    public static long GetUntilLiveTimestamp(MasterVirtualLiveSchedule schedule)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B5;
        TimeUtility.GetCurrentTimestamp(/* … */);
        return Result();

    B5:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static string GetUntilTimeText(VirtualLiveSelectData.Setting setting)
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
        if (x8 == 0) goto B44;
        // cmp w9, #4
        if (ArmCondition.NE) goto B12;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        StreamingLive.Utility.StreamingLiveUtility.GetScheduleStatus(/* … */);
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        StreamingLive.StreamingLiveScheduleStatusResponse.GetStatus(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        goto B29;

    B12:
        _ = VirtualLive.LiveSelect.Data.VirtualLiveSelectData.Setting.IsDuringShow;
        if (w0 == 0) goto B16;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        goto B29;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        Extensions.TimeSpanExtensions.ToDisplayTypeInt(/* … */);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B30;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B33;
        // cmp w0, #1
        if (ArmCondition.NE) goto B37;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        WordingManager.Get(/* … */);
        goto B36;

    B24:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:

    B29:
        TailCall(Sekai.WordingManager.Get);

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        WordingManager.Get(/* … */);
        goto B36;

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        WordingManager.Get(/* … */);

    B36:
        UnresolvedCall();
        System.String.Format(/* … */);

    B37:
        return Result();

    B38:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;

    B41:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        goto B29;

    B44:
        UnresolvedCall();
    }

    private static UserVirtualLiveReward GetUserVirtualLiveReward(MasterVirtualLive[] lives)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B11;
        if (x0 == 0) goto B11;
        UserDataManager.GetVirtualLiveReward(/* … */);
        if (x0 != 0) goto B10;
        // cmp w20, w8
        if (ArmCondition.LT) goto B5;

    B9:

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public static int GetVirtualItemQuantity(VirtualLiveCurrencyType currencyType, MasterVirtualItem item)
    {
        // cmp w0, #2
        if (ArmCondition.EQ) goto B5;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B6;
        if (w0 != 0) goto B9;
        if (x1 == 0) goto B8;
        return Result();

    B5:
        return Result();

    B6:
        if (x1 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static VirtualLiveSelectData.Setting GetVirtualLiveScheduleInfo(MasterVirtualLive live)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.Setting.Initialize(/* … */);
        if (x20 == 0) goto B41;
        UnresolvedCall();
        if (x8 == 0) goto B48;
        UnresolvedCall();
        if (x8 == 0) goto B48;
        UnresolvedCall();
        if (x20 == 0) goto B48;
        // cmp w9, #2
        if (ArmCondition.LO) goto B9;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B22;
        if (w8 != 0) goto B41;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        VirtualLiveUtility.GetDisplayedSchedule(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B41;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        VirtualLiveUtility.GetLiveScheduleStatus(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B48;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TimeUtility.GetCurrentTimestamp(/* … */);
        VirtualLiveUtility.GetUntilLiveTimeSpan(/* … */);
        if (x8 == 0) goto B48;
        // cmp w8, #4
        if (ArmCondition.NE) goto B34;
        goto B40;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        VirtualLiveUtility.GetDisplayedBeginnerSchedule(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B41;
        if (w8 == 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B27:
        if (w8 == 0) goto B47;

    B28:
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        VirtualLiveUtility.GetLiveScheduleStatus(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B42;
        if (w8 == 0) goto B43;

    B30:
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        if (w8 == 0) goto B44;

    B31:
        TimeUtility.GetCurrentTimestamp(/* … */);
        VirtualLiveUtility.GetUntilLiveTimeSpan(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B48;
        if (x0 != 0) goto B36;
        goto B48;

    B34:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;

    B36:
        UserDataManager.GetVirtualLiveReward(/* … */);
        UnresolvedCall();
        // cmp x8, #0
        if (x8 == 0) goto B38;
        // cmp w8, #0
        goto B39;

    B38:

    B39:

    B40:
        // cmp w8, #1

    B41:
        return Result();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B43:
        UnresolvedCall();
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        if (w8 != 0) goto B31;

    B44:
        UnresolvedCall();
        goto B31;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B46:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B47:
        UnresolvedCall();
        goto B28;

    B48:
        UnresolvedCall();
    }

    public static UniTask GoToVirtualLiveScene(MasterVirtualLive virtualLiveMaster, MenuScreenType fromScreenType = (MenuScreenType)0)
    {
        // Async MoveNext: 2204 bytes, 119 blocks, 42 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Sekai.AdditionalDownloadConfirmDialog.Setup x1
        // Async call: Sekai.AssetBundleManager.InitBundleListDownloadInfo x1
        // Async call: Sekai.AssetBundleManager.get_TotalDownloadFileSize x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.PushUIScreen x1
        // Async call: Sekai.ScreenManager.Show2ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.VirtualLiveBootData..ctor x1
        // Async call: Sekai.VirtualLiveBootData.GetDownloadAssetBundleNameList x1
        // Async call: Sekai.VirtualLiveBootData.Setup x1
        // Async call: System.Action..ctor x3
        // Async call: System.Double.ToString x1
        // Async call: System.Math.Round x1
        // Generated implementations: 8, 3748 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void HideLiveSelect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B24;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.GetLayerComponent<object>(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B10:
        if (w8 == 0) goto B18;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;

    B12:
        if (w8 == 0) goto B21;

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B14:
        return;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B16:
        if (x21 == 0) goto B24;
        ScreenLayerHeader.HideScreen(/* … */);
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B19:
        if (x20 == 0) goto B24;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (w8 != 0) goto B13;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B22:
        if (x19 == 0) goto B24;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    public static void InterruptionLoading()
    {
        return;
    }

    public static bool IsPlayerBusy(PlayerPropertyConst.LobbyStatus lobbyStatus)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #2
        if (ArmCondition.LO) goto B12;
        // cmn w8, #0xb
        if (ArmCondition.HI) goto B13;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B6:
        if (w8 == 0) goto B16;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);

    B12:
        return Result();

    B13:
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    public static void MoveSuperVirtualLiveLobbyScene()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.SceneManager.RequestScene);

    B6:
        UnresolvedCall();
    }

    private static void OnShowedAllRewardDialog(Action finished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x19 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public static int PrivateNumberToInt(string privateNumber)
    {
        System.Int32.TryParse(/* … */);
        return Result();
    }

    public static string PrivateNumberToString(int privateNumber)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public static void ShowAPIRetryDialog<A, B>(APICore<A, B> apiCore, Action onRetry, Action onFailed)
    {
        if (x8 != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<VirtualLiveUtility.<>c__DisplayClass50_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B14;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        VirtualLiveUtility.GetAPIErrorMessage<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B14;
        TailCall(Sekai.Common2ButtonDialog.SetMessageBodyText);

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B3;
        goto B4;

    B14:
        UnresolvedCall();
    }

    private static UniTask ShowHonorRewardDialog(UserResource[] honorResources, Action onFinishDialog)
    {
        // Async MoveNext: 1572 bytes, 91 blocks, 36 conditional branches.
        // Async call: CP.SystemUtility.SafeCallback x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.HonorRewardSubWindowDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.VirtualLiveUtility.<>c__DisplayClass31_0..ctor x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 4, 1604 bytes total.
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

    public static void ShowLatestLiveRewardDialog(Action finished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if (x20 == 0) goto B6;
        if (w8 == 0) goto B8;
        TailCall(Sekai.VirtualLiveUtility.ShowVirtualLiveRewardsDialog);

    B6:
        if (x19 == 0) goto B9;
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
        TailCall(Sekai.VirtualLiveUtility.ShowVirtualLiveRewardsDialog);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private static void ShowLiveSelect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B24;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.GetLayerComponent<object>(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B10:
        if (w8 == 0) goto B18;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;

    B12:
        if (w8 == 0) goto B21;

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B14:
        return;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B16:
        if (x21 == 0) goto B24;
        ScreenLayerHeader.ShowScreen(/* … */);
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B19:
        if (x20 == 0) goto B24;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        if (w8 != 0) goto B13;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B22:
        if (x19 == 0) goto B24;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    private static void ShowPrivateMemberCountRewardsDialog(VirtualLiveRewardData reward, Action finished)
    {
        // Generated implementations: 1, 252 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x22 == 0) goto B23;
        UnresolvedCall();
        if (x19 == 0) goto B23;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B18;
        goto B23;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        UserDataManager.GetUnreadTopics(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UIUtility.ShowRewardDialog(/* … */);
        goto B20;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B17:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;

    B18:
        UnresolvedCall();
        if (x19 == 0) goto B20;
        TailJumpIndirect(x2);

    B20:
        return;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B23:
        UnresolvedCall();
    }

    private static UniTask ShowResponseRewardDialog(UserVirtualLiveUpdateResponse response, string liveName, bool isStreamingLive = false)
    {
        // Async MoveNext: 5476 bytes, 330 blocks, 125 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x3
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x6
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: Sekai.VirtualLiveHomeRewardSubWindowDialog.Setup x1
        // Async call: Sekai.VirtualLiveUtility.ShowHonorRewardDialog x1
        // Async call: Sekai.VirtualLiveUtility.<>c__DisplayClass30_0..ctor x1
        // Async call: System.Action..ctor x3
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x9
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType> x6
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x3
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x9
        // Generated implementations: 18, 6764 bytes total.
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

    public static void ShowTutorialStory(Action onFinishPreTransition, Action onFinished, Object obj)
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
        if (x19 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        UserDataManager.IsUserOneTimeBehavior(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B10;
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Sekai.VirtualLiveUtility.ShowTutorialStory);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public static void ShowTutorialStory(Action<bool> onFinished, Object obj)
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        UserDataManager.IsUserOneTimeBehavior(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        return;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B16;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B16;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.DisableTapScreen(/* … */);

    B16:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TailCall(Sekai.UIUtility.PlayLiveTransition);

    B19:
        UnresolvedCall();
    }

    public static bool ShowTutorialStoryFromSelect(Action onFinished, Object obj)
    {
        // Generated implementations: 2, 776 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        UserDataManager.IsUserOneTimeBehavior(/* … */);
        if (w0 == 0) goto B8;
        if (x8 == 0) goto B7;
        CallIndirect(x9);

    B7:
        return Result();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        VirtualLiveUtility.ShowTutorialStory(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    private static void ShowVirtualLiveRewardsDialog(VirtualLiveRewardData reward, Action finished)
    {
        // Generated implementations: 1, 144 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B24;
        if (x1 == 0) goto B8;
        if (x9 == 0) goto B8;
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B24;

    B8:
        if (x1 == 0) goto B11;
        if (x8 == 0) goto B11;
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);

    B11:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(Sekai.VirtualLiveUtility.ShowPrivateMemberCountRewardsDialog);

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        UserDataManager.GetUnreadTopics(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UIUtility.ShowRewardDialog(/* … */);
        return;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B24:
        UnresolvedCall();
    }

    public static void TransitionLobby(Action onFinish, Object obj)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B13;
        ScreenManager.DisableTapScreen(/* … */);

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(Sekai.UIUtility.PlayLiveTransition);

    B13:
        UnresolvedCall();
    }

    public static int get_CurrentVirtualLiveId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B6;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 7.
}
