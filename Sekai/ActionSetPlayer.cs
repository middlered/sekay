// Sekai.ActionSetPlayer
namespace Sekai;

class ActionSetPlayer
{
    public ActionSetPlayer()
    {
        TailCall(System.Object..ctor);
    }

    public ActionSetData get_Data()
    {
        return Result();
    }

    public List<ActionSetDetailPlayer> get_DetailPlayers()
    {
        return Result();
    }

    public UserActionSet get_UserActionSet()
    {
        return Result();
    }

    public void set_Data(ActionSetData value)
    {
        TailCall(Unresolved);
    }

    public void set_DetailPlayers(List<ActionSetDetailPlayer> value)
    {
        TailCall(Unresolved);
    }

    public void set_UserActionSet(UserActionSet value)
    {
        TailCall(Unresolved);
    }

}
