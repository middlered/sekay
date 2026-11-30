// Sekai.CheerfulCarnival.MultilivePlayerCellOverlay
namespace Sekai.CheerfulCarnival;

class MultilivePlayerCellOverlay
{
    protected MultilivePlayerCellOverlay()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void Initialize()
    {
        return;
    }

    public virtual void Setup(string userId)
    {
        TailCall(Unresolved);
    }

    public string get_UserId()
    {
        return Result();
    }

    protected void set_UserId(string value)
    {
        TailCall(Unresolved);
    }

}
