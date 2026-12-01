// Sekai.MusicScoreMaker.Ingame.Views.MusicControllerView
namespace Sekai.MusicScoreMaker.Ingame.Views;

class MusicControllerView
{
    public MusicControllerView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicControllerView.Setup);
    }

    public void CallMusicPlayButton(CallMusicPlayButtonEvent value)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Events.UnityEvent.Invoke);

    B3:
        UnresolvedCall();
    }

    public void Dispose()
    {
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicControllerView.DisposeEventDispatcher);
    }

    private void DisposeEventDispatcher()
    {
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>);

    B6:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicControllerView.DisposeEventDispatcher);
    }

    private void OnPauseMusic(PauseMusicEvent evt)
    {
        if (x0 == 0) goto B3;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomImage.SetActive);

    B3:
        UnresolvedCall();
    }

    private void SetPlayButtonImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.SwitchPlayPauseMusicEvent>(/* … */);
        if (x21 == 0) goto B6;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B6;
        UI.CustomImage.SetActive(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B5;
        UI.CustomImage.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        MusicScoreMaker.Ingame.Views.MusicControllerView.UpdateMusicTimeText(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicControllerView.SetupEventDispatcher);

    B5:
        UnresolvedCall();
    }

    private void SetupEventDispatcher()
    {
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>);

    B6:
        UnresolvedCall();
    }

    private void UpdateMusicTimeText(UpdateMusicTimeTextEvent evt)
    {
        if (x1 == 0) goto B2;
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.MusicControllerView.UpdateMusicTimeText);

    B2:
        UnresolvedCall();
    }

    private void UpdateMusicTimeText(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w23 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // fcmp s0, s1
        UnresolvedCall();
        if ((w23 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 == 0) goto B10;
        goto B11;

    B10:
        UnresolvedCall();

    B11:
        // fcmp s0, s1
        UnresolvedCall();
        if ((w24 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s0, s1
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B17;
        CallIndirect(x9);
        return;

    B17:
        UnresolvedCall();
    }

}
