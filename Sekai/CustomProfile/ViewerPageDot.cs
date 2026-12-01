// Sekai.CustomProfile.ViewerPageDot
namespace Sekai.CustomProfile;

class ViewerPageDot
{
    public ViewerPageDot()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public bool get_Active()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

    public void set_Active(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

}
