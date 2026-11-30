// Sekai.Mysekai.CustomJoyStick
namespace Sekai.Mysekai;

class CustomJoyStick
{
    public CustomJoyStick()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiEventDataBase>(/* … */);
        UnresolvedCall();
        TailCall(Joystick..ctor);
    }

    public void ForcePointerUp()
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B4;
        TailCall(Sekai.Mysekai.CustomJoyStick.PublishEndStateJoyStickEventData);

    B4:
        UnresolvedCall();
    }

    private void HideUI()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    private void OnChangeGameState(MysekaiEventDataBase dataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        // cmp w20, #0xc
        if (ArmCondition.HI) goto B16;
        TailJumpIndirect(x9);
        if (x8 == 0) goto B15;
        Mysekai.CustomJoyStick.PublishEndStateJoyStickEventData(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        goto B14;
        if (x8 == 0) goto B15;
        Mysekai.CustomJoyStick.PublishEndStateJoyStickEventData(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;

    B14:
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.CustomJoyStick.UpdateLayerSize(/* … */);
        // cmp w20, #8
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B4:
        UnresolvedCall();
    }

    public override void OnDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (w8 == 0) goto B13;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B14;
        // cmp w8, w9
        if (ArmCondition.NE) goto B13;
        Joystick.OnDrag(/* … */);
        _ = Joystick.Direction;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 == 0) goto B13;
        if (x8 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        Mysekai.EventDispatcher.Publish(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (w8 == 0) goto B6;

    B5:
        return;

    B6:
        if (x20 == 0) goto B20;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        Joystick.ScreenPointToAnchoredPosition(/* … */);
        if (x21 == 0) goto B20;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (w8 == 0) goto B12;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);

    B12:
        Joystick.OnPointerDown(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 == 0) goto B5;
        if (x8 == 0) goto B20;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        Mysekai.EventDispatcher.Publish(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (w8 == 0) goto B10;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B11;
        // cmp w8, w9
        if (ArmCondition.NE) goto B10;
        Joystick.OnPointerUp(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.CustomJoyStick.PublishEndStateJoyStickEventData(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void PublishEndStateJoyStickEventData(Vector2 pos)
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 == 0) goto B8;
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void PublishJoyStickEventData(InputState state, Vector2 pos, Vector2 dir)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B6;
        if (x8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void ResetStateByCurrentPos()
    {
        if (x8 == 0) goto B2;
        TailCall(Sekai.Mysekai.CustomJoyStick.PublishEndStateJoyStickEventData);

    B2:
        UnresolvedCall();
    }

    private void SetLayerSizeToDefault()
    {
        return;
    }

    private void SetLayerSizeToScreenLeftHalf()
    {
        return;
    }

    private void ShowUI()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    protected override void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Joystick.Start(/* … */);
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.CustomJoyStick.UpdateLayerSize(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B6:
        UnresolvedCall();
    }

    private void UpdateLayerSize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B3:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B9;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B8:
        UnresolvedCall();

    B9:
        TailCall(UnityEngine.RectTransform.set_offsetMax);
    }

    private void UpdateLayerSize(GameStateType gameStateType)
    {
        TailCall(Sekai.Mysekai.CustomJoyStick.UpdateLayerSize);
    }

    private void UpdateUI(GameStateType gameStateType)
    {
        // cmp w1, #8
        return;
    }

}
