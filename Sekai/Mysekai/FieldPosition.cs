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
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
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
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (w8 == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (w8 != 0) goto B11;
        goto B14;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (w8 == 0) goto B13;
        if (w8 == 0) goto B14;

    B11:
        if (w8 != 0) goto B17;
        goto B16;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        if (w8 == 0) goto B18;
        if (w8 != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        // fcmp s1, s2
        // fcmp s3, s2
        // fcmp s1, s2
        CallConstructor<Mysekai.GridPosition>(/* … */);
        return Result();

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B17;
        goto B16;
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
