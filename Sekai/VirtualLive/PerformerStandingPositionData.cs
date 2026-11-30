// Sekai.VirtualLive.PerformerStandingPositionData
namespace Sekai.VirtualLive;

class PerformerStandingPositionData
{
    public PerformerStandingPositionData()
    {
        TailCall(System.Object..ctor);
    }

    public Vector3 get_Position()
    {
        return Result();
    }

    public string get_PositionKey()
    {
        return Result();
    }

    public void set_Position(Vector3 value)
    {
        return;
    }

    public void set_PositionKey(string value)
    {
        TailCall(Unresolved);
    }

}
