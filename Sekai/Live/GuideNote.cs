// Sekai.Live.GuideNote
namespace Sekai.Live;

class GuideNote
{
    public GuideNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, NoteType type, LiveBundleBuildData bundleBuildData, float speedRatio, NoteLineType lineType = (NoteLineType)0)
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
        if (ArmCondition.NE) goto B6;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B6:
        System.Single.Equals(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B8:
        if (x0 == 0) goto B53;

    B10:
        // cmp w21, w8
        if (ArmCondition.GE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B53;
        CallIndirect(x8);
        if (x0 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B53;
        // fcmp s9, s0
        if (ArmCondition.LS) goto B19;
        if (x0 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B53;
        CallIndirect(x9);
        if (x0 != 0) goto B10;
        goto B53;

    B19:
        if (x0 == 0) goto B53;
        goto B23;

    B21:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B22:
        if (x0 == 0) goto B53;

    B23:
        // cmp w21, w8
        if (ArmCondition.GE) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B53;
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
        if (x0 == 0) goto B53;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B53;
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
        goto B53;

    B43:
        if (x0 == 0) goto B53;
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

    B53:
        UnresolvedCall();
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
        // cmp w1, #6
        if (ArmCondition.EQ) goto B3;
        // cmp w1, #1
        if (ArmCondition.NE) goto B4;
        TailJumpIndirect(x2);

    B3:
        TailJumpIndirect(x2);

    B4:
        return;
    }

}
