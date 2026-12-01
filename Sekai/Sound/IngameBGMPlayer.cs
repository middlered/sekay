// Sekai.Sound.IngameBGMPlayer
namespace Sekai.Sound;

class IngameBGMPlayer
{
    public IngameBGMPlayer(string assetBundleName, string cueName)
    {
        CallConstructor<System.Object>(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B2;
        UnresolvedCall();
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        CriWare.CriAtomExPlayback.Stop(/* … */);

    B4:

    B5:
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B9;
        UnresolvedCall();
        goto B4;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        goto B16;
        goto B12;
        UnresolvedCall();

    B12:
        // cmp w1, w8
        if (ArmCondition.NE) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B15;
        UnresolvedCall();
        goto B4;

    B15:
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void LoadMusicInfo()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        CP.CRI.CriCore<object>.GetCueInfos(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x8, #1
        if (ArmCondition.LT) goto B16;
        return;

    B5:
        UnresolvedCall();
        goto B18;
        goto B10;
        goto B10;
        goto B10;
        goto B10;

    B10:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B17;
        UnresolvedCall();
        if (x20 == 0) goto B19;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CP.LogUtility.LogError(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:

    B19:
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Pause()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CriWare.CriAtomExPlayback.status;
        // cmp w0, #2
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = SoundManager.IsAudioSyncedUnityTimerEnabled;
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.SoundManager.StopIngame);

    B7:
        return;

    B8:
        TailCall(CriWare.CriAtomExPlayback.Pause);

    B9:
        UnresolvedCall();
    }

    public UniTask<bool> PlayFromPositionAsync(float startTimeSeconds = 0, float fadeInDurationSec = 0, CancellationToken cancellationToken)
    {
        // Async MoveNext: 2208 bytes, 125 blocks, 43 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Sound.IngameBGMPlayer.LoadMusicInfo x1
        // Async call: Sekai.Sound.IngameBGMPlayer.Stop x3
        // Async call: Sekai.Sound.IngameBGMPlayer.WaitForPlaybackReadyAsync x1
        // Async call: Sekai.SoundManager.GetPlayback x1
        // Async call: Sekai.SoundManager.IsLoadedSoundBundle x1
        // Async call: Sekai.SoundManager.LoadSoundBundle x1
        // Async call: Sekai.SoundManager.PrepareIngameBGM x1
        // Async call: Sekai.SoundManager.SetIngameBGMFadeInTime x1
        // Async call: System.String.Concat x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 2, 2300 bytes total.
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

    public void Resume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.ResumePreparedPlaybackIngame);

    B4:
        UnresolvedCall();
    }

    public void StartFadeOut(float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.StopIngameBGMWithFade);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void Stop()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        _ = CriWare.CriAtomExPlayback.status;
        // cmp w8, #2
        if (ArmCondition.HS) goto B5;
        CriWare.CriAtomExPlayback.Stop(/* … */);

    B5:

    B6:
        return;
        goto B9;

    B9:
        // cmp w1, #1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B12;
        UnresolvedCall();
        goto B5;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        goto B21;
        goto B15;
        UnresolvedCall();

    B15:
        // cmp w1, w8
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B6;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if (x21 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    private UniTask<bool> WaitForPlaybackReadyAsync(long startTimeMs, CancellationToken cancellationToken)
    {
        // Async MoveNext: 2656 bytes, 152 blocks, 59 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: CriWare.CriAtomExPlayback.get_status x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Timeout x2
        // Async call: Sekai.SoundManager.ResumePreparedPlaybackIngame x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.TimeSpan.FromSeconds x2
        // Generated implementations: 4, 2856 bytes total.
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

    public string get_AssetBundleName()
    {
        return Result();
    }

    public float get_CurrentPositionSeconds()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        CriWare.CriAtomExPlayback.GetTimeSyncedWithAudio(/* … */);

    B2:
        return Result();
    }

    public CriAtomExPlayback.Status get_CurrentStatus()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        TailCall(CriWare.CriAtomExPlayback.get_status);

    B2:
        return Result();
    }

    public bool get_IsFading()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.SoundManager.IsIngameBGMFading);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public float get_MusicLengthSeconds()
    {
        return Result();
    }

    private void set_MusicLengthSeconds(float value)
    {
        return;
    }

}
