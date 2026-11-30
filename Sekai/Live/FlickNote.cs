// Sekai.Live.FlickNote
namespace Sekai.Live;

class FlickNote
{
    public FlickNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, LiveBundleBuildData bundleBuildData, float speedRatio, NoteType type, NoteDirection direction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live.NoteBase>(/* … */);
        if (x20 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        LiveUtility.ScreenDpiToInch(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private void AddInputResult(ref LiveTouch touch, ref bool isUpdatedDelta, ref bool isTrueDirection)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        // tst x11, x10
        if (ArmCondition.EQ) goto B9;
        // cmp w12, w11
        if (ArmCondition.EQ) goto B10;
        // cmp w8, w23
        if (ArmCondition.NE) goto B5;

    B8:
        return;

    B9:
        // cmp w9, #0
        // cmp w10, #0
        goto B11;

    B10:
        // cmp w8, #0
        // cmp w9, #0

    B11:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp w23, w8
        if (ArmCondition.HS) goto B14;
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public override NoteResult CalcNoteResult(float musicTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Live.LiveConfig.CalculateLongStartNoteResult(/* … */);
        return Result();
    }

    public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)
    {
        Live.NoteBase.Excute(/* … */);
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.NE) goto B5;
        _ = UnityEngine.Time.frameCount;
        // cmp w8, w0
        if (ArmCondition.GE) goto B5;
        System.Single.Equals(/* … */);
        if (w0 != 0) goto B4;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B5;

    B4:
        Live.FlickNote.JudgmentFlick(/* … */);

    B5:
        return;
    }

    public override bool IsJudgment(ref LiveTouch touch, float lane)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.NE) goto B5;

    B4:
        return Result();

    B5:
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.NE) goto B11;
        if (x9 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B9:
        // cmp x12, #0
        // ccmp w21, w11, #0, ne
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B9;

    B11:
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.GT) goto B13;
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.PL) goto B14;

    B13:
        return Result();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        LiveUtility.GetINoteToJudgeFrameType(/* … */);
        LiveUtility.IsJudgmentTiming(/* … */);
        if (w0 == 0) goto B4;

    B17:
        if (x8 != 0) goto B20;
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;

    B20:
        return Result();

    B21:
        UnresolvedCall();
    }

    private bool IsLaneCheck(LiveTouch touch)
    {
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.NE) goto B8;
        if (x9 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        goto B5;

    B4:
        if (ArmCondition.EQ) goto B8;

    B5:
        // tst x11, x10
        if (ArmCondition.EQ) goto B4;
        // cmp w12, w11
        if (ArmCondition.NE) goto B4;
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public override bool Judgment(ref LiveTouch touch, float lane)
    {
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B19;
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B3;
        CallIndirect(x9);

    B3:
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.NE) goto B19;
        if (x8 == 0) goto B9;
        Live.FlickNote.UpdateDelta(/* … */);
        if (w21 == 0) goto B7;
        Live.FlickNote.AddInputResult(/* … */);

    B7:
        _ = UnityEngine.Time.frameCount;
        // fcmp s1, s2
        // ccmp w8, #0, #4, le
        // ccmp w21, #0, #4, ne
        if (ArmCondition.EQ) goto B19;
        TailCall(Sekai.Live.FlickNote.JudgmentFlick);

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        Live.FlickNote.AddInputResult(/* … */);
        goto B19;

    B11:
        if (x9 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B15;

    B14:
        if (ArmCondition.EQ) goto B19;

    B15:
        // tst x11, x10
        if (ArmCondition.EQ) goto B14;
        // cmp w12, w11
        if (ArmCondition.NE) goto B14;
        Live.FlickNote.UpdateDelta(/* … */);
        if (w8 == 0) goto B19;
        Live.FlickNote.AddInputResult(/* … */);
        TailCall(Sekai.Live.FlickNote.JudgmentFlick);

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    private bool JudgmentFlick(float musicTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x10 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B6:
        // cmp x14, #0
        // ccmp x15, #0, #4, ne
        // ccmp x13, #0, #4, ne
        if (ArmCondition.NE) goto B12;
        if (ArmCondition.NE) goto B6;

    B9:
        // cmp x12, #0
        // ccmp x13, #0, #4, ne
        if (ArmCondition.NE) goto B17;
        if (ArmCondition.NE) goto B9;

    B11:
        return Result();

    B12:
        if (x9 == 0) goto B22;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        Live.LiveConfig.CalculateLongEndFlickNoteResult(/* … */);
        if (x20 == 0) goto B29;

    B16:
        CallIndirect(x8);
        CallIndirect(x9);
        return Result();

    B17:
        if (x9 == 0) goto B26;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        // cmp x21, #0
        Live.LiveConfig.CalculateLongEndFlickNoteResult(/* … */);
        if (x20 != 0) goto B16;
        goto B29;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        Live.LiveConfig.CalculateFlickNoteResult(/* … */);
        if (x20 != 0) goto B16;
        goto B29;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        // cmp x21, #0
        Live.LiveConfig.CalculateFlickNoteResult(/* … */);
        if (x20 != 0) goto B16;

    B29:
        UnresolvedCall();
    }

    private void UpdateDelta(Vector2 touchDelta, ref bool isUpdatedDelta, ref bool isTrueDirection)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // fcmp s0, s9
        if (ArmCondition.EQ) goto B6;
        goto B7;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // fcmp s0, s9
        if (ArmCondition.NE) goto B7;

    B6:
        // fcmp s0, s8
        if (ArmCondition.EQ) goto B47;

    B7:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, #0.0
        // fcmp s10, s11
        if (ArmCondition.LE) goto B16;
        if (w8 == 0) goto B17;
        if (w9 == 0) goto B18;

    B10:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B22;
        // cmp w9, #2
        if (ArmCondition.NE) goto B26;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B28;
        goto B27;

    B16:
        goto B46;

    B17:
        UnresolvedCall();
        if (w9 != 0) goto B10;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B28;
        goto B27;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B28;
        goto B27;

    B26:
        if (w8 != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B33;
        if (w8 != 0) goto B37;
        goto B36;

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B42;
        // fcmp s0, #0.0
        if (ArmCondition.LT) goto B45;

    B41:
        goto B46;

    B42:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        // fcmp s0, #0.0
        if (ArmCondition.GE) goto B41;

    B45:
        // cmp w8, #0

    B46:

    B47:
        return;
    }

    public override NoteState get_State()
    {
        return Result();
    }

    protected override void set_State(NoteState value)
    {
        CallIndirect(x9);
        // cmp w20, #6
        if (ArmCondition.NE) goto B5;
        // cmp w0, #6
        if (ArmCondition.EQ) goto B5;
        if (x0 == 0) goto B4;
        CallIndirect(x9);

    B4:
        goto B8;

    B5:
        // cmp w20, #6
        if (ArmCondition.EQ) goto B8;
        // cmp w20, #1
        if (ArmCondition.NE) goto B9;
        TailJumpIndirect(x2);

    B8:
        TailJumpIndirect(x2);

    B9:
        return;
    }

}
