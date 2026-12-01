// Sekai.UI.CommonBackgroundDot
namespace Sekai.UI;

class CommonBackgroundDot
{
    public CommonBackgroundDot()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;
    }

    private void OnEnable()
    {
        TailCall(Sekai.UI.CommonBackgroundDot.SetDotImage);
    }

    private void SetDotImage()
    {
        if (x0 == 0) goto B16;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (x0 == 0) goto B16;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x21 == 0) goto B16;
        UnityEngine.UI.RawImage.set_uvRect(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.RectTransform.rect;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x19 == 0) goto B16;
        TailCall(UnityEngine.UI.RawImage.set_uvRect);

    B16:
        UnresolvedCall();
    }

}
