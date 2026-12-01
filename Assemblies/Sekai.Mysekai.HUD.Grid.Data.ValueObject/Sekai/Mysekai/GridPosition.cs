// Sekai.Mysekai.GridPosition
namespace Sekai.Mysekai;

class GridPosition
{
    static GridPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        if ((w8 & (1UL << 0)) == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B10:
        if (w8 == 0) goto B32;

    B53:
        if ((w8 & (1UL << 0)) == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B13:
        if (w8 == 0) goto B35;

    B54:
        if ((w8 & (1UL << 0)) == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B16:
        if (w8 == 0) goto B38;

    B55:
        if ((w8 & (1UL << 0)) == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B19:
        if (w8 == 0) goto B41;

    B56:
        if ((w8 & (1UL << 0)) == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B22:
        if (w8 == 0) goto B44;

    B57:
        if ((w8 & (1UL << 0)) == 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B25:
        if (w8 == 0) goto B47;

    B58:
        if ((w8 & (1UL << 0)) == 0) goto B48;
        if ((w8 & (1UL << 0)) == 0) goto B49;

    B28:
        if (w8 == 0) goto B50;

    B29:
        return Result();

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B53;

    B32:
        UnresolvedCall();
        goto B53;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B54;

    B35:
        UnresolvedCall();
        goto B54;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B55;

    B38:
        UnresolvedCall();
        goto B55;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B56;

    B41:
        UnresolvedCall();
        goto B56;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B57;

    B44:
        UnresolvedCall();
        goto B57;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B46:
        UnresolvedCall();
        if (w8 != 0) goto B58;

    B47:
        UnresolvedCall();
        goto B58;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B29;

    B50:
        UnresolvedCall();
        goto B29;
    }

    public GridPosition(GridPosition origin)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public GridPosition(Vector3Int tileIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public GridPosition(int x, int y, int z)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public GridPosition(sbyte x, int y, sbyte z)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public GridPosition(sbyte x, sbyte y, sbyte z)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public override bool Equals(object obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B4;
        // cmp x8, x1
        if (ArmCondition.EQ) goto B9;

    B4:
        return Result();

    B9:
        // cmp x8, x9
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        if (w8 == 0) goto B7;
        TailCall(Sekai.Mysekai.GridPosition.op_Equality);

    B7:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.GridPosition.op_Equality);

    B11:
        UnresolvedCall();
    }

    public override int GetHashCode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetHashCode(/* … */);
        return Result();
    }

    public bool get_IsInvalid()
    {
        return Result();
    }

    public float get_Magnitude()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    public sbyte get_X()
    {
        return Result();
    }

    public sbyte get_Y()
    {
        return Result();
    }

    public sbyte get_Z()
    {
        return Result();
    }

    public static GridPosition op_Addition(GridPosition a, GridPosition b)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        goto B4;
    }

    public static bool op_Equality(GridPosition a, GridPosition b)
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        // cmp w9, w8, uxtb
        if (ArmCondition.NE) goto B18;

    B3:
        if (w8 == 0) goto B13;
        // cmp w9, w8, uxtb
        if (ArmCondition.NE) goto B19;

    B5:
        if (w8 == 0) goto B15;
        // cmp w8, w19, lsr #24
        if (ArmCondition.NE) goto B20;

    B7:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        return Result();

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        // cmp w9, w8, uxtb
        if (ArmCondition.EQ) goto B3;

    B18:
        return Result();

    B13:
        UnresolvedCall();
        // cmp w9, w8, uxtb
        if (ArmCondition.EQ) goto B5;

    B19:
        return Result();

    B15:
        UnresolvedCall();
        // cmp w8, w19, lsr #24
        if (ArmCondition.EQ) goto B7;

    B20:
        return Result();
    }

    public static bool op_Inequality(GridPosition a, GridPosition b)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.GridPosition.op_Equality(/* … */);
        return Result();
    }

    public static GridPosition op_Subtraction(GridPosition a, GridPosition b)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        goto B4;
    }

    private void set_IsInvalid(bool value)
    {
        return;
    }

    public void set_X(sbyte value)
    {
        return;
    }

    public void set_Y(sbyte value)
    {
        return;
    }

    public void set_Z(sbyte value)
    {
        return;
    }

}
