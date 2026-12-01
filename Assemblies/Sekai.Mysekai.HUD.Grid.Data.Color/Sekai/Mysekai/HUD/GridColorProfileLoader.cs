// Sekai.Mysekai.HUD.GridColorProfileLoader
namespace Sekai.Mysekai.HUD;

class GridColorProfileLoader
{
    public static GridColorProfile LoadColorProfile(IGridColorData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (w9 == 0) goto B29;

    B25:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B26:
        if (w9 == 0) goto B31;

    B27:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B5:
        return Result();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w9 != 0) goto B25;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B26;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Object.op_Equality(/* … */);
        // cmp w0, #0
        UnresolvedCall();
        if (w9 != 0) goto B27;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B14:
        if (x19 == 0) goto B23;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if (x0 == 0) goto B23;
        TailCall(Sekai.Mysekai.HUD.GridColorProfileTable.GetGridColorProfile);

    B23:
        UnresolvedCall();
    }

    public static GridColorProfileTable LoadTable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        // cmp w0, #0
        return Result();
    }

}
