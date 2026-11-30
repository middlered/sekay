// Sekai.Mysekai.MysekaiUniqueID
namespace Sekai.Mysekai;

class MysekaiUniqueID
{
    static MysekaiUniqueID()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Guid.NewGuid(/* … */);
        System.Guid.GetHashCode(/* … */);
        System.Guid.GetHashCode(/* … */);
        UnresolvedCall();
        return Result();
    }

    public MysekaiUniqueID()
    {
        CallConstructor<System.Object>(/* … */);
        System.Guid.NewGuid(/* … */);
        System.Guid.GetHashCode(/* … */);
        return Result();
    }

    public MysekaiUniqueID(string guid)
    {
        CallConstructor<System.Object>(/* … */);
        System.Guid.Parse(/* … */);
        System.Guid.GetHashCode(/* … */);
        return Result();
    }

    public static MysekaiUniqueID Build(string uniqueId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Guid.Parse(/* … */);
        System.Guid.GetHashCode(/* … */);
        return Result();
    }

    public bool Equals(MysekaiUniqueID other)
    {
        // cmp x8, #0
        if (x0 == 0) goto B3;
        if (x1 == 0) goto B3;
        TailCall(System.Guid.op_Equality);

    B3:
        return Result();
    }

    public override bool Equals(object obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp x8, #0
        if (x20 == 0) goto B7;
        if (x19 == 0) goto B7;
        System.Object.GetType(/* … */);
        System.Object.GetType(/* … */);
        if (w8 == 0) goto B8;
        System.Type.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B6:

    B7:
        return Result();

    B8:
        UnresolvedCall();
        System.Type.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B9:
        // cmp w10, w9
        if (ArmCondition.LO) goto B12;
        // cmp x8, x1
        if (ArmCondition.NE) goto B12;
        TailCall(System.Guid.op_Equality);

    B12:
        UnresolvedCall();
    }

    public override int GetHashCode()
    {
        TailCall(System.Guid.GetHashCode);
    }

    public override string ToString()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(System.Guid.ToString);
    }

    public int get_HashCode()
    {
        return Result();
    }

    public static MysekaiUniqueID get_InValid()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static bool op_Equality(MysekaiUniqueID a, MysekaiUniqueID b)
    {
        // cmp x8, #0
        if (x0 == 0) goto B3;
        if (x1 == 0) goto B3;
        TailCall(System.Guid.op_Equality);

    B3:
        return Result();
    }

    public static bool op_Inequality(MysekaiUniqueID a, MysekaiUniqueID b)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp x8, #0
        if (x20 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp x8, #0
        if (x20 == 0) goto B3;

    B6:
        if (x19 == 0) goto B3;
        System.Guid.op_Equality(/* … */);
        return Result();
    }

}
