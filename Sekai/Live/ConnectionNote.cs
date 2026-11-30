// Sekai.Live.ConnectionNote
namespace Sekai.Live;

class ConnectionNote
{
    public ConnectionNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, LiveBundleBuildData bundleBuildData, NoteType type, float speedRatio, NoteLineType lineType = (NoteLineType)0)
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
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B9;
        CallIndirect(x9);
        // cmp w0, #5
        if (ArmCondition.NE) goto B5;
        goto B28;

    B5:
        CallIndirect(x9);
        if (w0 != 0) goto B7;
        CallIndirect(x9);

    B7:
        System.Single.Equals(/* … */);
        if (w0 == 0) goto B10;
        // fcmp s0, s1
        if (ArmCondition.LS) goto B11;

    B9:
        return;

    B10:
        // fcmp s0, s1
        if (ArmCondition.HI) goto B9;

    B11:
        if (x8 == 0) goto B32;
        if (x20 == 0) goto B32;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.LE) goto B20;
        goto B27;

    B19:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.GT) goto B27;

    B20:
        if (x8 == 0) goto B32;
        if (x20 == 0) goto B32;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.NE) goto B31;

    B27:

    B28:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B29:
        CallIndirect(x9);
        return;

    B30:
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B27;

    B31:
        goto B29;

    B32:
        UnresolvedCall();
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

    public override void Terminate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B22;
        if (x8 == 0) goto B23;
        if (x20 == 0) goto B23;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.LE) goto B12;
        goto B21;

    B11:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.GT) goto B21;

    B12:
        if (x8 == 0) goto B23;
        if (x20 == 0) goto B23;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        // cmp w0, #3

    B21:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public override NoteLineType get_LineType()
    {
        return Result();
    }

}
