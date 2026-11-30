// Sekai.NormalCutInUtility
namespace Sekai;

class NormalCutInUtility
{
    public static bool GetNormalCutInSupported(BootDataBase bootData)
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
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        // cmp w9, w11
        if (ArmCondition.LO) goto B5;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B18;

    B5:
        // cmp w9, w11
        if (ArmCondition.LO) goto B7;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B18;

    B7:
        // cmp w9, w11
        if (ArmCondition.LO) goto B9;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B18;

    B9:
        // cmp w9, w11
        if (ArmCondition.LO) goto B11;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B18;

    B11:
        // cmp w9, w11
        if (ArmCondition.LO) goto B13;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B18;

    B13:
        // cmp w9, w11
        if (ArmCondition.LO) goto B15;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B18;

    B15:
        // cmp w9, w11
        if (ArmCondition.LO) goto B17;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B18;

    B17:
        return Result();

    B18:
        return Result();
    }

    public static void SetupCutInFlag(LiveBootDataBase liveBootData)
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
        if (x19 == 0) goto B15;
        // cmp w9, w11
        if (ArmCondition.LO) goto B5;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B17;

    B5:
        // cmp w9, w11
        if (ArmCondition.LO) goto B7;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B17;

    B7:
        // cmp w9, w11
        if (ArmCondition.LO) goto B9;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B17;

    B9:
        // cmp w9, w11
        if (ArmCondition.LO) goto B11;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B17;

    B11:
        // cmp w9, w11
        if (ArmCondition.LO) goto B13;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B17;

    B13:
        // cmp w9, w11
        if (ArmCondition.LO) goto B15;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B17;

    B15:
        if (w8 == 0) goto B22;
        TailCall(Sekai.Core.Live.CutInFlags.SetDisableAll);

    B17:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        UnresolvedCall();

    B20:
        if (w8 == 0) goto B23;
        TailCall(Sekai.Core.Live.CutInFlags.SetFlag);

    B22:
        UnresolvedCall();
        TailCall(Sekai.Core.Live.CutInFlags.SetDisableAll);

    B23:
        UnresolvedCall();
        TailCall(Sekai.Core.Live.CutInFlags.SetFlag);

    B24:
        UnresolvedCall();
    }

}
