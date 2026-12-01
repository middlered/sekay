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
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListModel.CreateEntryRequestData);

    B5:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListModel.Dispose(/* … */);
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

    public BackNumberViewData GetViewData()
    {
        return Result();
    }

    public UniTask RefreshAsync()
    {
        // Async MoveNext: 1740 bytes, 106 blocks, 45 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.List.BackNumberListModel.RefreshAsync x1
        // Async call: System.ArgumentOutOfRangeException..ctor x1
        // Generated implementations: 2, 1752 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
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
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetSubmitEntryData(SubmitEntryData submitEntryData)
    {
        TailCall(Unresolved);
    }

    public UniTask SetupAsync()
    {
        // Async MoveNext: 1072 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1084 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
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
        if (x8 == 0) goto B5;
        return Result();

    B5:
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
