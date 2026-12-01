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
        if (ArmCondition.GT) goto B24;
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        if (w8 == 0) goto B25;

    B24:
        return Result();

    B25:
        if (w8 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x8 == 0) goto B30;
        CallIndirect(x9);

    B30:
        UnresolvedCall();
        if (x8 == 0) goto B32;
        CallIndirect(x9);

    B32:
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
        if (ArmCondition.GT) goto B153;
        if (x8 == 0) goto B117;
        if (x9 == 0) goto B117;
        if (w9 == 0) goto B8;

    B153:

    B7:
        return Result();

    B8:
        if (x8 == 0) goto B117;
        if (x20 == 0) goto B153;
        // cmp w11, w10
        if (ArmCondition.LO) goto B153;
        // cmp x9, x8
        if (ArmCondition.NE) goto B153;
        if ((w8 & (1UL << 0)) == 0) goto B164;
        if (w8 == 0) goto B165;

    B162:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B153;
        goto B18;

    B164:
        UnresolvedCall();
        if (w8 != 0) goto B162;

    B165:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B153;

    B18:
        if (x8 == 0) goto B117;
        if (x8 == 0) goto B117;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (x20 == 0) goto B117;
        UnityEngine.Camera.ViewportPointToRay(/* … */);
        if (w8 != 0) goto B129;
        UnresolvedCall();

    B129:
        // cmp w8, #1
        if (ArmCondition.NE) goto B85;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnityEngine.Physics.RaycastAll(/* … */);
        if (x0 == 0) goto B117;
        // cmp w8, #1
        if (ArmCondition.LT) goto B109;
        goto B31;

    B29:

    B167:
        // cmp x28, x8
        if (ArmCondition.GE) goto B169;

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
        if (w0 == 0) goto B167;
        if (x25 == 0) goto B117;
        if (x0 == 0) goto B117;
        CallIndirect(x9);
        if (x0 == 0) goto B63;
        if (x0 == 0) goto B117;
        CallIndirect(x9);
        if (x0 == 0) goto B117;
        if (x9 == 0) goto B155;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B156;
        if (ArmCondition.NE) goto B43;

    B155:
        UnresolvedCall();
        goto B157;

    B156:

    B157:
        CallIndirect(x9);
        if (w9 != 0) goto B135;
        UnresolvedCall();

    B135:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B63;
        if (x0 == 0) goto B117;
        CallIndirect(x9);
        if (x0 == 0) goto B117;
        if (x9 == 0) goto B137;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B137:
        UnresolvedCall();
        goto B140;

    B57:

    B140:
        CallIndirect(x9);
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
        if ((w8 & (1UL << 0)) == 0) goto B143;
        if (w8 == 0) goto B144;

    B142:
        if ((w8 & (1UL << 0)) == 0) goto B145;

    B70:
        if (w8 == 0) goto B84;

    B71:
        // fcmp s8, s3
        if (ArmCondition.LE) goto B146;
        goto B76;

    B143:
        UnresolvedCall();
        if (w8 != 0) goto B142;

    B144:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B70;

    B145:
        UnresolvedCall();
        if (w8 != 0) goto B71;

    B84:
        UnresolvedCall();
        goto B71;

    B146:
        if ((w8 & (1UL << 0)) != 0) goto B75;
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
        goto B167;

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
        if (w9 != 0) goto B149;
        UnresolvedCall();

    B149:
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
        goto B158;

    B109:

    B169:
        if (w8 != 0) goto B112;
        UnresolvedCall();

    B112:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B117;
        if (x0 == 0) goto B117;

    B158:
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
        if (ArmCondition.GE) goto B14;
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

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x8 == 0) goto B12;
        CallIndirect(x9);

    B12:
        return;
    }

    private void OnBeginDragMove(PointerEventData data)
    {
        // fcmp s0, #0.0
        if (ArmCondition.GE) goto B13;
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

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B7;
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
        if (ArmCondition.GE) goto B13;
        if (x0 == 0) goto B3;
        Core.VirtualLive.VirtualLiveCameraRotater.OnDrag(/* … */);

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:

    B13:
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
        if (x9 == 0) goto B19;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B6;

    B19:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B15;

    B20:
        if (x9 == 0) goto B21;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B11;

    B21:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B22:
        CallIndirect(x9);
        if (x0 != 0) goto B20;

    B15:
        return;

    B23:
        TailJumpIndirect(x2);

    B17:
        UnresolvedCall();
    }

    private void OnMoveMyPlayer(Vector2 direction)
    {
        if ((w8 & (1UL << 0)) == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B1:
        if (w8 == 0) goto B10;

    B3:
        // fcmp s10, s0
        if (ArmCondition.LE) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B6:
        // fcmp s10, s0
        if (ArmCondition.LE) goto B39;

    B7:
        goto B16;

    B37:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B1;

    B38:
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

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:

    B16:
        if (x8 == 0) goto B34;
        _ = ClientConfig.StreamingLive.PlayerAvatarMaxSpeed;
        Extensions.FloatExtensions.Remap(/* … */);

    B18:
        if (x0 == 0) goto B34;
        CallIndirect(x9);
        if (x0 == 0) goto B34;
        if (x9 == 0) goto B42;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B22;

    B42:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B31;

    B43:
        if (x9 == 0) goto B44;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B27;

    B44:
        UnresolvedCall();
        goto B46;

    B45:
        CallIndirect(x9);
        if (x0 != 0) goto B43;

    B31:
        return;

    B32:

    B46:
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
        goto B25;

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B15:

    B25:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        // fcmp s0, s1
        if (ArmCondition.GT) goto B21;
        if (x8 == 0) goto B21;
        CallIndirect(x9);

    B21:
        return;

    B24:
        UnresolvedCall();
    }

    public void SetHideJoyStick(bool isHide)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.VirtualLive.VirtualLiveJoystick.SetWorkWithoutDisplay);

    B5:
        UnresolvedCall();
    }

    public void Setup(VirtualLiveController controller, VirtualLiveJoystick joystick)
    {
        // Generated implementations: 4, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B28;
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

    B28:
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
        if (x0 == 0) goto B25;
        // cmp x9, x1
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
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
        if ((w8 & (1UL << 0)) != 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;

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
        if (w9 == 0) goto B35;
        UnresolvedCall();
        _ = NativeInput.Touches;
        if (x0 == 0) goto B34;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B35;
        UnresolvedCall();
        _ = UnityEngine.Touch.phase;
        if (w0 == 0) goto B42;
        // fcmp s0, #0.0
        if (ArmCondition.LT) goto B6;
        goto B44;

    B18:
        goto B6;

    B42:
        _ = UnityEngine.Touch.position;
        _ = UnityEngine.Touch.position;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        // fcmp s0, #0.0
        if (ArmCondition.LT) goto B6;

    B44:
        _ = UnityEngine.Touch.position;
        _ = UnityEngine.Touch.position;
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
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
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool get_IsBeganDrag()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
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
        if (x8 == 0) goto B5;
        return;

    B5:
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
