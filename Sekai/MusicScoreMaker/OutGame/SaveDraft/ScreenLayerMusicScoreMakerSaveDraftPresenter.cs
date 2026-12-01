// Sekai.MusicScoreMaker.OutGame.SaveDraft.ScreenLayerMusicScoreMakerSaveDraftPresenter
namespace Sekai.MusicScoreMaker.OutGame.SaveDraft;

class ScreenLayerMusicScoreMakerSaveDraftPresenter
{
    public ScreenLayerMusicScoreMakerSaveDraftPresenter()
    {
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.SaveDraft.ScreenLayerMusicScoreMakerSaveDraftView.Dispose);

    B2:
        UnresolvedCall();
    }

    private UniTask ExecuteDeleteAsync()
    {
        // Async MoveNext: 1856 bytes, 109 blocks, 44 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.ApplySlotData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectView.Refresh x1
        // Async call: Sekai.UI.GenericTabList<object, object>.Refresh x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.get_None x1
        // Generated implementations: 2, 1868 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ExecuteSaveAsync()
    {
        // Async MoveNext: 2768 bytes, 167 blocks, 65 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.RequestTransitionToOutGame x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.ApplySlotData x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.GetSelectedMusicScoreDraft x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectView.Refresh x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UI.GenericTabList<object, object>.Refresh x1
        // Async call: Sekai.WordingManager.Get x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x2
        // Async call: System.Threading.CancellationToken.get_None x1
        // Generated implementations: 3, 2836 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnDelete()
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

    private void OnSave()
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

    private void OnSelectedSlot(int slotNumber)
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.ApplySelectedSlot(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectView.RefreshSlotSelected);

    B5:
        UnresolvedCall();
    }

    public UniTask RefreshAsync()
    {
        // Async MoveNext: 1164 bytes, 72 blocks, 31 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectView.Refresh x1
        // Async call: Sekai.UI.GenericTabList<object, object>.Refresh x1
        // Generated implementations: 2, 1176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ResetSelectedSlot()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.ResetSelectedSlot(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectView.RefreshSlotSelected);

    B5:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerMusicScoreMakerSaveDraftView view, MusicScoreMakerData musicScoreMakerData, bool isExitOnSave, string baseMusicScoreId, int baseMusicDifficultyId = -1, Action onSaveCompleted, Action<int, UserCustomMusicScoreDraft> onSaveDraftInfoCallback, Action<int> onDraftDeletedCallback)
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
        CallConstructor<MusicScoreMaker.OutGame.SaveDraft.ScreenLayerMusicScoreMakerSaveDraftModel>(/* … */);
        UnresolvedCall();
        if (x28 == 0) goto B7;
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectModel.Setup(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Sekai.MusicScoreMaker.OutGame.SaveDraft.ScreenLayerMusicScoreMakerSaveDraftView.Setup);

    B7:
        UnresolvedCall();
    }

    private UniTask ShowConnectionErrorDialogAsync()
    {
        // Async MoveNext: 1300 bytes, 70 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1348 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
