// Sekai.VirtualLiveUtility
namespace Sekai;

class VirtualLiveUtility
{
    static VirtualLiveUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public static UniTask CheckFinishedPaidVirtualLiveReward()
    {
        // Async MoveNext: 2512 bytes, 137 blocks, 50 conditional branches.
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
        // Generated implementations: 2, 2524 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask CheckFinishedStreamingLiveReward(List<UserVirtualLiveScheduleStatus> finishedSchedules)
    {
        // Async MoveNext: 3164 bytes, 179 blocks, 69 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetMasterVirtualLive x1
        // Async call: Sekai.MasterDataManager.GetMasterVirtualLiveSchedule x1
        // Async call: Sekai.Service.VirtualLiveFinishAPIService..ctor x1
        // Async call: Sekai.Service.VirtualLiveFinishAPIService.ExecuteFinishAPI x1
        // Async call: Sekai.VirtualLiveUtility.ShowResponseRewardDialog x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.String.Format x3
        // Generated implementations: 2, 3176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask CheckFinishedVirtualLiveReward()
    {
        // Async MoveNext: 6960 bytes, 412 blocks, 162 conditional branches.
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
        // Async call: Sekai.VirtualLiveUtility.ShowResponseRewardDialog x3
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x2
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x2
        // Async call: System.String.Format x4
        // Generated implementations: 2, 6972 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask CheckMaintenanceAsync(float interval, Action onFinish, CancellationToken token)
    {
        // Async MoveNext: 2988 bytes, 171 blocks, 66 conditional branches.
        // Async call: CP.API.APIUtility.ExecuteGetModuleMaintenance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Common1ButtonDialog.SetMessageBodyText x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x2
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x2
        // Async call: System.String.IsNullOrEmpty x1
        // Generated implementations: 6, 3420 bytes total.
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
        // Generated implementations: 2, 48 bytes total.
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
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        if (x1 != 0) goto B57;
        if (w9 != 0) goto B56;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B57:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        MasterDataManager.GetMasterVirtualLiveGroup(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x1 != 0) goto B79;

    B11:

    B79:
        UnresolvedCall();
        if (x0 == 0) goto B87;
        _ = ApiData.MasterVirtualLiveGroup.IsSoloVirtualLive;
        if (w0 == 0) goto B87;
        if (w8 == 0) goto B89;
        VirtualLiveUtility.GetSoloVirtualLiveGroupScheduleStatus(/* … */);
        if (x1 == 0) goto B90;

    B83:
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        VirtualLiveUtility.GetUntilLiveTimeSpan(/* … */);
        if (w8 != 0) goto B13;
        goto B16;

    B87:
        if (w8 == 0) goto B16;

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B91;

    B88:
        if (x23 != 0) goto B18;
        goto B93;

    B89:
        UnresolvedCall();
        VirtualLiveUtility.GetSoloVirtualLiveGroupScheduleStatus(/* … */);
        if (x1 != 0) goto B83;

    B90:
        if (w8 != 0) goto B13;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B88;

    B91:
        UnresolvedCall();
        if (x23 == 0) goto B93;

    B18:
        // cmp w8, #1
        if (ArmCondition.LT) goto B93;

    B92:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x27 == 0) goto B54;
        if (x0 == 0) goto B54;
        UserDataManager.GetVirtualLiveReward(/* … */);
        if (x0 != 0) goto B99;
        // cmp x21, x8
        if (ArmCondition.LT) goto B92;

    B93:
        UnresolvedCall();
        if (w22 == 0) goto B100;

    B94:
        if (x8 == 0) goto B26;

    B26:
        if (x8 == 0) goto B101;

    B63:
        if (w8 == 0) goto B98;
        if ((w8 & (1UL << 0)) == 0) goto B74;

    B65:
        if (w8 == 0) goto B75;

    B66:
        TimeUtility.GetCurrentTimestamp(/* … */);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B96;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B97;
        // cmp x8, x21
        goto B103;

    B96:
        // cmp x21, x23
        if (ArmCondition.GE) goto B102;

    B97:
        goto B103;

    B98:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B65;

    B74:
        UnresolvedCall();
        if (w8 != 0) goto B66;

    B75:
        UnresolvedCall();
        goto B66;

    B99:
        UnresolvedCall();
        if (w22 != 0) goto B94;

    B100:
        if (x8 != 0) goto B63;

    B101:
        goto B104;

    B102:
        // cmp x8, x21

    B103:

    B104:
        // cmp w20, #0
        // cmp w22, #0
        if (w8 != 0) goto B39;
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
        if (x19 == 0) goto B28;
        if (x8 == 0) goto B28;
        // cmp w8, #4
        if (ArmCondition.LE) goto B8;
        // cmp w8, #0xb
        if (ArmCondition.LE) goto B24;
        // cmp w9, #2
        if (ArmCondition.HS) goto B26;
        return Result();

    B8:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #4
        if (ArmCondition.NE) goto B27;
        if (w8 != 0) goto B14;
        goto B21;

    B24:
        // cmp w8, #0xa
        if (ArmCondition.EQ) goto B27;
        // cmp w8, #0xb
        if (ArmCondition.NE) goto B27;
        if (w8 != 0) goto B14;
        goto B21;

    B17:
        if (w8 != 0) goto B14;
        goto B21;

    B26:
        // cmp w8, #0x1a
        if (ArmCondition.NE) goto B27;
        if (w8 != 0) goto B14;
        goto B21;

    B27:
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();

    B14:
        WordingManager.Get(/* … */);
        TailCall(System.String.Concat);

    B28:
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
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B52;

    B46:
        if ((w9 & (1UL << 0)) != 0) goto B52;

    B12:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B7;
        if (x8 == 0) goto B32;
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        TimeUtility.GetCurrentTimestamp(/* … */);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B61;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        // cmp x8, x22
        if (ArmCondition.GT) goto B7;
        goto B27;

    B61:
        // cmp x22, x28
        if (ArmCondition.LT) goto B7;
        // cmp x8, x22
        if (ArmCondition.LE) goto B7;

    B27:
        if (x19 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B7;

    B29:
        goto B64;

    B30:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B64:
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
        if (x20 == 0) goto B64;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static MasterVirtualLiveSchedule GetAdmissibleSchedule(MasterVirtualLive master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (w8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B6:
        if (w8 == 0) goto B19;

    B7:
        TimeUtility.GetCurrentTimestamp(/* … */);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B11;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        // cmp x8, x20
        if (ArmCondition.LE) goto B13;
        goto B16;

    B11:
        // cmp x20, x21
        if (ArmCondition.LT) goto B16;
        // cmp x8, x20
        if (ArmCondition.LE) goto B16;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        VirtualLiveUtility.GetDisplayedSchedule(/* … */);
        return Result();

    B16:
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B19:
        UnresolvedCall();
        goto B7;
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
        if (w8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B44:
        if (w8 == 0) goto B48;

    B45:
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

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B44;

    B47:
        UnresolvedCall();
        if (w8 != 0) goto B45;

    B48:
        UnresolvedCall();
        goto B45;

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

    B51:
        // cmp x25, x8
        if (ArmCondition.GE) goto B40;

    B19:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B57;
        if ((w8 & (1UL << 0)) == 0) goto B58;

    B54:
        if (w8 == 0) goto B59;

    B55:
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (x23 != 0) goto B29;
        goto B42;

    B57:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B54;

    B58:
        UnresolvedCall();
        if (w8 != 0) goto B55;

    B59:
        UnresolvedCall();
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (x23 == 0) goto B42;

    B29:
        if (w8 == 0) goto B41;
        TimeUtility.GetCurrentTime(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B41;
        TimeUtility.IsSameDay(/* … */);
        if (w0 == 0) goto B51;
        if (w8 == 0) goto B37;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        goto B38;

    B35:
        UnresolvedCall();
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        VirtualLiveUtility.GetLiveScheduleStatus(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B51;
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
        if (w9 == 0) goto B48;
        TimeUtility.GetDayOfWeekString(/* … */);
        if (x0 != 0) goto B15;
        goto B16;

    B48:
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
        // Generated implementations: 1, 40 bytes total.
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
        if (x22 == 0) goto B140;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B124;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B124:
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

    B140:
        if (x21 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B64;
        UnresolvedCall();
        CallConstructor<VirtualLiveUtility.<>c__DisplayClass27_0>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B127;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B142;

    B127:
        if ((w9 & (1UL << 0)) != 0) goto B142;

    B36:
        UnresolvedCall();

    B142:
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
        if (w8 != 0) goto B145;
        UnresolvedCall();

    B145:
        if ((w8 & (1UL << 0)) != 0) goto B147;
        UnresolvedCall();

    B147:
        if (w8 != 0) goto B148;
        UnresolvedCall();

    B148:
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (w8 != 0) goto B150;
        UnresolvedCall();

    B150:
        _ = System.DateTime.Day;
        _ = System.DateTime.Day;
        System.DateTime.AddDays(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B152;
        UnresolvedCall();

    B152:
        if (w8 != 0) goto B154;
        UnresolvedCall();

    B154:
        TimeUtility.DateTimeToUnixTime(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B156;
        UnresolvedCall();

    B156:
        if (w8 != 0) goto B158;
        UnresolvedCall();

    B158:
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
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B133;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B133;
        goto B133;
        goto B137;
        goto B137;
        goto B137;
        goto B133;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B137;
        goto B133;
        goto B137;
        goto B137;
        goto B133;
        goto B133;
        goto B133;
        goto B133;
        goto B133;
        goto B137;
        goto B133;
        goto B137;
        goto B137;

    B133:
        // cmp w1, #1
        if (ArmCondition.NE) goto B136;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B140;
        goto B139;

    B136:
        UnresolvedCall();
        goto B123;

    B137:
        // cmp w1, #1
        if (ArmCondition.NE) goto B121;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B65;

    B139:
        UnresolvedCall();

    B121:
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
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B65;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B65;

    B11:
        UnresolvedCall();

    B65:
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
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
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
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B48;
        goto B60;
        goto B48;
        goto B48;
        goto B48;
        goto B60;
        goto B48;

    B60:

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();

    B63:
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
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        if (w8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B20:
        if (w8 == 0) goto B26;

    B21:
        TimeUtility.UnixTimeToDateTime(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B22:
        if (w8 == 0) goto B28;

    B23:
        TimeUtility.UnixTimeToDateTime(/* … */);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B26:
        UnresolvedCall();
        TimeUtility.UnixTimeToDateTime(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B28:
        UnresolvedCall();
        goto B23;
    }

    public static Dictionary<int, MasterVirtualLive> GetLatestLiveMap()
    {
        // Generated implementations: 2, 148 bytes total.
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
        if (w9 == 0) goto B43;
        if (x1 != 0) goto B47;
        goto B44;

    B43:
        UnresolvedCall();
        if (x1 != 0) goto B47;

    B44:
        if (w10 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B47:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B50;
        if (x1 != 0) goto B52;
        goto B14;

    B50:
        UnresolvedCall();
        if (x1 != 0) goto B52;

    B14:
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B52:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B38;
        if (x20 == 0) goto B40;
        // cmp w8, #1
        if (x19 == 0) goto B33;
        if (ArmCondition.LT) goto B39;
        goto B30;

    B55:
        // cmp w23, w8
        if (ArmCondition.GE) goto B39;

    B30:
        if (x2 == 0) goto B40;
        // cmp x9, x21
        if (ArmCondition.NE) goto B55;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B55;

    B33:
        if (ArmCondition.LT) goto B38;

    B56:
        if (x9 == 0) goto B40;
        // cmp x9, x21
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B56;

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
        if (w8 == 0) goto B52;

    B44:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x0, x20
        if (ArmCondition.GE) goto B53;

    B45:
        if (w8 == 0) goto B63;
        if ((w8 & (1UL << 0)) == 0) goto B64;

    B47:
        if (w8 == 0) goto B65;

    B48:
        TimeUtility.GetCurrentTimestamp(/* … */);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B54;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        // cmp x8, x21
        if (ArmCondition.GT) goto B16;
        goto B56;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B44;

    B52:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x0, x20
        if (ArmCondition.LT) goto B45;

    B53:
        return Result();

    B54:
        // cmp x21, x19
        if (ArmCondition.LT) goto B16;
        // cmp x8, x21
        if (ArmCondition.LE) goto B16;

    B56:
        return Result();

    B16:
        if (w8 == 0) goto B31;
        if (w8 == 0) goto B70;

    B57:
        if ((w8 & (1UL << 0)) == 0) goto B71;

    B58:
        if (w8 == 0) goto B26;

    B59:
        TimeUtility.GetCurrentTimestamp(/* … */);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B66;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B69;
        // cmp x8, x20
        if (ArmCondition.LE) goto B68;
        goto B69;

    B63:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B47;

    B64:
        UnresolvedCall();
        if (w8 != 0) goto B48;

    B65:
        UnresolvedCall();
        goto B48;

    B66:
        // cmp x20, x21
        if (ArmCondition.LT) goto B69;
        // cmp x8, x20
        if (ArmCondition.LE) goto B69;

    B68:
        return Result();

    B69:
        return Result();

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B57;

    B70:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B58;

    B71:
        UnresolvedCall();
        if (w8 != 0) goto B59;

    B26:
        UnresolvedCall();
        goto B59;
    }

    public static int GetMusicVideoDataId(MasterVirtualLiveSetlist setlist, MasterMusicVocal vocal)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B25;
        // cmp w8, #6
        if (ArmCondition.NE) goto B19;
        _ = System.String.Chars;
        // cmp w8, #1
        if (ArmCondition.HI) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B11:
        if (w8 == 0) goto B23;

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
        if (x20 == 0) goto B20;
        return Result();

    B19:
        return Result();

    B20:
        return Result();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B25:
        UnresolvedCall();
    }

    public static UniTask<ValueTuple<VirtualLiveState, string>> GetNearVirtualLiveState()
    {
        // Async MoveNext: 3504 bytes, 226 blocks, 79 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterVirtualLive.GetAppealText x1
        // Async call: Sekai.StreamingLive.StreamingLiveScheduleStatusResponse.GetStatus x1
        // Async call: Sekai.StreamingLive.Utility.StreamingLiveUtility.GetScheduleStatus x1
        // Async call: Sekai.StreamingLive.Utility.StreamingLiveUtility.LoadScheduleStatus x1
        // Async call: Sekai.TimeUtility.GetCurrentTime x1
        // Async call: Sekai.UserDataManager.GetVirtualLiveBeginnerScheduleStatus x1
        // Async call: Sekai.UserDataManager.GetVirtualLiveScheduleStatus x2
        // Async call: Sekai.VirtualLiveUtility.GetLatestBeginnerLiveScheduleTime x1
        // Async call: Sekai.VirtualLiveUtility.GetPublishedLiveMap x1
        // Async call: System.DateTime.AddMinutes x2
        // Async call: System.DateTime.op_LessThan x10
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.op_Equality x4
        // Async call: System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x7
        // Generated implementations: 4, 3820 bytes total.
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

    public static MasterVirtualLiveSchedule GetNewestSchedule(MasterVirtualLive master)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B45;

    B44:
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
        if (w8 != 0) goto B44;

    B45:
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
        // cmp x13, x0
        if (ArmCondition.GE) goto B9;
        // cmp x0, x13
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
        if (w8 == 0) goto B41;
        if (x1 != 0) goto B43;
        goto B25;

    B23:
        return Result();

    B41:
        UnresolvedCall();
        if (x1 != 0) goto B43;

    B25:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B43:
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
        // Generated implementations: 2, 224 bytes total.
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
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B7:
        VirtualLiveUtility.GetNewestVirtualLive(/* … */);
        TailCall(Sekai.VirtualLiveUtility.GetVirtualLiveScheduleInfo);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B9:
        UnresolvedCall();
        VirtualLiveUtility.GetNewestVirtualLive(/* … */);
        TailCall(Sekai.VirtualLiveUtility.GetVirtualLiveScheduleInfo);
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
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        goto B7;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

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
        if (x19 == 0) goto B22;
        goto B8;

    B20:
        // cmp w22, w8
        if (ArmCondition.GE) goto B16;

    B8:
        if (x9 == 0) goto B17;
        if ((w10 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        goto B20;

    B22:

    B23:
        if (x10 == 0) goto B17;
        // cmp w10, #1
        if (ArmCondition.NE) goto B17;
        // cmp w9, w8
        if (ArmCondition.LT) goto B23;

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
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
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
        // Generated implementations: 3, 280 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<VirtualLiveUtility.<>c__DisplayClass16_0>(/* … */);
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x20 == 0) goto B48;
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        TimeUtility.UnixTimeToDateTime(/* … */);
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        _ = System.DateTime.Hour;
        _ = System.DateTime.Minute;
        _ = System.DateTime.Second;
        _ = System.DateTime.Millisecond;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        CallConstructor<System.TimeSpan>(/* … */);
        System.DateTime.op_Subtraction(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B46;
        if (w8 == 0) goto B47;

    B45:
        TimeUtility.DateTimeToUnixTime(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;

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

    B46:
        UnresolvedCall();
        if (w8 != 0) goto B45;

    B47:
        UnresolvedCall();
        TimeUtility.DateTimeToUnixTime(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B16;

    B48:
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
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        // cmp w19, #6
        if (ArmCondition.GT) goto B31;
        // cmp w19, #3
        if (ArmCondition.GT) goto B36;
        // cmp w19, #2
        if (ArmCondition.LO) goto B4;
        // cmp w19, #3
        if (ArmCondition.EQ) goto B41;
        goto B6;

    B31:
        // cmp w19, #8
        if (ArmCondition.LE) goto B39;
        // cmp w19, #9
        if (ArmCondition.EQ) goto B44;
        // cmp w19, #0xa
        if (ArmCondition.EQ) goto B42;
        // cmp w19, #0xb
        if (ArmCondition.NE) goto B6;
        goto B20;

    B36:
        // cmp w19, #4
        if (ArmCondition.EQ) goto B19;
        // cmp w19, #5
        if (ArmCondition.EQ) goto B43;
        // cmp w19, #6
        if (ArmCondition.NE) goto B6;

    B4:
        goto B21;

    B39:
        // cmp w19, #7
        if (ArmCondition.EQ) goto B41;
        // cmp w19, #8
        if (ArmCondition.NE) goto B6;
        goto B20;

    B41:
        goto B20;

    B42:
        goto B20;

    B43:
        goto B20;

    B44:
        goto B20;

    B19:

    B20:

    B21:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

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
        if (x0 == 0) goto B84;
        MasterDataManager.GetMasterVirtualLiveMap(/* … */);
        if (x0 == 0) goto B37;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B37;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B84;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B70;

    B61:
        if ((w9 & (1UL << 0)) != 0) goto B70;

    B12:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B7;
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        if ((w8 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();

    B73:
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:
        TimeUtility.GetCurrentTimestamp(/* … */);
        System.Int64.Equals(/* … */);
        if (w0 == 0) goto B79;
        System.Int64.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        // cmp x8, x22
        if (ArmCondition.GT) goto B7;
        goto B26;

    B79:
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
        if (w8 != 0) goto B81;
        UnresolvedCall();

    B81:
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B82;
        UnresolvedCall();

    B82:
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
        goto B85;

    B84:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        goto B85;

    B43:
        UnresolvedCall();
        goto B85;

    B44:
        UnresolvedCall();

    B85:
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

    private static ValueTuple<LiveScheduleStatus, MasterVirtualLiveSchedule> GetSoloVirtualLiveGroupScheduleStatus(MasterVirtualLive[] lives)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        goto B7;

    B5:

    B6:
        // cmp x26, x8
        if (ArmCondition.GE) goto B31;

    B7:
        if (w8 == 0) goto B10;
        VirtualLiveUtility.GetDisplayedSchedule(/* … */);
        if (x0 != 0) goto B11;
        goto B6;

    B10:
        UnresolvedCall();
        VirtualLiveUtility.GetDisplayedSchedule(/* … */);
        if (x0 == 0) goto B6;

    B11:
        if (w8 == 0) goto B14;
        VirtualLiveUtility.GetLiveScheduleStatus(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B15;
        goto B6;

    B14:
        UnresolvedCall();
        VirtualLiveUtility.GetLiveScheduleStatus(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B6;

    B15:
        // cmp w0, #2
        if (ArmCondition.EQ) goto B33;
        if (x20 == 0) goto B5;
        if (w8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B19:
        if (w8 == 0) goto B26;

    B20:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B21:
        if (w8 == 0) goto B28;

    B22:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B5;
        goto B6;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B26:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B28:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B5;
        goto B6;

    B30:

    B31:

    B32:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B33:
        goto B32;

    B34:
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
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (w8 == 0) goto B27;

    B22:
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        if (w8 == 0) goto B28;

    B23:
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B24:
        if (w8 == 0) goto B30;

    B25:
        TimeUtility.UnixTimeToDateTime(/* … */);
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TailCall(System.DateTime.op_Subtraction);

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B27:
        UnresolvedCall();
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        if (w8 != 0) goto B23;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B30:
        UnresolvedCall();
        goto B25;
    }

    public static TimeSpan GetUntilLiveTimeSpan(MasterVirtualLiveSchedule schedule)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (w8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B21;

    B18:
        if (w8 == 0) goto B22;

    B19:
        TimeUtility.UnixTimeToDateTime(/* … */);
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(System.DateTime.op_Subtraction);

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B21:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B22:
        UnresolvedCall();
        goto B19;

    B12:
        UnresolvedCall();
    }

    public static long GetUntilLiveTimestamp(MasterVirtualLiveBeginnerSchedule schedule)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        if (w8 == 0) goto B10;

    B9:
        TimeUtility.GetCurrentTimestamp(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        VirtualLiveUtility.GetLatestBeginnerLiveSchedule(/* … */);
        if (w8 != 0) goto B9;

    B10:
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
        if (w8 == 0) goto B10;
        TimeUtility.GetCurrentTimestamp(/* … */);
        return Result();

    B10:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static string GetUntilTimeText(VirtualLiveSelectData.Setting setting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B47:
        _ = VirtualLive.LiveSelect.Data.VirtualLiveSelectData.Setting.IsGroupedVirtualLive;
        if (w0 == 0) goto B2;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;
        // cmn w8, #2
        if (ArmCondition.HS) goto B56;

    B51:
        return Result();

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
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        TailCall(Sekai.WordingManager.Get);

    B12:
        _ = VirtualLive.LiveSelect.Data.VirtualLiveSelectData.Setting.IsDuringShow;
        if (w0 == 0) goto B56;

    B13:
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        TailCall(Sekai.WordingManager.Get);

    B56:
        if (w8 == 0) goto B59;
        TailCall(Sekai.VirtualLiveUtility.GetUntilTimespanText);

    B24:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;

    B26:
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        TailCall(Sekai.WordingManager.Get);

    B59:
        UnresolvedCall();
        TailCall(Sekai.VirtualLiveUtility.GetUntilTimespanText);

    B38:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;

    B41:
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        TailCall(Sekai.WordingManager.Get);

    B44:
        UnresolvedCall();
    }

    private static string GetUntilTimespanText(TimeSpan untilTimespan)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        Extensions.TimeSpanExtensions.ToDisplayTypeInt(/* … */);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B10;

    B3:
        // cmp w0, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w0, #1
        if (ArmCondition.NE) goto B17;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        goto B16;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        Extensions.TimeSpanExtensions.ToDisplayTypeInt(/* … */);
        // cmp w0, #3
        if (ArmCondition.NE) goto B3;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        goto B16;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        WordingManager.Get(/* … */);

    B16:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B17:
        return Result();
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
        // cmp w0, #1
        if (ArmCondition.GT) goto B14;
        if (w0 == 0) goto B10;
        // cmp w0, #1
        if (ArmCondition.EQ) goto B3;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B14:
        // cmp w0, #2
        if (ArmCondition.EQ) goto B18;
        // cmp w0, #3
        if (ArmCondition.NE) goto B13;

    B3:
        if (x1 == 0) goto B8;
        return Result();

    B10:
        if (x1 == 0) goto B8;
        return Result();

    B18:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static VirtualLiveSelectData.Setting GetVirtualLiveScheduleInfo(MasterVirtualLive live)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        VirtualLive.LiveSelect.Data.VirtualLiveSelectData.Setting.Initialize(/* … */);
        if (x20 == 0) goto B62;
        UnresolvedCall();
        if (x8 == 0) goto B48;
        UnresolvedCall();
        if (x8 == 0) goto B48;
        UnresolvedCall();
        if (x20 == 0) goto B48;
        // cmp w8, #7
        if (ArmCondition.HI) goto B62;
        // tst w9, w10
        if (ArmCondition.EQ) goto B71;
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        VirtualLiveUtility.GetDisplayedSchedule(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B62;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        VirtualLiveUtility.GetLiveScheduleStatus(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x20 == 0) goto B48;
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        TimeUtility.GetCurrentTimestamp(/* … */);
        VirtualLiveUtility.GetUntilLiveTimeSpan(/* … */);
        if (x8 == 0) goto B48;
        // cmp w8, #4
        if (ArmCondition.NE) goto B34;
        goto B61;

    B71:
        // cmp w8, #1
        if (ArmCondition.NE) goto B62;
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        VirtualLiveUtility.GetDisplayedBeginnerSchedule(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B62;
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        VirtualLiveUtility.GetLiveScheduleStatus(/* … */);
        VirtualLiveUtility.GetUntilLiveTimestamp(/* … */);
        VirtualLiveUtility.GetUntilLiveTimeSpan(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 != 0) goto B35;
        goto B48;

    B34:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B48;

    B35:
        if (x0 == 0) goto B48;
        UserDataManager.GetVirtualLiveReward(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B61;

    B61:
        // cmp w8, #1

    B62:
        return Result();

    B48:
        UnresolvedCall();
    }

    public static UniTask GoToVirtualLiveScene(MasterVirtualLive virtualLiveMaster, MenuScreenType fromScreenType = (MenuScreenType)0)
    {
        // Async MoveNext: 2200 bytes, 119 blocks, 42 conditional branches.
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
        // Generated implementations: 8, 3784 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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

    public static bool IsSoloVirtualLive(MasterVirtualLive live)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        _ = MasterVirtualLive.IsGroupingVirtualLive;
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterVirtualLiveGroup(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.ApiData.MasterVirtualLiveGroup.get_IsSoloVirtualLive);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static void MoveSuperVirtualLiveLobbyScene()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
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
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B3:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<VirtualLiveUtility.<>c__DisplayClass55_0<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x25 == 0) goto B14;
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
        goto B16;

    B14:
        UnresolvedCall();
    }

    private static UniTask ShowHonorRewardDialog(UserResource[] honorResources, Action onFinishDialog)
    {
        // Async MoveNext: 1536 bytes, 88 blocks, 33 conditional branches.
        // Async call: CP.SystemUtility.SafeCallback x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.HonorRewardSubWindowDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1568 bytes total.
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
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<VirtualLiveUtility.<>c__DisplayClass60_0>(/* … */);
        if (x22 == 0) goto B23;
        UnresolvedCall();
        if (x19 == 0) goto B23;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B28;
        goto B23;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        UserDataManager.GetUnreadTopics(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        UIUtility.ShowRewardDialog(/* … */);
        goto B40;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B17:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;

    B28:
        UnresolvedCall();
        if (x19 == 0) goto B40;
        TailJumpIndirect(x2);

    B40:
        return;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B23:
        UnresolvedCall();
    }

    private static UniTask ShowResponseRewardDialog(UserVirtualLiveUpdateResponse response, string liveName, bool isStreamingLive = false)
    {
        // Async MoveNext: 6140 bytes, 368 blocks, 139 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x4
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x6
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UIUtility.ShowRewardDialog x2
        // Async call: Sekai.VirtualLiveHomeRewardSubWindowDialog.Setup x1
        // Async call: Sekai.VirtualLiveUtility.ShowHonorRewardDialog x1
        // Async call: System.Action..ctor x4
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x9
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x4
        // Async call: System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType> x6
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x3
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x9
        // Async call: System.Object..ctor x1
        // Generated implementations: 21, 7544 bytes total.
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

    public static void ShowTutorialStory(Action onFinishPreTransition, Action onFinished, Object obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<VirtualLiveUtility.<>c__DisplayClass47_0>(/* … */);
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
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<VirtualLiveUtility.<>c__DisplayClass48_0>(/* … */);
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
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TailCall(Sekai.UIUtility.PlayLiveTransition);

    B19:
        UnresolvedCall();
    }

    public static bool ShowTutorialStoryFromSelect(Action onFinished, Object obj)
    {
        // Generated implementations: 2, 816 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<VirtualLiveUtility.<>c__DisplayClass46_0>(/* … */);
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
        // Generated implementations: 1, 108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<VirtualLiveUtility.<>c__DisplayClass59_0>(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x1 == 0) goto B8;
        if (x9 == 0) goto B8;
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B13;

    B8:
        if (x1 == 0) goto B11;
        if (x8 == 0) goto B11;
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);

    B11:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (w9 == 0) goto B43;
        TailCall(Sekai.VirtualLiveUtility.ShowPrivateMemberCountRewardsDialog);

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        UserDataManager.GetUnreadTopics(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        UIUtility.ShowRewardDialog(/* … */);
        return;

    B43:
        UnresolvedCall();
        TailCall(Sekai.VirtualLiveUtility.ShowPrivateMemberCountRewardsDialog);

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B39;
        goto B40;

    B13:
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
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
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
