// Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel
namespace Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult;

class LotteryResultModel
{
    public LotteryResultModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetMysekaiHousingCompetition(/* … */);
        if (x0 == 0) goto B8;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TimeUtility.IsWithinCurrentTime(/* … */);
        // cmp w0, #0
        goto B12;

    B8:

    B12:
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.SetEmptyCellDataList(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultViewData>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B16;
        if (x20 != 0) goto B10;

    B16:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData>(/* … */);
        if (x20 == 0) goto B11;

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private LotteryResultCellData CreateLotteryResultCellData(UserMysekaiHousingCompetitionGetResponseElement getResponseElement, bool isEntered, bool needsEnteredNotice)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B4;
        CallConstructor<Mysekai.MysekaiHousingCompetition.SubmitId>(/* … */);
        FriendUtility.IsFriend(/* … */);
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.IsSelf(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public MysekaiHousingCompetitionSubmitData CreateSubmitData(SubmitId submitId)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B5;
        CallConstructor<Mysekai.MysekaiHousingCompetitionSubmitData>(/* … */);
        goto B6;

    B5:

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private void DeleteCacheDataIfNeeded()
    {
        // Generated implementations: 2, 148 bytes total.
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
        if (x0 == 0) goto B22;
        MasterDataManager.GetMysekaiHousingCompetitionList(/* … */);
        if (x0 == 0) goto B33;
        if (w9 == 0) goto B34;
        if (x19 != 0) goto B38;
        goto B35;

    B33:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B27;
        if (x20 != 0) goto B28;

    B27:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData>(/* … */);
        if (x20 == 0) goto B22;

    B28:
        Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData.RemoveElements(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B22;
        UnresolvedCall();
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B34:
        UnresolvedCall();
        if (x19 != 0) goto B38;

    B35:
        if (w10 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B38:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x20 != 0) goto B42;
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B19:
        return;

    B22:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Mysekai.MysekaiHousingCompetition.ThumbnailOnMemoryCache.Instance;
        if (x0 == 0) goto B5;
        Mysekai.MysekaiHousingCompetition.ThumbnailOnMemoryCache.Dispose(/* … */);
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);

    B5:
        UnresolvedCall();
    }

    public UniTask<LotteryResultRefreshResultType> ExecuteForceLotteryAsync()
    {
        // Async MoveNext: 1004 bytes, 49 blocks, 17 conditional branches.
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x2
        // Async call: Sekai.ApplicationLocalSettings.SaveToStorage x1
        // Async call: Sekai.ClientConfig.Mysekai.get_MysekaiHousingCompetitionForceLotteryCoolTimeSeconds x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.RefreshViewData x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.TryRefreshAsync x1
        // Async call: Sekai.TimeUtility.DateTimeToTimestamp x1
        // Async call: Sekai.TimeUtility.GetCurrentTime x1
        // Async call: System.DateTime.AddSeconds x1
        // Generated implementations: 2, 1096 bytes total.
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
        return Result();
    }

    public UniTask<SubmissionGetRequestResultData> ExecuteSearchSubmitAsync(string submitId)
    {
        // Async MoveNext: 820 bytes, 25 blocks, 8 conditional branches.
        // Async call: Sekai.Service.GetMysekaiHousingCompetitionSubmitService..ctor x1
        // Async call: Sekai.Service.GetMysekaiHousingCompetitionSubmitService.ExecuteAsync x1
        // Generated implementations: 2, 912 bytes total.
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
        return Result();
    }

    private Status GetCurrentStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetMysekaiHousingCompetition(/* … */);
        if (x0 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.IsWithinCurrentTime(/* … */);
        // cmp w0, #0

    B6:
        return Result();
    }

    private LotteryResultCellData[] GetLotteryResultCellDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        // cmp w8, #1
        if (ArmCondition.GT) goto B22;
        if (w8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        return Result();

    B22:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #3
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B7:
        if (w8 == 0) goto B16;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        return Result();

    B11:
        return Result();

    B12:
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;
    }

    private UniTask<LotteryResultRequestResultData> GetLotteryResultRequestResultData(bool isForceLottery)
    {
        // Async MoveNext: 980 bytes, 53 blocks, 16 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResultRequestResultData..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResultRequestResultData.get_IsSuccess x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ThumbnailOnMemoryCache.Clear x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ThumbnailOnMemoryCache.get_Instance x1
        // Async call: Sekai.Service.GetMysekaiHousingCompetitionLotteryListService..ctor x1
        // Async call: Sekai.Service.GetMysekaiHousingCompetitionLotteryListService.ExecuteAsync x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Generated implementations: 2, 1072 bytes total.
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
        return Result();
    }

    public LotteryResultViewData GetViewData()
    {
        return Result();
    }

    private static bool IsSelf(long ownerUserId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B23;

    B21:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B5:
        if (w8 == 0) goto B18;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B21;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x8 == 0) goto B19;
        // cmp x8, x19
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B18:
        UnresolvedCall();
        goto B6;

    B19:
        UnresolvedCall();
    }

    private bool NeedsForceLottery()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B102;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B102:
        if ((w8 & (1UL << 0)) == 0) goto B4;
        goto B70;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B74;
        MasterDataManager.GetMysekaiHousingCompetitionLotteryHourList(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B94;
        goto B70;

    B94:
        if (w8 == 0) goto B98;
        TimeUtility.GetCurrentTime(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B99;

    B96:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 != 0) goto B103;
        goto B104;

    B98:
        UnresolvedCall();
        TimeUtility.GetCurrentTime(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B96;

    B99:
        UnresolvedCall();
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B104;

    B103:
        if (x0 != 0) goto B105;

    B104:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData>(/* … */);
        if (x21 == 0) goto B74;

    B105:
        Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData.GetElement(/* … */);
        if (x0 == 0) goto B16;
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        TimeUtility.TimestampToDateTime(/* … */);
        if (w8 == 0) goto B18;
        if (x21 != 0) goto B22;
        goto B19;

    B16:
        if (w8 != 0) goto B13;
        goto B12;

    B18:
        UnresolvedCall();
        if (x21 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B74;
        if (x9 == 0) goto B107;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B109;
        if (ArmCondition.NE) goto B25;

    B107:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B30;
        goto B71;

    B109:
        CallIndirect(x9);
        if (x0 == 0) goto B71;

    B30:
        goto B32;

    B31:
        if (x20 == 0) goto B71;

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B61;
        if (x21 == 0) goto B72;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        _ = System.DateTime.Year;
        _ = System.DateTime.Month;
        _ = System.DateTime.Day;
        _ = System.DateTime.Kind;
        CallConstructor<System.DateTime>(/* … */);
        System.DateTime.op_LessThan(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        System.DateTime.AddDays(/* … */);
        if (w8 != 0) goto B55;
        goto B54;

    B53:
        if (w8 != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        System.DateTime.op_LessThan(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        System.DateTime.op_LessThanOrEqual(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x21 != 0) goto B62;
        goto B69;

    B61:
        if (x21 == 0) goto B69;

    B62:
        if (x9 == 0) goto B66;

    B64:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B64;

    B66:
        UnresolvedCall();
        goto B68;

    B67:

    B68:
        CallIndirect(x8);

    B69:
        if (x19 != 0) goto B75;

    B70:
        return Result();

    B71:
        UnresolvedCall();
        goto B73;

    B72:
        UnresolvedCall();

    B73:

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;

    B89:
        // cmp w1, #1
        if (ArmCondition.NE) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B62;
        goto B69;

    B93:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RefreshCurrentStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetMysekaiHousingCompetition(/* … */);
        if (x0 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.IsWithinCurrentTime(/* … */);
        // cmp w0, #0
        return;

    B6:
        return;
    }

    public void RefreshForceLotteryButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B9;

    B7:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x20 == 0) goto B6;

    B8:
        // cmp x0, x8
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B9:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x20 != 0) goto B8;

    B6:
        UnresolvedCall();
    }

    public void RefreshViewData()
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
        // cmp w8, #2
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;
        if (w8 != 0) goto B29;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B48;
        if ((w8 & (1UL << 0)) != 0) goto B49;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B50;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B51;

    B11:
        if (x20 != 0) goto B72;
        goto B68;

    B17:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetBackgroundImageAssetbundleFileName(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetTheme(/* … */);
        if (x22 == 0) goto B68;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B70;

    B20:
        if (w8 == 0) goto B69;
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        WordingManager.GetFormat(/* … */);
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetSubmitPeriodOnlyEndAt(/* … */);
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetPeriodOnlyEndAt(/* … */);
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B60;
        if ((w8 & (1UL << 0)) != 0) goto B61;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B62;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B63;

    B27:
        if (x21 != 0) goto B73;
        goto B68;

    B13:
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.GetLotteryResultCellDataList(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.Get(/* … */);
        goto B35;

    B29:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B53;
        if ((w8 & (1UL << 0)) != 0) goto B54;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B55;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B56;
        goto B57;

    B34:

    B35:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetBackgroundImageAssetbundleFileName(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetTheme(/* … */);
        if (x24 == 0) goto B68;
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x0 == 0) goto B70;

    B38:
        if (w8 == 0) goto B69;
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        WordingManager.GetFormat(/* … */);
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetSubmitPeriodOnlyEndAt(/* … */);
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetPeriodOnlyEndAt(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B45;
        if (w8 == 0) goto B46;

    B43:
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x23 != 0) goto B71;
        goto B68;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B46:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        if (x23 == 0) goto B68;

    B71:
        // cmp x0, x8
        goto B65;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B49:
        if (w8 == 0) goto B10;

    B50:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B51:
        UnresolvedCall();
        if (x20 == 0) goto B68;

    B72:
        goto B65;

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B54:
        if (w8 == 0) goto B32;

    B55:
        if ((w8 & (1UL << 0)) != 0) goto B57;

    B56:
        UnresolvedCall();

    B57:
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        CP.LogUtility.LogError(/* … */);
        goto B66;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B61:
        if (w8 == 0) goto B26;

    B62:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B63:
        UnresolvedCall();
        if (x21 == 0) goto B68;

    B73:

    B65:
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultViewData.Refresh(/* … */);

    B66:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.HasSubmitted(/* … */);
        if (x20 == 0) goto B68;
        return;

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetEmptyCellDataList()
    {
        if ((w8 & (1UL << 0)) == 0) goto B22;
        if (x8 == 0) goto B23;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B3:
        if (w8 == 0) goto B25;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B8:
        if (w8 == 0) goto B29;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B32;

    B13:
        if (w8 == 0) goto B33;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B18:
        if (w8 == 0) goto B37;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        TailCall(Unresolved);

    B22:
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B5;
        goto B6;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B32:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;
    }

    public void SetTabType(MysekaiHousingCompetitionTabType tabType)
    {
        return;
    }

    public void Setup()
    {
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.DeleteCacheDataIfNeeded);
    }

    private UniTask<LotteryResultRequestResultType> TryCreateLotterySubmitCellDataListAsync(bool isForceLottery)
    {
        // Async MoveNext: 2624 bytes, 175 blocks, 63 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x2
        // Async call: Sekai.ApplicationLocalSettings.SaveToStorage x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData.GetElement x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData.Element.IsEntered x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData.Element.NeedsEnteredNotice x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData.Element.SetOffEnteredNotice x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.CreateLotteryResultCellData x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.TryGetMysekaiHousingCompetitionLotteryList x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResultRequestResultData.get_IsSuccess x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x4
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x4
        // Async call: System.String.Format x1
        // Generated implementations: 2, 2716 bytes total.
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

    private UniTask<LotteryResultRequestResultData> TryGetMysekaiHousingCompetitionLotteryList(bool isForceLottery)
    {
        // Async MoveNext: 1016 bytes, 49 blocks, 19 conditional branches.
        // Async call: Sekai.ApplicationLocalSettings.LoadFromStorage x2
        // Async call: Sekai.ApplicationLocalSettings.SaveToStorage x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData.GetOrAddElement x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.GetLotteryResultRequestResultData x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResultRequestResultData.get_IsSuccess x1
        // Async call: Sekai.TimeUtility.GetCurrentTimestamp x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x1
        // Generated implementations: 2, 1108 bytes total.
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
        return Result();
    }

    private UniTask<LotteryResultRefreshResultType> TryRefreshAsync()
    {
        // Async MoveNext: 940 bytes, 43 blocks, 14 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.NeedsForceLottery x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.RefreshViewData x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.SetEmptyCellDataList x2
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.TryCreateLotterySubmitCellDataListAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetMysekaiHousingCompetition x1
        // Async call: Sekai.TimeUtility.IsWithinCurrentTime x1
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
        return Result();
    }

    public UniTask<LotteryResultRefreshResultType> TryRefreshAsync(int mysekaiHousingCompetitionId)
    {
        // Async MoveNext: 648 bytes, 25 blocks, 8 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.TryRefreshAsync x1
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

    public UniTask WaitUntilForceLotteryCooldownIsOverAsync()
    {
        // Async MoveNext: 1696 bytes, 103 blocks, 48 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 3, 1820 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_IsForcedLotteryCooldown()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x0, x8
        return Result();
    }

    // Generated implementations without a unique parent method: 4.
}
