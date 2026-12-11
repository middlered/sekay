// Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerCreatePresenter
namespace Sekai.MusicScoreMaker.OutGame.Create;

class ScreenLayerMusicScoreMakerCreatePresenter
{
    public ScreenLayerMusicScoreMakerCreatePresenter()
    {
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        TailCall(Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerCreateView.Dispose);

    B12:
        UnresolvedCall();
    }

    private UniTask ExecuteBackProcessAsync()
    {
        // Async MoveNext: 1160 bytes, 69 blocks, 30 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerCreatePresenter.OnBackBeforeContentAsync x1
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Generated implementations: 2, 1172 bytes total.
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
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public UniTask<bool> OnBackBeforeContentAsync()
    {
        // Async MoveNext: 1004 bytes, 62 blocks, 23 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.RequestBackAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.get_IsEnableBackContent x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerCreatePresenter.get_Category x2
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

    public UniTask PlayInAnimationAsync(CancellationToken ct)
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

    public void Setup(ScreenLayerMusicScoreMakerCreateView view)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (x0 == 0) goto B11;
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerCreateView.Setup(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B11;
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B11;
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    public UniTask SetupCategoryAsync(CancellationToken ct)
    {
        // Async MoveNext: 1560 bytes, 103 blocks, 42 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.OnEnterAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.SetupAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerCreatePresenter.get_Category x2
        // Generated implementations: 2, 1572 bytes total.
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
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public void ShowHeaderImmediate()
    {
        return;
    }

    private MusicScoreCreateCategory get_Category()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
