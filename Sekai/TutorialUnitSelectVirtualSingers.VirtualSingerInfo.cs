// Sekai.TutorialUnitSelectVirtualSingers.VirtualSingerInfo
namespace Sekai;

class TutorialUnitSelectVirtualSingers.VirtualSingerInfo
{
    public VirtualSingerInfo()
    {
        TailCall(System.Object..ctor);
    }

    public void Hide()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void SetIcon(Texture2D texture2D)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B5:
        UnresolvedCall();
    }

    public void Show()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public bool get_IsActive()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B5:
        UnresolvedCall();
    }

}
