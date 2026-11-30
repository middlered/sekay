// Sekai.Mysekai.TweetSelectingEvent
namespace Sekai.Mysekai;

class TweetSelectingEvent
{
    public TweetSelectingEvent(MysekaiEventType type, bool state, MysekaiUniqueID uid, Action<bool> onClick)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public Action<bool> get_OnClick()
    {
        return Result();
    }

    public bool get_State()
    {
        return Result();
    }

    public MysekaiUniqueID get_UID()
    {
        return Result();
    }

}
