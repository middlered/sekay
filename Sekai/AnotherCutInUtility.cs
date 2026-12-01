// Sekai.AnotherCutInUtility
namespace Sekai;

class AnotherCutInUtility
{
    public static bool GetAnotherCutInSupported(BootDataBase bootData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        // cmp w9, w11
        if (ArmCondition.LO) goto B5;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B16;

    B5:
        // cmp w9, w11
        if (ArmCondition.LO) goto B7;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B16;

    B7:
        // cmp w9, w11
        if (ArmCondition.LO) goto B9;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B16;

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
        // cmp x11, x10
        if (ArmCondition.EQ) goto B17;

    B15:
        // cmp w9, w11
        if (ArmCondition.HS) goto B18;

    B16:
        return Result();

    B17:
        return Result();

    B18:
        // cmp x8, x10
        return Result();
    }

    public static int GetParentId(int cutInId)
    {
        return Result();
    }

    public static bool IsCutInEnable(MusicCategory musicCategory)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B4;
        return Result();

    B4:
        if (w8 == 0) goto B6;
        TailCall(Sekai.Core.Live.CutInFlags.get_IsCutInEnabled);

    B6:
        UnresolvedCall();
        TailCall(Sekai.Core.Live.CutInFlags.get_IsCutInEnabled);
    }

    private static void SetMulti(MultiLiveBootData liveBootData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        if (x8 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        DeckUtility.CollectValidAnotherCutInSettingsDeck(/* … */);
        if (w9 != 0) goto B12;
        goto B35;

    B13:
        if (w8 == 0) goto B36;
        TailCall(Sekai.Core.Live.CutInFlags.SetDisableAll);

    B15:
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        DeckUtility.CollectValidAnotherCutInSettingsMulti(/* … */);
        if (w9 == 0) goto B35;

    B12:
        TailCall(Sekai.Core.Live.CutInFlags.SetFlag);

    B35:
        UnresolvedCall();
        TailCall(Sekai.Core.Live.CutInFlags.SetFlag);

    B36:
        UnresolvedCall();
        TailCall(Sekai.Core.Live.CutInFlags.SetDisableAll);

    B20:
        UnresolvedCall();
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
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        // cmp w8, w11
        if (ArmCondition.LO) goto B5;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B17;

    B5:
        // cmp w8, w11
        if (ArmCondition.LO) goto B7;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B17;

    B7:
        // cmp w8, w11
        if (ArmCondition.LO) goto B9;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B17;

    B9:
        // cmp w8, w11
        if (ArmCondition.LO) goto B11;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B20;

    B11:
        // cmp w8, w11
        if (ArmCondition.LO) goto B13;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B20;

    B13:
        // cmp w8, w12
        if (ArmCondition.LO) goto B15;
        // cmp x12, x11
        if (ArmCondition.EQ) goto B29;

    B15:
        // cmp w8, w12
        if (ArmCondition.LO) goto B17;
        // cmp x9, x11
        if (ArmCondition.EQ) goto B30;

    B17:
        if (w8 == 0) goto B36;
        TailCall(Sekai.Core.Live.CutInFlags.SetDisableAll);

    B36:
        UnresolvedCall();
        TailCall(Sekai.Core.Live.CutInFlags.SetDisableAll);

    B20:
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        DeckUtility.CollectValidAnotherCutInSettingsDeck(/* … */);
        if (w9 == 0) goto B41;
        TailCall(Sekai.Core.Live.CutInFlags.SetFlag);

    B41:
        UnresolvedCall();
        TailCall(Sekai.Core.Live.CutInFlags.SetFlag);

    B29:

    B30:
        // cmp w8, w12
        if (ArmCondition.HS) goto B43;
        TailCall(Sekai.AnotherCutInUtility.SetMulti);

    B43:
        // cmp x8, x11
        TailCall(Sekai.AnotherCutInUtility.SetMulti);

    B33:
        UnresolvedCall();
    }

}
