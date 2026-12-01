// Sekai.Live.FrictionFlickNote
namespace Sekai.Live;

class FrictionFlickNote
{
    public FrictionFlickNote()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public FrictionFlickNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, float speedRatio, NoteType type, NoteDirection direction, float screenDpiToInch, float laneOffset)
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
        if ((w8 & (1UL << 0)) == 0) goto B4;

    B11:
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
        if (ArmCondition.LT) goto B11;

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
        if (x8 == 0) goto B19;
        // cmp w9, #1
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
        // cmp w21, #1
        if (ArmCondition.NE) goto B11;
        Live.FrictionFlickNote.AddInputResult(/* … */);

    B11:
        _ = UnityEngine.Time.frameCount;
        // fcmp s1, s2
        // ccmp w21, #0, #4, le
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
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
        if (x8 == 0) goto B17;
        // cmp w9, #1
        if (ArmCondition.LT) goto B11;

    B22:
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B22;
        goto B25;

    B24:
        if (ArmCondition.EQ) goto B11;

    B25:
        if ((x21 & (1UL << 32)) == 0) goto B24;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        goto B31;

    B11:
        return Result();

    B12:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:

    B31:
        Live.LiveConfig.CalculateFrictionFlickNoteResult(/* … */);
        if (x20 == 0) goto B17;
        CallIndirect(x8);
        CallIndirect(x9);
        return Result();

    B17:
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
        if (w8 == 0) goto B45;

    B44:
        // fcmp s0, s1
        if (ArmCondition.EQ) goto B46;
        goto B47;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B44;

    B45:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.NE) goto B47;

    B46:
        // fcmp s0, s1
        if (ArmCondition.EQ) goto B68;

    B47:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, #0.0
        // fcmp s10, s11
        if (ArmCondition.LE) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        if (w8 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B52;
        // cmp w8, #2
        if (ArmCondition.NE) goto B69;
        if ((w8 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B14:
        goto B68;

    B52:
        if ((w8 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B54:
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B58;
        if ((w8 & (1UL << 0)) == 0) goto B61;
        goto B62;

    B58:
        if ((w8 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();

    B60:
        if ((w8 & (1UL << 0)) != 0) goto B62;

    B61:
        UnresolvedCall();

    B62:
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B66;
        // fcmp s0, #0.0
        if (ArmCondition.LT) goto B41;

    B37:
        goto B42;

    B66:
        if ((w8 & (1UL << 0)) != 0) goto B67;
        UnresolvedCall();

    B67:
        // fcmp s0, #0.0
        if (ArmCondition.GE) goto B37;

    B41:
        // cmp w8, #0
        if (w8 != 0) goto B68;

    B42:

    B68:
        return;

    B69:
        if ((w8 & (1UL << 0)) == 0) goto B32;
        goto B33;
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
