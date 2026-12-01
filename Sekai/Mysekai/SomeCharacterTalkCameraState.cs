// Sekai.Mysekai.SomeCharacterTalkCameraState
namespace Sekai.Mysekai;

class SomeCharacterTalkCameraState
{
    static SomeCharacterTalkCameraState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public SomeCharacterTalkCameraState(FieldCamera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.Mysekai.FieldCameraConfigAddDistanceRatio;
        _ = ClientConfig.Mysekai.FieldCameraConfigMoveLookAtRatio;
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<Mysekai.FieldCameraModel>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B8;
        if (x9 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    private Vector3 CalcCenterPos(Transform[] targets)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        // cmp w20, w8
        if (ArmCondition.LT) goto B5;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private float GetStartCameraAngle(List<Transform> targetGameObjects)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.position;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.position;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        // fcmp s0, s2
        if (ArmCondition.MI) goto B33;
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B33:
        // fcmp s9, s11
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B25;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        goto B28;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:

    B28:
        return Result();

    B29:
        UnresolvedCall();
    }

    public override void OnDrag(Vector2 pos, Vector2 delta)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B4;
        if (x19 == 0) goto B4;
        UnresolvedCall();
        // fcmp s12, s10
        // fcmp s1, s3
        // fcmp s1, s2

    B9:
        return;

    B4:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x9 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.PlayerAvatarPresenter.SetDitherValue(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B9:
        UnresolvedCall();
    }

    public override void OnPinch(float distance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        // fcmp s0, s2
        // fcmp s0, s1
        // fcmp s1, s2
        if (ArmCondition.EQ) goto B22;
        // fcmp s1, s2
        // fcmp s1, #0.0

    B22:
        // fcmp s4, #0.0
        if (x20 == 0) goto B16;
        // fcmp s8, s2
        if (w8 == 0) goto B11;
        // fcmp s0, s8
        if (ArmCondition.MI) goto B12;
        goto B14;

    B11:
        UnresolvedCall();
        // fcmp s0, s8
        if (ArmCondition.PL) goto B14;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:

    B23:
        return;

    B16:
        UnresolvedCall();
    }

    private void OnShowTalkCamera(MysekaiEventDataBase mysekaiEventDataBase)
    {
        // Generated implementations: 2, 156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B24;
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

    B24:
        UnresolvedCall();
        CallConstructor<Mysekai.SomeCharacterTalkCameraState.<>c__DisplayClass13_0>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x21 == 0) goto B8;
        // cmp w11, w9
        if (ArmCondition.HS) goto B10;
        // cmp w11, w9
        if (ArmCondition.LO) goto B11;

    B6:
        // cmp x9, x8
        UnresolvedCall();
        if (x8 != 0) goto B12;
        goto B22;

    B8:
        UnresolvedCall();
        if (x8 != 0) goto B12;
        goto B22;

    B10:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B6;

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B22;

    B12:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x22 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B32;

    B30:
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.position;
        // cmp x23, w8, sxtw
        if (ArmCondition.LT) goto B30;

    B32:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B23;
        Mysekai.SomeCharacterTalkCameraState.GetStartCameraAngle(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Mysekai.FieldCameraStateBase.DoTweenCameraSetting(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B22;
        if (x0 == 0) goto B15;
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnityEngine.Transform.LookAt(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B22;
        TailCall(Sekai.Mysekai.SomeCharacterTalkCameraState.SetPlayerDitherValue);

    B22:
        return;

    B15:
        UnresolvedCall();
    }

    public override void ResetCameraSetting()
    {
        return;
    }

    private void SetPlayerDitherValue()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B46;
        if (x8 == 0) goto B46;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        if (x0 == 0) goto B46;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.SetDitherValue);

    B8:
        if (x0 == 0) goto B46;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Linq.Enumerable.Skip<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;
        if (x21 == 0) goto B46;
        if (x20 == 0) goto B40;
        // cmp w8, #1
        if (ArmCondition.LT) goto B36;
        goto B17;

    B14:
        if (w8 == 0) goto B35;

    B15:
        System.Math.Pow(/* … */);
        // fcmp s1, s0

    B16:
        // cmp w23, w8
        if (ArmCondition.GE) goto B36;

    B17:
        _ = UnityEngine.Transform.position;
        // cmp w23, w8
        if (ArmCondition.HS) goto B47;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.position;
        // cmp w23, w8
        if (ArmCondition.HS) goto B47;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B54;
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();

    B54:
        // fcmp s0, s1
        // fcmp s1, s2
        if (ArmCondition.MI) goto B14;
        // fcmp s1, s2
        if (ArmCondition.GT) goto B14;
        goto B16;

    B35:
        UnresolvedCall();
        goto B15;

    B36:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B41;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        if (x0 == 0) goto B46;
        goto B44;

    B40:
        // cmp w8, #0
        if (ArmCondition.GT) goto B46;

    B41:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        if (x0 == 0) goto B46;

    B44:
        Mysekai.PlayerAvatarPresenter.SetDitherValue(/* … */);

    B45:
        return;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
    }

}
