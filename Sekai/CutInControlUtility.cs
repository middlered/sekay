// Sekai.CutInControlUtility
namespace Sekai;

class CutInControlUtility
{
    public static bool CheckCutInSupported(BootDataBase bootData, int[] childIds)
    {
        CutInControlUtility.GetAllEqualCutInKinds(/* … */);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B19;
        // cmp w0, #1
        if (ArmCondition.NE) goto B20;
        TailCall(Sekai.AnotherCutInUtility.GetAnotherCutInSupported);

    B19:
        TailCall(Sekai.NormalCutInUtility.GetNormalCutInSupported);

    B20:
        return Result();
    }

    private static CutInKinds GetAllEqualCutInKinds(int[] childIds)
    {
        if (x0 == 0) goto B2;
        // cmp w8, #1
        if (ArmCondition.LT) goto B2;
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, #6
        if (ArmCondition.NE) goto B16;
        _ = System.String.Chars;
        // cmp w0, #0x32
        // cmp w0, #0x31
        // cmp w8, #2
        if (ArmCondition.GE) goto B17;
        goto B12;

    B16:
        // cmp w8, #2
        if (ArmCondition.LT) goto B12;

    B17:
        goto B20;

    B18:
        // cmp w20, w8
        if (ArmCondition.NE) goto B2;

    B19:
        // cmp x23, x8
        if (ArmCondition.GE) goto B12;

    B20:
        System.Int32.ToString(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, #6
        if (ArmCondition.NE) goto B18;
        _ = System.String.Chars;
        // cmp w0, #0x32
        // cmp w0, #0x31
        // cmp w20, w8
        if (ArmCondition.EQ) goto B19;

    B2:

    B12:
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
        if (w8 != 0) goto B40;
        CutInControlUtility.GetAllEqualCutInKinds(/* … */);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B43;
        // cmp w0, #1
        if (ArmCondition.NE) goto B44;
        TailCall(Sekai.AnotherCutInUtility.SetupCutInFlag);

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

    B40:
        if (w8 == 0) goto B42;
        TailCall(Sekai.Core.Live.CutInFlags.SetDisableAll);

    B42:
        UnresolvedCall();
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

    B43:
        TailCall(Sekai.NormalCutInUtility.SetupCutInFlag);

    B44:
        return;
    }

}
