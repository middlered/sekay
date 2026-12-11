// Sekai.CriMoviePlayer
namespace Sekai;

class CriMoviePlayer
{
    static CriMoviePlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public CriMoviePlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Activate()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

    private void ApplyUvRect()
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
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.UI.RawImage.set_uvRect);

    B8:
        UnresolvedCall();
    }

    public void ClearCropUvRect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.CriMoviePlayer.ApplyUvRect);
    }

    public void Deactivate()
    {
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    private void DisposeAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        AssetManager.Dispose(/* … */);
        UnresolvedCall();

    B6:
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public UniTask DisposeAsync(bool resetSeekPosition = false)
    {
        // Async MoveNext: 3992 bytes, 269 blocks, 117 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x3
        // Async call: Sekai.CriMoviePlayer.DisposeAssetBundle x2
        // Async call: Sekai.UIMovieRenderTexture.ResetSeekPositionToStart x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.UI.RawImage.set_texture x1
        // Generated implementations: 5, 4052 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void DisposeCtsDeferred(CancellationTokenSource cts)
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

    public UniTask FadeIn(float duration, CancellationToken ct, Ease ease = (Ease)1)
    {
        // Async MoveNext: 1088 bytes, 64 blocks, 25 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Generated implementations: 2, 1100 bytes total.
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

    public UniTask FadeOut(float duration, CancellationToken ct)
    {
        // Async MoveNext: 1036 bytes, 61 blocks, 24 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x1
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Generated implementations: 2, 1048 bytes total.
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

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private bool IsPlayingMovie()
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
        if (x8 == 0) goto B8;
        // cmp w8, #2
        return Result();

    B8:
        UnresolvedCall();
    }

    public UniTask Load(CriMoviePlayerData data, CancellationToken ct)
    {
        // Async MoveNext: 2340 bytes, 147 blocks, 59 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.CriMoviePlayer.LoadCore x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.op_Equality x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 3, 2368 bytes total.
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

    private AssetBundleLoader LoadAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.AssetManager.LoadAssetBundle);

    B4:
        UnresolvedCall();
    }

    private UniTask LoadCore(CriMoviePlayerData data, CancellationToken ct)
    {
        // Async MoveNext: 4388 bytes, 290 blocks, 107 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownloadWithDependencies x1
        // Async call: Sekai.AssetManager.AbortDownloadIncludingCurrent x1
        // Async call: Sekai.AssetManager.DownloadAssetBundleWithElement x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.CriMoviePlayer.DisposeAssetBundle x2
        // Async call: Sekai.UIMovieTextureBase.get_MovieInfo x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x2
        // Async call: System.String.Format x2
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Object.GetInstanceID x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 4, 4692 bytes total.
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

    private static Rect NormalizeUvRect(Rect uvRect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // fcmp s13, s0
        // fcmp s13, #0.0
        // fcmp s8, s0
        // fcmp s8, #0.0
        // fcmp s15, s1
        // fcmp s15, #0.0
        // fcmp s14, s0
        // fcmp s14, #0.0
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s15, #0.0
        // fcmp s0, s1
        // fcmp s2, s0
        // fcmp s2, s1
        if (ArmCondition.PL) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // fcmp s14, #0.0
        // fcmp s2, s3
        // fcmp s2, s0
        // fcmp s3, s2
        if (ArmCondition.PL) goto B11;
        // fcmp s13, s2
        // fcmp s13, #0.0
        // fcmp s1, s3
        // fcmp s1, s0
        // fcmp s3, s1
        if (ArmCondition.PL) goto B11;
        // fcmp s11, s2
        // fcmp s11, #0.0
        // fcmp s2, s1
        // fcmp s1, s0
        // fcmp s1, s0
        if (ArmCondition.PL) goto B11;
        goto B21;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B15:
        if (w8 == 0) goto B24;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B24:
        UnresolvedCall();
        goto B16;
    }

    private void OnDestroy()
    {
        // Generated implementations: 1, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        if (w8 == 0) goto B14;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B9;
        if (x21 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B14:
        return;
    }

    public void Pause()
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
        // cmp w8, #2
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B10;
        TailJumpIndirect(x2);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public UniTask<bool> PauseAtFrameAsync(int pauseFrame, CancellationToken ct)
    {
        // Async MoveNext: 1892 bytes, 106 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x1
        // Async call: Sekai.CriMoviePlayer.<>c__DisplayClass46_0.<PauseAtFrameAsync>g__HasReachedPauseFrame|1 x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: UnityEngine.UI.RawImage.set_texture x1
        // Generated implementations: 4, 2252 bytes total.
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

    public UniTask Play(CancellationToken ct)
    {
        // Async MoveNext: 1068 bytes, 70 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.AttachExternalCancellation x1
        // Async call: Sekai.UIMovieRenderTexture.Play x1
        // Async call: UnityEngine.UI.RawImage.set_texture x1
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

    public UniTask Play(int startFrame, CancellationToken ct)
    {
        // Async MoveNext: 1076 bytes, 70 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.AttachExternalCancellation x1
        // Async call: UnityEngine.UI.RawImage.set_texture x1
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

    public UniTask PlayFromCurrentPositionAsync(CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        // cmp w8, #2
        if (ArmCondition.NE) goto B17;
        if (x21 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B10:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B20;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B14:
        if (x0 == 0) goto B23;
        // cmp w8, #4
        if (ArmCondition.NE) goto B20;
        CallIndirect(x9);

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        return Result();

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B23:
        UnresolvedCall();
    }

    private void ResetSeekPositionToStart()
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
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIMovieRenderTexture.ResetSeekPositionToStart);

    B8:
        UnresolvedCall();
    }

    public void ResetUvRect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.CriMoviePlayer.ApplyUvRect);
    }

    public bool ResumePausedPlayback()
    {
        // cmp w19, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B4;
        CallIndirect(x9);

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public UniTask<bool> SeekAsync(int frame, CancellationToken ct)
    {
        // Async MoveNext: 816 bytes, 37 blocks, 12 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.AttachExternalCancellation<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.UIMovieRenderTexture.SeekAsync x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 908 bytes total.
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

    public void SetClipRect(Sprite sprite)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x20 == 0) goto B30;
        _ = UnityEngine.Sprite.texture;
        if (w9 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B11:
        _ = UnityEngine.Sprite.rect;
        _ = UnityEngine.Sprite.texture;
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        _ = UnityEngine.Sprite.texture;
        if (x0 == 0) goto B30;
        CallIndirect(x9);
        if (w21 == 0) goto B16;
        if (w0 == 0) goto B16;
        TailCall(Sekai.CriMoviePlayer.ApplyUvRect);

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B20:
        if (w8 == 0) goto B28;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);
        return;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B30:
        UnresolvedCall();
    }

    public void SetCropUvRect(Rect cropUvRect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CriMoviePlayer.NormalizeUvRect(/* … */);
        TailCall(Sekai.CriMoviePlayer.ApplyUvRect);
    }

    public void SetupRenderTexture()
    {
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (x20 == 0) goto B4;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    public void ShowRenderTexture()
    {
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public UniTask StopPlaybackAsync()
    {
        // Async MoveNext: 1232 bytes, 81 blocks, 37 conditional branches.
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 1244 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void StretchToParent(RectTransform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B13;
        // cmp x9, x8
        if (ArmCondition.NE) goto B13;
        UnityEngine.Transform.SetParent(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.RectTransform.set_offsetMin(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(UnityEngine.RectTransform.set_offsetMax);

    B13:
        UnresolvedCall();
    }

    public int get_CurrentFrame()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x0 == 0) goto B11;
        _ = UIMovieTextureBase.FrameInfo;
        if (x0 == 0) goto B3;
        if (x0 == 0) goto B11;
        _ = UIMovieTextureBase.FrameInfo;
        if (x0 == 0) goto B11;
        return Result();

    B11:
        UnresolvedCall();
    }

    public CriMoviePlayer.LoadStatus get_CurrentLoadStatus()
    {
        return Result();
    }

    public UIMovieTextureBase.Status get_CurrentStatus()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x8 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    public float get_Framerate()
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UIMovieTextureBase.get_Framerate);

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get_HasFrameInfo()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        _ = UIMovieTextureBase.FrameInfo;
        // cmp x0, #0
        return Result();

    B8:
        UnresolvedCall();
    }

    public bool get_HasPausedPlayback()
    {
        return Result();
    }

    public bool get_IsActive()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B2:
        UnresolvedCall();
    }

    public bool get_IsMoviePlaying()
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
        if (x8 == 0) goto B8;
        // cmp w8, #2
        return Result();

    B8:
        UnresolvedCall();
    }

    public Vector2Int get_MovieDisplaySize()
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public CustomRawImage get_RenderingRawImage()
    {
        return Result();
    }

    public uint get_TotalFrame()
    {
        // cmp w8, #2
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        return Result();
    }

    public RectTransform get_Transform()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B5;
        // cmp x8, x1
        if (ArmCondition.NE) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private void set_CurrentLoadStatus(CriMoviePlayer.LoadStatus value)
    {
        return;
    }

    private void set_HasPausedPlayback(bool value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 8.
}
