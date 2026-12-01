// Sekai.MusicScoreMaker.Ingame.Presenters.MusicScoreMakerPresenter.NoteTicksComparer
namespace Sekai.MusicScoreMaker.Ingame.Presenters;

class MusicScoreMakerPresenter.NoteTicksComparer
{
    public int Compare(MusicScoreNoteBase x, MusicScoreNoteBase y)
    {
        // cmp x8, #0
        // cmp x1, #0
        if (x1 == 0) goto B3;
        if (x2 == 0) goto B3;
        TailCall(System.Int64.CompareTo);

    B3:
        return Result();
    }

}
