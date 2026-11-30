// Sekai.Core.VirtualLive.StateBase
namespace Sekai.Core.VirtualLive;

class StateBase
{
    protected StateBase()
    {
        TailCall(System.Object..ctor);
    }

    public virtual void PreLoad(int index, LivePerformanceManager manager)
    {
        UnresolvedCall();
        if (x20 == 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public long get_Duration()
    {
        return Result();
    }

    public int get_Index()
    {
        return Result();
    }

    protected void set_Duration(long value)
    {
        return;
    }

    private void set_Index(int value)
    {
        return;
    }

}
