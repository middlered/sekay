// Sekai.Live.LiveConfig
namespace Sekai.Live;

class LiveConfig
{
    static LiveConfig()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        if (x19 == 0) goto B39;
        if (w8 == 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B39;
        if (w8 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B38;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B39;
        if (w8 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B38;
        // cmp w8, #2
        if (ArmCondition.LS) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B39;
        if (w8 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B38;
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B39;
        if (w8 == 0) goto B38;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B38;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B38;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B38;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B38;
        UnresolvedCall();
        // cmp w8, #5
        if (ArmCondition.LS) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B39;
        if (w8 == 0) goto B38;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B38;
        // cmp w8, #2
        if (ArmCondition.LS) goto B38;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B38;
        // cmp w8, #4
        if (ArmCondition.LS) goto B38;
        // cmp w8, #5
        if (ArmCondition.EQ) goto B38;
        // cmp w8, #6
        if (ArmCondition.LS) goto B38;
        // cmp w8, #7
        if (ArmCondition.EQ) goto B38;
        // cmp w8, #8
        if (ArmCondition.LS) goto B38;
        // cmp w8, #9
        if (ArmCondition.EQ) goto B38;
        // cmp w8, #0xa
        if (ArmCondition.LS) goto B38;
        // cmp w8, #0xb
        if (ArmCondition.EQ) goto B38;
        UnresolvedCall();
        return Result();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    public static float CalcFrameToTime(float frame)
    {
        return Result();
    }

    public static ValueTuple<NoteResult, NoteResultDescription> CalculateDefaultNoteResult(INote note, float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x9);
        if (x9 == 0) goto B19;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B11;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (w9 != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        // cmp w0, #0
        Live.LiveConfig.GetJudgeResultInternal(/* … */);
        return Result();

    B22:
        CallIndirect(x8);
        if (w9 != 0) goto B21;
        goto B20;

    B16:
        UnresolvedCall();
    }

    public static ValueTuple<NoteResult, NoteResultDescription> CalculateFlickNoteResult(INote note, float time, bool isDirection)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x9);
        if (x9 == 0) goto B19;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B11;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (w9 != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        // cmp w0, #0
        Live.LiveConfig.GetJudgeResultInternal(/* … */);
        return Result();

    B22:
        CallIndirect(x8);
        if (w9 != 0) goto B21;
        goto B20;

    B16:
        UnresolvedCall();
    }

    public static ValueTuple<NoteResult, NoteResultDescription> CalculateFrictionFlickNoteResult(INote note, float time, bool isDirection)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x9);
        if (x9 == 0) goto B19;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B11;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (w9 != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        // cmp w0, #0
        Live.LiveConfig.GetJudgeResultInternal(/* … */);
        return Result();

    B22:
        CallIndirect(x8);
        if (w9 != 0) goto B21;
        goto B20;

    B16:
        UnresolvedCall();
    }

    public static ValueTuple<NoteResult, NoteResultDescription> CalculateLongEndFlickNoteResult(INote note, float time, bool isDirection)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x9);
        if (x9 == 0) goto B19;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B11;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (w9 != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        // cmp w0, #0
        Live.LiveConfig.GetJudgeResultInternal(/* … */);
        return Result();

    B22:
        CallIndirect(x8);
        if (w9 != 0) goto B21;
        goto B20;

    B16:
        UnresolvedCall();
    }

    public static ValueTuple<NoteResult, NoteResultDescription> CalculateLongEndNoteResult(INote note, float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x9);
        if (x9 == 0) goto B19;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B11;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (w9 != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        // cmp w0, #0
        Live.LiveConfig.GetJudgeResultInternal(/* … */);
        return Result();

    B22:
        CallIndirect(x8);
        if (w9 != 0) goto B21;
        goto B20;

    B16:
        UnresolvedCall();
    }

    public static ValueTuple<NoteResult, NoteResultDescription> CalculateLongStartNoteResult(INote note, float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x9);
        if (x9 == 0) goto B19;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B11;

    B19:
        UnresolvedCall();
        CallIndirect(x8);
        if (w9 != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        // cmp w0, #0
        Live.LiveConfig.GetJudgeResultInternal(/* … */);
        return Result();

    B22:
        CallIndirect(x8);
        if (w9 != 0) goto B21;
        goto B20;

    B16:
        UnresolvedCall();
    }

    public static string GetEffectBundleName(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public static string GetFeverBundleName(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    private static ValueTuple<NoteResult, NoteResultDescription> GetJudgeResultInternal(float offset, JudgeFrameType judgeFrameType, bool isDirection)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if (x0 == 0) goto B9;

    B3:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B16;
        // fcmp s1, s8
        if (ArmCondition.LS) goto B17;
        goto B19;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B9:
        UnresolvedCall();

    B10:

    B11:
        // fcmp s0, s8
        if (ArmCondition.GE) goto B15;
        // fcmp s0, s8
        if (ArmCondition.GE) goto B23;
        // fcmp s12, s8
        // fcmp s0, s8
        if (w8 != 0) goto B25;
        goto B24;

    B15:
        goto B26;

    B16:
        UnresolvedCall();
        // fcmp s1, s8
        if (ArmCondition.HI) goto B19;

    B17:
        if (w8 == 0) goto B27;
        // fcmp s0, s8
        if (ArmCondition.GE) goto B28;

    B19:
        // fcmp s0, s8
        if (ArmCondition.HI) goto B11;
        // fcmp s15, s8
        if (ArmCondition.LT) goto B11;
        if (w8 != 0) goto B25;
        goto B24;

    B23:
        if (w8 != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        Live.LiveConfig.GetNoteResultDescription(/* … */);

    B26:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B27:
        UnresolvedCall();
        // fcmp s0, s8
        if (ArmCondition.LT) goto B19;

    B28:
        if (w8 != 0) goto B25;
        goto B24;
    }

    public static string GetNoteBundleName(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public static float GetNoteDisplayOffsetTime(float noteSpeed)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B26;

    B24:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B3:
        if (w8 == 0) goto B12;

    B4:
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B27;

    B5:
        if (w8 == 0) goto B30;

    B25:
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B7:
        if (w8 == 0) goto B23;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B24;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B5;

    B27:
        // fcmp s0, #0.0
        // fcmp s0, s8
        UnresolvedCall();
        // fcmp s0, s8
        // fcmp s0, #0.0
        if (w8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B15:
        if (w8 == 0) goto B20;

    B16:
        if (w8 != 0) goto B25;
        goto B30;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B23:
        UnresolvedCall();
        goto B8;
    }

    public static float GetNoteLineCenterProgress(float t, INote startNote)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B13;

    B8:
        // cmp w0, #2
        if (ArmCondition.NE) goto B11;
        if (w8 == 0) goto B15;
        TailCall(CP.Easing.Quad.EaseIn);

    B11:
        return Result();

    B12:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.NE) goto B8;

    B13:
        if (w8 == 0) goto B16;
        TailCall(CP.Easing.Quad.EaseOut);

    B15:
        UnresolvedCall();
        TailCall(CP.Easing.Quad.EaseIn);

    B16:
        UnresolvedCall();
        TailCall(CP.Easing.Quad.EaseOut);

    B17:
        UnresolvedCall();
    }

    public static float GetNoteLineParentProgress(float time, INote startNote, INote endNote)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x9);
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x9);
        if (x19 == 0) goto B20;

