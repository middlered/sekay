// Sekai.Core.Rendering.RenderCharacterRimLight
namespace Sekai.Core.Rendering;

class RenderCharacterRimLight
{
    public RenderCharacterRimLight()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Awake()
    {
        return;
    }

    private void LateUpdate()
    {
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B2;
        // fcmp s0, s1

    B2:
        return;
    }

    private void OnDrawGizmos()
    {
        _ = UnityEngine.Gizmos.color;
        UnityEngine.Gizmos.set_color(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Gizmos.DrawCube(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        UnityEngine.Gizmos.DrawRay(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.up;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.right;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        UnityEngine.Gizmos.DrawRay(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.up;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.right;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        UnityEngine.Gizmos.DrawRay(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.up;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.right;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        UnityEngine.Gizmos.DrawRay(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.up;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.right;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        UnityEngine.Gizmos.DrawRay(/* … */);
        TailCall(UnityEngine.Gizmos.set_color);

    B27:
        UnresolvedCall();
    }

    public void Reset()
    {
        return;
    }

    public void ResetRate(float rate)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;
    }

    public void SetSwitchPreParameter()
    {
        return;
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B19;

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x20 != 0) goto B10;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x20 == 0) goto B5;

    B10:
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        if (x21 == 0) goto B17;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.forward;
        if (x8 == 0) goto B17;
        return;

    B17:
        UnresolvedCall();
    }

    public float get_Brightness()
    {
        return Result();
    }

    public Color get_Color()
    {
        return Result();
    }

    public float get_Intensity()
    {
        return Result();
    }

    public Vector3 get_Vector()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        TailCall(UnityEngine.Quaternion.Internal_MakePositive);

    B2:
        UnresolvedCall();
    }

    public void set_Brightness(float value)
    {
        return;
    }

    public void set_Color(Color value)
    {
        return;
    }

    public void set_Intensity(float value)
    {
        return;
    }

    public void set_Vector(Vector3 value)
    {
        _ = UnityEngine.Component.transform;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x19 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_rotation);

    B2:
        UnresolvedCall();
    }

}
