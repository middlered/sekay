// Sekai.Live.LongHoldCombo
namespace Sekai.Live;

class LongHoldCombo
{
    public LongHoldCombo()
    {
        TailCall(System.Object..ctor);
    }

    public LongHoldCombo(MusicScoreInfo info, NoteType type, float speedRatio, float laneOffset)
    {
        CallConstructor<Live.NoteBase>(/* … */);
        return Result();
    }

    public LongHoldCombo(MusicScoreInfo info, NoteType type, int id, float speedRatio, float laneOffset)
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
        if (ArmCondition.EQ) goto B24;
        CallIndirect(x9);
        // cmp w0, #5
        if (ArmCondition.NE) goto B5;
        goto B23;

    B5:
        // fcmp s0, s1
        if (ArmCondition.HI) goto B24;
        if (x8 == 0) goto B27;
        if (x20 == 0) goto B27;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.LE) goto B15;
        goto B22;

    B14:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.GT) goto B22;

    B15:
        if (x8 == 0) goto B27;
        if (x20 == 0) goto B27;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.NE) goto B26;

    B22:

    B23:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);

    B24:
        return;

    B25:
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B22;

    B26:
        TailJumpIndirect(x3);

    B27:
        UnresolvedCall();
    }

    public override bool IsJudgment(ref LiveTouch touch, float lane)
    {
        CallIndirect(x9);
        // cmp w0, #5
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.GT) goto B5;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.PL) goto B6;

    B5:
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public override void Terminate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B23;
        if (x8 == 0) goto B24;
        if (x20 == 0) goto B24;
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
        if (x8 == 0) goto B24;
        if (x20 == 0) goto B24;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.NE) goto B26;
        goto B21;

    B20:
        CallIndirect(x8);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B21;

    B26:
        if (x8 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;

    B21:

    B22:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);

    B23:
        return;

    B19:
        goto B22;

    B24:
        UnresolvedCall();
    }

}
