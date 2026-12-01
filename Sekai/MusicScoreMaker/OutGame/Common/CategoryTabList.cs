// Sekai.MusicScoreMaker.OutGame.Common.CategoryTabList
namespace Sekai.MusicScoreMaker.OutGame.Common;

class CategoryTabList
{
    public CategoryTabList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.UI.GenericTabList<object, object>..ctor);
    }

}
