// Sekai.MusicScoreMaker.Ingame.Views.EventSettingModeButton
namespace Sekai.MusicScoreMaker.Ingame.Views;

class EventSettingModeButton
{
    public EventSettingModeButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        MusicScoreMaker.Ingame.Views.EventSettingModeButton.SetupEventDispatcher(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.EventSettingModeButton.UpdateSelectedState);
    }

    private void Dispose()
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.EventSettingModeButton.DisposeEventDispatcher);
    }

    private void DisposeEventDispatcher()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Remove<object>);

    B4:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.EventSettingModeButton.DisposeEventDispatcher);
    }

    private void OnUpdateButtonSelectionState(UpdateButtonSelectionStateEvent obj)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.EventSettingModeButton.UpdateSelectedState);
    }

    private void Setup()
    {
        MusicScoreMaker.Ingame.Views.EventSettingModeButton.SetupEventDispatcher(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.EventSettingModeButton.UpdateSelectedState);
    }

    private void SetupEventDispatcher()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Register<object>);

    B4:
        UnresolvedCall();
    }

    private void UpdateSelectedState()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetSelectedEventSettingModeTypeEvent>(/* … */);
        if (x21 == 0) goto B16;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        if (x0 == 0) goto B16;
        // cmp w20, w21
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

}
