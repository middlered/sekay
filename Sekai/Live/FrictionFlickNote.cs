// Sekai.Live.FrictionFlickNote
namespace Sekai.Live;

class FrictionFlickNote
{
    public FrictionFlickNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, LiveBundleBuildData bundleBuildData, float speedRatio, NoteType type, NoteDirection direction)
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
        if (w8 == 0) goto B4;

    B1:
        System.Single.Equals(/* … */);
        if (w0 != 0) goto B3;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B6;

    B3:
        Live.FrictionFlickNote.JudgmentFlick(/* … */);
        return;

    B4:
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.NE) goto B6;
        _ = UnityEngine.Time.frameCount;
        // cmp w8, w0
        if (ArmCondition.LT) goto B1;

    B6:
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
        if (x9 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B9:
        // cmp x12, #0
        // ccmp w21, w11, #0, ne
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B9;

    B11:
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.LE) goto B13;
        return Result();

    B13:
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.PL) goto B15;
        return Result();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        LiveUtility.GetINoteToJudgeFrameType(/* … */);
        LiveUtility.IsJudgmentTiming(/* … */);
        if (w0 == 0) goto B4;

    B18:
        return Result();

    B19:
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
        if (ArmCondition.EQ) goto B9;
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B3;
        CallIndirect(x9);

    B3:
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.NE) goto B9;
        Live.FrictionFlickNote.UpdateDelta(/* … */);
        if (w21 == 0) goto B6;
        Live.FrictionFlickNote.AddInputResult(/* … */);

    B6:
        _ = UnityEngine.Time.frameCount;
        if (w21 == 0) goto B9;
        // fcmp s1, s2
        // ccmp w8, #0, #4, le
        if (ArmCondition.EQ) goto B9;
        TailCall(Sekai.Live.FrictionFlickNote.JudgmentFlick);

    B9:
        return Result();
    }

    private bool JudgmentFlick(float musicTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x10 == 0) goto B19;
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
        if (ArmCondition.NE) goto B16;
        if (ArmCondition.NE) goto B9;

    B11:
        return Result();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Live.LiveConfig.CalculateFrictionFlickNoteResult(/* … */);
        if (x20 == 0) goto B19;

    B15:
        CallIndirect(x8);
        CallIndirect(x9);
        return Result();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        // cmp x21, #0
        Live.LiveConfig.CalculateFrictionFlickNoteResult(/* … */);
        if (x20 != 0) goto B15;

    B19:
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
        if (ArmCondition.EQ) goto B43;

    B7:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, #0.0
        // fcmp s12, s13
        if (ArmCondition.LE) goto B14;
        if (w8 == 0) goto B15;
        if (w8 == 0) goto B16;

    B10:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B20;
        // cmp w8, #2
        if (ArmCondition.NE) goto B22;
        if (w8 != 0) goto B24;
        goto B23;

    B14:
        goto B43;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B24;
        goto B23;

    B20:
        if (w8 != 0) goto B24;
        goto B23;

    B22:
        if (w8 != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B29;
        if (w8 != 0) goto B33;
        goto B32;

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B38;
        // fcmp s0, #0.0
        if (ArmCondition.LT) goto B41;

    B37:
        goto B42;

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        // fcmp s0, #0.0
        if (ArmCondition.GE) goto B37;

    B41:
        // cmp w8, #0
        if (w8 != 0) goto B43;

    B42:

    B43:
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
