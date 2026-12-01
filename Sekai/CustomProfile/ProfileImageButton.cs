// Sekai.CustomProfile.ProfileImageButton
namespace Sekai.CustomProfile;

class ProfileImageButton
{
    public ProfileImageButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 1, 108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B6;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        return;

    B6:
        UnresolvedCall();
    }

    public void Refresh(int dataIndex, bool enableButton)
    {
        if (w2 == 0) goto B2;
        goto B3;

    B2:

    B3:
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    public void SetTexture(Texture texture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (x21 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        UnityEngine.Object.op_Equality(/* … */);
        if (x20 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    public void SetTextureFitScale(Texture texture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        CustomProfile.ProfileImageButton.SetTexture(/* … */);
        if (w8 == 0) goto B14;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B3:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        if (x0 == 0) goto B16;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s0, s1
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.Transform.set_localScale);

    B13:
        UnresolvedCall();
        UnresolvedCall();
        CustomProfile.ProfileImageButton.SetTexture(/* … */);
        if (w8 != 0) goto B2;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void SetTextureFitUV(Texture texture)
    {
        if (x1 == 0) goto B2;
        CallIndirect(x9);
        CallIndirect(x9);
        TailCall(Sekai.CustomProfile.ProfileImageButton.SetTextureFitUV);

    B2:
        UnresolvedCall();
    }

    public void SetTextureFitUV(Texture texture, float baseTextureWidth, float baseTextureHeight)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (x21 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        UnityEngine.Object.op_Equality(/* … */);
        if (x21 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        _ = UnityEngine.RectTransform.rect;
        if (x20 == 0) goto B16;
        CallIndirect(x9);
        CallIndirect(x9);
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.UI.RawImage.set_uvRect);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public int get_DataIndex()
    {
        return Result();
    }

    public bool get_EnableButton()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.get_enabled);

    B5:
        UnresolvedCall();
    }

    public Action<int> get_OnSelected()
    {
        return Result();
    }

    public SeType get_PlaySeType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public void set_EnableButton(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void set_OnSelected(Action<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_PlaySeType(SeType value)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

}
