// Sekai.Timeline.Common.ControlGroupBase
namespace Sekai.Timeline.Common;

class ControlGroupBase
{
    protected ControlGroupBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public IReadOnlyList<GameObject> get_GroupTargets()
    {
        return Result();
    }

}
