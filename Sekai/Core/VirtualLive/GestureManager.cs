// Sekai.Core.VirtualLive.GestureManager
namespace Sekai.Core.VirtualLive;

class GestureManager
{
    public GestureManager()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private bool CheackClearLockOnCharacter()
    {
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B4;
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        if (w8 == 0) goto B5;

    B4:
        return Result();

    B5:
        if (w8 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B10;
        CallIndirect(x9);

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B12;
        CallIndirect(x9);

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private bool CheackTapLockOnCharacter(Vector2 tapPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B6;
        if (x8 == 0) goto B117;
        if (x9 == 0) goto B117;
        if (w9 == 0) goto B8;

    B6:

    B7:
        return Result();

    B8:
        if (x8 == 0) goto B117;
        if (x20 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B17;

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        goto B18;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B18:
        if (x8 == 0) goto B117;
        if (x8 == 0) goto B117;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (x20 == 0) goto B117;
        UnityEngine.Camera.ViewportPointToRay(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if (w8 == 0) goto B85;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnityEngine.Physics.RaycastAll(/* … */);
        if (x0 == 0) goto B117;
        // cmp w8, #1
        if (ArmCondition.LT) goto B109;
        goto B31;

    B29:

    B30:
        // cmp x28, x8
        if (ArmCondition.GE) goto B110;

    B31:
        _ = UnityEngine.RaycastHit.collider;
        if (x0 == 0) goto B117;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B117;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;
        if (x25 == 0) goto B117;
        if (x0 == 0) goto B117;
        CallIndirect(x9);
        if (x0 == 0) goto B63;
        if (x0 == 0) goto B117;
        CallIndirect(x9);
        if (x0 == 0) goto B117;
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        goto B47;

    B46:

    B47:
        CallIndirect(x8);
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B63;
        if (x0 == 0) goto B117;
        CallIndirect(x9);
        if (x0 == 0) goto B117;
        if (x9 == 0) goto B56;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        CallIndirect(x8);
        if (x24 == 0) goto B117;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B117;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B117;
        _ = UnityEngine.Transform.position;
        if (x26 == 0) goto B117;
        SekaiGlobalSpotLight.CheckInsideOnHorizontal(/* … */);
        if (w0 == 0) goto B7;

    B63:
        if (x0 == 0) goto B117;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B117;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B117;
        _ = UnityEngine.SphereCollider.center;
        if (x26 == 0) goto B117;
        UnityEngine.Transform.TransformPoint(/* … */);
        if (w8 == 0) goto B81;
        if (w8 == 0) goto B82;

    B69:
        if (w8 == 0) goto B83;

    B70:
        if (w8 == 0) goto B84;

    B71:
        // fcmp s8, s3
        if (ArmCondition.LE) goto B73;
        goto B76;

    B73:
        if (w8 != 0) goto B75;
        UnresolvedCall();

    B75:

    B76:
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;
        // fcmp s8, s9
        if (ArmCondition.MI) goto B29;
        goto B30;

    B81:
        UnresolvedCall();
        if (w8 != 0) goto B69;

    B82:
        UnresolvedCall();
        if (w8 != 0) goto B70;

    B83:
        UnresolvedCall();
        if (w8 != 0) goto B71;

    B84:
        UnresolvedCall();
        goto B71;

    B85:
        if (w8 != 0) goto B87;
        UnresolvedCall();

    B87:
        UnityEngine.Physics.Raycast(/* … */);
        if (w0 == 0) goto B7;
        _ = UnityEngine.RaycastHit.collider;
        if (x0 == 0) goto B117;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B117;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;
        if (x20 == 0) goto B117;
        if (x0 == 0) goto B117;
        CallIndirect(x9);
        if (x0 == 0) goto B117;
        UnresolvedCall();
        if (w8 != 0) goto B98;
        UnresolvedCall();

    B98:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B106;
        if (x0 == 0) goto B117;
        CallIndirect(x9);
        if (x0 == 0) goto B117;
        UnresolvedCall();
        if (x20 == 0) goto B117;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B117;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B117;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B117;
        SekaiGlobalSpotLight.CheckInsideOnHorizontal(/* … */);
        if (w0 == 0) goto B7;

    B106:
        UnresolvedCall();
        if (x8 == 0) goto B117;
        if (x0 == 0) goto B117;
        goto B116;

    B109:

    B110:
        if (w8 != 0) goto B112;
        UnresolvedCall();

    B112:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B117;
        if (x0 == 0) goto B117;

    B116:
        Core.VirtualLive.LockOnModule.SetTarget(/* … */);
        goto B7;

    B117:
        UnresolvedCall();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        return;
    }

    private void OnBeginDragCamera(PointerEventData data)
    {
        // fcmp s0, #0.0
        if (ArmCondition.GE) goto B9;
        if (x0 == 0) goto B3;
        Core.VirtualLive.VirtualLiveCameraRotater.StartDrag(/* … */);

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:

    B8:
        return;

    B9:
        if (w8 != 0) goto B8;
        if (x8 == 0) goto B12;
        CallIndirect(x9);

    B12:
        return;
    }

    private void OnBeginDragMove(PointerEventData data)
    {
        // fcmp s0, #0.0
        if (ArmCondition.GE) goto B8;
        if (x0 == 0) goto B12;
        Core.VirtualLive.VirtualLiveJoystick.StartDrag(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:

    B7:
        return;

    B8:
        if (w8 != 0) goto B7;
        if (x8 == 0) goto B11;
        CallIndirect(x9);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnDragCamera(PointerEventData data)
    {
        // fcmp s0, #0.0
        if (ArmCondition.GE) goto B8;
        if (x0 == 0) goto B3;
        Core.VirtualLive.VirtualLiveCameraRotater.OnDrag(/* … */);

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:

    B8:
        return;
    }

    private void OnDragMove(PointerEventData data)
    {
        // fcmp s0, #0.0
        if (ArmCondition.GE) goto B7;
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnEndDragCamera(PointerEventData data)
    {
        if (x0 == 0) goto B2;
        Core.VirtualLive.VirtualLiveCameraRotater.EndDrag(/* … */);

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        return;
    }

    private void OnEndDragMove(PointerEventData data)
    {
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void OnLockOnTapDisableAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    private void OnMoveEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B15;

    B9:
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B14:
        CallIndirect(x8);
        if (x0 != 0) goto B9;

    B15:
        return;

    B16:
        TailJumpIndirect(x2);

    B17:
        UnresolvedCall();
    }

    private void OnMoveMyPlayer(Vector2 direction)
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        if (w8 == 0) goto B10;

    B3:
        // fcmp s10, s0
        if (ArmCondition.LE) goto B18;
        if (w8 == 0) goto B11;
        if (w8 == 0) goto B12;

    B6:
        // fcmp s10, s0
        if (ArmCondition.LE) goto B13;

    B7:
        goto B16;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B10:
        UnresolvedCall();
        goto B3;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        // fcmp s10, s0
        if (ArmCondition.GT) goto B7;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:

    B16:
        if (x8 == 0) goto B34;
        _ = ClientConfig.StreamingLive.PlayerAvatarMaxSpeed;
        Extensions.FloatExtensions.Remap(/* … */);

    B18:
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B31;

    B25:
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B33;

    B30:
        CallIndirect(x8);
        if (x0 != 0) goto B25;

    B31:
        return;

    B32:

    B33:
        TailJumpIndirect(x2);

    B34:
        UnresolvedCall();
    }

    private void OnPinchScale(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Screen.dpi;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x20 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.LO) goto B9;
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B18;
        Core.ValueController.Clear(/* … */);
        // fcmp s0, s1
        // fcmp s0, #0.0
        Core.VirtualLive.GyroCamera.UpdateCameraScale(/* … */);

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 == 0) goto B15;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B12:
        if (w8 == 0) goto B17;

    B13:
        return;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B17:
        UnresolvedCall();
        goto B13;

    B18:
        UnresolvedCall();
    }

    private void OnPointerDown(PointerEventData pointerEventData, out Vector2 pointerDownLocalPos, out float pointerDownTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Canvas.worldCamera;
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B7:
        // cmp x9, x8
        goto B10;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B7;

    B9:

    B10:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        _ = UnityEngine.Time.time;
        if (x8 == 0) goto B12;
        TailJumpIndirect(x2);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnPointerUp(PointerEventData pointerEventData, Vector2 pointerDownLocalPos, ref float pointerDownTime, GestureManager.AreaType areaType)
    {
        if (x1 == 0) goto B2;
        Core.VirtualLive.GestureManager.OnTapEvent(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public void OnSwingPenlightsDisableAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return;
    }

    private void OnTapEvent(Vector2 pointerPos, Vector2 pointerDownLocalPos, float pointerDownTime, GestureManager.AreaType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B21;
        Core.VirtualLive.GestureManager.CheackTapLockOnCharacter(/* … */);
        if (w0 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        goto B21;

    B9:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Canvas.worldCamera;
        if (w8 == 0) goto B14;
        if (x21 == 0) goto B15;

    B13:
        // cmp x9, x8
        goto B16;

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B15:

    B16:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        if (w8 == 0) goto B22;
        if (w8 == 0) goto B23;

    B18:
        // fcmp s0, s1
        if (ArmCondition.GT) goto B21;
        if (x8 == 0) goto B21;
        CallIndirect(x9);

    B21:
        return;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B23:
        UnresolvedCall();
        goto B18;

    B24:
        UnresolvedCall();
    }

    public void SetHideJoyStick(bool isHide)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.VirtualLive.VirtualLiveJoystick.SetWorkWithoutDisplay);

    B2:
        UnresolvedCall();
    }

    public void Setup(VirtualLiveController controller, VirtualLiveJoystick joystick)
    {
        // Generated implementations: 4, 176 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B22;
        Core.Guesture.PointerHandler.add_OnEnterArea(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B22;
        Core.Guesture.PointerHandler.add_OnExitArea(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B22;
        Core.Guesture.PointerHandler.add_OnBeginDragArea(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B22;
        Core.Guesture.PointerHandler.add_OnDragArea(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B22;
        Core.Guesture.PointerHandler.add_OnEndDragArea(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B22;
        Core.Guesture.PointerHandler.add_OnEnterArea(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B22;
        Core.Guesture.PointerHandler.add_OnExitArea(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B22;
        Core.Guesture.PointerHandler.add_OnBeginDragArea(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B22;
        Core.Guesture.PointerHandler.add_OnDragArea(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B22;
        Core.Guesture.PointerHandler.add_OnEndDragArea(/* … */);
        if (x20 == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B16;
        UnresolvedCall();
        if (x0 != 0) goto B17;
        UnresolvedCall();

    B16:

    B17:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B19;
        // cmp x9, x1
        if (ArmCondition.NE) goto B23;

    B19:
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UIUtility.GetBelongedCanvas(/* … */);
        UnresolvedCall();
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
    }

    private void Update()
    {
        // fcmp s8, #0.0
        if (ArmCondition.GT) goto B3;
        // fcmp s8, #0.0
        if (ArmCondition.GT) goto B6;

    B2:
        TailCall(Sekai.Core.VirtualLive.GestureManager.UpdatePinch);

    B3:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s8, s0
        if (ArmCondition.LS) goto B5;
        _ = UnityEngine.Time.deltaTime;

    B5:
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B2;

    B6:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s8, s0
        if (ArmCondition.LS) goto B8;
        _ = UnityEngine.Time.deltaTime;

    B8:
        TailCall(Sekai.Core.VirtualLive.GestureManager.UpdatePinch);
    }

    private void UpdatePinch()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.NE) goto B5;
        if (w8 != 0) goto B5;
        if (w8 == 0) goto B7;

    B5:

    B6:
        return;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = NativeInput.Touches;
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LE) goto B18;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = NativeInput.Touches;
        if (x0 == 0) goto B34;
        if (w8 == 0) goto B35;
        UnresolvedCall();
        _ = NativeInput.Touches;
        if (x0 == 0) goto B34;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B35;
        UnresolvedCall();
        _ = UnityEngine.Touch.phase;
        if (w0 == 0) goto B19;
        goto B24;

    B18:
        goto B6;

    B19:
        _ = UnityEngine.Touch.position;
        _ = UnityEngine.Touch.position;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:

    B24:
        // fcmp s0, #0.0
        if (ArmCondition.LT) goto B6;
        _ = UnityEngine.Touch.position;
        _ = UnityEngine.Touch.position;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        Core.VirtualLive.GestureManager.OnPinchScale(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        goto B6;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
    }

    private void UpdateTapDisableTime()
    {
        // fcmp s8, #0.0
        if (ArmCondition.GT) goto B3;
        // fcmp s8, #0.0
        if (ArmCondition.GT) goto B6;

    B2:
        return;

    B3:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s8, s0
        if (ArmCondition.LS) goto B5;
        _ = UnityEngine.Time.deltaTime;

    B5:
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B2;

    B6:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s8, s0
        if (ArmCondition.LS) goto B8;
        _ = UnityEngine.Time.deltaTime;

    B8:
        return;
    }

    public bool get_EnablePlayerMove()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool get_IsBeganDrag()
    {
        if (w8 == 0) goto B2;
        return Result();

    B2:
        // cmp w8, #0
        return Result();
    }

    private bool get_IsPinch()
    {
        // fcmp s0, #0.0
        return Result();
    }

    public bool get_IsSwingPenlightsDisable()
    {
        // fcmp s0, #0.0
        return Result();
    }

    private bool get_IslockOnTapDisable()
    {
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B2;
        return Result();

    B2:
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        // cmp w8, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    public Action get_OnBeginPinch()
    {
        return Result();
    }

    public Action get_OnPointerDownEvent()
    {
        return Result();
    }

    public Action<Vector2> get_OnTap()
    {
        return Result();
    }

    public void set_EnablePlayerMove(bool value)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    public void set_OnBeginPinch(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnPointerDownEvent(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_OnTap(Action<Vector2> value)
    {
        TailCall(Unresolved);
    }

}
