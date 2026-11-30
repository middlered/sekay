// Sekai.CheerfulCarnival.EventTopBase
namespace Sekai.CheerfulCarnival;

class EventTopBase
{
    public EventTopBase(ScreenLayerCheerfulCarnivalTop owner)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public virtual void OnEnter()
    {
        return;
    }

    public virtual void OnEnterd(object[] args)
    {
        return;
    }

    public virtual void OnExit()
    {
        return;
    }

    public virtual void OnUpdate()
    {
        return;
    }

    protected ScreenLayerCheerfulCarnivalTop get_Owner()
    {
        return Result();
    }

}
