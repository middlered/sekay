// Sekai.Mysekai.LearnSiteEnvironmentCameraState
namespace Sekai.Mysekai;

class LearnSiteEnvironmentCameraState
{
    public LearnSiteEnvironmentCameraState(FieldCamera camera)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.Mysekai.FieldCameraConfigAddDistanceRatio;
        _ = ClientConfig.Mysekai.FieldCameraConfigMoveLookAtRatio;
        return Result();
    }

    private GameObject GetFollowTarget(LearnSiteEnvironmentCameraState.PlayerRoot root)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        if (w19 == 0) goto B17;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B13;
        // cmp w19, #2
        if (ArmCondition.NE) goto B13;
        if (x20 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 != 0) goto B20;
        goto B21;

    B13:
        if (x20 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B20;
        goto B21;

    B17:
        if (x20 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;

    B20:
        TailCall(UnityEngine.Component.get_gameObject);

    B21:
        UnresolvedCall();
    }

    public override void OnDrag(Vector2 pos, Vector2 delta)
    {
        return;
    }

    public override void OnDuoDrag(Vector2 pos, Vector2 delta)
    {
        return;
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        Mysekai.LearnSiteEnvironmentCameraState.GetFollowTarget(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (x20 == 0) goto B14;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        // fcmp s1, s0
        // fcmp s1, #0.0
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        TailCall(Sekai.Mysekai.FieldCameraStateBase.DoTweenCameraSetting);

    B14:
        UnresolvedCall();
    }

    public void OnExit()
    {
        return;
    }

    public override void OnPinch(float distance)
    {
        return;
    }

    public void OnUpdate()
    {
        Mysekai.LearnSiteEnvironmentCameraState.GetFollowTarget(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B10;
        if (x0 == 0) goto B10;
        Mysekai.FieldCamera.UpdatePosition(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x19 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Transform.LookAt);

    B10:
        UnresolvedCall();
    }

    public override void ResetCameraSetting()
    {
        return;
    }

}
