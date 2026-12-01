// Sekai.FixedFloatingJoystick
namespace Sekai;

class FixedFloatingJoystick
{
    public FixedFloatingJoystick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Joystick..ctor);
    }

    protected override void HandleInput(float magnitude, Vector2 normalised, Vector2 radius, Camera cam)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x21 == 0) goto B5;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x21 == 0) goto B5;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        TailCall(Joystick.HandleInput);

    B5:
        UnresolvedCall();
    }

    private void HideOtherSideHandle(float x)
    {
        _ = UnityEngine.Screen.width;
        if (x0 == 0) goto B3;
        // fcmp s9, s8
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B3;
        // fcmp s9, s8
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B3:
        UnresolvedCall();
    }

    public override void OnDrag(PointerEventData eventData)
    {
        if (x1 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.HI) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        _ = UnityEngine.Screen.width;
        if (x0 == 0) goto B12;
        // fcmp s9, s8
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B12;
        // fcmp s9, s8
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B12;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        Joystick.ScreenPointToAnchoredPosition(/* … */);
        if (x21 == 0) goto B12;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        Joystick.OnPointerDown(/* … */);

    B10:
        TailCall(Joystick.OnDrag);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        return;
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        if (x1 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.HI) goto B6;
        if (x0 == 0) goto B7;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B7;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        Joystick.OnPointerUp(/* … */);
        if (x8 == 0) goto B6;
        TailJumpIndirect(x3);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void SetMode(FixedFloatingJoystick.JoystickType joystickType)
    {
        if (w1 == 0) goto B4;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        if (x0 == 0) goto B8;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    protected override void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Joystick.Start(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectTransform.anchoredPosition;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    public float get_MoveThreshold()
    {
        return Result();
    }

    public Action<PointerEventData> get_OnJoystickUp()
    {
        return Result();
    }

    public void set_MoveThreshold(float value)
    {
        return;
    }

    public void set_OnJoystickUp(Action<PointerEventData> value)
    {
        TailCall(Unresolved);
    }

}
