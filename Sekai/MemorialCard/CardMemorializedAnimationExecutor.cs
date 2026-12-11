// Sekai.MemorialCard.CardMemorializedAnimationExecutor
namespace Sekai.MemorialCard;

class CardMemorializedAnimationExecutor
{
    public CardMemorializedAnimationExecutor(Action onFinished, Action onPlaybackStarted)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public CardMemorializedAnimationExecutor(bool isLoadFromResources, Action onFinished, Action onPlaybackStarted)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        MemorialCard.CardMemorializedAnimationExecutor.NotifyFinished(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B6;
        MemorialCard.CardMemorialAnimationView.StopAnimators(/* … */);

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        if (x8 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        SoundManager.UnloadSoundBundle(/* … */);

    B12:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        AssetManager.Dispose(/* … */);
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private UniTaskVoid DisposeMoviePlayersAndDestroyAsync()
    {
        // Async MoveNext: 1228 bytes, 76 blocks, 29 conditional branches.
        // Async call: Sekai.MemorialCard.CardMemorialAnimationView.DisposeAllMoviesAsync x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1240 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private UniTask<bool> LoadAnimationPrefabAsync(Transform parent)
    {
        // Async MoveNext: 1960 bytes, 100 blocks, 35 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: CP.LogUtility.LogError x2
        // Async call: Sekai.AssetBundleNames.GetEffectMemorialBundleName x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadGameObjectAsync x1
        // Async call: Sekai.MemorialCard.CardMemorialAnimationView.SetVisible x1
        // Async call: Sekai.MemorialCard.CardMemorialAnimationView.SetupOrderInLayer x1
        // Async call: Sekai.MemorialCard.CardMemorializedAnimationExecutor.ResolveBaseOrderInLayer x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Generated implementations: 2, 2052 bytes total.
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

    private UniTask<RuntimeAnimatorController> LoadOverrideController()
    {
        // Async MoveNext: 936 bytes, 43 blocks, 13 conditional branches.
        // Async call: Sekai.AssetBundleNames.GetEffectMemorialCardBundleName x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAssetAsync<object> x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1028 bytes total.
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

    private UniTask LoadVoiceAsync()
    {
        // Async MoveNext: 1424 bytes, 81 blocks, 29 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownloadWithDependencies x1
        // Async call: Sekai.AssetBundleManager.ExistsBundleFile x1
        // Async call: Sekai.AssetManager.DownloadAssetBundleAsync x1
        // Async call: Sekai.SoundManager.LoadSoundBundle x1
        // Async call: System.String.Concat x1
        // Async call: System.Threading.CancellationToken.get_None x1
        // Generated implementations: 2, 1436 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void NotifyFinished()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        MemorialCard.CardMemorializedAnimationExecutor.NotifyPlaybackStarted(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x0 == 0) goto B13;
        _ = BGMPlayer.IsPaused;
        if ((w0 & (1UL << 0)) == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B15;
        BGMPlayer.Resume(/* … */);

    B9:
        if (x8 == 0) goto B11;
        CallIndirect(x9);

    B11:
        return;

    B12:
        UnresolvedCall();
        goto B27;

    B13:
        UnresolvedCall();
        goto B27;

    B14:
        UnresolvedCall();
        goto B27;

    B15:
        UnresolvedCall();
        goto B27;
        goto B21;
        goto B21;
        goto B21;
        goto B21;
        goto B21;

    B21:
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
        TailCall(CP.LogUtility.LogError);

    B26:
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void NotifyPlaybackStarted()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (x8 == 0) goto B3;
        CallIndirect(x9);

    B3:
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        TailCall(CP.LogUtility.LogError);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnEndUpCut(int upCutIndex)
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
        MemorialCard.CardMemorialAnimationView.DisposeUpCutMovieAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B8:
        UnresolvedCall();
    }

    private void OnPlayAnimationSE(string cueName)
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
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B6:
        UnresolvedCall();
    }

    private void OnPlayMainVideo()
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
        if (x0 == 0) goto B10;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = System.Threading.CancellationToken.None;
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    private void OnPlayMemorialVoice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if (w0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(Sekai.SoundManager.PlayVoice);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnPlayUpCut(int upCutIndex)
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
        if (x0 == 0) goto B10;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = System.Threading.CancellationToken.None;
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    private void OnPrepareUpCut(int upCutIndex, float seekFrame)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B10;
        // fcmp s8, s0
        if (x0 == 0) goto B14;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x22 != 0) goto B17;
        goto B20;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B20;
        goto B19;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = System.Threading.CancellationToken.None;
        if (x22 == 0) goto B20;

    B17:
        MemorialCard.CardMemorialAnimationView.PrepareUpCutSeekAsync(/* … */);
        if (x20 == 0) goto B20;

    B19:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    public UniTask PlayAsync()
    {
        // Async MoveNext: 2356 bytes, 143 blocks, 67 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.BGMPlayer.Pause x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.MemorialCard.CardMemorialAnimationView.PlayAnimators x1
        // Async call: Sekai.MemorialCard.CardMemorialAnimationView.SetSkipAction x1
        // Async call: Sekai.MemorialCard.CardMemorialAnimationView.SetVisible x1
        // Async call: Sekai.MemorialCard.CardMemorializedAnimationExecutor.NotifyFinished x1
        // Async call: Sekai.MemorialCard.CardMemorializedAnimationExecutor.NotifyPlaybackStarted x1
        // Async call: System.Action..ctor x1
        // Async call: System.ObjectDisposedException..ctor x1
        // Async call: System.String.Format x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 2368 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTaskVoid PlayMainVideoAsync(CancellationToken ct)
    {
        // Async MoveNext: 1308 bytes, 78 blocks, 30 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.MemorialCard.CardMemorialAnimationView.PlayMainMovieAsync x1
        // Async call: System.String.Format x1
        // Generated implementations: 2, 1320 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private UniTaskVoid PlayUpCutAsync(int upCutIndex, CancellationToken ct)
    {
        // Async MoveNext: 1552 bytes, 85 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.MemorialCard.CardMemorialAnimationView.PlayUpCutMovieAsync x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Generated implementations: 2, 1564 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private UniTask PrepareMoviePlayersAsync()
    {
        // Async MoveNext: 1784 bytes, 120 blocks, 49 conditional branches.
        // Async call: Sekai.CardMemorialMovieDataCreator..ctor x1
        // Async call: Sekai.CardMemorialMovieDataCreator.Create x1
        // Async call: Sekai.MemorialCard.CardMemorialAnimationView.LoadMainMovieAsync x1
        // Async call: Sekai.MemorialCard.CardMemorialAnimationView.LoadUpCutMovieAsync x1
        // Async call: Sekai.MemorialCard.CardMemorialAnimationView.SetVisible x1
        // Generated implementations: 2, 1796 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static int ResolveBaseOrderInLayer(Transform parent)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B3:

    B4:
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x19 == 0) goto B14;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B12:
        if (x19 == 0) goto B14;
        _ = UnityEngine.Canvas.sortingOrder;
        return Result();

    B14:
        UnresolvedCall();
    }

    public UniTask<bool> SetupAsync(MemorializeCardInfo cardInfo, Transform parent)
    {
        // Async MoveNext: 3532 bytes, 184 blocks, 65 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetMemberStillName x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.MemorialCard.CardMemorialAnimationView.Initialize x1
        // Async call: Sekai.MemorialCard.CardMemorialAnimationView.SetBeforeCardTexture x1
        // Async call: Sekai.MemorialCard.CardMemorialAnimationView.SetEffectAnimatorController x1
        // Async call: Sekai.MemorialCard.CardMemorialAnimationView.SetMemorialPhrase x1
        // Async call: Sekai.MemorialCard.CardMemorializedAnimationExecutor.LoadAnimationPrefabAsync x1
        // Async call: Sekai.MemorialCard.CardMemorializedAnimationExecutor.LoadOverrideController x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.ObjectDisposedException..ctor x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Generated implementations: 2, 3624 bytes total.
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

    private void Skip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        if (x0 == 0) goto B6;
        MemorialCard.CardMemorialAnimationView.StopAnimators(/* … */);

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        SoundManager.StopSEAll(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        SoundManager.StopVoiceAll(/* … */);
        if (x0 == 0) goto B10;
        TailCall(System.Threading.CancellationTokenSource.Cancel);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void ThrowIfDisposed()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B2;
        return;

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ObjectDisposedException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask WaitFinishAsync(CancellationToken ct)
    {
        // Async MoveNext: 1100 bytes, 60 blocks, 24 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1292 bytes total.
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

}
