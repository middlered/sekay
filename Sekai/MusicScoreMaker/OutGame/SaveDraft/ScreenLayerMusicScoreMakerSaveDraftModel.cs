// Sekai.MusicScoreMaker.OutGame.SaveDraft.ScreenLayerMusicScoreMakerSaveDraftModel
namespace Sekai.MusicScoreMaker.OutGame.SaveDraft;

class ScreenLayerMusicScoreMakerSaveDraftModel
{
    public ScreenLayerMusicScoreMakerSaveDraftModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.OutGame.Common.CategoryTabData>(/* … */);
        if (x20 == 0) goto B10;
        if (x22 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B7:
        if (w8 == 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ApplySelectedSlot(int slotNumber)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.ApplySelectedSlot);

    B2:
        UnresolvedCall();
    }

    public void ApplySlotData(IEnumerable<UserCustomMusicScoreDraft> slotData)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.ApplySlotData);

    B2:
        UnresolvedCall();
    }

    public UniTask CreateDataAsync()
    {
        // Async MoveNext: 956 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.CreateDataAsync x1
        // Generated implementations: 2, 968 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UserCustomMusicScoreDraft GetSelectedMusicScoreDraft()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.GetSelectedMusicScoreDraft);

    B2:
        UnresolvedCall();
    }

    public void ResetSelectedSlot()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.ResetSelectedSlot);

    B2:
        UnresolvedCall();
    }

    public void Setup(MusicScoreMakerData musicScoreMakerData, bool isExitOnSave, string baseMusicScoreId, int baseMusicDifficultyId = -1)
    {
        if (x0 == 0) goto B2;
        MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.Setup(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return;

    B2:
        UnresolvedCall();
    }

    public int get_BaseMusicDifficultyId()
    {
        return Result();
    }

    public string get_BaseMusicScoreId()
    {
        return Result();
    }

    public bool get_IsExitOnSave()
    {
        return Result();
    }

    public bool get_IsSelectedSavedSlot()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.get_IsSelectedSavedSlot);

    B2:
        UnresolvedCall();
    }

    public bool get_IsSelectedSlotValid()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.get_IsSelectedSlotValid);

    B2:
        UnresolvedCall();
    }

    public MusicScoreMakerData get_MusicScoreMakerData()
    {
        return Result();
    }

    public int get_SelectedSlotNo()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private void set_BaseMusicDifficultyId(int value)
    {
        return;
    }

    private void set_BaseMusicScoreId(string value)
    {
        TailCall(Unresolved);
    }

    private void set_IsExitOnSave(bool value)
    {
        return;
    }

    private void set_MusicScoreMakerData(MusicScoreMakerData value)
    {
        TailCall(Unresolved);
    }

}
