// Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView
namespace Sekai.MusicScoreMaker.OutGame.Common;

class MusicScoreInfoView
{
    public MusicScoreInfoView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ApplyDetailInfoMode(CancellationToken ct)
    {
        if (x0 == 0) goto B12;
        MusicScoreMaker.OutGame.MusicScorePreviewInfoView.RefreshContent(/* … */);
        if (x0 == 0) goto B12;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.Refresh(/* … */);
        if (x0 == 0) goto B12;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.Show(/* … */);
        if (x0 == 0) goto B12;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.InitializeInAnimation(/* … */);
        if (x0 == 0) goto B12;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.PlayInAnimationAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfoViewData.IsDetailInfoMode;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        MusicScoreMaker.OutGame.Common.MusicScoreInfoView.RefreshMusicScoreReviewButton(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.RefreshChildMusicScoreInfo);

    B12:
        UnresolvedCall();
    }

    public UniTask ChangeInDetailModeAsync(CancellationToken ct)
    {
        // Async MoveNext: 2368 bytes, 152 blocks, 63 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.PlayChangeInAnimationAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.PlayChangeOutAnimationAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.Refresh x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Generated implementations: 2, 2380 bytes total.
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

    public void ClearDetailInfoMode(bool skipPreviewAnimation = false)
    {
        if (w1 == 0) goto B3;
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.MusicScorePreviewInfoView.RefreshContent(/* … */);
        goto B5;

    B3:
        if (x0 == 0) goto B7;
        MusicScoreMaker.OutGame.MusicScorePreviewInfoView.Refresh(/* … */);

    B5:
        MusicScoreMaker.OutGame.Common.MusicScoreInfoView.RefreshExcludingPreview(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoView.Hide);

    B7:
        UnresolvedCall();
    }

    public void Dispose()
    {
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.Common.MusicScoreReviewButton.Dispose(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B4;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.Dispose(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.Dispose);

    B4:
        UnresolvedCall();
    }

    public UniTask FadeInAsync(float duration = 0.2, CancellationToken ct)
    {
        // Async MoveNext: 664 bytes, 38 blocks, 13 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 676 bytes total.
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

    public void FadeInPreviewOnLoop(float duration, CancellationToken ct)
    {
        if (x0 == 0) goto B2;
        MusicScoreMaker.OutGame.MusicScorePreviewInfoView.FadeInPreviewAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B2:
        UnresolvedCall();
    }

    public UniTask FadeOutAsync(float duration = 0.2, CancellationToken ct)
    {
        // Async MoveNext: 664 bytes, 38 blocks, 13 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.CanvasGroup.set_blocksRaycasts x1
        // Async call: UnityEngine.CanvasGroup.set_interactable x1
        // Generated implementations: 2, 676 bytes total.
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

    public void FadeOutPreviewOnLoop(float duration, CancellationToken ct)
    {
        if (x0 == 0) goto B2;
        MusicScoreMaker.OutGame.MusicScorePreviewInfoView.FadeOutPreviewAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B2:
        UnresolvedCall();
    }

    public void InitializeInAnimation()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoView.InitializeInAnimation);

    B2:
        UnresolvedCall();
    }

    public void OnPause()
    {
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.OnPause(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.OnPause);

    B3:
        UnresolvedCall();
    }

    public void OnResume()
    {
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.ResetAnimatorState(/* … */);
        if (x0 == 0) goto B3;
        MusicScoreMaker.OutGame.MusicScorePreviewInfoView.Refresh(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.RefreshExcludingPreview);

    B3:
        UnresolvedCall();
    }

    public void PlayBookmarkAnimation(bool isBookmarked)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (w20 == 0) goto B7;
        if (x0 == 0) goto B13;
        UnityEngine.Animator.Play(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B7:
        if (x0 == 0) goto B13;
        UnityEngine.Animator.Play(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        // cmp w8, #0
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B13:
        UnresolvedCall();
    }

    public UniTask PlayChangeInAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 960 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoView.PlaySlideInAnimationAsync x1
        // Generated implementations: 2, 972 bytes total.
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

    public UniTask PlayChangeOutAnimationAsync(CancellationToken ct)
    {
        // Async MoveNext: 960 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreDetailInfoView.PlaySlideOutAnimationAsync x1
        // Generated implementations: 2, 972 bytes total.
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

    public UniTask PlayMusicScorePreviewInAnimation(CancellationToken ct)
    {
        // Async MoveNext: 960 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.PlayInAnimationAsync x1
        // Generated implementations: 2, 972 bytes total.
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
        if (x0 == 0) goto B2;
        MusicScoreMaker.OutGame.MusicScorePreviewInfoView.Refresh(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.RefreshExcludingPreview);

    B2:
        UnresolvedCall();
    }

    private void RefreshBookMarkButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (x0 == 0) goto B20;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x8 == 0) goto B20;
        // cmp w9, #1
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B20;
        UI.CustomButton.HideCover(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B12:
        if (x0 == 0) goto B20;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B14:
        if (x0 == 0) goto B20;
        UI.CustomButton.ShowCover(/* … */);

    B16:

    B17:
        if (x0 == 0) goto B20;
        // cmp w8, #0
        UnityEngine.Animator.Play(/* … */);
        if (x0 == 0) goto B20;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B20:
        UnresolvedCall();
    }

    private void RefreshBookMarkButtonText()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        // cmp w8, #0
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B5:
        UnresolvedCall();
    }

    public void RefreshChildMusicScoreInfo()
    {
        if (x0 == 0) goto B12;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfoViewData.IsDetailInfoMode;
        if (w0 == 0) goto B17;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w20, #1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B17:
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void RefreshDecideButton()
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B5:
        UnresolvedCall();
    }

    private void RefreshExcludingPreview()
    {
        if (x0 == 0) goto B18;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.Refresh(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UI.CustomButton.SetActive(/* … */);
        MusicScoreMaker.OutGame.Common.MusicScoreInfoView.RefreshBookMarkButton(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B18;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfoViewData.IsDetailInfoMode;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        MusicScoreMaker.OutGame.Common.MusicScoreInfoView.RefreshMusicScoreReviewButton(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.RefreshChildMusicScoreInfo);

    B18:
        UnresolvedCall();
    }

    public void RefreshLiveMusicDownloadButton()
    {
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    private void RefreshLockButton()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B3:
        UnresolvedCall();
    }

    public void RefreshMusicScoreIdCopyButton()
    {
        if (x0 == 0) goto B4;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfoViewData.IsDetailInfoMode;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        UnresolvedCall();
    }

    public void RefreshMusicScoreReviewButton()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B15;
        _ = MusicScoreMaker.OutGame.Common.MusicScoreInfoViewData.IsDetailInfoMode;
        if (w0 == 0) goto B20;
        if (x8 == 0) goto B15;
        goto B21;

    B20:
        if (x8 == 0) goto B15;

    B21:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B15;
        MusicScoreMaker.OutGame.Common.MusicScoreReviewButton.Setup(/* … */);
        if ((w24 & (1UL << 0)) == 0) goto B25;
        if (x0 == 0) goto B15;
        MusicScoreMaker.OutGame.Common.MusicScoreReviewButton.HideAsync(/* … */);
        goto B27;

    B25:
        if (x0 == 0) goto B15;
        MusicScoreMaker.OutGame.Common.MusicScoreReviewButton.ShowAsync(/* … */);

    B27:
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B15:
        UnresolvedCall();
    }

    public void RefreshPreview()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.Refresh);

    B2:
        UnresolvedCall();
    }

    public UniTask RefreshPreviewAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 960 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.RefreshPreviewAsync x1
        // Generated implementations: 2, 972 bytes total.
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

    public void RefreshPreviewContent()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.RefreshContent);

