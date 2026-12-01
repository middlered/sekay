// Sekai.UI.MusicSelectCellBase.ViewData
namespace Sekai.UI;

class MusicSelectCellBase.ViewData
{
    public ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public bool IsPreliminaryTournamentMusic()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B4;
        _ = MusicViewDataBase.MusicId;
        TailCall(Sekai.PreliminaryTournamentUtility.IsSpecifiedMusic);

    B3:
        return Result();

    B4:
        UnresolvedCall();
    }

    public int get_MusicId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        return Result();
    }

}
