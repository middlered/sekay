// Sekai.Core.Live.CutInFlags
namespace Sekai.Core.Live;

class CutInFlags
{
    static CutInFlags()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public static int CutInFlagCount()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        return Result();
    }

    public static bool IsCutInActive(CutInClip clip)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B26;
        if ((w19 & (1UL << 31)) != 0) goto B12;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B26;
        // cmp w19, w9
        if (ArmCondition.GE) goto B12;
        if (w9 != 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B26;

    B10:
        // cmp w19, w9
        if (ArmCondition.HS) goto B27;
        return Result();

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x8 == 0) goto B26;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B17:
        if (w8 == 0) goto B25;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B25:
        UnresolvedCall();
        goto B18;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    public static bool IsCutInActive(int cutInOrder)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 31)) != 0) goto B11;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B25;
        // cmp w9, w19
        if (ArmCondition.LE) goto B11;
        if (w9 != 0) goto B9;
        UnresolvedCall();
        if (x8 == 0) goto B25;

    B9:
        // cmp w9, w19
        if (ArmCondition.LS) goto B26;
        return Result();

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B25;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        goto B17;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    public static void SetDisableAll()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        UnresolvedCall();

    B5:
        if (w8 == 0) goto B7;
        TailCall(Sekai.Core.Live.CutInFlags.SetFlag);

    B7:
        UnresolvedCall();
        TailCall(Sekai.Core.Live.CutInFlags.SetFlag);

    B8:
        UnresolvedCall();
    }

    public static void SetFlag(bool[] isCutInEnabled)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (w8 == 0) goto B20;
        TailCall(Unresolved);

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogError);

    B20:
        UnresolvedCall();
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;
    }

    public static bool get_IsCutInEnabled()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B3;

    B6:

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x9 == 0) goto B16;
        // cmp x20, x8
        if (ArmCondition.GE) goto B3;
        if (w8 != 0) goto B19;
        UnresolvedCall();
        if (x9 == 0) goto B16;

    B19:
        // cmp x20, x8
        if (ArmCondition.HS) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B7;
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

}
