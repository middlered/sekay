// Sekai.Live.GuideHiddenConnectionNote
namespace Sekai.Live;

class GuideHiddenConnectionNote
{
    public GuideHiddenConnectionNote()
    {
        TailCall(System.Object..ctor);
    }

    public GuideHiddenConnectionNote(MusicScoreInfo info, int id, int laneStart, int laneEnd, NoteCategory category, LiveBundleBuildData bundleBuildData, NoteType type, float speedRatio, NoteLineType lineType = (NoteLineType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        LiveUtility.GetLaneOffset(/* … */);
        CallConstructor<Live.NoteBase>(/* … */);
        return Result();
    }

}
