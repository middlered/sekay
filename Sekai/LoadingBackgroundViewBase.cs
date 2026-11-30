// Sekai.LoadingBackgroundViewBase
namespace Sekai;

class LoadingBackgroundViewBase
{
    protected LoadingBackgroundViewBase()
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

    protected virtual void Load()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        UnityEngine.Resources.Load<object>(/* … */);
        TailCall(Unresolved);
    }

    protected virtual void SetImage()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B2:
        UnresolvedCall();
    }

    public void Setup()
    {
        CallIndirect(x9);
        TailJumpIndirect(x2);
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public virtual void Unload()
    {
        if (x0 == 0) goto B2;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        TailCall(UnityEngine.Resources.UnloadAsset);

    B2:
        UnresolvedCall();
    }

}
