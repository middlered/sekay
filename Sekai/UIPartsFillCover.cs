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
        if (w8 != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x20 == 0) goto B17;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B17;
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B17;
        UnityEngine.RectTransform.set_offsetMin(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x19 == 0) goto B17;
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
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public ColorFader get_Fader()
    {
        return Result();
    }

    public Color get_FillColor()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ColorFader.get_CurrentColor);

    B2:
        UnresolvedCall();
    }

    public void set_EnableClick(bool value)
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    public void set_FillColor(Color value)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.ColorFader.Set);

    B2:
        UnresolvedCall();
    }

}
