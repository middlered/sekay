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
        if (ArmCondition.EQ) goto B17;

    B5:
        return;

    B17:
        // cmp w20, #4
        if (ArmCondition.LE) goto B23;
        // cmp w20, #0xc
        if (ArmCondition.HI) goto B16;
        // tst w8, w9
        if (ArmCondition.NE) goto B8;
        // cmp w20, #8
        if (ArmCondition.EQ) goto B11;
        // cmp w20, #9
        if (ArmCondition.EQ) goto B27;
        goto B16;

    B23:
        if (ArmCondition.LO) goto B27;
        // cmp w8, #2
        if (ArmCondition.HS) goto B25;

    B8:
        if (x8 == 0) goto B15;
        Mysekai.CustomJoyStick.PublishEndStateJoyStickEventData(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        goto B14;

    B25:
        // cmp w20, #4
        if (ArmCondition.EQ) goto B27;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B15;
        Mysekai.CustomJoyStick.PublishEndStateJoyStickEventData(/* … */);

    B27:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;

    B14:
        UnityEngine.GameObject.SetActive(/* … */);
        Mysekai.CustomJoyStick.UpdateLayerSize(/* … */);
        // cmp w20, #8
        return;

    B15:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B4:
        UnresolvedCall();
    }

    public override void OnDrag(PointerEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B14;
        // cmp w8, w9
        if (ArmCondition.NE) goto B13;
        Joystick.OnDrag(/* … */);
        _ = Joystick.Direction;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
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
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        if (x20 == 0) goto B20;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        Joystick.ScreenPointToAnchoredPosition(/* … */);
        if (x21 == 0) goto B20;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);

    B24:
        Joystick.OnPointerDown(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B26:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;

    B5:
        return;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B26;

    B28:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;

    B17:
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
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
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
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B12:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;

    B5:
        if (x8 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B15:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;

    B16:
        return;

    B9:
        UnresolvedCall();
    }

    public void PublishJoyStickEventData(InputState state, Vector2 pos, Vector2 dir)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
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
        if (x8 == 0) goto B5;
        TailCall(Sekai.Mysekai.CustomJoyStick.PublishEndStateJoyStickEventData);

    B5:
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
        if (x21 == 0) goto B6;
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
