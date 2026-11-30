// Sekai.CharacterArchive.ScreenLayerCharacterArchiveLive2DVoicePlayer
namespace Sekai.CharacterArchive;

class ScreenLayerCharacterArchiveLive2DVoicePlayer
{
    public ScreenLayerCharacterArchiveLive2DVoicePlayer()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        if (x0 == 0) goto B5;
        UIPartsLive2DCharacterViewer.StopVoice(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsLive2DCharacterViewer.Destroy);

    B5:
        UnresolvedCall();
    }

    public void Initialize(ScreenLayerCharacterArchiveLive2DVoicePlayer.Configuration configuration, Action onFinish)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.TalkWindow.Init);

    B2:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.SoundManager.UnloadSoundBundle);

    B6:
        UnresolvedCall();
    }

    private void OnFinishSerif()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    protected override void OnInitComponent()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UIPartsLive2DCharacterViewer.Initialize(/* … */);
        if (x0 == 0) goto B12;
        UIPartsLive2DCharacterViewer.InitializeCharacterHeightConstantsValue(/* … */);
        if (x8 == 0) goto B12;
        if (x9 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x8 == 0) goto B12;
        if (x20 == 0) goto B12;
        UIPartsLive2DCharacterViewer.SetupCharacter(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B12;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x20 == 0) goto B12;
        TailCall(Sekai.UIPartsLive2DCharacterViewer.SetupCharacterPosition);

    B12:
        UnresolvedCall();
    }

    private UniTask Play()
    {
        // Async MoveNext: 2276 bytes, 132 blocks, 56 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.SoundManager.LoadSoundBundleAsync x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 4, 2308 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayVoice()
    {
        // Async MoveNext: 1612 bytes, 113 blocks, 44 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.TalkWindow.Play x1
        // Async call: Sekai.TalkWindow.SetWordsInfo x1
        // Async call: Sekai.UIPartsLive2DCharacterViewer.ChangeFacial x1
        // Async call: Sekai.UIPartsLive2DCharacterViewer.ChangeMotion x1
        // Async call: Sekai.UIPartsLive2DCharacterViewer.PlayVoice x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 3, 1632 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
