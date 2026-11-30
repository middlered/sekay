// Sekai.CustomProfile.PreviewScreen
namespace Sekai.CustomProfile;

class PreviewScreen
{
    public PreviewScreen()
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

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public Vector2 get_CardPosition()
    {
        return Result();
    }

    public Transform get_ContentRoot()
    {
        return Result();
    }

}
