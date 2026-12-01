// Sekai.Live.FrictionNote
namespace Sekai.Live;

class FrictionNote
{
    public FrictionNote()
    {
        TailCall(Sekai.Live.ConnectionNote..ctor);
    }

    public FrictionNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, LiveBundleBuildData bundleBuildData, NoteType type, float speedRatio, NoteLineType lineType = (NoteLineType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        LiveUtility.GetLaneOffset(/* … */);
        CallConstructor<Live.ConnectionNote>(/* … */);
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
        goto B24;

    B6:
        CallIndirect(x9);
        if (w0 != 0) goto B27;
        CallIndirect(x9);

    B27:
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B29;
        goto B12;

    B29:
        // fcmp s8, #0.0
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

    B24:
        CallIndirect(x9);

    B22:
        return;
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

    public override void ResetNote()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return;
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
