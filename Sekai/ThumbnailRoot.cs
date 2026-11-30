// Sekai.ThumbnailRoot
namespace Sekai;

class ThumbnailRoot
{
    public ThumbnailRoot()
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

    private void SetLayout()
    {
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public void SetThumbnail(ThumbnailRoot.UserResourceData[] resourceDatas, bool visibleInnerText = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        SRF.SRFTransformExtensions.DestroyChildren(/* … */);
        if (x21 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B5:
        if (x23 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        CallIndirect(x9);
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B5;

    B10:
        TailCall(Sekai.ThumbnailRoot.SetLayout);

    B11:
        UnresolvedCall();
    }

}
