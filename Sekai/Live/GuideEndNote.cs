// Sekai.Live.GuideEndNote
namespace Sekai.Live;

class GuideEndNote
{
    public GuideEndNote()
    {
        TailCall(Sekai.Live.ConnectionNote..ctor);
    }

    public GuideEndNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, LiveBundleBuildData bundleBuildData, NoteType type, float speedRatio, NoteLineType lineType = (NoteLineType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        LiveUtility.GetLaneOffset(/* … */);
        CallConstructor<Live.ConnectionNote>(/* … */);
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
