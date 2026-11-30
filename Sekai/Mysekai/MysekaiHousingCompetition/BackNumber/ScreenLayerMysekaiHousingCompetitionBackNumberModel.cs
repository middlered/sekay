// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.ScreenLayerMysekaiHousingCompetitionBackNumberModel
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber;

class ScreenLayerMysekaiHousingCompetitionBackNumberModel
{
    public ScreenLayerMysekaiHousingCompetitionBackNumberModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.BackNumber.BackNumberTopModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public EntryRequestData CreateEntryRequestData(SubmitId submitId)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListModel.CreateEntryRequestData);

    B2:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        AssetManager.DisposeImmediate(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public UniTask<SubmissionGetRequestResultData> ExecuteSearchSubmitAsync(string submitId)
    {
        // Async MoveNext: 824 bytes, 25 blocks, 8 conditional branches.
        // Async call: Sekai.Service.GetMysekaiHousingCompetitionSubmitService..ctor x1
        // Async call: Sekai.Service.GetMysekaiHousingCompetitionSubmitService.ExecuteAsync x1
        // Generated implementations: 2, 916 bytes total.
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

    public BackNumberViewData GetViewData()
    {
        return Result();
    }

    public UniTask RefreshAsync()
    {
        // Async MoveNext: 1920 bytes, 112 blocks, 50 conditional branches.
        // Async call: System.ArgumentOutOfRangeException..ctor x1
        // Generated implementations: 2, 1932 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetDisplayType(BackNumberDisplayType displayType)
    {
        return;
    }

    public void SetMysekaiHousingCompetitionId(int value)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void SetSubmitEntryData(SubmitEntryData submitEntryData)
    {
        TailCall(Unresolved);
    }

    public UniTask SetupAsync()
    {
        // Async MoveNext: 1120 bytes, 65 blocks, 29 conditional branches.
        // Generated implementations: 2, 1132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<SubmissionEntryRequestResultData> TryEntrySubmissionAsync(EntryRequestData entryRequestData)
    {
        // Async MoveNext: 768 bytes, 28 blocks, 9 conditional branches.
        // Async call: Sekai.Service.MysekaiHousingCompetitionEntryService..ctor x1
        // Async call: Sekai.Service.MysekaiHousingCompetitionEntryService.ExecuteAsync x1
        // Generated implementations: 2, 860 bytes total.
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

    public void UpdateSelectedYear(int value)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public int get_SelectedMysekaiHousingCompetitionId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_SelectedYearIndex()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public SubmitEntryData get_SubmitEntryData()
    {
        return Result();
    }

    private void set_SubmitEntryData(SubmitEntryData value)
    {
        TailCall(Unresolved);
    }

}
