// Sekai.VirtualLivePenlightColorDialCell
namespace Sekai;

class VirtualLivePenlightColorDialCell
{
    public VirtualLivePenlightColorDialCell()
    {
        TailCall(Sekai.VirtualLivePenlightColorCell..ctor);
    }

    public override void UpdateCell(PenlightColorData colorData)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B34;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B34;

    B6:
        _ = MasterPenlightColorModel.IsExist;
        if (w0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B34;
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x21 == 0) goto B34;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        CallIndirect(x9);

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B34;
        _ = MasterSubGameCharacterPenlightColorModel.IsExist;
        if (w0 == 0) goto B33;
        UnresolvedCall();
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B34;
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x21 == 0) goto B34;
        AtlasImage.set_SpriteName(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        TailJumpIndirect(x2);

    B33:
        return;

    B34:
        UnresolvedCall();
    }

    public CustomButton get_Button()
    {
        return Result();
    }

    public Color get_Color()
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public PenlightColorData get_SetColor()
    {
        return Result();
    }

    private void set_SetColor(PenlightColorData value)
    {
        TailCall(Unresolved);
    }

}
