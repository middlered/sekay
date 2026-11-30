// Sekai.UI.PierceRaycastBase
namespace Sekai.UI;

class PierceRaycastBase
{
    protected PierceRaycastBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetIgnores(GameObject[] ignores)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;

    B4:
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    protected PierceRaycastExecutor get_Executor()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (x0 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (x0 != 0) goto B2;

    B4:
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