    B2:
        UnresolvedCall();
    }

    public void SetPreviewAlpha(float alpha)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.SetPreviewAlpha);

    B2:
        UnresolvedCall();
    }

    public void Setup(MusicScoreInfoViewData viewData, Action onShowsDetailButtonClicked, Action onFinishRefreshAnimation, Action onBookMarkButtonClicked, Action onToCreatorButtonClicked, Action onShowBaseMusicScoreButtonClicked, Action onDecideButtonClicked, Action onLockButtonClicked, Action onDeleteButtonClicked, Action onLiveMusicDownloadButtonClicked, Action onMusicScoreIdCopyButtonClicked, Action onMusicScoreReviewButtonClicked)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x21 == 0) goto B12;
        if (x0 == 0) goto B12;
        MusicScoreMaker.OutGame.MusicScorePreviewInfoView.Setup(/* … */);
        if (x0 == 0) goto B12;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.Setup(/* … */);
        if (x0 == 0) goto B12;
        MusicScoreMaker.OutGame.MusicScoreDetailInfoView.Hide(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        MusicScoreMaker.OutGame.Common.MusicScoreReviewButton.Setup(/* … */);
        if (x0 == 0) goto B12;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        if (x0 == 0) goto B12;
        MusicScoreMaker.OutGame.MusicScorePreviewInfoView.Refresh(/* … */);
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreInfoView.RefreshExcludingPreview);

    B12:
        UnresolvedCall();
    }

    public void ShowReleaseConditionsBalloon(int releaseConditionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);
        if (x0 == 0) goto B6;
        UI.UIPartsReleaseConditionsBalloon.Setup(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Show);

    B6:
        UnresolvedCall();
    }

    public void ShowReviewedBalloon()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.OutGame.Common.MusicScoreReviewButton.ShowReviewedBalloon);

    B5:
        UnresolvedCall();
    }

    public void SyncWithMusicPlayback()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.OutGame.MusicScorePreviewInfoView.SyncWithMusicPlayback);

    B2:
        UnresolvedCall();
    }

}
