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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // fcmp s9, s0
        if (ArmCondition.LE) goto B9;
        if (w8 != 0) goto B13;
        goto B12;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s9, s0
        if (ArmCondition.LE) goto B18;
        if (w8 != 0) goto B22;
        goto B21;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B27;
        if (w8 != 0) goto B31;
        goto B30;

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        if (w8 == 0) goto B34;
        // fcmp s9, s0
        if (ArmCondition.LE) goto B35;

    B33:
        goto B38;

    B34:
        UnresolvedCall();
        // fcmp s9, s0
        if (ArmCondition.GT) goto B33;

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B45;
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B48;
        goto B51;

    B45:
        if (w8 != 0) goto B47;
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
        if (w8 == 0) goto B9;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B22;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Streaming.NameView.CleckCollision(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.TextMesh.color;
        // tst x20, #1
        if ((w20 & (1UL << 0)) != 0) goto B10;
        goto B11;

    B9:
        return;

    B10:

    B11:
        if (x0 == 0) goto B22;
        UnityEngine.TextMesh.set_color(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Camera.fieldOfView;
        UnresolvedCall();
        if (w8 == 0) goto B20;
        if (w8 == 0) goto B21;

    B15:
        UnresolvedCall();
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x20 == 0) goto B22;
        TailCall(UnityEngine.Transform.set_localScale);

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B21:
        UnresolvedCall();
        goto B15;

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
