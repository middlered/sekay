// Sekai.MusicScoreMaker.OutGame.Load.Content.SaveDraftMusicScoreListSelectContentForLoad
namespace Sekai.MusicScoreMaker.OutGame.Load.Content;

class SaveDraftMusicScoreListSelectContentForLoad
{
    public SaveDraftMusicScoreListSelectContentForLoad()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>..ctor);
    }

    private UniTask ExecuteLoadAsync()
    {
        // Async MoveNext: 1624 bytes, 89 blocks, 33 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.GetSelectedMusicScoreDraft x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateMusicScoreMakerDataAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.RequestTransitionToInGame x1
        // Async call: System.String.Concat x1
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationToken.get_None x1
        // Generated implementations: 2, 1636 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnLoad()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    protected override UniTask OnPostBootAsync(CancellationToken ct)
    {
        // Async MoveNext: 1516 bytes, 99 blocks, 42 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.CreateDataAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectView.Refresh x1
        // Generated implementations: 2, 1528 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override UniTask OnPostSetupAsync(CancellationToken ct)
    {
        // Async MoveNext: 1144 bytes, 62 blocks, 26 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.Setup x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectView.Setup x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnSelectedSlotCell(int slotNumber)
    {
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.ApplySelectedSlot(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectView.RefreshSlotSelected);

    B3:
        UnresolvedCall();
    }

}
