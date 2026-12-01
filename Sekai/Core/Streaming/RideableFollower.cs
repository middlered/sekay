// Sekai.Core.Streaming.RideableFollower
namespace Sekai.Core.Streaming;

class RideableFollower
{
    public RideableFollower()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B46;
        if (x8 == 0) goto B47;
        if (w8 == 0) goto B46;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        // fcmp s11, #0.0
        if ((w8 & (1UL << 0)) != 0) goto B12;
        if (x20 == 0) goto B48;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.op_Multiply(/* … */);
        _ = UnityEngine.Transform.rotation;
        if ((w28 & (1UL << 0)) != 0) goto B11;
        UnityEngine.Quaternion.Slerp(/* … */);
        goto B11;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B46;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B47;
        _ = UnityEngine.Transform.parent;
        if (w8 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;

    B29:
        if (x20 == 0) goto B47;
        _ = UnityEngine.Transform.position;
        if (w8 != 0) goto B37;
        goto B36;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (x20 == 0) goto B47;
        _ = UnityEngine.Transform.rotation;
        goto B43;

    B40:
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:

    B43:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B47;
        // fcmp s1, s2
        // fcmp s1, #0.0
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        UnityEngine.Quaternion.Slerp(/* … */);
        if (x20 == 0) goto B47;
        UnityEngine.Transform.set_rotation(/* … */);

    B46:
        return;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetFollowInfos(List<RideableFollowInfo> infos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x20 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B19;
        UnresolvedCall();
        goto B9;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_IsActiveFollow()
    {
        return Result();
    }

    public float get_TotalWeight()
    {
        return Result();
    }

    public void set_IsActiveFollow(bool value)
    {
        return;
    }

    public void set_TotalWeight(float value)
    {
        return;
    }

}
