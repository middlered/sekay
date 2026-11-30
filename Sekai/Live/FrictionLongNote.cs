// Sekai.Live.FrictionLongNote
namespace Sekai.Live;

class FrictionLongNote
{
    public FrictionLongNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, NoteType type, LiveBundleBuildData bundleBuildData, float speedRatio, NoteLineType lineType = (NoteLineType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<Live.NoteBase>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        LiveUtility.GetLaneOffset(/* … */);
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
        if (w0 != 0) goto B4;
        CallIndirect(x9);

    B4:
        CallIndirect(x9);
        // cmp w0, #5
        if (ArmCondition.NE) goto B6;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        CallIndirect(x9);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);

    B6:
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B8:
        if (x0 == 0) goto B65;

    B10:
        // cmp w21, w8
        if (ArmCondition.GE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x27 == 0) goto B65;
        CallIndirect(x8);
        if (x0 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B65;
        // fcmp s9, s0
        if (ArmCondition.LS) goto B19;
        if (x0 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B65;
        CallIndirect(x9);
        if (x0 != 0) goto B10;
        goto B65;

    B19:
        if (x0 == 0) goto B65;
        goto B23;

    B21:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B22:
        if (x0 == 0) goto B65;

    B23:
        // cmp w21, w8
        if (ArmCondition.GE) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B65;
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
        if (x0 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B65;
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
        if (x0 != 0) goto B21;
        goto B65;

    B43:
        if (x0 == 0) goto B65;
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
        if (w8 == 0) goto B57;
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

    B65:
        UnresolvedCall();
    }

    public override bool IsJudgment(ref LiveTouch touch, float lane)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        // cmp w0, #6
        if (ArmCondition.EQ) goto B12;
        if (x9 == 0) goto B7;
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.GT) goto B12;
        CallIndirect(x9);
        // fcmp s0, s8
        if (ArmCondition.PL) goto B9;
        goto B12;

    B7:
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
        if (ArmCondition.EQ) goto B26;
        CallIndirect(x9);
        // cmp w0, #4
        if (ArmCondition.EQ) goto B5;
        CallIndirect(x9);
        // cmp w0, #2
        if (ArmCondition.NE) goto B6;

    B5:
        CallIndirect(x9);

    B6:
        _ = UnityEngine.Time.frameCount;
        Live.LongNote.ConnectionNoteJudgment(/* … */);
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        if (w0 == 0) goto B26;
        if (x8 == 0) goto B27;
        if (w8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B11:
        if (w8 == 0) goto B16;

    B12:
        // fcmp s9, s0
        if (ArmCondition.PL) goto B17;
        goto B26;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B16:
        UnresolvedCall();
        // fcmp s9, s0
        if (ArmCondition.MI) goto B26;

    B17:
        if (w9 == 0) goto B20;
        // fcmp s0, s9
        if (ArmCondition.PL) goto B21;
        goto B26;

    B20:
        UnresolvedCall();
        // fcmp s0, s9
        if (ArmCondition.MI) goto B26;

    B21:
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        if (w0 == 0) goto B26;
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        if (w0 == 0) goto B26;
        CallIndirect(x9);

    B26:
        // cmp w21, #6
        return Result();

    B27:
        UnresolvedCall();
    }

}
