// Sekai.Live.GuideEndNote
namespace Sekai.Live;

class GuideEndNote
{
    public GuideEndNote()
    {
        TailCall(System.Object..ctor);
    }

    public GuideEndNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, LiveBundleBuildData bundleBuildData, NoteType type, float speedRatio, NoteLineType lineType = (NoteLineType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        LiveUtility.GetLaneOffset(/* … */);
        CallConstructor<Live.NoteBase>(/* … */);
        return Result();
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

}
