// Sekai.MusicScoreMaker.OutGame.SaveDraft.ScreenLayerMusicScoreMakerSaveDraftView
namespace Sekai.MusicScoreMaker.OutGame.SaveDraft;

class ScreenLayerMusicScoreMakerSaveDraftView
{
    public ScreenLayerMusicScoreMakerSaveDraftView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UI.GenericTabList<object, object>.Dispose(/* … */);
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B6:
        UnresolvedCall();
    }

    public void Refresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UI.GenericTabList<object, object>.Refresh(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectView.Refresh);

    B5:
        UnresolvedCall();
    }

    public void RefreshSlotSelected()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectView.RefreshSlotSelected);

    B2:
        UnresolvedCall();
    }

    public void Setup(SaveDraftScreenViewData viewData, Action<int> onSelectedSlot, Action onSave, Action onDelete)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x23 == 0) goto B10;
        if (x0 == 0) goto B10;
        MusicScoreMaker.OutGame.Common.Content.ContentViewBase<object>.ApplyViewData(/* … */);
        if (x0 == 0) goto B10;
        UI.GenericTabList<object, object>.Setup(/* … */);
        if (x0 == 0) goto B10;
        MusicScoreMaker.OutGame.Created.Content.SaveDraftMusicScoreListSelectView.Setup(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B10;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B10:
        UnresolvedCall();
    }

}
