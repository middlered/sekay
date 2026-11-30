// Sekai.Mysekai.HUD.GridColorProfileLoader
namespace Sekai.Mysekai.HUD;

class GridColorProfileLoader
{
    public static GridColorProfile LoadColorProfile(IGridColorData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B13;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        // cmp w0, #0
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B13:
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
