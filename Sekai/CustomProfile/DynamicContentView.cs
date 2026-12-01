// Sekai.CustomProfile.DynamicContentView
namespace Sekai.CustomProfile;

class DynamicContentView
{
    public DynamicContentView()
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

    public void Refresh(ContentType type)
    {
        return;
    }

    public void SetViewInfo(Texture texture, Rect uvRect, float viewportSize)
    {
        if (x0 == 0) goto B10;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B10;
        UnityEngine.UI.RawImage.set_uvRect(/* … */);
        // fcmp s0, s1
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B10;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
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

    public override bool get_Editable()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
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

    public void set_DataId(int value)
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

}
