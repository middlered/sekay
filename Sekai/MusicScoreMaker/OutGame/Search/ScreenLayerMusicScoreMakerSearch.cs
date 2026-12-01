// Sekai.MusicScoreMaker.OutGame.Search.ScreenLayerMusicScoreMakerSearch
namespace Sekai.MusicScoreMaker.OutGame.Search;

class ScreenLayerMusicScoreMakerSearch
{
    public ScreenLayerMusicScoreMakerSearch()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private UniTask InitComponentAsync()
    {
        // Async MoveNext: 2852 bytes, 201 blocks, 81 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.ApplyCategoryAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.ApplyCategoryWithMusicScoreAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.PlayInAnimationAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.ResumeAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.SetupCategoryTab x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.ForceBackUIScreen x1
        // Async call: Sekai.ScreenManager.GetPrevUIScreenType x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x4
        // Generated implementations: 2, 2864 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B19;

    B5:
        UnresolvedCall();

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0xbb9
        if (ArmCondition.NE) goto B13;
        ScreenLayer.ShowComponentRoot(/* … */);

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B21;
        ScreenManager.DisableTapScreen(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B19:
        UnresolvedCall();
        goto B6;

    B20:
        UnresolvedCall();
        goto B37;

    B21:
        UnresolvedCall();
        goto B37;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CP.LogUtility.LogException(/* … */);
        ScreenLayer.ScreenBootDone(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B38;
        ScreenManager.BackUIScreen(/* … */);
        return;

    B36:
        UnresolvedCall();
        UnresolvedCall();

    B37:

    B38:
        UnresolvedCall();
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if (x8 == 0) goto B2;
        MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.Dispose(/* … */);

    B2:
        TailCall(Unresolved);
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B3;
        MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.Dispose(/* … */);

    B3:
        TailCall(Unresolved);

    B4:
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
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

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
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
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (x0 == 0) goto B12;
        MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.OnWillExit(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private UniTaskVoid PauseAndExitAsync()
    {
        // Async MoveNext: 1364 bytes, 78 blocks, 30 conditional branches.
        // Async call: Sekai.ScreenLayer.ScreenWillExitDone x2
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 2, 1376 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private UniTask SetupPresenterAsync()
    {
        // Async MoveNext: 1312 bytes, 80 blocks, 34 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.Dispose x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.Presenter.ScreenLayerMusicScoreMakerSearchPresenter.SetupAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.ScreenLayerMusicScoreMakerSearch.get_IsForwardInsert x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Search.ScreenLayerMusicScoreMakerSearch.get_IsFromTop x1
        // Async call: Sekai.ScreenLayer.ScreenBootDone x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x2
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 2, 1324 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool get_IsForwardInsert()
    {
        // cmp w8, #0
        return Result();
    }

    private bool get_IsFromTop()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0xbb9
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
