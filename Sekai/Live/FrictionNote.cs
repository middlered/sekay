// Sekai.Live.FrictionNote
namespace Sekai.Live;

class FrictionNote
{
    public FrictionNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, LiveBundleBuildData bundleBuildData, NoteType type, float speedRatio, NoteLineType lineType = (NoteLineType)0)
    {
        CallConstructor<Live.NoteBase>(/* … */);
        return Result();
    }

    public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B22;
        CallIndirect(x9);
        // cmp w0, #5
        if (ArmCondition.NE) goto B6;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B24:
        CallIndirect(x9);

    B22:
        return;

    B6:
        CallIndirect(x9);
        if (w0 != 0) goto B23;
        CallIndirect(x9);

    B23:
        Live.NoteBase.CalcProgress(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.PL) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;

    B12:
        CallIndirect(x9);
        if (w0 != 0) goto B14;
        CallIndirect(x9);

    B14:
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;

    B16:
        // fcmp s8, s0
        if (ArmCondition.MI) goto B22;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        // fcmp s8, s0
        if (ArmCondition.LE) goto B22;
        goto B24;
    }

    public override bool IsJudgment(ref LiveTouch touch, float lane)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B5;
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.GT) goto B5;
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.PL) goto B6;

    B5:
        return Result();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        LiveUtility.GetINoteToJudgeFrameType(/* … */);
        TailCall(Sekai.LiveUtility.IsJudgmentTiming);
    }

    public override bool Judgment(ref LiveTouch touch, float lane)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #5
        if (ArmCondition.NE) goto B4;
        goto B6;

    B4:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B6;
        return Result();

    B6:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);
        return Result();
    }

    protected override void OnUnSpawnNote()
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

    public override void SetParentNote(LongNote note)
    {
        UnresolvedCall();
        if (x8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;

    B3:
        goto B5;

    B4:

    B5:
        TailJumpIndirect(x3);

    B6:
        UnresolvedCall();
    }

    public override NoteState get_State()
    {
        return Result();
    }

    protected override void set_State(NoteState value)
    {
        CallIndirect(x9);
        // cmp w19, #6
        if (ArmCondition.NE) goto B11;
        // cmp w0, #6
        if (ArmCondition.EQ) goto B11;
        if (x0 == 0) goto B11;
        CallIndirect(x9);

    B11:
        TailCall(Sekai.Live.NoteBase.set_State);
    }

}
