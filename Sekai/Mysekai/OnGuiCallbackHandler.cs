// Sekai.Mysekai.OnGuiCallbackHandler
namespace Sekai.Mysekai;

class OnGuiCallbackHandler
{
    public OnGuiCallbackHandler()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public static OnGuiCallbackHandler Create()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x19 == 0) goto B4;
        UnityEngine.Object.set_hideFlags(/* … */);
        TailCall(UnityEngine.GameObject.AddComponent<object>);

    B4:
        UnresolvedCall();
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B9;

    B7:
        TailCall(UnityEngine.Object.DestroyImmediate);

    B8:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B7;

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.DestroyImmediate);
    }

    private void OnGUI()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public Action get_OnGuiAction()
    {
        return Result();
    }

    public void set_OnGuiAction(Action value)
    {
        TailCall(Unresolved);
    }

}
