// Sekai.Live.HiddenConnectionNote
namespace Sekai.Live;

class HiddenConnectionNote
{
    public HiddenConnectionNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, LiveBundleBuildData bundleBuildData, NoteType type, float speedRatio, NoteLineType lineType = (NoteLineType)0)
    {
        CallConstructor<Live.NoteBase>(/* … */);
        return Result();
    }

    public override bool AutoJudgment(MusicScoreInfo currentFrameInfo)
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

    public override void Excute(MusicScoreInfo currentFrameInfo, float offsetTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B9;
        CallIndirect(x9);
        // cmp w0, #5
        if (ArmCondition.NE) goto B5;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B18;

    B5:
        CallIndirect(x9);
        if (w0 != 0) goto B15;
        CallIndirect(x9);

    B15:
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B17;
        // fcmp s0, s1
        if (ArmCondition.LS) goto B11;

    B9:
        return;

    B17:
        // fcmp s0, s1
        if (ArmCondition.HI) goto B9;

    B11:

    B18:
        CallIndirect(x9);
        return;
    }

    public override bool IsJudgment(ref LiveTouch touch, float lane)
    {
        CallIndirect(x9);
        // cmp w0, #5
        if (ArmCondition.NE) goto B3;
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.GT) goto B3;
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.PL) goto B4;

    B3:
        return Result();

    B4:
        return Result();
    }

    public override bool Judgment(ref LiveTouch touch, float lane)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #5
        if (ArmCondition.NE) goto B4;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);

    B4:
        return Result();
    }

    protected override void OnSpawnNote()
    {
        return;
    }

    protected override void OnUnSpawnNote()
    {
        return;
    }

    public override void Terminate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B4;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);

    B4:
        return;
    }

    public override bool get_HasJudgment()
    {
        return Result();
    }

    public override NoteLineType get_LineType()
    {
        return Result();
    }

}
