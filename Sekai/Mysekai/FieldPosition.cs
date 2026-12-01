// Sekai.Mysekai.FieldPosition
namespace Sekai.Mysekai;

class FieldPosition
{
    public FieldPosition(Vector3 pos)
    {
        return Result();
    }

    public FieldPosition(float x, float y, float z)
    {
        return Result();
    }

    public override bool Equals(object obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        // cmp x8, x1
        if (ArmCondition.NE) goto B16;
        // cmp x8, x9
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B16;
        goto B10;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.PL) goto B16;

    B10:
        if (w8 == 0) goto B15;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B16;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        // fcmp s0, s1
        goto B17;

    B15:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.MI) goto B12;

    B16:

    B17:
        return Result();

    B21:
        UnresolvedCall();
    }

    public static FieldPosition FromRaycastHit(RaycastHit hit, Vector3 ownerPosition)
    {
        _ = UnityEngine.RaycastHit.point;
        return Result();
    }

    public override int GetHashCode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHashCode(/* … */);
        return Result();
    }

    public GridPosition ToGridPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (w9 == 0) goto B29;

    B26:
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B10:
        if (w8 == 0) goto B30;

    B27:
        goto B15;

    B28:
        UnresolvedCall();
        if (w9 != 0) goto B26;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B27;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        // fcmp s1, s2
        // fcmp s3, s2
        // fcmp s1, s2
        CallConstructor<Mysekai.GridPosition>(/* … */);
        return Result();
    }

    public Vector3 ToVector3()
    {
        return Result();
    }

    public float get_Magnitude()
    {
        return Result();
    }

    public float get_X()
    {
        return Result();
    }

    public float get_Y()
    {
        return Result();
    }

    public float get_Z()
    {
        return Result();
    }

    public static FieldPosition op_Addition(FieldPosition a, FieldPosition b)
    {
        return Result();
    }

    public static bool op_Equality(FieldPosition a, FieldPosition b)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B12;
        goto B6;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.PL) goto B12;

    B6:
        if (w8 == 0) goto B11;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B12;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // fcmp s0, s1
        return Result();

    B11:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.MI) goto B8;

    B12:
        return Result();
    }

    public static bool op_Inequality(FieldPosition a, FieldPosition b)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.PL) goto B3;

    B6:
        if (w8 == 0) goto B9;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B3;
        goto B10;

    B9:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.PL) goto B3;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        // fcmp s0, s1
        return Result();
    }

    public static FieldPosition op_Subtraction(FieldPosition a, FieldPosition b)
    {
        return Result();
    }

    public void set_X(float value)
    {
        return;
    }

    public void set_Y(float value)
    {
        return;
    }

    public void set_Z(float value)
    {
        return;
    }

}
