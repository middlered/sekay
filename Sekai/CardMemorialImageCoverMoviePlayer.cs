// Sekai.CardMemorialImageCoverMoviePlayer
namespace Sekai;

class CardMemorialImageCoverMoviePlayer
{
    private CardMemorialImageCoverMoviePlayer(CardMemorialImageCoverMoviePlayer.CoverImageType coverImageType, float fadeDuration, bool syncSpriteSize)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public CardMemorialImageCoverMoviePlayer(CustomImage image, float fadeDuration = 0.25, bool syncSpriteSize = true)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public CardMemorialImageCoverMoviePlayer(CustomRawImage rawImage, float fadeDuration = 0.25)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private int BeginPlayRequest(CancellationToken ct, out CancellationToken requestCt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x23 == 0) goto B4;
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        CardMemorialImageCoverMoviePlayer.DisposePlayRequestCtsDeferred(/* … */);

    B4:
        UnresolvedCall();
        if (x0 == 0) goto B10;
        if (w8 == 0) goto B11;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        System.Threading.CancellationTokenSource.CreateLinkedTokenSource(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B10;
        _ = System.Threading.CancellationTokenSource.Token;
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private void CancelPlayRequest()
    {
        UnresolvedCall();
        if (x19 == 0) goto B2;
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        TailCall(Sekai.CardMemorialImageCoverMoviePlayer.DisposePlayRequestCtsDeferred);

    B2:
        return;
    }

    public void DeactivateMovie()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        LoopMoviePlayer.Deactivate(/* … */);
        return;

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogError);

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    public void Detach()
    {
        return;
    }

    public void DetachAndRestoreCover()
    {
        UnresolvedCall();
        if (x20 == 0) goto B2;
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        CardMemorialImageCoverMoviePlayer.DisposePlayRequestCtsDeferred(/* … */);

    B2:
        TailCall(Sekai.CardMemorialImageCoverMoviePlayer.RestoreCoverImageAlpha);
    }

