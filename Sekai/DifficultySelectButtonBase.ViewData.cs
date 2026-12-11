// Sekai.DifficultySelectButtonBase.ViewData
namespace Sekai;

class DifficultySelectButtonBase.ViewData
{
    public ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public bool GetIsPlus()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        if (x8 == 0) goto B4;

    B4:
        return Result();
    }

    public int GetPlayLevel()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        if (x0 == 0) goto B4;
        TailCall(Sekai.MasterMusicDifficultyModel.get_PlayLevel);

    B4:
        return Result();
    }

    public bool get_IsSelectedCustomMusicScore()
    {
        // cmp x8, #0
        return Result();
    }

}
