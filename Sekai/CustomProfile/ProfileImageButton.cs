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
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B13:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;
        goto B32;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B16:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B32;

    B17:
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;

    B19:
        if (w8 == 0) goto B33;

    B20:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B22:
        // tst w20, #1
        if (x21 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CustomProfile.ProfileImageButton.OtherImage;
        if (w9 == 0) goto B29;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B27:
        _ = CustomProfile.ProfileImageButton.OtherImage;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B27;

    B30:
        return;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B32:
        if (w8 != 0) goto B20;

    B33:
        UnresolvedCall();
        goto B20;

    B10:
        UnresolvedCall();
    }

    public void SetColor(Color color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B5:
        if (x0 == 0) goto B9;

    B6:
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B8:
        if (x0 != 0) goto B6;

    B9:
        UnresolvedCall();
    }

    public void SetTexture(Texture texture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B13:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;
        goto B22;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B16:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;

    B17:
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;

    B19:
        if (x21 != 0) goto B23;
        goto B31;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B22:
        if (x21 == 0) goto B31;

    B23:
        UnityEngine.UI.RawImage.set_texture(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (x21 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CustomProfile.ProfileImageButton.OtherImage;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B2;
        _ = CustomProfile.ProfileImageButton.OtherImage;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);

    B2:
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Object.op_Equality(/* … */);
        if (x20 == 0) goto B31;
        TailCall(UnityEngine.GameObject.SetActive);

    B31:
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

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        // cmp w8, #1
        if (ArmCondition.NE) goto B29;
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;

    B26:
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B4;
        goto B16;

    B13:
        UnresolvedCall();
        UnresolvedCall();
        CustomProfile.ProfileImageButton.SetTexture(/* … */);
        if (w8 != 0) goto B2;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B15:
        return;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B29:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;

    B4:
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        _ = UnityEngine.RectTransform.rect;
        if (x20 == 0) goto B16;
        CallIndirect(x9);
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s0, s1
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.Transform.set_localScale);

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
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B19:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B23;
        goto B28;

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B22:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;

    B23:
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;

    B25:
        if (x21 != 0) goto B29;
        goto B16;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B28:
        if (x21 == 0) goto B16;

    B29:
        UnityEngine.UI.RawImage.set_texture(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Object.op_Inequality(/* … */);
        if (x22 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CustomProfile.ProfileImageButton.OtherImage;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B2;
        _ = CustomProfile.ProfileImageButton.OtherImage;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);

    B2:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Object.op_Equality(/* … */);
        if (x22 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B40;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        _ = UnityEngine.RectTransform.rect;
        if (x19 == 0) goto B16;
        CallIndirect(x9);
        CallIndirect(x9);
        TailCall(UnityEngine.UI.RawImage.set_uvRect);

    B40:
        return;

    B16:
        UnresolvedCall();
    }

    public void SetUseOriginalColor(bool useOriginal)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        return;

    B6:
        if (x19 == 0) goto B8;
        return;

    B8:
        UnresolvedCall();
    }

    private CustomRawImage get_CurrentImage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        return Result();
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

    private CustomRawImage get_OtherImage()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;

    B6:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;

    B8:
        if (w8 == 0) goto B12;

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        // cmp w0, #0
        return Result();

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B11:
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        goto B9;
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
