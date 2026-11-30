// Sekai.FixedSizeReuseScroller.UpdateItemEvent
namespace Sekai;

class FixedSizeReuseScroller.UpdateItemEvent
{
    public UpdateItemEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor);
    }

}
