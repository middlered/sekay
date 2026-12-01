// Sekai.MusicScoreMaker.Ingame.Models.ClipboardCacheListData
namespace Sekai.MusicScoreMaker.Ingame.Models;

class ClipboardCacheListData
{
    public ClipboardCacheListData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public List<ClipboardCacheData> get_Caches()
    {
        return Result();
    }

    public void set_Caches(List<ClipboardCacheData> value)
    {
        TailCall(Unresolved);
    }

}
