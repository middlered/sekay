// Sekai.HomeMemberIllustView
namespace Sekai;

class HomeMemberIllustView
{
    public HomeMemberIllustView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AdjustIllustUvRectCover()
    {
        TailCall(Sekai.HomeMemberIllustView.ApplyCoverUvRect);
    }

    private void AdjustMovieUvRectCover()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        return;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        if (x8 == 0) goto B13;
        TailCall(Sekai.HomeMemberIllustView.ApplyCoverUvRect);

    B13:
        UnresolvedCall();
    }

    private static void ApplyCoverUvRect(RawImage rawImage)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B6:
        if (x19 == 0) goto B20;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B19;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B11:
        UnityEngine.UI.RawImage.set_uvRect(/* … */);
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B20;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s2, #0.0
        if (ArmCondition.LS) goto B19;
        // fcmp s3, #0.0
        if (ArmCondition.LS) goto B19;
        if (x20 == 0) goto B20;
        CallIndirect(x9);
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        // fcmp s0, s1
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.MI) goto B19;
        // fcmp s8, s10
        TailCall(UnityEngine.UI.RawImage.set_uvRect);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void BindCallbacks()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B8:
        UnresolvedCall();
    }

    public UniTask CancelSwipeChangeAndWaitAsync()
    {
        // Async MoveNext: 1404 bytes, 75 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 3, 1432 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ChangeSlotAsync(bool isForward, CancellationToken ct)
    {
        // Async MoveNext: 3320 bytes, 193 blocks, 83 conditional branches.
        // Async call: Sekai.HomeMemberIllustView.PreloadMemorialMovieAsync x1
        // Generated implementations: 2, 3332 bytes total.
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

    private void ChangeSlotWithTransition(bool isForward)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.GE) goto B10;

    B8:
        return;

    B9:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.LT) goto B8;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (w19 == 0) goto B19;
        if (x21 == 0) goto B47;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B26;

    B19:
        if (x21 == 0) goto B47;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B28;

    B25:

    B26:
        CallIndirect(x8);
        goto B36;

    B27:

    B28:
        CallIndirect(x8);
        if (x22 == 0) goto B47;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);

    B36:
        HomeMemberIllustView.SaveCurrentSlotNo(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        SoundManager.PlaySEOneShot(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        UnresolvedCall();
        _ = UnityEngine.MonoBehaviour.destroyCancellationToken;
        if (x21 == 0) goto B47;
        if (w8 == 0) goto B48;
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        System.Threading.CancellationTokenSource.CreateLinkedTokenSource(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B47;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
    }

    private void CleanupSlotCrossFadeOverlay()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B3:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private CardMemorialMoviePlayerData CreateCurrentMoviePlayerData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B12;
        goto B37;

    B9:

    B10:
        return Result();

    B11:
        CallIndirect(x8);
        if (w0 == 0) goto B37;

    B12:
        if ((w22 & (1UL << 31)) != 0) goto B37;
        if (x20 == 0) goto B38;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.GE) goto B37;
        goto B21;

    B20:
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.GE) goto B37;

    B21:
        if (x20 == 0) goto B38;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B29;
        goto B38;

    B28:
        CallIndirect(x8);
        if (x0 == 0) goto B38;

    B29:
        // cmp w8, #1
        if (ArmCondition.NE) goto B37;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B10;
        HomeMemberIllustView.HasMemorialMovie(/* … */);
        if (w0 == 0) goto B37;
        UnresolvedCall();
        CallConstructor<CardMemorialMovieDataCreator>(/* … */);
        if (x20 == 0) goto B38;
        CardMemorialMovieDataCreator.Create(/* … */);
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B37;
        return Result();

    B37:
        return Result();

    B38:
        UnresolvedCall();
    }

    private void CreateStandbyMoviePlayer()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Transform.parent;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x21 == 0) goto B22;
        UnityEngine.Object.set_name(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        if (x19 == 0) goto B22;
        TailCall(UnityEngine.Transform.SetSiblingIndex);

    B22:
        UnresolvedCall();
    }

    private UniTask CrossFadeFromIllustAsync(bool moviePreloaded, CancellationToken ct)
    {
        // Async MoveNext: 3544 bytes, 210 blocks, 88 conditional branches.
        // Async call: Sekai.HomeMemberIllustView.CleanupSlotCrossFadeOverlay x1
        // Async call: Sekai.HomeMemberIllustView.LoadCurrentIllustAsync x1
        // Async call: Sekai.HomeMemberIllustView.StartMemorialMovieImmediateAsync x1
        // Async call: Sekai.HomeMemberIllustView.TryShowSlotCrossFadeOverlay x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 3556 bytes total.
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

    private UniTask CrossFadeFromLiveMovieAsync(bool moviePreloaded, CancellationToken ct)
    {
        // Async MoveNext: 5068 bytes, 296 blocks, 124 conditional branches.
        // Async call: Sekai.HomeMemberIllustView.LoadCurrentIllustAsync x1
        // Async call: Sekai.HomeMemberIllustView.StartMemorialMovieImmediateAsync x2
        // Async call: Sekai.HomeMemberIllustView.TryPromoteStandbyMoviePlayer x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 5080 bytes total.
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

    public void DiscardPreloadedMovieData()
    {
        TailCall(Unresolved);
    }

    private static UniTask DisposeMoviePlayerAsync(CriMoviePlayer player)
    {
        // Async MoveNext: 940 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.CriMoviePlayer.DisposeAsync x1
        // Generated implementations: 2, 952 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void DisposePreparedResources()
    {
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.Dispose(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private CanvasGroup EnsureContentCanvasGroup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B11:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    public void EnsureIllustVisible()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void EnsureRectMask()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B11:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        return;

    B13:
        UnresolvedCall();
    }

    public UniTask FadeContentAlphaAsync(float to, float duration, CancellationToken ct)
    {
        // Async MoveNext: 1252 bytes, 68 blocks, 26 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.HomeMemberIllustView.EnsureContentCanvasGroup x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Generated implementations: 2, 1264 bytes total.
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

    public UniTask FadeOutAndStopMemorialMovieAsync(CancellationToken ct)
    {
        // Async MoveNext: 1668 bytes, 97 blocks, 37 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 1680 bytes total.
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

    private static UniTask FadeOutMovieRenderingAsync(CriMoviePlayer player, CancellationToken ct)
    {
        // Async MoveNext: 1396 bytes, 80 blocks, 30 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1408 bytes total.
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

    private UniTask FadeOutSlotCrossFadeOverlayAsync(CancellationToken ct)
    {
        // Async MoveNext: 1368 bytes, 82 blocks, 31 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1380 bytes total.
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

    public bool HasAnyDisplaySlot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B10;

    B8:
        return Result();

    B9:

    B10:
        CallIndirect(x8);
        // cmp w0, #0
        return Result();
    }

    public bool HasHeldMemorialMovieForCurrentSlot()
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B4;
        HomeMemberIllustView.CreateCurrentMoviePlayerData(/* … */);
        if (x0 == 0) goto B4;
        if (x8 == 0) goto B5;
        TailCall(System.String.op_Equality);

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool HasMemorialMovie(MasterCard masterCard)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B8;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterCardMemorialization(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UserDataManager.GetUserCardMemorialization(/* … */);
        // cmp x0, #0

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private bool HasMovieToRelease()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B8;
        return Result();

    B8:
        if (x8 == 0) goto B10;
        // cmp w8, #0
        return Result();

    B10:
        UnresolvedCall();
    }

    private bool HasMultipleDisplaySlots()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B10;

    B8:
        return Result();

    B9:

    B10:
        CallIndirect(x8);
        // cmp w0, #1
        return Result();
    }

    private bool HasNewerStart(int ownStartSequence)
    {
        if (w1 == 0) goto B2;
        // cmp w8, w1
        return Result();

    B2:
        return Result();
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void HideIllust()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private bool IsIllustDisplayed()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B13;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B9:
        return Result();

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B11:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        // fcmp s3, #0.0
        return Result();

    B13:
        UnresolvedCall();
    }

    private bool IsTapOnForwardSide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = UnityEngine.Screen.width;
        // fcmp s8, s0
        return Result();

    B6:
        return Result();
    }

    public UniTask<bool> LoadCurrentIllustAsync(CancellationToken ct)
    {
        // Async MoveNext: 1068 bytes, 61 blocks, 23 conditional branches.
        // Async call: Sekai.HomeMemberIllustView.LoadIllustAsync x1
        // Generated implementations: 2, 1160 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    private UniTask<bool> LoadIllustAsync(UserHomeCard slot, CancellationToken ct)
    {
        // Async MoveNext: 1352 bytes, 78 blocks, 25 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetMemberStillName x1
        // Async call: Sekai.HomeMemberIllustView.ApplyCoverUvRect x1
        // Async call: Sekai.MasterDataManager.GetMasterCard x1
        // Async call: Sekai.UI.UITextureLoader.LoadAsync x1
        // Async call: Sekai.UI.UITextureLoader.SetLoadOption x1
        // Async call: System.String.op_Equality x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1444 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void LoadSlots()
    {
        // Generated implementations: 2, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        if (x20 == 0) goto B18;
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x21 != 0) goto B17;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B24;

    B18:
        if (x8 == 0) goto B55;
        if ((w8 & (1UL << 0)) == 0) goto B56;

    B20:
        if (w8 == 0) goto B57;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:

    B24:
        if (x19 == 0) goto B54;
        UnresolvedCall();
        if (x21 == 0) goto B54;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.GE) goto B33;

    B31:
        return;

    B32:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.LT) goto B31;

    B33:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B54;
        // cmp w24, #1
        if (ArmCondition.LT) goto B31;
        if (x22 == 0) goto B54;

    B37:
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.LT) goto B44;
        goto B31;

    B43:
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.GE) goto B31;

    B44:
        if (x22 == 0) goto B54;
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B52;
        goto B54;

    B51:
        CallIndirect(x8);
        if (x0 == 0) goto B54;

    B52:
        // cmp w8, w24
        if (ArmCondition.EQ) goto B59;
        if (x22 != 0) goto B37;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B56:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B57:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B59:
        return;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (x1 == 0) goto B4;

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnClickIllustTapArea()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B16;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.GE) goto B13;
        goto B16;

    B12:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.LT) goto B16;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UI.CustomSelectableDefine.PlaySE(/* … */);

    B16:
        HomeMemberIllustView.IsTapOnForwardSide(/* … */);
        if (x8 == 0) goto B18;
        CallIndirect(x9);

    B18:
        TailCall(Sekai.HomeMemberIllustView.ChangeSlotWithTransition);
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        HomeMemberIllustView.CleanupSlotCrossFadeOverlay(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B4:
        if (w8 != 0) goto B9;
        goto B14;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B7:
        if (x0 == 0) goto B15;
        CriMoviePlayer.Deactivate(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B14;

    B9:
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B11:
        if (x0 == 0) goto B15;
        TailCall(Sekai.CriMoviePlayer.Deactivate);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        return;
    }

    public void OnDrag(PointerEventData eventData)
    {
        return;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (x1 == 0) goto B8;
        // fcmp s2, s3
        if (ArmCondition.PL) goto B7;
        HomeMemberIllustView.IsTapOnForwardSide(/* … */);
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        TailCall(Sekai.HomeMemberIllustView.ChangeSlotWithTransition);

    B6:
        return;

    B7:
        // fcmp s0, #0.0
        TailCall(Sekai.HomeMemberIllustView.ChangeSlotWithTransition);

    B8:
        UnresolvedCall();
    }

    public void OnInitializePotentialDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void OnTapIllust()
    {
        HomeMemberIllustView.IsTapOnForwardSide(/* … */);
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        TailCall(Sekai.HomeMemberIllustView.ChangeSlotWithTransition);
    }

    public void ParkUnder(Transform parkingParent)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.parent;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        HomeMemberIllustView.EnsureContentCanvasGroup(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    private static void PlaceMoviePlayerBelow(Transform target, Transform reference)
    {
        if (x1 == 0) goto B5;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        if (x19 == 0) goto B5;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        // cmp w0, w20
        if (ArmCondition.GE) goto B4;
        return;

    B4:
        TailCall(UnityEngine.Transform.SetSiblingIndex);

    B5:
        UnresolvedCall();
    }

    public UniTask PlayCutInAsync(CancellationToken ct, bool isMoviePlaying = false)
    {
        // Async MoveNext: 1236 bytes, 81 blocks, 33 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.UI.UITextureLoader.get_RawImage x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 1248 bytes total.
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

    public UniTask PreloadCurrentIllustAsync(CancellationToken ct)
    {
        // Async MoveNext: 2112 bytes, 125 blocks, 49 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleNames.GetMemberStillName x1
        // Async call: Sekai.AssetManager.Dispose x1
        // Async call: Sekai.AssetManager.LoadAssetBundleAndDownload x1
        // Async call: Sekai.MasterDataManager.GetMasterCard x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.String.op_Equality x1
        // Generated implementations: 4, 2680 bytes total.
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

    public UniTask<bool> PreloadMemorialMovieAsync(CancellationToken ct)
    {
        // Async MoveNext: 2692 bytes, 154 blocks, 55 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownloadWithDependencies x2
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: Sekai.AssetManager.DownloadAssetBundleAsync x1
        // Async call: Sekai.HomeMemberIllustView.CreateCurrentMoviePlayerData x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Generated implementations: 4, 2836 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    public void PrepareCutIn(bool isMoviePlaying = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B7;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B17;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B7:
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B9:
        if (w8 == 0) goto B16;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B11:
        if (x20 == 0) goto B18;
        TailJumpIndirect(x2);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B14:
        if (x0 == 0) goto B18;
        _ = UI.UITextureLoader.RawImage;
        if (w8 != 0) goto B10;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public UniTask<bool> PrepareMemorialMovieFirstFrameAsync(CancellationToken ct)
    {
        // Async MoveNext: 1820 bytes, 99 blocks, 38 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x1
        // Async call: Sekai.HomeMemberIllustView.EnsureContentCanvasGroup x1
        // Async call: Sekai.HomeMemberIllustView.Show x1
        // Async call: Sekai.HomeMemberIllustView.StartMemorialMovieImmediateAsync x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 3, 1920 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    public void RefreshDisplaySlots()
    {
        TailCall(Sekai.HomeMemberIllustView.LoadSlots);
    }

    public void ReleaseHeldMemorialMovie()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B2;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask ReleaseHeldMemorialMovieAsync()
    {
        // Async MoveNext: 1116 bytes, 67 blocks, 28 conditional branches.
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ReleasePreloadedIllustBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.Dispose(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void ResumeHeldMemorialMovie()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B6;
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = System.Threading.CancellationTokenSource.Token;
        LoopMoviePlayer.ResumePausedPlaybackAsync(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B6:
        return;
    }

    public void ReturnFromParking()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        HomeMemberIllustView.EnsureContentCanvasGroup(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        UnityEngine.Transform.SetSiblingIndex(/* … */);
        TailCall(Sekai.HomeMemberIllustView.AdjustMovieUvRectCover);

    B11:
        UnresolvedCall();
    }

    private void SaveCurrentSlotNo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B25;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B10;
        goto B25;

    B9:
        CallIndirect(x8);
        if (w0 == 0) goto B25;

    B10:
        if ((w22 & (1UL << 31)) != 0) goto B25;
        if (x20 == 0) goto B29;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.GE) goto B25;

    B17:
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x21 == 0) goto B29;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B27;
        goto B29;

    B24:
        CallIndirect(x8);
        // cmp w22, w0
        if (ArmCondition.LT) goto B17;

    B25:
        return;

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B29;

    B27:
        if (x20 == 0) goto B29;
        TailCall(Sekai.ApplicationLocalSettings.SaveToStorage);

    B29:
        UnresolvedCall();
    }

    public void SetContentAlpha(float alpha)
    {
        HomeMemberIllustView.EnsureContentCanvasGroup(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x19 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    public void SetOnPress(Action callback)
    {
        TailCall(Unresolved);
    }

    public void SetOnSwipeChanged(Action<bool> callback)
    {
        TailCall(Unresolved);
    }

    public void SetOnTapInteraction(Action callback)
    {
        TailCall(Unresolved);
    }

    public void SetSlotChangeLocked(bool isLocked)
    {
        if (w1 == 0) goto B2;

    B2:
        return;
    }

    public void SetTopPriorityChild(Transform child)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x19 == 0) goto B8;
        TailCall(UnityEngine.Transform.SetAsLastSibling);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return;

    B2:
        HomeMemberIllustView.LoadSlots(/* … */);
        HomeMemberIllustView.BindCallbacks(/* … */);
        TailCall(Sekai.HomeMemberIllustView.CreateStandbyMoviePlayer);
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        HomeMemberIllustView.EnsureContentCanvasGroup(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x19 == 0) goto B3;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B3:
        UnresolvedCall();
    }

    public UniTask<bool> StartMemorialMovieImmediateAsync(CancellationToken ct, bool holdFirstFrame = false, Action<int> onSequenceIssued)
    {
        // Async MoveNext: 5508 bytes, 362 blocks, 127 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.CardMemorialUtility.TryLoadLoopStartFrameAsync x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.HomeMemberIllustView.AdjustMovieUvRectCover x1
        // Async call: Sekai.HomeMemberIllustView.CreateCurrentMoviePlayerData x1
        // Async call: Sekai.LoopMoviePlayer..ctor x1
        // Async call: Sekai.LoopMoviePlayer.Activate x1
        // Async call: Sekai.LoopMoviePlayer.Deactivate x1
        // Async call: Sekai.LoopMoviePlayer.FadeIn x2
        // Async call: Sekai.LoopMoviePlayer.Load x1
        // Async call: Sekai.LoopMoviePlayer.PauseAtFrameAsync x1
        // Async call: Sekai.LoopMoviePlayer.Play x1
        // Async call: Sekai.LoopMoviePlayer.SetupRenderTexture x1
        // Async call: Sekai.LoopMoviePlayer.get_CurrentLoadStatus x1
        // Async call: System.Action..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.Threading.CancellationToken.Register x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x2
        // Async call: System.Threading.CancellationTokenRegistration.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.MonoBehaviour.get_destroyCancellationToken x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Generated implementations: 3, 5612 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask StopMemorialMovieAsync()
    {
        // Async MoveNext: 2480 bytes, 157 blocks, 66 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.CriMoviePlayer.Deactivate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 2492 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask StopRetiringMoviePlayerAsync()
    {
        // Async MoveNext: 2024 bytes, 122 blocks, 48 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.CriMoviePlayer.Deactivate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x2
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 2036 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool TryPromoteStandbyMoviePlayer()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        if (x19 == 0) goto B17;
        UnityEngine.Transform.GetSiblingIndex(/* … */);
        // cmp w0, w20
        if (ArmCondition.LT) goto B16;
        UnityEngine.Transform.SetSiblingIndex(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    private bool TryShowSlotCrossFadeOverlay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        HomeMemberIllustView.CleanupSlotCrossFadeOverlay(/* … */);
        HomeMemberIllustView.IsIllustDisplayed(/* … */);
        if (w0 == 0) goto B25;
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B26;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B26;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x22 == 0) goto B26;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.RectTransform.set_offsetMin(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.RectTransform.set_offsetMax(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B26;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B26;
        UnityEngine.UI.RawImage.set_uvRect(/* … */);
        if (x0 == 0) goto B26;
        CallIndirect(x9);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B26;
        UnityEngine.Transform.SetAsLastSibling(/* … */);
        if (w9 == 0) goto B22;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 != 0) goto B23;
        goto B25;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B25;

    B23:
        if (x0 == 0) goto B26;
        UnityEngine.Transform.SetAsLastSibling(/* … */);

    B25:
        return Result();

    B26:
        UnresolvedCall();
    }

    private static UniTask WaitForFirstMovieFrameAsync(CriMoviePlayer player, CancellationToken ct)
    {
        // Async MoveNext: 2628 bytes, 156 blocks, 61 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.CriMoviePlayer.get_HasFrameInfo x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 3, 2668 bytes total.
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

    public bool get_IsMemorialMovieHeld()
    {
        // cmp w8, #2
        return Result();
    }

    private bool get_IsMemorialMoviePlaying()
    {
        // cmp w8, #0
        return Result();
    }

    public bool get_IsParked()
    {
        return Result();
    }

    private static string get_SpecialTrainingStatusAfter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private void set_IsParked(bool value)
    {
        return;
    }

}
