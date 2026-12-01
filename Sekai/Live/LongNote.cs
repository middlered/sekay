// Sekai.Live.LongNote
namespace Sekai.Live;

class LongNote
{
    public LongNote()
    {
        TailCall(System.Object..ctor);
    }

    public LongNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, NoteType type, float speedRatio, float laneOffset, NoteLineType lineType = (NoteLineType)0)
    {
        CallConstructor<Live.NoteBase>(/* … */);
        return Result();
    }

    public void AddConnectionNote(NoteBase connectionNote)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        UnresolvedCall();
        TailJumpIndirect(x3);

    B6:
        UnresolvedCall();
    }

    public void AddHoldCombo(LongHoldCombo longHoldCombo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    public void AddNoteListAndSetupChildNote(NoteBase note)
    {
        // Generated implementations: 2, 324 bytes total.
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

    B2:
        if (x22 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x1 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x1 != 0) goto B17;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B18:
        UnresolvedCall();
    }

    public override bool AutoJudgment(MusicScoreInfo currentFrameInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B12;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B12;
        _ = UnityEngine.Time.frameCount;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B7;
        CallIndirect(x9);
        // cmp w0, #5
        if (ArmCondition.EQ) goto B7;
        CallIndirect(x9);
        // cmp w0, #4
        if (ArmCondition.NE) goto B13;

    B7:

    B8:
        CallIndirect(x9);
        Live.LongNote.ConnectionNoteAutoJudgment(/* … */);
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (w0 == 0) goto B11;
        CallIndirect(x9);

    B11:
        return Result();

    B12:
        return Result();

    B13:
        goto B8;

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

    private void ConnectionNoteAutoJudgment(MusicScoreInfo currentFrameInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B4;
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.NE) goto B10;

    B4:
        if (x0 == 0) goto B9;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (x0 != 0) goto B6;

    B9:
        UnresolvedCall();

    B10:
        return;
    }

    protected void ConnectionNoteJudgment(ref LiveTouch touch, float lane)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B5;
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B5;
        CallIndirect(x9);
        // cmp w0, #4
        if (ArmCondition.NE) goto B11;

    B5:
        if (x0 == 0) goto B10;

    B7:
        // cmp w21, w8
        if (ArmCondition.GE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 != 0) goto B7;

    B10:
        UnresolvedCall();

    B11:
        return;
    }

    protected void ConnectionNoteTerminate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)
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
        CallIndirect(x9);
        if (w0 != 0) goto B4;
        CallIndirect(x9);

    B4:
        CallIndirect(x9);
        // cmp w0, #5
        if (ArmCondition.NE) goto B63;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);

    B63:
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B65;

    B65:
        if (x0 == 0) goto B66;

    B10:
        // cmp w21, w8
        if (ArmCondition.GE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B66;
        CallIndirect(x8);
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B66;
        // fcmp s9, s0
        if (ArmCondition.LS) goto B19;
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B66;
        CallIndirect(x9);
        if (x0 != 0) goto B10;

    B66:
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B66;
        goto B23;

    B22:
        if (x0 == 0) goto B66;

    B23:
        // cmp w21, w8
        if (ArmCondition.GE) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B66;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        goto B32;

    B31:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B32:
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B66;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);
        // cmp w8, #6
        if (ArmCondition.NE) goto B43;
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B22;

    B43:
        if (x0 == 0) goto B66;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B45:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        LiveUtility.CalcExcuteNoteLane(/* … */);
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B52;
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B52;
        goto B58;

    B52:
        CallIndirect(x9);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B54;
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.NE) goto B59;

    B54:
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        _ = UnityEngine.Time.frameCount;
        // cmp w8, w0
        if (ArmCondition.GE) goto B59;

    B58:
        CallIndirect(x9);

    B59:
        return;
    }

    public virtual void ForceTerminate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B21;
        if (x20 == 0) goto B22;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.LE) goto B11;
        goto B17;

    B10:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.GT) goto B17;

    B11:
        if (x20 == 0) goto B22;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.NE) goto B19;

    B17:
        goto B20;

    B18:
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B17;

    B19:

    B20:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);

    B21:
        return;

    B22:
        UnresolvedCall();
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
        if (x9 == 0) goto B9;
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.GT) goto B18;
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.PL) goto B11;
        goto B18;

    B9:
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.GT) goto B18;
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.MI) goto B18;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        LiveUtility.GetINoteToJudgeFrameType(/* … */);
        LiveUtility.IsJudgmentTiming(/* … */);
        if (w0 == 0) goto B4;
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B16;
        CallIndirect(x9);
        // cmp w0, #5
        if (ArmCondition.NE) goto B17;

    B16:
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;

    B17:
        return Result();

    B18:
        return Result();
    }

    public virtual bool IsJudgmentChild(ref LiveTouch touch, float lane)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;

    B4:
        // cmp w21, w23
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:
        // cmp w21, w23
        return Result();
    }

    public override bool Judgment(ref LiveTouch touch, float lane)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B43;
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B39;
        CallIndirect(x9);
        // cmp w0, #5
        if (ArmCondition.NE) goto B11;

    B39:
        if (w8 != 0) goto B10;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        Live.LiveConfig.CalculateLongStartNoteResult(/* … */);
        if (x22 == 0) goto B36;
        CallIndirect(x8);

    B10:
        CallIndirect(x9);
        goto B15;

    B11:
        CallIndirect(x9);
        // cmp w0, #4
        if (ArmCondition.NE) goto B13;
        goto B14;

    B13:

    B14:
        CallIndirect(x8);

    B15:
        _ = UnityEngine.Time.frameCount;
        Live.LongNote.ConnectionNoteJudgment(/* … */);
        if (x0 == 0) goto B36;
        CallIndirect(x9);
        if (w0 == 0) goto B43;
        if (x8 == 0) goto B36;
        if (w8 == 0) goto B42;
        Live.LiveConfig.IsLongEndJudgeTime(/* … */);
        if (w0 != 0) goto B30;
        goto B43;

    B42:
        UnresolvedCall();
        Live.LiveConfig.IsLongEndJudgeTime(/* … */);
        if (w0 == 0) goto B43;

    B30:
        if (x0 == 0) goto B36;
        CallIndirect(x9);
        if (w0 == 0) goto B43;
        if (x0 == 0) goto B36;
        CallIndirect(x9);
        if (w0 == 0) goto B43;
        CallIndirect(x9);

    B43:
        // cmp w21, #6
        return Result();

    B36:
        UnresolvedCall();
    }

    public override float LaneDistance(ref MusicScoreInfo currentFrameInfo, float inputLane)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (w8 == 0) goto B20;
        Live.LiveConfig.IsLongEndJudgeTime(/* … */);
        if (w0 == 0) goto B21;

    B15:
        if (x0 == 0) goto B17;
        TailJumpIndirect(x3);

    B20:
        UnresolvedCall();
        Live.LiveConfig.IsLongEndJudgeTime(/* … */);
        if (w0 != 0) goto B15;

    B21:
        CallIndirect(x9);
        CallIndirect(x9);
        return Result();

    B17:
        UnresolvedCall();
    }

    protected override void OnUnSpawnNote()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Live.LongNote.ConnectionNoteTerminate(/* … */);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public void SortNoteList()
    {
        // Generated implementations: 2, 324 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x22 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x21 != 0) goto B14;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public float get_JudgedLaneEnd()
    {
        CallIndirect(x9);
        return Result();
    }

    public float get_JudgedLaneStart()
    {
        CallIndirect(x9);
        return Result();
    }

    public override int get_LaneEnd()
    {
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B6;

    B2:
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B7;

    B3:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B10;
        goto B9;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.LT) goto B3;

    B7:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B11;

    B9:
        // tst x8, #1
        goto B12;

    B10:
        goto B12;

    B11:

    B12:
        // fcmp d0, d1
        return Result();
    }

    public float get_LaneOffset()
    {
        return Result();
    }

    public override int get_LaneStart()
    {
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (w8 == 0) goto B6;

    B2:
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.GE) goto B7;

    B3:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B10;
        goto B9;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s8, #0.0
        if (ArmCondition.LT) goto B3;

    B7:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B11;

    B9:
        // tst x8, #1
        goto B12;

    B10:
        goto B12;

    B11:

    B12:
        // fcmp d0, d1
        return Result();
    }

    public override NoteState get_State()
    {
        return Result();
    }

    public bool get_WasHoldingWhenTerminated()
    {
        return Result();
    }

    public override void set_LaneEnd(int value)
    {
        TailJumpIndirect(x2);
    }

    public void set_LaneOffset(float value)
    {
        return;
    }

    public override void set_LaneStart(int value)
    {
        TailJumpIndirect(x2);
    }

    public override void set_OnDamage(Action<NoteBase> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public override void set_OnJudgment(Action<NoteBase> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public override void set_OnSpawn(Action<NoteBase> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public override void set_OnUnspawn(Action<NoteBase> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public override void set_OnUpdateCombo(Action<NoteBase> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public override void set_OnUpdateResult(Func<ValueTuple<NoteResult, NoteResultDescription>, ValueTuple<NoteResult, NoteResultDescription>> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    public override void set_OnUpdateScore(Action<NoteBase> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B7;

    B4:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 != 0) goto B4;

    B7:
        UnresolvedCall();

    B8:
        return;
    }

    protected override void set_State(NoteState value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #1
        if (ArmCondition.NE) goto B19;
        // cmp w20, #6
        if (ArmCondition.EQ) goto B28;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B20;
        goto B30;

    B19:
        CallIndirect(x9);
        // cmp w20, #2
        if (ArmCondition.NE) goto B22;
        // cmp w0, #5
        if (ArmCondition.NE) goto B22;

    B20:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        goto B24;

    B22:
        // cmp w20, #6
        if (ArmCondition.NE) goto B30;

    B28:
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.NE) goto B31;
        goto B32;

    B30:
        // cmp w20, #1
        if (ArmCondition.NE) goto B24;
        goto B26;

    B24:
        return;

    B31:
        CallIndirect(x9);
        // cmp w0, #2

    B32:

    B26:
        TailJumpIndirect(x2);
    }

    public void set_WasHoldingWhenTerminated(bool value)
    {
        return;
    }

}
