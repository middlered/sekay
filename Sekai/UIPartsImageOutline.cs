// Sekai.UIPartsImageOutline
namespace Sekai;

class UIPartsImageOutline
{
    public UIPartsImageOutline()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        TailCall(Sekai.UIPartsImageOutline.SetupTransforms);
    }

    private void SetupTransforms()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x10, x9
        // cmp x10, x9
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;

    B5:
        // cmp x9, x8
        // cmp x9, x8
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B5;

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void Update()
    {
        if (x0 == 0) goto B8;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x20 == 0) goto B8;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.localScale;
        if (x0 == 0) goto B8;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.localScale;
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B8:
        UnresolvedCall();
    }

}
