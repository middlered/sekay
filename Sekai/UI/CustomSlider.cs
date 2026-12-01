// Sekai.UI.CustomSlider
namespace Sekai.UI;

class CustomSlider
{
    public CustomSlider()
    {
        TailCall(UnityEngine.UI.Slider..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.UI.Selectable.Awake(/* … */);
        if (w8 == 0) goto B8;
        UI.CustomSelectableDefine.SetDefalutValue(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;

    B4:
        _ = UnityEngine.UI.Slider.value;
        TailCall(Sekai.UI.CustomSlider.SetOnValueChangeEvent);

    B8:
        UnresolvedCall();
        UI.CustomSelectableDefine.SetDefalutValue(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;

    B6:
        return;
    }

    public override void OnDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        InputManager.EnableControledTouchCount(/* … */);
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        _ = InputManager.ControledSelectable;
        if ((w0 & (1UL << 0)) != 0) goto B8;
        UnityEngine.UI.Slider.OnDrag(/* … */);
        if (x8 == 0) goto B8;
        CallIndirect(x9);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    protected override void OnEnable()
    {
        UnityEngine.UI.Slider.OnEnable(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        UI.CustomSlider.SetOnValueChangeEvent(/* … */);

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s0, s1
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.PL) goto B17;
        if (x0 == 0) goto B11;
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.RectTransform.set_anchorMax);

    B17:
        return;

    B11:
        UnresolvedCall();
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        InputManager.EnableControledTouchCount(/* … */);
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        _ = InputManager.ControledSelectable;
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return;

    B7:
        TailCall(UnityEngine.UI.Slider.OnPointerDown);

    B8:
        UnresolvedCall();
    }

    private void OnValueChange(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        InputManager.EnableControledTouchCount(/* … */);
        if (w0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        _ = InputManager.ControledSelectable;
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (w8 == 0) goto B9;
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B8;

    B10:
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // fcmp s9, s8
        if (ArmCondition.LS) goto B17;
        if (x0 == 0) goto B21;
        goto B19;

    B17:
        if (x0 == 0) goto B21;

    B19:
        SoundManager.PlaySEOneShot(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public void RemoveAllAndAddListener(Action<float> action)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B8;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void RemoveAllListeners()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Events.UnityEventBase.RemoveAllListeners);

    B2:
        UnresolvedCall();
    }

    public void SetOnDrag(Action<float> onDrag)
    {
        TailCall(Unresolved);
    }

    public void SetOnValueChangeEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.RemoveListener(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B5:
        UnresolvedCall();
    }

    public void SetSliderPositionOneValueMax()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        // fcmp s0, s1
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.PL) goto B7;
        if (x0 == 0) goto B11;
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        if (x0 == 0) goto B11;
        goto B10;

    B7:
        if (x0 == 0) goto B11;
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        if (x0 == 0) goto B11;

    B10:
        TailCall(UnityEngine.RectTransform.set_anchorMax);

    B11:
        UnresolvedCall();
    }

    public bool get_IsSEPlaying()
    {
        return Result();
    }

    public void set_IsSEPlaying(bool value)
    {
        return;
    }

}
