// Sekai.MusicScoreMaker.Ingame.Events.PasteFromClipboardCacheEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class PasteFromClipboardCacheEvent
{
    public PasteFromClipboardCacheEvent()
    {
        TailCall(System.Object..ctor);
    }

    public string get_CacheId()
    {
        return Result();
    }

    public bool get_IsFlipHorizontal()
    {
        return Result();
    }

    public void set_CacheId(string value)
    {
        TailCall(Unresolved);
    }

    public void set_IsFlipHorizontal(bool value)
    {
        return;
    }

}
