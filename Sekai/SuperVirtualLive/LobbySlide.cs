// Sekai.SuperVirtualLive.LobbySlide
namespace Sekai.SuperVirtualLive;

class LobbySlide
{
    public LobbySlide()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_eulerAngles);

    B2:
        UnresolvedCall();
    }

    public bool CanPlay(Transform player)
    {
        if (x1 == 0) goto B18;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // fcmp s14, s1
        if (ArmCondition.MI) goto B7;
        // fcmp s14, s0
        if (ArmCondition.GT) goto B7;
        UnityEngine.Quaternion.LookRotation(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        // fcmp s0, s1
        // fcmp s0, #0.0
        // fcmp s0, s2
        // fcmp s0, s1
        if (ArmCondition.LE) goto B9;

    B7:

    B8:
        return Result();

    B9:
        _ = UnityEngine.Transform.forward;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B15;
        goto B8;

    B15:
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        // fcmp s0, s1
        goto B8;

    B18:
        UnresolvedCall();
    }

    private void DrawWireCircle(Vector3 center, float radius)
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        goto B6;

    B5:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        UnityEngine.Gizmos.DrawLine(/* … */);
        // cmp w24, #0x41
        if (ArmCondition.EQ) goto B8;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B8:
        return;
    }

    private void OnDrawGizmosSelected()
    {
        UnityEngine.Gizmos.set_color(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B3;
        UnresolvedCall();

    B3:
        SuperVirtualLive.LobbySlide.DrawWireCircle(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        SuperVirtualLive.LobbySlide.DrawWireCircle(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        UnityEngine.Transform.set_eulerAngles(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.forward;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.forward;
        UnityEngine.Gizmos.DrawLine(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TailCall(UnityEngine.Gizmos.DrawLine);

    B19:
        UnresolvedCall();
    }

    private void OnValidate()
    {
        // fcmp s2, s0
        return;
    }

    public Vector3 get_Center()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B3;
        UnresolvedCall();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public float get_DownRadus()
    {
        return Result();
    }

}
