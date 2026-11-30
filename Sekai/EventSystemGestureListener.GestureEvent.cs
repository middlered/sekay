// Sekai.EventSystemGestureListener.GestureEvent
namespace Sekai;

class EventSystemGestureListener.GestureEvent
{
    public GestureEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>..ctor);
    }

}
