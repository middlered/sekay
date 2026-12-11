// Sekai.Streaming.NameView
namespace Sekai.Streaming;

class NameView
{
    public NameView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private ValueTuple<bool, float> CleckCollision(Vector3 start, Vector3 end, Vector3 center, float radius)
    {
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();

    B54:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // fcmp s9, s0
        if (ArmCondition.LE) goto B56;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B56:
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s9, s0
        if (ArmCondition.LE) goto B59;
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B59:
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B62;
        if ((w8 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B62:
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        if (w8 == 0) goto B34;
        // fcmp s9, s0
        if (ArmCondition.LE) goto B64;

    B33:
        goto B65;

    B34:
        UnresolvedCall();
        // fcmp s9, s0
        if (ArmCondition.GT) goto B33;

    B64:
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:

    B65:
        if ((w8 & (1UL << 0)) != 0) goto B66;
        UnresolvedCall();

    B66:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B67;
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B48;
        goto B51;

    B67:
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        // fcmp s8, #0.0
        if (ArmCondition.LT) goto B51;

    B48:
        // fcmp s0, #0.0
        if (ArmCondition.LT) goto B51;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B51;
        goto B52;

    B51:

    B52:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    private void LateUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        Streaming.NameView.CleckCollision(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.TextMesh.color;
        if ((w20 & (1UL << 0)) == 0) goto B39;

    B39:
        // fcmp s4, s3
        if (ArmCondition.EQ) goto B41;
        if (x0 == 0) goto B22;
        UnityEngine.TextMesh.set_color(/* … */);

    B41:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Camera.fieldOfView;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x0 == 0) goto B22;
        TailCall(UnityEngine.Transform.set_localScale);

    B9:
        return;

    B22:
        UnresolvedCall();
    }

    public void Setup(Camera target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return;
    }

}
