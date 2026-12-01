// Sekai.ParentRectFitter
namespace Sekai;

class ParentRectFitter
{
    public ParentRectFitter()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void FitParent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B15;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B15;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.RectTransform.set_offsetMin(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.RectTransform.set_offsetMax(/* … */);
        if (x20 == 0) goto B15;
        _ = UnityEngine.RectTransform.rect;
        UnityEngine.RectTransform.SetSizeWithCurrentAnchors(/* … */);
        _ = UnityEngine.RectTransform.rect;
        UnityEngine.RectTransform.SetSizeWithCurrentAnchors(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        TailCall(Sekai.ParentRectFitter.FitParent);
    }

}
