// Sekai.CutInControlUtility
namespace Sekai;

class CutInControlUtility
{
    public static bool CheckCutInSupported(BootDataBase bootData, int[] childIds)
    {
        if (x1 == 0) goto B2;
        // cmp x8, #0
        // ccmp w8, #1, #8, ne
        if (ArmCondition.GE) goto B3;

    B2:
        return Result();

    B3:
        goto B7;

    B4:
        if (x21 == 0) goto B6;

    B5:
        // cmp w24, w8
        if (ArmCondition.NE) goto B2;

    B6:
        // cmp x21, x9
        if (ArmCondition.GE) goto B11;

    B7:
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B15;
        // cmp w8, #6
        if (ArmCondition.NE) goto B4;
        _ = System.String.Chars;
        // cmp w0, #0x32
        // cmp w0, #0x31
        if (x21 != 0) goto B5;
        goto B6;

    B11:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        AnotherCutInUtility.GetAnotherCutInSupported(/* … */);
        return Result();

    B14:
        NormalCutInUtility.GetNormalCutInSupported(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    private static CutInKinds GetAllEqualCutInKinds(int[] childIds)
    {
        if (x0 == 0) goto B3;
        // cmp x8, #0
        // ccmp w8, #1, #8, ne
        if (ArmCondition.GE) goto B4;

    B3:
        return Result();

    B4:
        goto B6;

    B5:
        // cmp x20, x8
        if (ArmCondition.GE) goto B3;

    B6:
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, #6
        if (ArmCondition.NE) goto B10;
        _ = System.String.Chars;
        // cmp w0, #0x32
        // cmp w0, #0x31
        if (x20 != 0) goto B11;
        goto B5;

    B10:
        if (x20 == 0) goto B5;

    B11:
        // cmp w23, w0
        if (ArmCondition.EQ) goto B5;
        return Result();

    B13:
        UnresolvedCall();
    }

    private static CutInKinds GetCutInKinds(int cutInId)
    {
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B4;
        // cmp w8, #6
        if (ArmCondition.NE) goto B3;
        _ = System.String.Chars;
        // cmp w0, #0x32
        // cmp w0, #0x31
        return Result();

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public static void SetupCutInFlag(LiveBootDataBase liveBootData, int[] childIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        if (w8 != 0) goto B24;
        if (x20 == 0) goto B15;
        if (x8 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        goto B9;

    B8:
        // cmp x21, x9
        if (ArmCondition.GE) goto B31;

    B9:
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B35;
        // cmp w8, #6
        if (ArmCondition.NE) goto B13;
        _ = System.String.Chars;
        // cmp w0, #0x32
        // cmp w0, #0x31
        if (x21 != 0) goto B14;
        goto B8;

    B13:
        if (x21 == 0) goto B8;

    B14:
        // cmp w24, w8
        if (ArmCondition.EQ) goto B8;

    B15:
        return;

    B16:
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) == 0) goto B28;

    B18:
        if (w8 == 0) goto B29;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        TailCall(Sekai.Core.Live.CutInFlags.SetDisableAll);

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B28:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B31:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B34;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        AnotherCutInUtility.SetupCutInFlag(/* … */);
        return;

    B34:
        NormalCutInUtility.SetupCutInFlag(/* … */);
        return;

    B35:
        UnresolvedCall();
    }

}
