// Sekai.ScenarioBackgroundMovie
namespace Sekai;

class ScenarioBackgroundMovie
{
    public ScenarioBackgroundMovie()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UniTask DeferredReleaseAndDestroyAsync()
    {
        // Async MoveNext: 3536 bytes, 223 blocks, 86 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.ScenarioBackgroundMovie.Release x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x1
        // Generated implementations: 3, 3764 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void HideVisual()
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
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
    }

    public void Initialize(ColorFader frontCoverFader)
    {
        // Generated implementations: 1, 360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x0 != 0) goto B8;
        goto B20;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        // cmp w11, #1
        UnityEngine.Resources.Load<object>(/* … */);
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B8:
        CallIndirect(x9);
        if (w8 != 0) goto B14;
        if (x8 == 0) goto B20;
        // cmp w12, w11
        if (ArmCondition.LO) goto B20;
        // cmp x10, x9
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B14:
        if (x8 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.HI) goto B19;
        ScenarioBackgroundMovie.StopAndUnload(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);

    B19:
        UnresolvedCall();
        return;

    B20:
        UnresolvedCall();
    }

    private bool IsAbandoned()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (w8 == 0) goto B10;
        TailCall(UnityEngine.Object.op_Equality);

    B10:
        UnresolvedCall();
        TailCall(UnityEngine.Object.op_Equality);
    }

    private bool IsAutoStopTiming()
    {
        if (x0 == 0) goto B12;
        _ = UIMovieTextureBase.FrameInfo;
        if (x0 == 0) goto B6;
        if (x0 == 0) goto B12;
        _ = UIMovieTextureBase.TotalTime;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        if (x0 == 0) goto B12;
        _ = UIMovieTextureBase.CurrentTime;
        if (x0 == 0) goto B12;
        _ = UIMovieTextureBase.TotalTime;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B11;

    B10:
        return Result();

    B11:
        _ = UnityEngine.Time.unscaledTime;
        // fcmp s0, s1
        return Result();

    B12:
        UnresolvedCall();
    }

    private UniTask<MovieLoadResult> Load()
    {
        // Async MoveNext: 744 bytes, 37 blocks, 12 conditional branches.
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 836 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<MovieLoadResult> LoadWithRetry()
    {
        // Async MoveNext: 2660 bytes, 147 blocks, 64 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Timeout<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.ScenarioBackgroundMovie.Load x1
        // Async call: System.String.Format x1
        // Async call: System.TimeSpan.FromSeconds x2
        // Async call: UnityEngine.Object.GetInstanceID x1
        // Async call: UnityEngine.Object.op_Equality x4
        // Generated implementations: 2, 2752 bytes total.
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

    private void OnDestroy()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B10;
        if (x21 != 0) goto B14;
        goto B11;

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    public UniTask Play()
    {
        // Async MoveNext: 6632 bytes, 429 blocks, 224 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.AttachExternalCancellation x1
        // Async call: Sekai.ScenarioBackgroundMovie.LoadWithRetry x1
        // Async call: Sekai.ScenarioBackgroundMovie.PlayFrontCoverFadeOut x1
        // Async call: Sekai.UIMovieTextureBase.IsMoviePreloaded x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x3
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.Object.op_Equality x12
        // Async call: UnityEngine.UI.RawImage.set_texture x1
        // Generated implementations: 5, 7044 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PlayFrontCoverFadeOut()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        // cmp w8, #0
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B10;
        TailCall(Sekai.ColorFader.Play);

    B10:
        UnresolvedCall();
    }

    public UniTask<bool> Release()
    {
        // Async MoveNext: 1900 bytes, 98 blocks, 28 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.ScenarioBackgroundMovie.StopAndUnload x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Generated implementations: 3, 2000 bytes total.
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

    private UniTask ReleaseWithFallbackAsync()
    {
        // Async MoveNext: 1612 bytes, 95 blocks, 36 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Movie.MovieManager.ForceFree x1
        // Async call: Sekai.Movie.MovieManager.IsMoviePreloaded x1
        // Async call: Sekai.ScenarioBackgroundMovie.Release x1
        // Generated implementations: 2, 1624 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void RequestSelfDestruct(GameObject rootObject)
    {
        // Generated implementations: 1, 300 bytes total.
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
        UnresolvedCall();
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
        return;
    }

    private void SetViewTextureVisible(bool isVisible)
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
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
    }

    private UniTask<bool> StopAndUnload()
    {
        // Async MoveNext: 3556 bytes, 230 blocks, 87 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x2
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.ScenarioBackgroundMovie.SetViewTextureVisible x1
        // Async call: Sekai.ScenarioBackgroundMovie.<>c__DisplayClass36_0..ctor x1
        // Async call: Sekai.ScenarioBackgroundMovie.<>c__DisplayClass36_1..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x1
        // Generated implementations: 4, 3892 bytes total.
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

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;

    B18:
        return;

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B20:
        if (x8 == 0) goto B14;
        // cmp w8, #3
        if (ArmCondition.NE) goto B18;
        ScenarioBackgroundMovie.IsAutoStopTiming(/* … */);
        if (w0 == 0) goto B18;
        _ = UnityEngine.Time.unscaledTime;
        ScenarioBackgroundMovie.Release(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private UniTask WaitFirstFrameAvailable()
    {
        // Async MoveNext: 1204 bytes, 68 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ScenarioBackgroundMovie.<>c__DisplayClass32_0..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x1
        // Generated implementations: 3, 1608 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public string get_MovieAssetBundleName()
    {
        return Result();
    }

}
