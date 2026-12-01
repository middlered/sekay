// Sekai.Live.FlickNote
namespace Sekai.Live;

class FlickNote
{
    public FlickNote()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public FlickNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, float speedRatio, NoteType type, NoteDirection direction, float laneOffset, float screenDpiToInch)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live.NoteBase>(/* … */);
        return Result();
    }

    private void AddInputResult(ref LiveTouch touch, ref bool isUpdatedDelta, ref bool isTrueDirection)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x24 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        // tst x11, x10
        if (ArmCondition.EQ) goto B19;
        // cmp w9, w11
        if (ArmCondition.EQ) goto B10;
        // cmp w8, w22
        if (ArmCondition.NE) goto B5;

    B8:
        return;

    B19:
        // cmp w8, #0
        // cmp w10, #0
        goto B20;

    B10:
        // cmp w8, #0
        // cmp w9, #0

    B20:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp w22, w8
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
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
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
        if (x8 == 0) goto B21;
        // cmp w9, #1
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
        if (x8 == 0) goto B9;
        // cmp w9, #1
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
        // cmp w21, #1
        if (ArmCondition.NE) goto B22;
        Live.FlickNote.AddInputResult(/* … */);

    B22:
        _ = UnityEngine.Time.frameCount;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B24:
        if (w21 != 0) goto B30;

    B19:
        return Result();

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        Live.FlickNote.AddInputResult(/* … */);
        return Result();

    B26:
        if (x8 == 0) goto B20;
        // cmp w9, #1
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
        // cmp w21, #1
        if (ArmCondition.NE) goto B24;
        Live.FlickNote.AddInputResult(/* … */);

    B30:
        TailCall(Sekai.Live.FlickNote.JudgmentFlick);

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
        if (x8 == 0) goto B29;
        // cmp w9, #1
        if (ArmCondition.LT) goto B11;

    B32:
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B32;
        goto B35;

    B34:
        if (ArmCondition.EQ) goto B11;

    B35:
        if ((x21 & (1UL << 32)) == 0) goto B34;
        if (x9 == 0) goto B26;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        Live.LiveConfig.CalculateLongEndFlickNoteResult(/* … */);
        goto B41;

    B11:
        return Result();

    B12:
        if (x9 == 0) goto B22;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        Live.LiveConfig.CalculateLongEndFlickNoteResult(/* … */);
        if (x20 == 0) goto B29;

    B16:
        CallIndirect(x8);
        CallIndirect(x9);
        return Result();

    B22:
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        Live.LiveConfig.CalculateFlickNoteResult(/* … */);
        if (x20 != 0) goto B16;
        goto B29;

    B26:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        Live.LiveConfig.CalculateFlickNoteResult(/* … */);

    B41:
        if (x20 != 0) goto B16;

    B29:
        UnresolvedCall();
    }

    public override void ResetNote()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        CallIndirect(x9);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B4;

    B2:
        // cmp x9, x10
        if (ArmCondition.GE) goto B9;
        if (x8 != 0) goto B2;

    B4:
        UnresolvedCall();

    B9:
        return;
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
        if (ArmCondition.EQ) goto B63;

    B7:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, #0.0
        // fcmp s10, s11
        if (ArmCondition.LE) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();

    B51:
        if (w9 == 0) goto B54;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B22;
        // cmp w9, #2
        if (ArmCondition.NE) goto B56;
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        goto B57;

    B16:
        goto B46;

    B22:
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        goto B57;

    B54:
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        goto B57;

    B56:

    B57:
        if ((w8 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();

    B58:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B60;
        if ((w8 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B60:
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();

    B61:
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B62;
        // fcmp s0, #0.0
        if (ArmCondition.LT) goto B45;

    B41:
        goto B46;

    B62:
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        // fcmp s0, #0.0
        if (ArmCondition.GE) goto B41;

    B45:
        // cmp w8, #0

    B46:

    B63:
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
        if (ArmCondition.NE) goto B14;
        // cmp w0, #6
        if (ArmCondition.EQ) goto B14;
        if (x0 == 0) goto B13;
        CallIndirect(x9);

    B13:
        goto B16;

    B14:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B18;
        // cmp w20, #6
        if (ArmCondition.NE) goto B19;

    B16:

    B17:
        TailJumpIndirect(x2);

    B18:
        goto B17;

    B19:
        return;
    }

}
