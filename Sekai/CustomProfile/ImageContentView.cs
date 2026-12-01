// Sekai.CustomProfile.ImageContentView
namespace Sekai.CustomProfile;

class ImageContentView
{
    public ImageContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B11;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (x20 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    public void Refresh(int id, ContentType type, Sprite sprite)
    {
        if (x0 == 0) goto B11;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.UI.Image.set_useSpriteMesh(/* … */);
        if (x20 == 0) goto B11;
        _ = UnityEngine.Sprite.rect;
        _ = UnityEngine.Sprite.rect;
        if (x0 == 0) goto B11;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B11;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x0 == 0) goto B11;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.GameObject.SetActive);

    B11:
        UnresolvedCall();
    }

    public override float get_Alpha()
    {
        if (x0 == 0) goto B2;
        CallIndirect(x9);
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_DataId()
    {
        return Result();
    }

    public override bool get_Duplicatable()
    {
        // cmp w8, #0xe
        return Result();
    }

    public override bool get_Editable()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public CustomImage get_Image()
    {
        return Result();
    }

    public override ContentType get_Type()
    {
        return Result();
    }

    public override void set_Alpha(float value)
    {
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

    private void set_DataId(int value)
    {
        return;
    }

    public override void set_Editable(bool value)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    private void set_Image(CustomImage value)
    {
        TailCall(Unresolved);
    }

}
