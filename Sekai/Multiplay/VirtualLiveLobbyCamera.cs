// Sekai.Multiplay.VirtualLiveLobbyCamera
namespace Sekai.Multiplay;

class VirtualLiveLobbyCamera
{
    public VirtualLiveLobbyCamera()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void AddDistance(float delta)
    {
        // fcmp s0, s1
        // fcmp s0, s2
        return;
    }

    protected void AdjustTargetPosition()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        // fcmp s0, s3
        // fcmp s0, s4
        // fcmp s2, s3
        // fcmp s2, s5
        return;

    B9:
        UnresolvedCall();
    }

    public virtual void BindFollowTarget(Transform t)
    {
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        _ = UnityEngine.Transform.position;
        TailCall(Sekai.Multiplay.VirtualLiveLobbyCamera.AdjustTargetPosition);

    B2:
        UnresolvedCall();
    }

    public virtual void UpdateProcess()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B3:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.position;
        // fcmp s0, s3
        // fcmp s0, s4
        // fcmp s2, s3
        // fcmp s2, s5
        _ = UnityEngine.Component.transform;
        UnityEngine.Quaternion.LookRotation(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.Transform.set_rotation(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Transform.set_position);

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public float get_FocusFarMax()
    {
        return Result();
    }

    public float get_FocusLeftMax()
    {
        return Result();
    }

    public float get_FocusNearMax()
    {
        return Result();
    }

    public float get_FocusRightMax()
    {
        return Result();
    }

    public virtual Camera get_ViewCamera()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    public void set_FocusFarMax(float value)
    {
        return;
    }

    public void set_FocusLeftMax(float value)
    {
        return;
    }

    public void set_FocusNearMax(float value)
    {
        return;
    }

    public void set_FocusRightMax(float value)
    {
        return;
    }

}
