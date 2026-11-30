// Sekai.UIPartsIcon
namespace Sekai;

class UIPartsIcon
{
    public UIPartsIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetLayoutContent(Vector2 thumbnailAnchor, float thumbnailSize, Vector2 nameAnchor)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        Extensions.RectTransformExtensions.InitializeAnchor(/* … */);
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B7;
        _ = TMPro.TMP_Text.rectTransform;
        TailCall(Sekai.Extensions.RectTransformExtensions.InitializeAnchor);

    B7:
        UnresolvedCall();

    B8:
        Extensions.RectTransformExtensions.InitializeAnchor(/* … */);
        UnresolvedCall();
    }

    public void SetQuantity(int quantity)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UIPartsThumbnail.SetQuantity);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetSize(Vector2 size)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        // cmp x9, x8
        if (ArmCondition.NE) goto B11;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B9:
        if (x19 == 0) goto B11;
        CallIndirect(x9);
        CallIndirect(x9);
        return;

    B11:
        UnresolvedCall();
    }

    public void Setup(UserResource userResource)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.Destroy(/* … */);

    B10:
        _ = UnityEngine.Component.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    public void Setup(UserResource userResource, UIPartsIcon.IconSetting.Setting setting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UIPartsIcon.Setup(/* … */);
        if (x0 == 0) goto B9;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x8 == 0) goto B6;
        // cmp x9, x10
        if (ArmCondition.EQ) goto B6;
        // cmp w12, w11
        if (ArmCondition.LO) goto B6;
        // cmp x9, x10
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B9:
        UnresolvedCall();
    }

    public void Setup(UserResource userResource, string param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UIPartsIcon.Setup(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B4;
        goto B6;

    B4:
        if (x19 == 0) goto B8;
        System.String.Replace(/* … */);

    B6:
        if (x20 == 0) goto B8;
        TailJumpIndirect(x3);

    B8:
        UnresolvedCall();
    }

    public void Setup(UserResource userResource, string param, UIPartsIcon.IconSetting.Setting setting)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UIPartsIcon.Setup(/* … */);
        if (x0 == 0) goto B10;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (x22 == 0) goto B10;
        // cmp w0, #0
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B10;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B10;
        TailCall(TMPro.TMP_Text.set_fontSize);

    B10:
        UnresolvedCall();
    }

}
