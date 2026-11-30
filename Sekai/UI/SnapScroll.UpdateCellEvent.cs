// Sekai.UI.SnapScroll.UpdateCellEvent
namespace Sekai.UI;

class SnapScroll.UpdateCellEvent
{
    public UpdateCellEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor);
    }

}
