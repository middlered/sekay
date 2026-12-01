// Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerBookMarkForCreatePresenter
namespace Sekai.MusicScoreMaker.OutGame.Create;

class ScreenLayerMusicScoreMakerBookMarkForCreatePresenter
{
    public ScreenLayerMusicScoreMakerBookMarkForCreatePresenter()
    {
        TailCall(System.Object..ctor);
    }

    private void ClearBackUIScreenOverride()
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
        MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerBookMarkForCreatePresenter.ClearBackUIScreenOverride(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.ScreenBackground.Dispose);

    B5:
        UnresolvedCall();
    }

    private UniTask ExecuteBackProcessAsync()
    {
        // Async MoveNext: 1160 bytes, 69 blocks, 30 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerBookMarkForCreatePresenter.OnBackBeforeContentAsync x1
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
        // Async MoveNext: 1008 bytes, 65 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.RequestBackAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.get_IsEnableBackContent x1
        // Async call: System.Threading.CancellationToken.get_None x1
        // Generated implementations: 2, 1100 bytes total.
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
        // Async MoveNext: 1024 bytes, 70 blocks, 29 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.OnExitAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.ScreenBackground.Dispose x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerBookMarkForCreatePresenter.ClearBackUIScreenOverride x1
        // Generated implementations: 2, 1036 bytes total.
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
        // Async MoveNext: 1196 bytes, 76 blocks, 31 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.OnEnterAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.ScreenBackground.Initialize x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1208 bytes total.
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

    public void Setup(ScreenLayerMusicScoreMakerBookMarkForCreateView view)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        MusicScoreMaker.OutGame.Common.ScreenBackground.Initialize(/* … */);
        if (x8 == 0) goto B10;
        Extensions.CanvasGroupExtensions.ShowImmediate(/* … */);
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
        // Async MoveNext: 1600 bytes, 110 blocks, 45 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.OnEnterAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.Category.CategoryPresenterBase.SetupAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Create.ScreenLayerMusicScoreMakerBookMarkForCreateView.SetupCategoryTab x1
        // Generated implementations: 2, 1612 bytes total.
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
        if (x8 == 0) goto B2;
        TailCall(Sekai.Extensions.CanvasGroupExtensions.ShowImmediate);

    B2:
        UnresolvedCall();
    }

    private BookMarkForCreateCategory get_Category()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
