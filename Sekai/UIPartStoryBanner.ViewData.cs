// Sekai.UIPartStoryBanner.ViewData
namespace Sekai;

class UIPartStoryBanner.ViewData
{
    public ViewData(MasterEventStory eventStory)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public ViewData(MasterUnitStoryEpisodeGroup unitStory)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public int GetStoryId()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x8 == 0) goto B4;

    B2:
        return Result();

    B3:
        if (x8 != 0) goto B2;

    B4:
        UnresolvedCall();
    }

    public string GetStoryType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if ((w9 & (1UL << 0)) == 0) goto B4;
        goto B5;

    B4:

    B5:
        System.Enum.ToString(/* … */);
        return Result();
    }

    public bool get_IsEmpty()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        // cmp x8, #0
        return Result();
    }

}
