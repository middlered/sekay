// Sekai.MusicScoreMaker.OutGame.Create.Content.SaveDraftMusicScoreCreateSelect
namespace Sekai.MusicScoreMaker.OutGame.Create.Content;

class SaveDraftMusicScoreCreateSelect
{
    public SaveDraftMusicScoreCreateSelect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.Content.ContentPresenterBase<__Il2CppFullySharedGenericType, object, object, object>..ctor);
    }

    private UniTask ExecuteCreateAsync()
    {
        // Async MoveNext: 2016 bytes, 106 blocks, 38 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetMenuBGMName x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.GetSelectedMusicScoreDraft x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDataFactory.CreateMusicScoreMakerDataAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.RequestTransitionToInGame x1
        // Async call: Sekai.SoundManager.AddUnloadIgnoreSoundBundle x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x1
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationToken.get_None x1
        // Generated implementations: 3, 2212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnDecide()
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreMakerUtility.ExecuteWithPublishLimitConfirmation);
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

    // Generated implementations without a unique parent method: 2.
}
