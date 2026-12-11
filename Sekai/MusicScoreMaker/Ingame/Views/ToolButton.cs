// Sekai.MusicScoreMaker.Ingame.Views.ToolButton
namespace Sekai.MusicScoreMaker.Ingame.Views;

class ToolButton
{
    public ToolButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetSelectedToolType(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.ToolButton.Setup);
    }

    private void Dispose()
    {
        MusicScoreMaker.Ingame.Views.ToolButton.DisposeEventDispatcher(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);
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

    private void OnClick()
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.ToolButton.PublishEvent);
    }

    private void OnDestroy()
    {
        MusicScoreMaker.Ingame.Views.ToolButton.DisposeEventDispatcher(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);
    }

    private void OnSetSelectedToolTypeEvent(OnToolIconClickEvent obj)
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
        // cmp w9, #0x16
        if (ArmCondition.EQ) goto B17;
        // cmp w9, #0x13
        if (ArmCondition.EQ) goto B13;
        // cmp w9, #0x11
        if (ArmCondition.NE) goto B21;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsRemoveMode(/* … */);
        if (x19 == 0) goto B29;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsAreaSelectMode(/* … */);
        if (x19 != 0) goto B20;
        goto B29;

    B17:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsEditRestricted(/* … */);
        if (x19 == 0) goto B29;

    B20:
        TailCall(UnityEngine.GameObject.SetActive);

    B21:
        if (w8 == 0) goto B40;
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsRemoveMode(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;

    B23:
        if (x19 == 0) goto B29;

    B24:
        TailCall(UnityEngine.GameObject.SetActive);

    B40:
        UnresolvedCall();
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.IsRemoveMode(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B26:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        MusicScoreMaker.Ingame.Utilities.MusicScoreMakerUtility.GetSelectedToolType(/* … */);
        // cmp w0, w8
        if (x19 != 0) goto B24;

    B29:
        UnresolvedCall();
    }

    private void PublishEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.OnToolIconClickEvent>(/* … */);
        if (x21 == 0) goto B5;
        if (x20 == 0) goto B5;
        TailCall(Sekai.MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>);

    B5:
        UnresolvedCall();
    }

    private void Setup(MusicScoreMakerUtility.ToolType selectedToolType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B9;
        // cmp w8, w20
        UnityEngine.GameObject.SetActive(/* … */);

    B8:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.ToolButton.SetupEventDispatcher);

    B9:
        UnresolvedCall();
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

}
