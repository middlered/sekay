// Sekai.AreaCamera.BehaviourContainer
namespace Sekai;

class AreaCamera.BehaviourContainer
{
    public BehaviourContainer()
    {
        TailCall(System.Object..ctor);
    }

    public Action<PointerGestureData> get_Drag()
    {
        return Result();
    }

    public Action<PointerGestureData> get_PinchScale()
    {
        return Result();
    }

    public void set_Drag(Action<PointerGestureData> value)
    {
        TailCall(Unresolved);
    }

    public void set_PinchScale(Action<PointerGestureData> value)
    {
        TailCall(Unresolved);
    }

}
