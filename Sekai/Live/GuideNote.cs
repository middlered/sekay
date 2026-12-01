// Sekai.Live.GuideNote
namespace Sekai.Live;

class GuideNote
{
    public GuideNote()
    {
        TailCall(System.Object..ctor);
    }

    public GuideNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, NoteType type, LiveBundleBuildData bundleBuildData, float speedRatio, NoteLineType lineType = (NoteLineType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        LiveUtility.GetLaneOffset(/* … */);
        CallConstructor<Live.NoteBase>(/* … */);
        return Result();
    }

    public override bool AutoJudgment(MusicScoreInfo currentFrameInfo)
    {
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

    B2:
        CallIndirect(x9);
        if (w0 != 0) goto B4;
        CallIndirect(x9);

    B4:
        CallIndirect(x9);
        // cmp w0, #5
        if (ArmCondition.NE) goto B56;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B56:
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B58;

    B58:
        if (x0 == 0) goto B59;

    B10:
        // cmp w21, w8
        if (ArmCondition.GE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B59;
        CallIndirect(x8);
        if (x0 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B59;
        // fcmp s9, s0
        if (ArmCondition.LS) goto B19;
        if (x0 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B59;
        CallIndirect(x9);
        if (x0 != 0) goto B10;

    B59:
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B59;
        goto B23;

    B22:
        if (x0 == 0) goto B59;

    B23:
        // cmp w21, w8
        if (ArmCondition.GE) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B59;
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
        if (x0 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B59;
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
        if (x0 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B22;

    B43:
        if (x0 == 0) goto B59;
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
        CallIndirect(x9);

    B52:
        return;
    }

    public override bool IsJudgment(ref LiveTouch touch, float lane)
    {
        return Result();
    }

    public override bool IsJudgmentChild(ref LiveTouch touch, float lane)
    {
        return Result();
    }

    public override bool Judgment(ref LiveTouch touch, float lane)
    {
        return Result();
    }

    protected override void OnSpawnNote()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    protected override void OnUnSpawnNote()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Live.LongNote.ConnectionNoteTerminate(/* … */);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public override bool get_HasJudgment()
    {
        return Result();
    }

    public override NoteState get_State()
    {
        return Result();
    }

    protected override void set_State(NoteState value)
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

}
