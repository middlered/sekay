// Sekai.SuperVirtualLive.NavigationPropertyConst
namespace Sekai.SuperVirtualLive;

class NavigationPropertyConst
{
    static NavigationPropertyConst()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        SuperVirtualLive.NavigationPropertyConst.InitializeMasks(/* … */);
        TailCall(Unresolved);
    }

    public static NavigationPropertyConst.AreaType GetAreaType(int mask)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;

    B3:
        UnresolvedCall();

    B4:
        if (x8 == 0) goto B14;
        // cmp w20, w9
        if (ArmCondition.GE) goto B12;
        if (w9 != 0) goto B8;
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B8:
        // cmp w20, w9
        if (ArmCondition.HS) goto B15;
        if (ArmCondition.EQ) goto B13;
        if (w8 != 0) goto B4;
        goto B3;

    B12:

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public static int GetMask(NavigationPropertyConst.AreaType mask)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x8 == 0) goto B7;

    B3:
        // cmp w9, w19
        if (ArmCondition.LS) goto B8;
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    private static int[] InitializeMasks()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        System.Enum.ToString(/* … */);
        UnityEngine.AI.NavMesh.GetAreaFromName(/* … */);
        // cmp x20, x8
        if (ArmCondition.HS) goto B8;
        // cmp x20, w8, sxtw
        if (ArmCondition.LT) goto B5;

    B7:
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

}
