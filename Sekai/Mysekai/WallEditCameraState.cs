// Sekai.Mysekai.WallEditCameraState
namespace Sekai.Mysekai;

class WallEditCameraState
{
    public WallEditCameraState(FieldCamera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<Mysekai.FieldCameraStateBase>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<Mysekai.FieldCameraModel>(/* … */);
        if (x20 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private float GetRotationY()
    {
        if (x8 == 0) goto B10;
        // cmp w8, #0x20
        if (ArmCondition.HI) goto B7;
        // cmp w8, #0x10
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #0x20
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        // fcmp s0, s1
        return Result();

    B7:
        // cmp w8, #0x80
        // cmp w8, #0x40
        return Result();

    B8:
        return Result();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private Vector3 GetWallCenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B6:
        if (w8 == 0) goto B16;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B12:
        if (x19 == 0) goto B18;
        _ = UnityEngine.Collider.bounds;
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B18:
        UnresolvedCall();
    }

    private void OnChangeTargetWall(MysekaiEventDataBase dataBase)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x20 == 0) goto B40;
        if (x21 == 0) goto B8;
        // cmp w11, w9
        if (ArmCondition.HS) goto B10;
        // cmp w11, w9
        if (ArmCondition.LO) goto B11;

    B6:
        // cmp x9, x8
        UnresolvedCall();
        if (x8 != 0) goto B12;
        goto B39;

    B8:
        UnresolvedCall();
        if (x8 != 0) goto B12;
        goto B39;

    B10:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B6;

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B39;

    B12:
        UnresolvedCall();
        if (x9 == 0) goto B40;
        // cmp w9, #0x20
        if (ArmCondition.HI) goto B20;
        // cmp w9, #0x10
        if (ArmCondition.EQ) goto B21;
        // cmp w9, #0x20
        if (ArmCondition.NE) goto B22;
        if (x9 == 0) goto B40;
        if (x9 == 0) goto B40;
        // fcmp s0, s1
        goto B23;

    B20:
        // cmp w9, #0x80
        // cmp w9, #0x40
        goto B23;

    B21:
        goto B23;

    B22:

    B23:
        if (x8 == 0) goto B40;
        Mysekai.WallEditCameraState.GetWallCenter(/* … */);
        if (x0 == 0) goto B40;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B40;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B40;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B40;
        if (x9 == 0) goto B43;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B43:
        UnresolvedCall();
        goto B44;

    B33:

    B44:
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B40;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x20 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s1, s0
        Mysekai.FieldCameraStateBase.DoTweenCameraSetting(/* … */);

    B39:
        return;

    B40:
        UnresolvedCall();
    }

    public override void OnDrag(Vector2 pos, Vector2 delta)
    {
        if (x8 == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B10;
        return;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.FieldCameraStateBase.MoveLookAt(/* … */);
        TailCall(Sekai.Mysekai.FieldCameraStateBase.ClampCameraLookAtToFloorBounds);

    B6:
        UnresolvedCall();
    }

    public override void OnDuoDrag(Vector2 pos, Vector2 delta)
    {
        return;
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B7:
        UnresolvedCall();
    }

    public void OnExit()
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

    public override void OnPinch(float distance)
    {
        return;
    }

    public void OnUpdate()
    {
        if (x0 == 0) goto B6;
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Transform.LookAt);

    B6:
        UnresolvedCall();
    }

    public override void ResetCameraSetting()
    {
        return;
    }

}
