// Sekai.MusicScoreMaker.Ingame.Views.ZoomScaleInputView
namespace Sekai.MusicScoreMaker.Ingame.Views;

class ZoomScaleInputView
{
    static ZoomScaleInputView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.GetCurrentMusicScoreScaleEvent>(/* … */);
        TailCall(Unresolved);
    }

    public ZoomScaleInputView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private float ConvertDisplayValueToScale(int displayValue)
    {
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if (w8 == 0) goto B28;

    B23:
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B24:
        if (w8 == 0) goto B30;

    B25:
        if (x8 != 0) goto B31;
        goto B16;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B30:
        UnresolvedCall();
        if (x8 == 0) goto B16;

    B31:
        if ((w8 & (1UL << 0)) == 0) goto B35;
        if (w8 == 0) goto B36;

    B33:
        if (x8 == 0) goto B16;

    B34:
        // fcmp s1, s0
        // fcmp s1, s8
        return Result();

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B33;

    B36:
        UnresolvedCall();
        if (x8 != 0) goto B34;

    B16:
        UnresolvedCall();
    }

    private int ConvertScaleToDisplayValue(float scale)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B7;

    B3:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B10;
        goto B9;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.LT) goto B3;

    B7:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B11;

    B9:
        // tst x8, #1
        goto B12;

    B10:
        goto B12;

    B11:

    B12:
        // fcmp d0, d1
        return Result();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B3:
        if (w9 == 0) goto B17;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B5:
        if (w9 == 0) goto B21;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B7:
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.ZoomScaleInputView.DisposeEventDispatcher);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (w9 != 0) goto B4;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B18:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (w9 != 0) goto B6;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B22:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.ZoomScaleInputView.DisposeEventDispatcher);

    B25:
        UnresolvedCall();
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

    private void InitializeInputField()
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
        if (x0 == 0) goto B25;
        TMPro.TMP_InputField.set_contentType(/* … */);
        if (x0 == 0) goto B25;
        TMPro.TMP_InputField.set_lineType(/* … */);
        if (x0 == 0) goto B25;
        TMPro.TMP_InputField.set_inputType(/* … */);
        if (x0 == 0) goto B25;
        TMPro.TMP_InputField.set_keyboardType(/* … */);
        if (x0 == 0) goto B25;
        TMPro.TMP_InputField.set_characterValidation(/* … */);
        if (x0 == 0) goto B25;
        TMPro.TMP_InputField.set_characterLimit(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B25;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B25;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B25;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B25:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.ZoomScaleInputView.Dispose);
    }

    private void OnScaleInputDeselected(string text)
    {
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.ZoomScaleInputView.UpdateScaleDisplay);
    }

    private void OnScaleInputEndEdit(string text)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        MusicScoreMaker.Ingame.Views.ZoomScaleInputView.ConvertDisplayValueToScale(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<MusicScoreMaker.Ingame.Events.SetZoomTimelineScaleEvent>(/* … */);
        if (x20 == 0) goto B7;
        if (x19 == 0) goto B7;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.Publish<object>(/* … */);
        return;

    B6:
        MusicScoreMaker.Ingame.Views.ZoomScaleInputView.UpdateScaleDisplay(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void OnScaleInputSelected(string text)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 == 0) goto B20;

    B6:
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B8:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B13;

    B9:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B16;
        goto B15;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.LT) goto B9;

    B13:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B17;

    B15:
        // tst x8, #1
        goto B18;

    B16:
        goto B18;

    B17:

    B18:
        // fcmp d0, d1
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B20;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private void OnZoomTimelineScaleChanged(ZoomTimelineScaleChangedEvent evt)
    {
        MusicScoreMaker.Ingame.Views.ZoomScaleInputView.UpdateScaleDisplay(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.ZoomScaleInputView.UpdateZoomButtonsState);
    }

    public void Setup()
    {
        MusicScoreMaker.Ingame.Views.ZoomScaleInputView.InitializeInputField(/* … */);
        MusicScoreMaker.Ingame.Views.ZoomScaleInputView.SetupEventDispatcher(/* … */);
        MusicScoreMaker.Ingame.Views.ZoomScaleInputView.UpdateScaleDisplay(/* … */);
        TailCall(Sekai.MusicScoreMaker.Ingame.Views.ZoomScaleInputView.UpdateZoomButtonsState);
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

    private void UpdateScaleDisplay()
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
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B23;
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B11:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B16;

    B12:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B19;
        goto B18;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.LT) goto B12;

    B16:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B20;

    B18:
        // tst x8, #1
        goto B21;

    B19:
        goto B21;

    B20:

    B21:
        // fcmp d0, d1
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B23;
        TMPro.TMP_InputField.SetTextWithoutNotify(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    private void UpdateZoomButtonsState()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B53;

    B2:
        if (x0 != 0) goto B54;
        goto B42;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B2;

    B53:
        UnresolvedCall();
        if (x20 == 0) goto B42;

    B54:
        MusicScoreMaker.Ingame.Events.MusicScoreMakerEventDispatcher.PublishFirst<object, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B59;
        if ((w8 & (1UL << 0)) == 0) goto B60;

    B56:
        if (w8 == 0) goto B61;

    B57:
        if (x8 != 0) goto B62;
        goto B42;

    B59:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B56;

    B60:
        UnresolvedCall();
        if (w8 != 0) goto B57;

    B61:
        UnresolvedCall();
        if (x8 == 0) goto B42;

    B62:
        if ((w8 & (1UL << 0)) == 0) goto B66;
        if (w8 == 0) goto B67;

    B64:
        if (x8 != 0) goto B68;
        goto B42;

    B66:
        UnresolvedCall();
        if (w8 != 0) goto B64;

    B67:
        UnresolvedCall();
        if (x8 == 0) goto B42;

    B68:
        if (w9 == 0) goto B70;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B71;

    B22:
        if (w9 == 0) goto B33;

    B23:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B73;
        goto B41;

    B70:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B71:
        // fcmp s8, s10
        if (ArmCondition.GT) goto B31;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B31;
        if (x0 == 0) goto B42;
        UI.CustomButton.StopHoldRepeat(/* … */);

    B31:
        if (x0 == 0) goto B42;
        // fcmp s8, s10
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w9 != 0) goto B23;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B41;

    B73:
        // fcmp s8, s9
        if (ArmCondition.MI) goto B39;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B39;
        if (x0 == 0) goto B42;
        UI.CustomButton.StopHoldRepeat(/* … */);

    B39:
        if (x0 == 0) goto B42;
        // fcmp s8, s9
        UnityEngine.Behaviour.set_enabled(/* … */);

    B41:
        return;

    B42:
        UnresolvedCall();
    }

}
