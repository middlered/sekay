// Sekai.UI.CustomImage
namespace Sekai.UI;

class CustomImage
{
    public CustomImage()
    {
        TailCall(Sekai.AtlasImage..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetActive(bool active)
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

    public void SnapSize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Sprite.rect;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Sprite.rect;
        if (x20 == 0) goto B10;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public float get_Alpha()
    {
        CallIndirect(x9);
        return Result();
    }

    public void set_Alpha(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallIndirect(x9);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        ColorUtility.SetColor(/* … */);
        TailJumpIndirect(x2);
    }

}
