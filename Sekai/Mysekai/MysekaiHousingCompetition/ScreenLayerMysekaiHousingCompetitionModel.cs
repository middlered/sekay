// Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionModel
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class ScreenLayerMysekaiHousingCompetitionModel
{
    public ScreenLayerMysekaiHousingCompetitionModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionModel.GetCurrentMysekaiHousingCompetitionIdArray(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B4;
        Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionModel.CreateTabViewDataArray(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionViewData>(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public MysekaiHousingCompetitionSubmitData CreateSubmitData(SubmitId submitId)
    {
        if (x0 == 0) goto B2;
        Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.CreateSubmitData(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    private UIPartsSelectorCell.ViewData[] CreateTabViewDataArray()
    {
        // Generated implementations: 1, 148 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x20 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.Dispose);

    B2:
        UnresolvedCall();
    }

    public UniTask<LotteryResultRefreshResultType> ExecuteForceLotteryAsync()
    {
        // Async MoveNext: 664 bytes, 28 blocks, 9 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.ExecuteForceLotteryAsync x1
        // Generated implementations: 2, 756 bytes total.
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

    public UniTask<SubmissionGetRequestResultData> ExecuteSearchSubmitAsync(string submitId)
    {
        // Async MoveNext: 820 bytes, 28 blocks, 9 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.ExecuteSearchSubmitAsync x1
        // Generated implementations: 2, 912 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    private int[] GetCurrentMysekaiHousingCompetitionIdArray()
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B17;
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetCurrentMysekaiHousingCompetitions(/* … */);
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.GetCurrentMysekaiHousingCompetitions(/* … */);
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
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);
    }

    private UniTask GetUserFriend()
    {
        // Async MoveNext: 1328 bytes, 74 blocks, 30 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: Sekai.APIExecutor.get_Instance x1
        // Async call: Sekai.Api.GetSuiteUserPartsApi..ctor x1
        // Async call: Sekai.UserInformationModel.get_UserId x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1448 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public MysekaiHousingCompetitionViewData GetViewData()
    {
        return Result();
    }

    public void RefreshCurrentCompetition()
    {
        Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionModel.GetCurrentMysekaiHousingCompetitionIdArray(/* … */);
        UnresolvedCall();
        Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionModel.CreateTabViewDataArray(/* … */);
        if (x20 == 0) goto B3;
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionViewData.SetTabViewDataArray(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionViewData.SetSelectedLotteryResultIndex);

    B3:
        UnresolvedCall();
    }

    public void RefreshForceLotteryButton()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.RefreshForceLotteryButton);

    B2:
        UnresolvedCall();
    }

    public void SetLotteryResultIndex(int value)
    {
        return;
    }

    public void SetTabType(MysekaiHousingCompetitionTabType tabType)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.RefreshViewData);

    B2:
        UnresolvedCall();
    }

    public UniTask SetupAsync()
    {
        // Async MoveNext: 1476 bytes, 82 blocks, 34 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.Setup x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.ScreenLayerMysekaiHousingCompetitionModel.TryRefreshAsync x1
        // Generated implementations: 2, 1488 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<SubmissionEntryRequestResultData> TryEntrySubmissionAsync(MysekaiHousingCompetitionSubmitData submitData)
    {
        // Async MoveNext: 952 bytes, 37 blocks, 10 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData.LoadOrCreate x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData.SaveToStorage x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.CurrentLotterySubmitList.CacheData.UpdateElementByEnteredSubmitOwnerId x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.SubmissionEntryRequestResultData.get_IsSuccess x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetitionSubmitData.get_MysekaiHousingCompetitionId x2
        // Async call: Sekai.Mysekai.MysekaiHousingCompetitionSubmitData.get_MysekaiOwnerUserId x2
        // Async call: Sekai.Service.MysekaiHousingCompetitionEntryService..ctor x1
        // Async call: Sekai.Service.MysekaiHousingCompetitionEntryService.ExecuteAsync x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Generated implementations: 2, 1044 bytes total.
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

    public UniTask<LotteryResultRefreshResultType> TryRefreshAsync()
    {
        // Async MoveNext: 792 bytes, 38 blocks, 14 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.TryRefreshAsync x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionViewData.SetSelectedLotteryResultIndex x1
        // Generated implementations: 2, 884 bytes total.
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

    public UniTask WaitUntilForceLotteryCooldownIsOverAsync()
    {
        // Async MoveNext: 1000 bytes, 63 blocks, 28 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.WaitUntilForceLotteryCooldownIsOverAsync x1
        // Generated implementations: 2, 1012 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_HasCurrentCompetition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public bool get_IsForcedLotteryCooldown()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.LotteryResult.LotteryResultModel.get_IsForcedLotteryCooldown);

    B2:
        UnresolvedCall();
    }

    public int get_SelectedMysekaiHousingCompetitionId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 31)) != 0) goto B6;
        if (x9 == 0) goto B7;
        // cmp w8, w10
        if (ArmCondition.GE) goto B6;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

}