    public UniTask DisposeMovieAsync()
    {
        // Async MoveNext: 1192 bytes, 75 blocks, 33 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.LoopMoviePlayer.DisposeAsync x1
        // Generated implementations: 2, 1204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void DisposePlayRequestCtsDeferred(CancellationTokenSource cts)
    {
        // Generated implementations: 1, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Cysharp.Threading.Tasks.UniTask.Void);

    B6:
        UnresolvedCall();
    }

    private UniTask FadeCoverGraphicAsync(float targetAlpha, bool enableBeforeFade, CancellationToken ct)
    {
        // Async MoveNext: 1260 bytes, 76 blocks, 30 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.TryGetCoverGraphic x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Generated implementations: 2, 1272 bytes total.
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

    private UniTask FadeInImageAsync(CancellationToken ct)
    {
        // Async MoveNext: 948 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.FadeCoverGraphicAsync x1
        // Generated implementations: 2, 960 bytes total.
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

    private UniTask FadeOutCoverImageAsync(CancellationToken ct)
    {
        // Async MoveNext: 948 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.FadeCoverGraphicAsync x1
        // Generated implementations: 2, 960 bytes total.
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

    private UniTask FadeToCoverImageAsync()
    {
        // Async MoveNext: 1356 bytes, 83 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x2
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.FadeInImageAsync x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.RestoreCoverImageAlpha x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.TryGetCoverGraphic x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.get_AttachedCriMoviePlayer x3
        // Async call: Sekai.LoopMoviePlayer.FadeOut x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1368 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask HideAsync()
    {
        // Async MoveNext: 2328 bytes, 141 blocks, 60 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.CancelPlayRequest x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.FadeToCoverImageAsync x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw x1
        // Generated implementations: 2, 2340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void HideCoverImageImmediate()
    {
        CardMemorialImageCoverMoviePlayer.TryGetCoverGraphic(/* … */);
        if (w0 == 0) goto B4;
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        CallIndirect(x9);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void HideMovie()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.LoopMoviePlayer.Hide);

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogError);

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    private bool IsCurrentPlayRequest(int requestId)
    {
        // cmp w8, w1
        return Result();
    }

    public bool IsCurrentPlayer(CriMoviePlayer criMoviePlayer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.Object.op_Equality);

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(UnityEngine.Object.op_Equality);
    }

    public bool IsPlayRequestInProgress(CancellationToken requestCt)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x9 == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B6:
        return Result();

    B7:
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B9:
        if (w8 == 0) goto B14;
        _ = System.Threading.CancellationToken.CanBeCanceled;
        if (w0 == 0) goto B15;

    B11:
        if (w8 == 0) goto B16;
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if ((w0 & (1UL << 0)) == 0) goto B17;

    B13:
        return Result();

    B14:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.CanBeCanceled;
        if (w0 != 0) goto B11;

    B15:
        return Result();

    B16:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        System.Threading.CancellationToken.op_Inequality(/* … */);
        return Result();
    }

    private bool IsSameBinding(CustomImage image)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        return Result();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(UnityEngine.Object.op_Equality);
    }

    public void Play(CardMemorialMoviePlayerData movieData, CancellationToken ct)
    {
        // Generated implementations: 1, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x9 == 0) goto B10;
        if (w8 == 0) goto B11;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B8:
        CardMemorialImageCoverMoviePlayer.IsPlayRequestInProgress(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;

    B9:
        return;

    B10:
        if (w8 != 0) goto B7;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B12:
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B14:
        if (w8 == 0) goto B37;

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        TailCall(CP.LogUtility.LogError);

    B20:
        if (x0 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        _ = LoopMoviePlayer.CurrentLoadStatus;
        // cmp w0, #2
        if (ArmCondition.NE) goto B28;
        if (x0 == 0) goto B39;
        _ = LoopMoviePlayer.IsMoviePlaying;
        if (w0 == 0) goto B28;
        CardMemorialImageCoverMoviePlayer.ReattachPlaying(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B28:
        CardMemorialImageCoverMoviePlayer.RestoreCoverImageAlpha(/* … */);
        CardMemorialImageCoverMoviePlayer.DeactivateMovie(/* … */);
        CardMemorialImageCoverMoviePlayer.ResetForReplay(/* … */);
        CardMemorialImageCoverMoviePlayer.PlayAsync(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x21 != 0) goto B34;
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B39:
        UnresolvedCall();
    }

    public UniTask PlayAsync(CardMemorialMoviePlayerData movieData, CancellationToken ct)
    {
        // Async MoveNext: 5940 bytes, 376 blocks, 185 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x1
        // Async call: Sekai.AssetManager.Dispose x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.BeginPlayRequest x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.DeactivateMovie x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.FadeOutCoverImageAsync x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.IsCurrentPlayRequest x2
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.RestoreCoverImageAlpha x3
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.ShouldSyncClipRect x1
        // Async call: Sekai.CardMemorialUtility.TryLoadLoopStartFrameAsync x1
        // Async call: Sekai.CriMoviePlayer.PauseAtFrameAsync x1
        // Async call: Sekai.CriMoviePlayer.SetClipRect x1
        // Async call: Sekai.CriMoviePlayer.SetupRenderTexture x1
        // Async call: Sekai.LoopMoviePlayer.DisposeAsync x1
        // Async call: Sekai.LoopMoviePlayer.Load x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Format x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x4
        // Generated implementations: 2, 5952 bytes total.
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

    private void ReattachPlaying()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        CardMemorialImageCoverMoviePlayer.TryGetCoverGraphic(/* … */);
        if (w0 == 0) goto B7;
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        if (x0 == 0) goto B20;
        CallIndirect(x9);

    B7:
        return;

    B8:
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B10:
        if (w8 == 0) goto B18;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(CP.LogUtility.LogError);

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B20:
        UnresolvedCall();
        goto B27;
        // cmp w1, #1
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);
        return;

    B26:
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RebindCover(CustomImage image)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B7;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        CardMemorialImageCoverMoviePlayer.RestoreCoverImageAlpha(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void ResetForReplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        return;

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogError);

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    private void RestoreCoverImageAlpha()
    {
        CardMemorialImageCoverMoviePlayer.TryGetCoverGraphic(/* … */);
        if (w0 == 0) goto B5;
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        CallIndirect(x9);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private UniTask ResumeLoopAsync(CancellationToken ct)
    {
        // Async MoveNext: 1372 bytes, 78 blocks, 33 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.BeginPlayRequest x1
        // Generated implementations: 2, 1384 bytes total.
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

    public void SetMoviePlayer(CriMoviePlayer criMoviePlayer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<LoopMoviePlayer>(/* … */);
        TailCall(Unresolved);
    }

    public void SetMovieSize(Vector2 size)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B22;
        if (w8 != 0) goto B5;

    B4:
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B31;
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B9:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B11:
        // fcmp s9, #0.0
        if (ArmCondition.LS) goto B24;
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B24;
        if (x19 == 0) goto B50;
        _ = CriMoviePlayer.Transform;
        if (x0 == 0) goto B50;
        _ = UnityEngine.RectTransform.anchorMin;
        _ = UnityEngine.RectTransform.anchorMax;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B39;
        if (x8 == 0) goto B45;
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B47;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B48;

    B20:
        if (w8 == 0) goto B49;

    B21:
        goto B30;

    B22:
        if (w8 != 0) goto B5;
        goto B4;

    B24:
        if (x8 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B41;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B42;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B28:
        if (w8 == 0) goto B44;

    B29:

    B30:
        goto B38;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B32:
        if (w8 == 0) goto B9;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:

    B38:
        TailCall(CP.LogUtility.LogError);

    B39:
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B41:
        if (w8 == 0) goto B27;

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B44:
        UnresolvedCall();
        goto B29;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B46:
        if (w8 == 0) goto B19;

    B47:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B48:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B49:
        UnresolvedCall();
        goto B21;

    B50:
        UnresolvedCall();
    }

    private bool ShouldSyncClipRect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (w8 == 0) goto B5;

    B4:
        return Result();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.op_Equality(/* … */);
        return Result();
    }

    public void ShowMovie()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.LoopMoviePlayer.Activate);

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogError);

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    public UniTask StopAsync()
    {
        // Async MoveNext: 2224 bytes, 141 blocks, 60 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.CancelPlayRequest x1
        // Async call: Sekai.CardMemorialImageCoverMoviePlayer.FadeToCoverImageAsync x1
        // Async call: Sekai.LoopMoviePlayer.DisposeAsync x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw x1
        // Generated implementations: 2, 2236 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void StretchMovieToParent(RectTransform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.LoopMoviePlayer.StretchToParent);

    B4:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogError);

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    private bool TryGetCoverGraphic(out Graphic coverGraphic)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        goto B6;

    B5:

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(UnityEngine.Object.op_Inequality);

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;
    }

    public void UnbindCover()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private CriMoviePlayer get_AttachedCriMoviePlayer()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

    public bool get_CanReattachPlaying()
    {
        if (x0 == 0) goto B5;
        // cmp w9, #1
        if (ArmCondition.NE) goto B5;
        _ = LoopMoviePlayer.CurrentLoadStatus;
        // cmp w0, #2
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B6;
        TailCall(Sekai.LoopMoviePlayer.get_IsMoviePlaying);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private float get_FadeDuration()
    {
        return Result();
    }

    public bool get_HasMoviePlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B5;
        if (w8 == 0) goto B6;

    B4:
        TailCall(UnityEngine.Object.op_Inequality);

    B5:
        if (w8 != 0) goto B4;

    B6:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public bool get_IsPlaying()
    {
        return Result();
    }

    public Action get_OnMovieLoaded()
    {
        return Result();
    }

    private void set_IsPlaying(bool value)
    {
        return;
    }

    public void set_OnMovieLoaded(Action value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 2.
}
