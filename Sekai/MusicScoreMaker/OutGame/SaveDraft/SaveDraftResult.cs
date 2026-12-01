// Sekai.MusicScoreMaker.OutGame.SaveDraft.SaveDraftResult
namespace Sekai.MusicScoreMaker.OutGame.SaveDraft;

class SaveDraftResult
{
    public SaveDraftResult(SaveDraftResultType resultType, IEnumerable<UserCustomMusicScoreDraft> userMusicScoreDrafts)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public SaveDraftResultType get_ResultType()
    {
        return Result();
    }

    public IEnumerable<UserCustomMusicScoreDraft> get_UserMusicScoreDrafts()
    {
        return Result();
    }

    private void set_ResultType(SaveDraftResultType value)
    {
        return;
    }

    private void set_UserMusicScoreDrafts(IEnumerable<UserCustomMusicScoreDraft> value)
    {
        TailCall(Unresolved);
    }

}
