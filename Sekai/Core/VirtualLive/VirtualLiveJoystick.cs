// Sekai.Core.VirtualLive.VirtualLiveJoystick
namespace Sekai.Core.VirtualLive;

class VirtualLiveJoystick
{
    public VirtualLiveJoystick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Joystick..ctor);
    }

    public void EndDrag()
    {
        if (x0 == 0) goto B3;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B3:
        UnresolvedCall();
    }

    public override void OnDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();

    B19:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x19 == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B22:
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
        // cmp w21, w23
        if (ArmCondition.NE) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B17;
        Joystick.OnDrag(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        TailCall(Joystick.OnPointerDown);
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();

    B23:
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (x19 == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B26:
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
        // cmp w21, w23
        if (ArmCondition.NE) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if (x0 == 0) goto B22;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x8 == 0) goto B20;
        CallIndirect(x9);

    B20:
        Joystick.OnPointerUp(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    public void SetWorkWithoutDisplay(bool enable)
    {
        if (w1 == 0) goto B7;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B7:
        return;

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

    public void StartDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();

    B16:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        if (x20 == 0) goto B15;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        if (x0 == 0) goto B15;
        UnityEngine.CanvasGroup.set_alpha(/* … */);

    B11:
        Joystick.ScreenPointToAnchoredPosition(/* … */);
        if (x21 == 0) goto B15;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);

    B6:
        return;

    B15:
        UnresolvedCall();
    }

    private void Update()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        _ = Joystick.Direction;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B10;
        if (x20 == 0) goto B10;
        _ = Joystick.Direction;
        CallIndirect(x8);

    B10:

    B11:
        return;
    }

    public bool get_Enable()
    {
        return Result();
    }

    public Action get_OnDragEndJoystick()
    {
        return Result();
    }

    public Action<Vector2> get_OnDragJoyStick()
    {
        return Result();
    }

    public void set_Enable(bool value)
    {
        return;
    }

    public void set_OnDragEndJoystick(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnDragJoyStick(Action<Vector2> value)
    {
        TailCall(Unresolved);
    }

}
