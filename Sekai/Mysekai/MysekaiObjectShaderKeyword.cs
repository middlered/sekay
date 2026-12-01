// Sekai.Mysekai.MysekaiObjectShaderKeyword
namespace Sekai.Mysekai;

class MysekaiObjectShaderKeyword
{
    private static string CreateKeyword(ObjectShaderUsage usage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B4;
        System.String.ToUpper(/* … */);
        System.String.Concat(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static string GetUsageKeyword(ObjectShaderUsage usage)
    {
        _ = Mysekai.MysekaiObjectShaderKeyword.ObjectShaderUsageKeywords;
        if (x0 == 0) goto B3;
        // cmp w8, w19
        if (ArmCondition.LS) goto B4;
        return Result();

    B3:
        UnresolvedCall();

    B4:
        UnresolvedCall();
    }

    public static string[] get_ObjectShaderUsageKeywords()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B43;
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B64;
        UnresolvedCall();

    B64:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B51;
        _ = System.Array.Length;
        UnresolvedCall();
        UnresolvedCall();
        System.Array.GetEnumerator(/* … */);

    B9:
        if (x21 == 0) goto B45;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if (x21 == 0) goto B46;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if (x0 == 0) goto B47;
        // cmp x8, x9
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();

    B28:
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B44;
        System.String.ToUpper(/* … */);
        System.String.Concat(/* … */);
        if (x21 == 0) goto B44;
        // cmp w23, w8
        if (ArmCondition.HS) goto B48;
        UnresolvedCall();
        goto B9;

    B32:

    B33:
        UnresolvedCall();
        if (x0 == 0) goto B41;
        if (x9 == 0) goto B68;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B68:
        UnresolvedCall();
        goto B69;

    B39:

    B69:
        CallIndirect(x9);

    B41:
        if (x19 != 0) goto B52;

    B43:
        return Result();

    B44:
        UnresolvedCall();
        goto B50;

    B45:
        UnresolvedCall();
        goto B50;

    B46:
        UnresolvedCall();
        goto B50;

    B47:
        UnresolvedCall();
        goto B50;

    B48:
        UnresolvedCall();
        goto B50;

    B49:
        UnresolvedCall();

    B50:

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;

    B70:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        goto B33;

    B72:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
