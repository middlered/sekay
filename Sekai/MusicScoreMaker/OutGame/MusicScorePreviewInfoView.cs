// Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView
namespace Sekai.MusicScoreMaker.OutGame;

class MusicScorePreviewInfoView
{
    public MusicScorePreviewInfoView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B3;
        UI.UITextureLoader.Unload(/* … */);
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.MusicScoreTagsView.Dispose(/* … */);
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
    }

    public UniTask FadeInPreviewAsync(float duration, CancellationToken ct)
    {
        // Async MoveNext: 956 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.DOTweenAnimation.DOTweenAnimationUtility.FadeInAsync x1
        // Generated implementations: 2, 968 bytes total.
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

    public UniTask FadeOutPreviewAsync(float duration, CancellationToken ct)
    {
        // Async MoveNext: 956 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.DOTweenAnimation.DOTweenAnimationUtility.FadeOutAsync x1
        // Generated implementations: 2, 968 bytes total.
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

    private Color GetDecorationColor(MusicDifficulty difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        ColorUtility.GetDifficultyColor(/* … */);
        return Result();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        return Result();
    }

    private void LoadJacket()
    {
        if (x0 == 0) goto B7;
        UI.UITextureLoader.Unload(/* … */);
        if (x0 == 0) goto B7;
        _ = MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.ShowsMusicJacket;
        if (w0 == 0) goto B6;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.UITextureLoader.LoadSync);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnFinishRefreshAnimation()
    {
        if (x0 == 0) goto B4;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x8 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void OnPause()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UITextureLoader.Unload);

    B2:
        UnresolvedCall();
    }

    public void OnResume()
    {
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.Refresh);
    }

    public UniTask PlayInAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 972 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Generated implementations: 2, 984 bytes total.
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

    private UniTask PlayMusicTitleAnimationAsync(string title, CancellationToken cancellationToken)
    {
        // Async MoveNext: 2232 bytes, 140 blocks, 54 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.UI.CustomTextMesh.SetText x2
        // Async call: Sekai.UI.UIPartsMarquee.Init x1
        // Async call: Sekai.UI.UIPartsMarquee.set_EnableMarquee x1
        // Async call: System.String.Concat x1
        // Async call: System.String.Substring x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 2, 2244 bytes total.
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

    private void PlayRefreshAnimation(string headerTitle, MusicScorePreviewInfoView.RefreshDirectionType refreshDirection)
    {
        // cmp w2, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B9;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B9;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x8 == 0) goto B8;
        TailJumpIndirect(x2);

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private UniTask PlayRefreshAnimationAsync(string headerTitle)
    {
        // Async MoveNext: 2512 bytes, 185 blocks, 69 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.DOTweenAnimation.DOTweenAnimationUtility.FadeInAsync x1
        // Async call: Sekai.DOTweenAnimation.DOTweenAnimationUtility.FadeOutAsync x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.OnFinishRefreshAnimation x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.PlayMusicTitleAnimationAsync x1
        // Async call: Sekai.UI.UIPartsMarquee.set_EnableMarquee x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Async call: UnityEngine.CanvasGroup.set_alpha x2
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 2, 2524 bytes total.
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

    public void Refresh()
    {
        if (x23 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        goto B5;

    B3:
        ColorUtility.GetDifficultyColor(/* … */);

    B4:
        Extensions.GraphicExtensions.SetColorKeepAlpha(/* … */);
        // cmp x24, x8
        if (ArmCondition.GE) goto B14;

    B5:
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w22 == 0) goto B11;
        if (w8 != 0) goto B3;
        UnresolvedCall();
        goto B3;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        goto B4;

    B14:
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        MusicScoreMaker.OutGame.MusicScoreTagsView.Setup(/* … */);
        MusicScoreMaker.OutGame.MusicScorePreviewInfoView.RefreshContent(/* … */);
        if (x0 == 0) goto B24;
        _ = MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.HeaderMusicTitle;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.PlayRefreshAnimation);

    B24:
        UnresolvedCall();
    }

    public void RefreshContent()
    {
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        _ = MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.ShowsMusicJacket;
        if (x20 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        MusicScoreMaker.OutGame.MusicScorePreviewInfoView.LoadJacket(/* … */);
        if (x0 == 0) goto B15;
        _ = MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.ShowsMusicTitle;
        if (x20 == 0) goto B15;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.ShowsMusicArtistName;
        if (x20 == 0) goto B15;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.ShowsComment;
        if (x20 == 0) goto B15;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.ShowTag;
        if (x20 == 0) goto B15;
        MusicScoreMaker.OutGame.MusicScoreTagsView.SetActive(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        _ = MusicScoreMaker.OutGame.MusicScorePreviewInfoViewData.ShowDetailButton;
        if (x20 == 0) goto B15;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        UnresolvedCall();
    }

    public UniTask RefreshPreviewAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1964 bytes, 125 blocks, 53 conditional branches.
        // Async call: Sekai.DOTweenAnimation.DOTweenAnimationUtility.FadeInAsync x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController.Initialize x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController.SetActivePreview x2
        // Async call: Sekai.MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetTicksFromTime x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Generated implementations: 2, 1976 bytes total.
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

    public void SetPreviewAlpha(float alpha)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    public void Setup(MusicScorePreviewInfoViewData data, Action onFinishRefreshAnimation, Action onShowsDetailButtonClicked)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void SyncWithMusicPlayback()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.Ingame.Controllers.StandaloneMusicScorePreviewController.SyncWithMusicPlayback);

    B3:
        UnresolvedCall();
    }

}