    B14:
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B43;

    B19:
        CallIndirect(x9);
        if (x19 != 0) goto B14;

    B20:
        UnresolvedCall();

    B21:

    B43:
        CallIndirect(x9);
        // fcmp s0, s1
        // fcmp s0, #0.0
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.NE) goto B31;

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        CP.Easing.Quad.EaseIn(/* … */);
        goto B41;

    B30:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B27;

    B31:
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B38;
        goto B42;

    B37:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.NE) goto B42;

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        CP.Easing.Quad.EaseOut(/* … */);

    B41:

    B42:
        return Result();
    }

    public static string GetNotePreviewBundleName(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    private static NoteResultDescription GetNoteResultDescription(float judgeOffsetTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // fcmp s1, s8
        if (ArmCondition.LS) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // fcmp s1, s8
        if (ArmCondition.HI) goto B8;

    B6:
        if (w8 == 0) goto B15;
        // fcmp s0, s8
        if (ArmCondition.GE) goto B16;

    B8:
        if (w8 == 0) goto B11;
        // fcmp s0, s8
        if (ArmCondition.PL) goto B12;

    B10:
        return Result();

    B11:
        UnresolvedCall();
        // fcmp s0, s8
        if (ArmCondition.MI) goto B10;

    B12:
        if (w8 == 0) goto B17;
        // fcmp s0, s8
        if (ArmCondition.LE) goto B18;

    B14:
        return Result();

    B15:
        UnresolvedCall();
        // fcmp s0, s8
        if (ArmCondition.LT) goto B8;

    B16:
        return Result();

    B17:
        UnresolvedCall();
        // fcmp s0, s8
        if (ArmCondition.GT) goto B14;

    B18:
        return Result();
    }

    public static string GetNoteSeName(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public static string GetNoteSeViewName(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    public static float GetNoteViewProgress(float progress)
    {
        // fcmp s0, s8
        UnresolvedCall();
        // fcmp s0, s1
        // fcmp s0, s2
        // cmp w8, w9
        return Result();
    }

    public static ValueTuple<NoteResult, NoteResultDescription> GetPreviewJudgeResult(float viewTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(Sekai.Live.LiveConfig.GetJudgeResultInternal);
    }

    public static ScreenConfig.ScreenSize GetRenderTextureSize(MVQualityType qualityType, LivePlayMode playMode = (LivePlayMode)4)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // cmp w20, #4
        if (ArmCondition.NE) goto B6;

    B3:
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w20, #4
        if (ArmCondition.EQ) goto B3;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:

    B9:
        // cmp w19, #1
        return Result();
    }

    public static bool IsLongEndJudgeTime(float offsetTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // fcmp s0, s8
        if (ArmCondition.LE) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // fcmp s0, s8
        if (ArmCondition.GT) goto B3;

    B6:
        if (w9 == 0) goto B9;
        // fcmp s0, s8
        if (ArmCondition.PL) goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        // fcmp s0, s8
        if (ArmCondition.MI) goto B8;

    B10:
        return Result();
    }

    public static void LoadMasterConfig()
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        // cmp w8, #0
        if (ArmCondition.LE) goto B28;
        if (w8 == 0) goto B31;

    B43:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        System.Enum.GetValues(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;
        goto B16;

    B15:
        // cmp x25, x8
        if (ArmCondition.GE) goto B42;

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterIngameJudgeFrame(/* … */);
        if (x0 == 0) goto B15;
        if (w8 == 0) goto B22;
        if (x8 != 0) goto B41;
        goto B23;

    B22:
        UnresolvedCall();
        if (x8 != 0) goto B41;

    B23:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B41:
        CallConstructor<Live.JudgeTimeData>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        Live.LiveConfig.UpdateJudgeTimeBeforeAndAfter(/* … */);
        goto B15;

    B42:
        return;

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B43;

    B31:
        UnresolvedCall();
        goto B43;

    B32:
        UnresolvedCall();
    }

    public static void LoadOptionData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        LiveSettingData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B6;
        LiveSettingData.GetNoteAlpha(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        LiveSettingData.GetGuideAlpha(/* … */);
        Live.LiveConfig.SetNoteSkinAssetBundleName(/* … */);
        Live.LiveConfig.SetNoteSeName(/* … */);
        Live.LiveConfig.SetNoteEffectName(/* … */);
        TailCall(Sekai.Live.LiveConfig.SetFeverEffectName);

    B6:
        UnresolvedCall();
    }

    public static void SetFeverEffectName(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        return;
    }

    public static void SetNoteEffectName(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        return;
    }

    public static void SetNoteSeName(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Live.LiveConfig.GetNoteSeViewName(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        return;
    }

    public static void SetNoteSkinAssetBundleName(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        return;
    }

    private static void UpdateJudgeTimeBeforeAndAfter(JudgeTimeData judgeTimeData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        // fcmp s9, s0
        if (ArmCondition.GT) goto B8;

    B3:
        if (w8 == 0) goto B12;

    B4:
        // fcmp s8, s0
        if (ArmCondition.GT) goto B13;

    B5:
        return;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        // fcmp s9, s0
        if (ArmCondition.LE) goto B3;

    B8:
        if (w9 == 0) goto B11;
        if (w8 != 0) goto B4;
        goto B12;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.LE) goto B5;

    B13:
        if (w9 == 0) goto B15;
        return;

    B15:
        UnresolvedCall();
        return;
    }

    public static float get_CacheSpeedTime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static float get_CacheTimingTime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static float get_MaxNoteSpeedTime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static float get_MinNoteSpeedTime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static float get_NoteSpeedCoefficient()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static float get_NoteSpeedOffset()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public static void set_CacheSpeedTime(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    public static void set_CacheTimingTime(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    public static void set_MaxNoteSpeedTime(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    public static void set_MinNoteSpeedTime(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    public static void set_NoteSpeedCoefficient(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

    public static void set_NoteSpeedOffset(float value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return;
    }

}
