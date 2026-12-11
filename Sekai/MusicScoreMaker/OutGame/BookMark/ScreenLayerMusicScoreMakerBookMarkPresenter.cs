// Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter
namespace Sekai.MusicScoreMaker.OutGame.BookMark;

class ScreenLayerMusicScoreMakerBookMarkPresenter
{
    public ScreenLayerMusicScoreMakerBookMarkPresenter()
    {
        TailCall(System.Object..ctor);
    }

    public UniTask ApplyCategoryWithMusicScoreAsync(string musicScoreId, CancellationToken ct)
    {
        // Async MoveNext: 1872 bytes, 121 blocks, 48 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter.get_Category x2
        // Async call: Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkView.SetupCategoryTab x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.OnEnterAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.SetupForCustomInitialContentAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.ContentNavigationData..ctor x2
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Category.Content.MusicScoreInfoBootData..ctor x1
        // Generated implementations: 2, 1884 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ClearBackUIScreenOverride()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        TailCall(Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkView.Dispose);

    B9:
        UnresolvedCall();
    }

    private UniTask ExecuteBackProcessAsync()
    {
        // Async MoveNext: 1120 bytes, 65 blocks, 29 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter.ClearBackUIScreenOverride x1
        // Async call: Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter.OnBackBeforeContentAsync x1
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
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

    public MenuScreenType GetScreenType()
    {
        return Result();
    }

    public bool GetShowingHeader()
    {
        return Result();
    }

    public UniTask HideHeaderAsync(CancellationToken ct)
    {
        // Async MoveNext: 1096 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<bool> OnBackBeforeContentAsync()
    {
        // Async MoveNext: 1004 bytes, 62 blocks, 23 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter.get_Category x2
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.RequestBackAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.get_IsEnableBackContent x1
        // Async call: System.Threading.CancellationToken.get_None x1
        // Generated implementations: 2, 1096 bytes total.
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

    private void OnBackUIScreenOverride(bool _)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        ScreenManager.DisableTapScreen(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public UniTask PauseAsync(CancellationToken ct)
    {
        // Async MoveNext: 1216 bytes, 79 blocks, 36 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter.ClearBackUIScreenOverride x1
        // Async call: Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter.get_Category x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.OnExitAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.ScreenBackground.Dispose x1
        // Generated implementations: 2, 1228 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayInAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 1052 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1064 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ResumeAsync(CancellationToken ct)
    {
        // Async MoveNext: 1188 bytes, 74 blocks, 30 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter.get_Category x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.OnEnterAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.ScreenBackground.Initialize x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(ScreenLayerMusicScoreMakerBookMarkView view)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkView.Setup(/* … */);
        if (x0 == 0) goto B10;
        MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkView.ShowHeaderImmediate(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B10;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public UniTask SetupCategoryAsync(CancellationToken ct)
    {
        // Async MoveNext: 1584 bytes, 106 blocks, 43 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkPresenter.get_Category x2
        // Async call: Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkView.SetupCategoryTab x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.OnEnterAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.SetupAsync x1
        // Generated implementations: 2, 1596 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ShowHeaderAsync(CancellationToken ct)
    {
        // Async MoveNext: 1096 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ShowHeaderImmediate()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkView.ShowHeaderImmediate);

    B2:
        UnresolvedCall();
    }

    private MusicScoreBookMarkCategory get_Category()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
