// Sekai.MysekaiFixtureColorId
namespace Sekai;

class MysekaiFixtureColorId
{
    public MysekaiFixtureColorId(int value)
    {
        TailCall(Sekai.MysekaiFixtureColorId.Validate);
    }

    public int AsArrayIndex()
    {
        return Result();
    }

    public int AsPrimitive()
    {
        return Result();
    }

    public bool Equals(MysekaiFixtureColorId other)
    {
        System.Int32.Equals(/* … */);
        return Result();
    }

    public override bool Equals(object obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        System.Object.GetType(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if (w0 == 0) goto B9;
        // cmp x8, x9
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        goto B14;

    B8:
        return Result();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if (w0 == 0) goto B15;
        // cmp x8, x9
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();

    B14:
        System.Int32.Equals(/* … */);
        return Result();

    B15:
        System.Int32.Equals(/* … */);
        return Result();

    B16:
        UnresolvedCall();
    }

    public override int GetHashCode()
    {
        System.Int32.GetHashCode(/* … */);
        return Result();
    }

    public override string ToString()
    {
        System.Int32.ToString(/* … */);
        return Result();
    }

    public string ToString(string format, IFormatProvider formatProvider)
    {
        System.Int32.ToString(/* … */);
        return Result();
    }

    private void Validate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        // cmp w8, #0
        if (ArmCondition.LE) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #0
        if (ArmCondition.GT) goto B2;

    B4:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B6:
        if (w8 == 0) goto B14;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        CP.LogUtility.LogError(/* … */);
        return;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B9;
    }

    public static bool op_Equality(MysekaiFixtureColorId x, MysekaiFixtureColorId y)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TailJumpIndirect(x4);

    B4:
        UnresolvedCall();
    }

    public static MysekaiFixtureColorId op_Explicit(int value)
    {
        MysekaiFixtureColorId.Validate(/* … */);
        return Result();
    }

    public static int op_Explicit(MysekaiFixtureColorId value)
    {
        return Result();
    }

    public static bool op_Inequality(MysekaiFixtureColorId x, MysekaiFixtureColorId y)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        return Result();

    B4:
        UnresolvedCall();
    }

}
