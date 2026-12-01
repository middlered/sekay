// Sekai.Live.NoteBase
namespace Sekai.Live;

class NoteBase
{
    public NoteBase()
    {
        TailCall(System.Object..ctor);
    }

    public NoteBase(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, float speedRatio, float laneOffset, NoteType type = (NoteType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public virtual bool AutoJudgment(MusicScoreInfo currentFrameInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.NE) goto B4;
        return Result();

    B4:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B6;
        return Result();

    B6:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);
        return Result();
    }

    public virtual NoteResult CalcNoteResult(float musicTime)
    {
        return Result();
    }

    protected float CalcProgress(MusicScoreInfo currentFrameInfo, float offsetTime)
    {
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B2;

    B2:
        return Result();
    }

    public virtual void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B16;
        CallIndirect(x9);
        // cmp w0, #5
        if (ArmCondition.GE) goto B6;
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B7;
        goto B9;

    B6:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B15;

    B7:
        // fcmp s8, #0.0
        if (ArmCondition.PL) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;

    B9:
        CallIndirect(x9);
        if (w0 != 0) goto B11;
        CallIndirect(x9);

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        // fcmp s8, s0
        if (ArmCondition.LE) goto B16;

    B15:
        CallIndirect(x9);

    B16:
        return;
    }

    public virtual bool IsJudgment(ref LiveTouch touch, float lane)
    {
        return Result();
    }

    public virtual bool IsJudgmentTime()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        // fcmp s8, s0
        if (ArmCondition.PL) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.MI) goto B3;

    B6:
        if (w9 == 0) goto B9;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.GT) goto B8;

    B10:
        return Result();
    }

    public virtual bool Judgment(ref LiveTouch touch, float lane)
    {
        return Result();
    }

    public virtual float LaneDistance(ref MusicScoreInfo currentFrameInfo, float inputLane)
    {
        CallIndirect(x9);
        CallIndirect(x9);
        return Result();
    }

    protected virtual void OnSpawnNote()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    protected virtual void OnUnSpawnNote()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public virtual void ResetNote()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return;
    }

    public void SetChildNote(NoteBase note)
    {
        TailCall(Unresolved);
    }

    public virtual void SetFever(bool fever)
    {
        TailJumpIndirect(x3);
    }

    public void SetPairNote(NoteBase note)
    {
        TailCall(Unresolved);
    }

    public virtual void SetParentNote(LongNote note)
    {
        UnresolvedCall();
        if (x8 == 0) goto B4;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public virtual void SetSkip(bool skip)
    {
        TailJumpIndirect(x3);
    }

    public void SetStateUnnotice(NoteState state)
    {
        return;
    }

    public virtual void Terminate()
    {
        return;
    }

    public virtual NoteCategory get_Category()
    {
        return Result();
    }

    public INote get_ChildNote()
    {
        return Result();
    }

    public int get_DefaultLeftLane()
    {
        return Result();
    }

    public int get_DefaultRightLane()
    {
        return Result();
    }

    public NoteResultDescription get_Description()
    {
        return Result();
    }

    public NoteDirection get_Direction()
    {
        return Result();
    }

    public virtual bool get_FinishFirstAction()
    {
        return Result();
    }

    public virtual bool get_HasJudgment()
    {
        return Result();
    }

    public virtual int get_Id()
    {
        return Result();
    }

    public virtual bool get_IsFever()
    {
        return Result();
    }

    public virtual bool get_IsSkip()
    {
        return Result();
    }

    public ValueTuple<NoteResult, NoteResultDescription> get_JudgeInfo()
    {
        return Result();
    }

    public virtual float get_JudgeLaneEnd()
    {
        return Result();
    }

    public virtual float get_JudgeLaneStart()
    {
        return Result();
    }

    public virtual int get_LaneEnd()
    {
        return Result();
    }

    public virtual float get_LaneEndF()
    {
        return Result();
    }

    public virtual int get_LaneStart()
    {
        return Result();
    }

    public virtual float get_LaneStartF()
    {
        return Result();
    }

    public NoteLineType get_LineType()
    {
        return Result();
    }

    public MusicScoreInfo get_MusicScoreInfo()
    {
        return Result();
    }

    public List<NoteBase> get_NoteList()
    {
        return Result();
    }

    public float get_OffsetJudgeTime()
    {
        return Result();
    }

    public INote get_PairNote()
    {
        return Result();
    }

    public INote get_ParentNote()
    {
        return Result();
    }

    public float get_Progress()
    {
        return Result();
    }

    public NoteResult get_Result()
    {
        return Result();
    }

    public virtual NoteState get_State()
    {
        return Result();
    }

    public NoteType get_Type()
    {
        return Result();
    }

    public List<INote> get_ViewNoteList()
    {
        return Result();
    }

    public float get_offsetTime()
    {
        return Result();
    }

    public float get_speedRatio()
    {
        return Result();
    }

    public virtual void set_Category(NoteCategory value)
    {
        return;
    }

    public void set_DefaultLeftLane(int value)
    {
        return;
    }

    public void set_DefaultRightLane(int value)
    {
        return;
    }

    public void set_Direction(NoteDirection value)
    {
        return;
    }

    public virtual void set_Id(int value)
    {
        return;
    }

    public virtual void set_IsFever(bool value)
    {
        return;
    }

    public virtual void set_IsSkip(bool value)
    {
        return;
    }

    protected void set_JudgeInfo(ValueTuple<NoteResult, NoteResultDescription> value)
    {
        return;
    }

    public virtual void set_JudgeLaneEnd(float value)
    {
        return;
    }

    public virtual void set_JudgeLaneStart(float value)
    {
        return;
    }

    public virtual void set_LaneEnd(int value)
    {
        return;
    }

    public virtual void set_LaneEndF(float value)
    {
        return;
    }

    public virtual void set_LaneStart(int value)
    {
        return;
    }

    public virtual void set_LaneStartF(float value)
    {
        return;
    }

    public void set_LineType(NoteLineType value)
    {
        return;
    }

    public void set_MusicScoreInfo(MusicScoreInfo value)
    {
        return;
    }

    public void set_NoteList(List<NoteBase> value)
    {
        TailCall(Unresolved);
    }

    public void set_OffsetJudgeTime(float value)
    {
        return;
    }

    public virtual void set_OnDamage(Action<NoteBase> value)
    {
        TailCall(Unresolved);
    }

    public virtual void set_OnJudgment(Action<NoteBase> value)
    {
        TailCall(Unresolved);
    }

    public virtual void set_OnSpawn(Action<NoteBase> value)
    {
        TailCall(Unresolved);
    }

    public virtual void set_OnUnspawn(Action<NoteBase> value)
    {
        TailCall(Unresolved);
    }

    public virtual void set_OnUpdateCombo(Action<NoteBase> value)
    {
        TailCall(Unresolved);
    }

    public virtual void set_OnUpdateResult(Func<ValueTuple<NoteResult, NoteResultDescription>, ValueTuple<NoteResult, NoteResultDescription>> value)
    {
        TailCall(Unresolved);
    }

    public virtual void set_OnUpdateScore(Action<NoteBase> value)
    {
        TailCall(Unresolved);
    }

    private void set_PairNote(INote value)
    {
        TailCall(Unresolved);
    }

    protected void set_Progress(float value)
    {
        return;
    }

    protected virtual void set_State(NoteState value)
    {
        // cmp w1, #1
        if (ArmCondition.EQ) goto B3;
        // cmp w1, #6
        if (ArmCondition.NE) goto B4;
        TailJumpIndirect(x2);

    B3:
        TailJumpIndirect(x2);

    B4:
        return;
    }

    public void set_Type(NoteType value)
    {
        return;
    }

    public void set_ViewNoteList(List<INote> value)
    {
        TailCall(Unresolved);
    }

    public void set_offsetTime(float value)
    {
        return;
    }

    public void set_speedRatio(float value)
    {
        return;
    }

}
