// Sekai.AdLoadingIndicator
namespace Sekai;

class AdLoadingIndicator
{
    public AdLoadingIndicator()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Initialize(Action onDestroy)
    {
        TailCall(Unresolved);
    }

    private void OnDestroy()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        TailCall(Unresolved);
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
