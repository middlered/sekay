// Sekai.UI.RenderTextureRenderer
namespace Sekai.UI;

class RenderTextureRenderer
{
    public RenderTextureRenderer()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void DestroyChildrenObject(Action<int> onStopRefreshCoroutine)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        SRF.SRFTransformExtensions.GetChildren(/* … */);
        if (x0 == 0) goto B57;
        if (x9 == 0) goto B78;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B5;

    B78:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B10;
        goto B49;

    B80:
        CallIndirect(x9);
        if (x0 == 0) goto B49;

    B10:
        goto B13;

    B11:
        UnityEngine.Object.Destroy(/* … */);

    B12:
        if (x21 == 0) goto B49;

    B13:
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if (x21 == 0) goto B51;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x19 == 0) goto B36;
        if (x21 == 0) goto B53;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B54;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B52;
        UnityEngine.Object.GetInstanceID(/* … */);
        CallIndirect(x8);
        goto B37;

    B36:
        if (x21 == 0) goto B55;

    B37:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B11;
        UnresolvedCall();
        goto B11;

    B39:
        if (x20 == 0) goto B47;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);

    B47:
        if (x19 != 0) goto B58;
        return;

    B49:
        UnresolvedCall();
        goto B56;

    B50:
        UnresolvedCall();
        goto B56;

    B51:
        UnresolvedCall();
        goto B56;

    B52:
        UnresolvedCall();
        goto B56;

    B53:
        UnresolvedCall();
        goto B56;

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;

    B81:
        // cmp w1, #1
        if (ArmCondition.NE) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B40;
        goto B47;

    B83:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public T GeneratePage<T>(T target)
    {
        if (x25 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x25 != 0) goto B3;
        UnresolvedCall();

    B3:
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B6;
        if (x25 != 0) goto B7;
        goto B8;

    B6:
        UnresolvedCall();
        if (x25 == 0) goto B8;

    B7:
        // cmp w11, w10
        if (ArmCondition.HS) goto B10;

    B8:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B38;

    B10:
        // cmp x9, x8
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B38;

    B11:
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B38;
        // cmp w11, w10
        if (ArmCondition.LO) goto B38;
        // cmp x9, x8
        if (ArmCondition.NE) goto B38;
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B38;
        _ = UnityEngine.Component.transform;
        if (w8 == 0) goto B18;
        if (x8 != 0) goto B20;
        goto B19;

    B18:
        UnresolvedCall();
        if (x8 != 0) goto B20;

    B19:
        UnresolvedCall();
        if (x8 == 0) goto B36;

    B20:
        if (w8 != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B25;
        // cmp x9, x8
        // cmp x9, x8
        goto B40;

    B25:

    B40:
        UnresolvedCall();
        SRF.SRFTransformExtensions.ResetLocal(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x26 == 0) goto B38;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        if (x0 == 0) goto B38;
        UnityEngine.RectTransform.set_pivot(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp x9, x8
        if (ArmCondition.NE) goto B39;
        return Result();

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B22;
        goto B21;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
    }

    public Texture GenerateTexture<T>(T target)
    {
        if (x22 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B3;
        UnresolvedCall();

    B3:
        // cmp w8, #0
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B42;
        // cmp w11, w10
        if (ArmCondition.LO) goto B42;
        // cmp x9, x8
        if (ArmCondition.NE) goto B42;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B42;
        // cmp x9, x8
        if (ArmCondition.NE) goto B42;
        _ = UnityEngine.RectTransform.rect;
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B34;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Texture.texelSize;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B14;

    B13:

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.MI) goto B34;

    B26:
        if (x8 == 0) goto B30;
        // cmp w11, w10
        if (ArmCondition.LO) goto B30;
        // cmp x9, x0
        if (ArmCondition.NE) goto B30;
        UnityEngine.RenderTexture.Release(/* … */);

    B30:
        UnresolvedCall();
        // fcmp s8, s0
        // fcmp s9, s0
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B34;
        // cmp w11, w10
        if (ArmCondition.LO) goto B34;
        // cmp x9, x8
        if (ArmCondition.NE) goto B34;
        UnityEngine.RenderTexture.Create(/* … */);

    B34:
        if (x0 == 0) goto B42;
        UnityEngine.UI.CanvasScaler.set_referenceResolution(/* … */);
        if (x0 == 0) goto B42;
        if (x8 == 0) goto B38;
        // cmp w12, w11
        if (ArmCondition.HS) goto B41;

    B38:
        UnityEngine.Camera.set_targetTexture(/* … */);
        if (x0 == 0) goto B42;

    B39:
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B43;
        return Result();

    B41:
        // cmp x10, x9
        UnityEngine.Camera.set_targetTexture(/* … */);
        if (x0 != 0) goto B39;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.UI.RenderTextureRenderer.Release);
    }

    public void Refresh(Action<int> onStopRefreshCoroutine)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);

    B4:
        UI.RenderTextureRenderer.DestroyChildrenObject(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void Release()
    {
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B3:
        if (x0 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        UnityEngine.RenderTexture.Release(/* … */);

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B10:
        return;
    }

    public void SetCanvasEnable(bool flag)
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        // cmp w8, #0
        // ccmp w19, #0, #4, eq
        if (ArmCondition.EQ) goto B1;

    B8:
        goto B1;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        if ((w19 & (1UL << 0)) == 0) goto B16;
        // cmp w8, #0
        // ccmp w19, #0, #4, eq
        if (ArmCondition.NE) goto B8;
        goto B1;

    B16:

    B1:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        return;

    B10:
        UnresolvedCall();
    }

    public void SetNeedRender(bool flag)
    {
        return;
    }

    public void UpdateNeedRender()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B3;
        if ((w8 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        UnresolvedCall();
    }

    public bool get_IsNeedRender()
    {
        return Result();
    }

    public bool get_IsRendered()
    {
        return Result();
    }

    public bool get_IsRendering()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        return Result();

    B9:
        return Result();

    B6:
        UnresolvedCall();
    }

    private void set_IsNeedRender(bool value)
    {
        return;
    }

    private void set_IsRendered(bool value)
    {
        return;
    }

}
