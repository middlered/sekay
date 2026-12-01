// Sekai.Live.NormalNote
namespace Sekai.Live;

class NormalNote
{
    public NormalNote()
    {
        CallConstructor<System.Object>(/* … */);
        TailJumpIndirect(x3);
    }

    public NormalNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, float speedRatio, NoteType type, float laneOffset)
    {
        CallConstructor<Live.NoteBase>(/* … */);
        return Result();
    }

    public override NoteResult CalcNoteResult(float musicTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B6;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Live.LiveConfig.CalculateLongEndNoteResult(/* … */);
        return Result();

    B6:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        Live.LiveConfig.CalculateDefaultNoteResult(/* … */);
        return Result();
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
        // fcmp s0, s8
        if (ArmCondition.GT) goto B7;
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.PL) goto B8;

    B7:
        return Result();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        LiveUtility.GetINoteToJudgeFrameType(/* … */);
        LiveUtility.IsJudgmentTiming(/* … */);
        if (w0 == 0) goto B4;
        CallIndirect(x9);
        if (w0 != 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B15;

    B13:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B7;
        UnityEngine.InputSystem.InputExtensions.IsEndedOrCanceled(/* … */);
        if (w0 == 0) goto B4;

    B15:
        return Result();
    }

    public override bool Judgment(ref LiveTouch touch, float lane)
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
        if (w0 != 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;

    B7:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B14;
        UnityEngine.InputSystem.InputExtensions.IsEndedOrCanceled(/* … */);
        if (w0 == 0) goto B4;

    B9:
        if (x9 == 0) goto B15;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        Live.LiveConfig.CalculateLongEndNoteResult(/* … */);
        if (x21 == 0) goto B18;

    B13:
        CallIndirect(x8);
        CallIndirect(x9);
        return Result();

    B14:
        return Result();

    B15:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        Live.LiveConfig.CalculateDefaultNoteResult(/* … */);
        if (x21 != 0) goto B13;

    B18:
        UnresolvedCall();
    }

    public override void SetParentNote(LongNote note)
    {
        UnresolvedCall();
        if (x8 == 0) goto B4;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B3;

    B3:
        // cmp w8, #1
        // ccmp w9, #1, #4, ne
        TailJumpIndirect(x3);

    B4:
        UnresolvedCall();
    }

    public override NoteState get_State()
    {
        return Result();
    }

    protected override void set_State(NoteState value)
    {
        CallIndirect(x9);
        // cmp w20, #6
        if (ArmCondition.NE) goto B10;
        // cmp w0, #6
        if (ArmCondition.EQ) goto B10;
        if (x0 == 0) goto B4;
        CallIndirect(x9);

    B4:
        goto B12;

    B10:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B14;
        // cmp w20, #6
        if (ArmCondition.NE) goto B9;

    B12:

    B13:
        TailJumpIndirect(x2);

    B14:
        goto B13;

    B9:
        return;
    }

}
