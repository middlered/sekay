// Sekai.ScreenLayerAreaExpAnimation.PlayData
namespace Sekai;

class ScreenLayerAreaExpAnimation.PlayData
{
    public PlayData()
    {
        TailCall(System.Object..ctor);
    }

    public Vector3 get_ExpWorldPosition()
    {
        return Result();
    }

    public MasterActionSet get_MasterActionSet()
    {
        return Result();
    }

    public UserActionSetResponse get_Response()
    {
        return Result();
    }

    public void set_ExpWorldPosition(Vector3 value)
    {
        return;
    }

    public void set_MasterActionSet(MasterActionSet value)
    {
        TailCall(Unresolved);
    }

    public void set_Response(UserActionSetResponse value)
    {
        TailCall(Unresolved);
    }

}
