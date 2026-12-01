// Sekai.LiveTransitioner
namespace Sekai;

class LiveTransitioner
{
    public LiveTransitioner()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        SubScreenStudio.Awake(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B7;
        TailCall(UnityEngine.Object.DontDestroyOnLoad);

    B7:
        UnresolvedCall();
        TailCall(UnityEngine.Object.DontDestroyOnLoad);
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        CP.SystemUtility.StopCoroutine(/* … */);
        _ = UnityEngine.Component.gameObject;
        TailCall(CP.GameObjectUtility.Destroy);
    }

    private void DestroyMusicScoreMakerLoading()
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
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Destroy(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private IEnumerator DestroyMySelf(float delay)
    {
        // Generated implementations: 6, 456 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void DisposeMusicScoreMakerLoading()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        LiveTransitioner.DestroyMusicScoreMakerLoading(/* … */);
        if (x8 == 0) goto B7;
        CallIndirect(x9);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B7;
        ColorFader.Play(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CP.SystemUtility.DelayCall(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private UniTask DisposeMusicScoreMakerLoadingAsync(Action onFinish, Action onFinishFadeBGM)
    {
        // Async MoveNext: 2020 bytes, 124 blocks, 48 conditional branches.
        // Async call: CP.SystemUtility.DelayCall x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.ContinueWith x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: DG.Tweening.ShortcutExtensions.DOKill x1
        // Async call: Sekai.ColorFader.Play x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerLoading.FadeOutAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerLoading.PlayIdle x1
        // Async call: System.Action..ctor x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 2032 bytes total.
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

    public void Finish(Action onFinish, Action onFinishFadeBGM)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B28;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B25:
        if (w8 == 0) goto B29;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B27:
        LiveTransitioner.DisposeMusicScoreMakerLoadingAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;

    B14:
        return;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B27;

    B5:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x21 == 0) goto B23;
        ColorFader.Play(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B22;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B16:
        if (x0 == 0) goto B23;
        _ = UnityEngine.ParticleSystem.isPaused;
        if (w0 == 0) goto B22;
        if (x0 == 0) goto B23;
        UnityEngine.ParticleSystem.IsAlive(/* … */);
        if (w0 == 0) goto B22;
        if (x0 == 0) goto B23;
        UnityEngine.ParticleSystem.Play(/* … */);

    B22:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(CP.SystemUtility.DelayCall);

    B23:
        UnresolvedCall();
    }

    public void ForceFinish(Action onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B29;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B8:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B10:
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 != 0) goto B14;
        goto B30;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B13:
        LiveTransitioner.DisposeMusicScoreMakerLoading(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B30;

    B14:
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x21 == 0) goto B30;
        ColorFader.Set(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B27;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B21:
        if (x0 == 0) goto B30;
        _ = UnityEngine.ParticleSystem.isPaused;
        if (w0 == 0) goto B27;
        if (x0 == 0) goto B30;
        UnityEngine.ParticleSystem.IsAlive(/* … */);
        if (w0 == 0) goto B27;
        if (x0 == 0) goto B30;
        UnityEngine.ParticleSystem.Play(/* … */);

    B27:
        LiveTransitioner.Destroy(/* … */);
        if (x19 == 0) goto B29;
        TailJumpIndirect(x2);

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    public void Play(Action onFinish, string seName = "SE_AREA_TRANSITION_SEKAI", bool showsLoading = false, float timeout = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B24;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B9:
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x22 == 0) goto B25;
        ColorFader.Set(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B25;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B25;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B25;
        UnityEngine.ParticleSystem.Play(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        SoundManager.PlaySEOneShot(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B25;
        ColorFader.Play(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.EQ) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    public void Play(LiveTransitioner.TransitionType type, Action onFinisehd, string seName = "SE_AREA_TRANSITION_SEKAI", bool showsLoading = false, float timeout = 0, float delay = 1, float duration = 1)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B13:
        // cmp w23, #1
        if (ArmCondition.LE) goto B17;
        // cmp w23, #2
        if (ArmCondition.EQ) goto B21;
        // cmp w23, #3
        if (ArmCondition.EQ) goto B22;
        // cmp w23, #4
        if (ArmCondition.NE) goto B20;
        TailCall(Sekai.LiveTransitioner.PlayMusicScoreMakerLoadingTransition);

    B17:
        if (w23 == 0) goto B19;
        // cmp w23, #1
        if (ArmCondition.NE) goto B20;

    B19:
        TailCall(Sekai.LiveTransitioner.Play);

    B20:
        return;

    B21:
        TailCall(Sekai.LiveTransitioner.PlayForceWhite);

    B22:
        TailCall(Sekai.LiveTransitioner.PlayWhiteOut);
    }

    public void PlayDummy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B5:
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x19 == 0) goto B14;
        TailCall(Sekai.ColorFader.Set);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void PlayForVirtualLive(Action onFinish)
    {
        // Generated implementations: 2, 116 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnityEngine.Canvas.set_sortingOrder(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x21 == 0) goto B23;
        ColorFader.Set(/* … */);
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B23;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnityEngine.ParticleSystem.Play(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        SoundManager.PlaySEOneShot(/* … */);
        if (w8 == 0) goto B19;
        if (x22 == 0) goto B20;

    B17:
        if (x21 == 0) goto B23;

    B18:
        ColorFader.Play(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CP.SystemUtility.DelayCall(/* … */);
        return;

    B19:
        UnresolvedCall();
        if (x22 != 0) goto B17;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x21 != 0) goto B18;

    B23:
        UnresolvedCall();
    }

    private void PlayForceWhite(Action onFinish, string seName = "SE_AREA_TRANSITION_SEKAI", bool showsLoading = false, float timeout = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x22 == 0) goto B15;
        ColorFader.Set(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B10;
        CallIndirect(x8);

    B10:
        // fcmp s8, #0.0
        if (ArmCondition.NE) goto B12;
        return;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B15:
        UnresolvedCall();
    }

    private UniTask PlayMusicScoreMakerLoadingAnimationAsync(Action onFinished)
    {
        // Async MoveNext: 1920 bytes, 125 blocks, 49 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerLoading.FadeOutAsync x1
        // Async call: Sekai.MusicScoreMaker.OutGame.MusicScoreMakerLoading.PlayLoopAsync x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.TimeSpan.FromSeconds x2
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1932 bytes total.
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

    private void PlayMusicScoreMakerLoadingTransition(Action onFinished, float delay, float duration)
    {
        // Generated implementations: 1, 100 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x22 == 0) goto B16;
        ColorFader.Set(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        if (x0 == 0) goto B16;
        ColorFader.Play(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B11;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        goto B13;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        SoundManager.PlaySE(/* … */);

    B13:
        UnityEngine.Resources.Load<object>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public void PlayWhiteOut(Action onFinish, bool showsLoading = false, float timeout = 0, float delay = 1, float duration = 1)
    {
        // Generated implementations: 1, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B19;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B9:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x21 == 0) goto B20;
        ColorFader.Set(/* … */);
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B20;
        ColorFader.Play(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.EQ) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public static void SafeFinish(Action onFinish, Action onFinishFadeBGM)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B7;

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;

    B6:
        return;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.LiveTransitioner.Finish);

    B12:
        UnresolvedCall();
    }

    public static void SafeForceFinish(Action onFinish)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B5:
        return;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.LiveTransitioner.ForceFinish);

    B12:
        UnresolvedCall();
    }

    private void SetCameraLayer(Camera targetCamera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        _ = UnityEngine.Camera.cullingMask;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        TailCall(UnityEngine.Camera.set_cullingMask);

    B4:
        UnresolvedCall();
    }

    public void SetOnTransitionBGMStop(Func<float, UniTask> onTransitionBGMStop)
    {
        TailCall(Unresolved);
    }

    public GameObject get_ContentObject()
    {
        return Result();
    }

    public static bool get_Exists()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Object.op_Inequality);
    }

    public static LiveTransitioner get_Instance()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
