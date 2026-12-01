// Sekai.UIPartsFillCover
namespace Sekai;

class UIPartsFillCover
{
    public UIPartsFillCover()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if (x0 == 0) goto B17;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B17;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B17;
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x0 == 0) goto B17;
        UnityEngine.RectTransform.set_offsetMin(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x0 == 0) goto B17;
        TailCall(UnityEngine.RectTransform.set_offsetMax);

    B17:
        UnresolvedCall();
    }

    public CustomButton get_CloseButton()
    {
        return Result();
    }

    public bool get_EnableClick()
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public ColorFader get_Fader()
    {
        return Result();
    }

    public Color get_FillColor()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ColorFader.get_CurrentColor);

    B5:
        UnresolvedCall();
    }

    public void set_EnableClick(bool value)
    {
        if (x0 == 0) goto B5;
        TailJumpIndirect(x3);

    B5:
        UnresolvedCall();
    }

    public void set_FillColor(Color value)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ColorFader.Set);

    B5:
        UnresolvedCall();
    }

}
