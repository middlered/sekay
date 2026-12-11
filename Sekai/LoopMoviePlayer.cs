// Sekai.LoopMoviePlayer
namespace Sekai;

class LoopMoviePlayer
{
    public LoopMoviePlayer(CriMoviePlayer criMoviePlayer)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public void Activate()
    {
        if (x19 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    public void Deactivate()
    {
        if (x19 == 0) goto B3;
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

    public UniTask DisposeAsync()
    {
        if (x19 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public UniTask FadeIn(float duration, CancellationToken ct, Ease ease = (Ease)1)
    {
        if (x21 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public UniTask FadeOut(float duration, CancellationToken ct)
    {
        if (x20 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public void Hide()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public UniTask Load(CriMoviePlayerData data, CancellationToken ct)
    {
        // Async MoveNext: 1076 bytes, 67 blocks, 27 conditional branches.
        // Async call: Sekai.CriMoviePlayer.Load x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 2, 1088 bytes total.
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

    private UniTask LoopPlayback(CancellationToken ct)
    {
        // Async MoveNext: 1700 bytes, 102 blocks, 43 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Generated implementations: 2, 1712 bytes total.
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

    public UniTask<bool> PauseAtFrameAsync(int pauseFrame, CancellationToken ct)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CriMoviePlayer.PauseAtFrameAsync);

    B2:
        UnresolvedCall();
    }

    public UniTask Play(CancellationToken ct)
    {
        // Async MoveNext: 1768 bytes, 102 blocks, 43 conditional branches.
        // Generated implementations: 2, 1780 bytes total.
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

    public UniTask ResumeLoop(CancellationToken ct)
    {
        // Async MoveNext: 1512 bytes, 96 blocks, 35 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x3
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1524 bytes total.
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

    public UniTask ResumePausedPlaybackAsync(CancellationToken ct)
    {
        // Async MoveNext: 1512 bytes, 96 blocks, 35 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x3
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1524 bytes total.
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

    public void SetClipRect(Sprite sprite)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CriMoviePlayer.SetClipRect);

    B2:
        UnresolvedCall();
    }

    public void SetLoopStartFrame(int loopStartFrame)
    {
        return;
    }

    public void SetupRenderTexture()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CriMoviePlayer.SetupRenderTexture);

    B2:
        UnresolvedCall();
    }

    public void ShowRenderTexture()
    {
        if (x19 == 0) goto B3;
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

    public UniTask StopPlaybackAsync()
    {
        if (x19 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public void StretchToParent(RectTransform parent)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CriMoviePlayer.StretchToParent);

    B2:
        UnresolvedCall();
    }

    public CriMoviePlayer get_CriMoviePlayer()
    {
        return Result();
    }

    public CriMoviePlayer.LoadStatus get_CurrentLoadStatus()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsMoviePlaying()
    {
        if (x20 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B7:
        if (x8 == 0) goto B9;
        // cmp w8, #2
        return Result();

    B9:
        UnresolvedCall();
    }

    public RectTransform get_Transform()
    {
        if (x19 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B6;
        // cmp x8, x1
        if (ArmCondition.NE) goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

}
