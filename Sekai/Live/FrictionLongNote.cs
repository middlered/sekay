// Sekai.Live.FrictionLongNote
namespace Sekai.Live;

class FrictionLongNote
{
    public FrictionLongNote()
    {
        TailCall(Sekai.Live.LongNote..ctor);
    }

    public FrictionLongNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, NoteType type, LiveBundleBuildData bundleBuildData, float speedRatio, NoteLineType lineType = (NoteLineType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        LiveUtility.GetLaneOffset(/* … */);
        CallConstructor<Live.LongNote>(/* … */);
        return Result();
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
        if (w0 != 0) goto B67;
        CallIndirect(x9);

    B67:
        CallIndirect(x9);
        // cmp w0, #5
        if (ArmCondition.NE) goto B78;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);

    B78:
        Live.NoteBase.CalcProgress(/* … */);
        if (x0 == 0) goto B70;

    B10:
        // cmp w21, w8
        if (ArmCondition.GE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x28 == 0) goto B70;
        CallIndirect(x8);
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B70;
        // fcmp s9, s0
        if (ArmCondition.LS) goto B19;
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B70;
        CallIndirect(x9);
        if (x0 != 0) goto B10;

    B70:
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B70;
        goto B23;

    B22:
        if (x0 == 0) goto B70;

    B23:
        // cmp w21, w8
        if (ArmCondition.GE) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B70;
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
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B70;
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
        if (x0 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B22;

    B43:
        if (x0 == 0) goto B70;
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
        goto B63;

    B52:
        if (x8 != 0) goto B57;
        // cmp w8, #5
        if (ArmCondition.GT) goto B57;
        // cmp w8, #1
        if (ArmCondition.NE) goto B57;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B64;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);

    B57:
        CallIndirect(x9);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B59;
        CallIndirect(x9);
        // cmp w0, #3
        if (ArmCondition.NE) goto B64;

    B59:
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        _ = UnityEngine.Time.frameCount;
        // cmp w8, w0
        if (ArmCondition.GE) goto B64;

    B63:
        CallIndirect(x9);

    B64:
        return;
    }

    public override bool IsJudgment(ref LiveTouch touch, float lane)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B12;
        if (x8 == 0) goto B24;
        _ = Live.LongNote.JudgedLaneStart;
        // fcmp s0, s8
        if (ArmCondition.GT) goto B12;
        _ = Live.LongNote.JudgedLaneEnd;
        // fcmp s0, s8
        if (ArmCondition.PL) goto B9;
        goto B12;

    B24:
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.GT) goto B12;
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.MI) goto B12;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        LiveUtility.GetINoteToJudgeFrameType(/* … */);
        TailCall(Sekai.LiveUtility.IsJudgmentTiming);

    B12:
        return Result();
    }

    public override bool Judgment(ref LiveTouch touch, float lane)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B46;
        CallIndirect(x9);
        // cmp w0, #4
        if (ArmCondition.EQ) goto B5;
        CallIndirect(x9);
        // cmp w0, #2
        if (ArmCondition.NE) goto B35;

    B5:
        CallIndirect(x9);

    B35:
        _ = UnityEngine.Time.frameCount;
        Live.LongNote.ConnectionNoteJudgment(/* … */);
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        if (w0 == 0) goto B46;
        if (x8 == 0) goto B27;
        if (w8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B37:
        if (w8 == 0) goto B41;

    B38:
        // fcmp s9, s0
        if (ArmCondition.PL) goto B42;
        goto B46;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B38;

    B41:
        UnresolvedCall();
        // fcmp s9, s0
        if (ArmCondition.MI) goto B46;

    B42:
        if (w9 == 0) goto B45;
        // fcmp s0, s9
        if (ArmCondition.PL) goto B21;
        goto B46;

    B45:
        UnresolvedCall();
        // fcmp s0, s9
        if (ArmCondition.MI) goto B46;

    B21:
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        if (w0 == 0) goto B46;
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        if (w0 == 0) goto B46;
        CallIndirect(x9);

    B46:
        // cmp w21, #6
        return Result();

    B27:
        UnresolvedCall();
    }

}
