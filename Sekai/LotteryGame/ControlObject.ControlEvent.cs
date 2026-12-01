// Sekai.LotteryGame.ControlObject.ControlEvent
namespace Sekai.LotteryGame;

class ControlObject.ControlEvent
{
    public ControlEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor);
    }

}
