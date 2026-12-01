// Sekai.UI.ScrollMask
namespace Sekai.UI;

class ScrollMask
{
    public ScrollMask()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ResetMaskPadding(bool isVertical)
    {
        if (w1 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Sekai.UI.ScrollMask.SetMaskVertical);

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(Sekai.UI.ScrollMask.SetMaskHorizontal);
    }

    public void SetMaskEnabled(bool maskEnabled)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void SetMaskHorizontal(Vector2 leftBottomViewportPos, Vector2 rightTopViewportPos, Vector2 leftBottomContentPos, Vector2 rightTopContentPos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Math.Min(/* … */);
        System.Math.Min(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.UI.RectMask2D.set_padding);

    B7:
        UnresolvedCall();
    }

    public void SetMaskVertical(Vector2 leftBottomViewportPos, Vector2 rightTopViewportPos, Vector2 leftBottomContentPos, Vector2 rightTopContentPos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Math.Min(/* … */);
        System.Math.Min(/* … */);
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.UI.RectMask2D.set_padding);

    B7:
        UnresolvedCall();
    }

    public Vector2 get_MaskSoftness()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

}
