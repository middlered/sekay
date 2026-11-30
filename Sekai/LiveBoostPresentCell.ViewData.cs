// Sekai.LiveBoostPresentCell.ViewData
namespace Sekai;

class LiveBoostPresentCell.ViewData
{
    public ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public bool get_IsFree()
    {
        // cmp x8, #0
        return Result();
    }

    public int get_RemainingCount()
    {
        if (x8 == 0) goto B2;

    B2:
        if (x9 == 0) goto B4;

    B4:
        return Result();
    }

}
