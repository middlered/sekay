// Sekai.UIPartsEmptyHonorImage
namespace Sekai;

class UIPartsEmptyHonorImage
{
    public UIPartsEmptyHonorImage()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void KillIfLoading()
    {
        return;
    }

    public void Release()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (w8 == 0) goto B4;
        TailCall(UnityEngine.Object.Destroy);

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);
    }

    public void SetActive(bool acitve)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void SetScale(UIPartsHonorImage.Size sizeType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        HonorUtility.GetScaleFactorValue(/* … */);
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.Transform.set_localScale);

    B8:
        UnresolvedCall();
    }

    public void SetSlot(HonorSlot slotType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        HonorUtility.GetSlotSize(/* … */);
        if (x20 == 0) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B7:
        UnresolvedCall();
    }

    public CustomText get_BodyText()
    {
        return Result();
    }

    public bool get_Enabled()
    {
        return Result();
    }

    public int get_Id()
    {
        return Result();
    }

    public bool get_IsLoading()
    {
        return Result();
    }

    public GameObject get_Obj()
    {
        TailCall(UnityEngine.Component.get_gameObject);
    }

    public Vector2 get_SizeDelta()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        TailCall(UnityEngine.RectTransform.get_sizeDelta);

    B5:
        UnresolvedCall();
    }

    public HonorType get_Type()
    {
        return Result();
    }

    public void set_Enabled(bool value)
    {
        return;
    }

}
