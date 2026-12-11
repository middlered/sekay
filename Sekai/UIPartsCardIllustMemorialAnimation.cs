// Sekai.UIPartsCardIllustMemorialAnimation
namespace Sekai;

class UIPartsCardIllustMemorialAnimation
{
    static UIPartsCardIllustMemorialAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public UIPartsCardIllustMemorialAnimation()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Activate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.CriMoviePlayer.Activate);

    B8:
        UnresolvedCall();
    }

    public void ApplyZoomState(bool isZoomed)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (w20 == 0) goto B14;
        if (x0 == 0) goto B10;
        // cmp x8, x1
        if (ArmCondition.NE) goto B19;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B18;
        goto B17;

    B14:
        if (x0 == 0) goto B18;
        // cmp x8, x1
        if (ArmCondition.NE) goto B19;

    B17:
        UnityEngine.Transform.set_localScale(/* … */);
        TailCall(Sekai.UIPartsCardIllustMemorialAnimation.RefreshRenderLayout);

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    private void ConfigureLayout()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        // cmp x8, x1
        if (ArmCondition.NE) goto B21;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        UnityEngine.RectTransform.set_pivot(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B20;
        CriMoviePlayer.ResetUvRect(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B20;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        UnityEngine.RectTransform.set_pivot(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        TailCall(Sekai.UIPartsCardIllustMemorialAnimation.ApplyZoomState);

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public void Deactivate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(Sekai.CriMoviePlayer.Deactivate);

    B8:
        UnresolvedCall();
    }

    private Vector2 GetFullRenderSize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        _ = CriMoviePlayer.MovieDisplaySize;
        // cmp w19, #1
        // ccmp w21, #0, #4, ge
        if (ArmCondition.GT) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        return Result();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public void RefreshRenderLayout()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        _ = UnityEngine.UI.Graphic.rectTransform;
        UIPartsCardIllustMemorialAnimation.GetFullRenderSize(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B14;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B17;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B17;
        TailCall(Sekai.CriMoviePlayer.SetCropUvRect);

    B14:
        if (x20 == 0) goto B17;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B17;
        TailCall(Sekai.CriMoviePlayer.ClearCropUvRect);

    B17:
        UnresolvedCall();
    }

    public void SetCropEnabled(bool enabled)
    {
        TailCall(Sekai.UIPartsCardIllustMemorialAnimation.RefreshRenderLayout);
    }

    public void Setup()
    {
        TailCall(Sekai.UIPartsCardIllustMemorialAnimation.ConfigureLayout);
    }

    public CriMoviePlayer get_MoviePlayer()
    {
        return Result();
    }

    public Vector3 get_ShrinkScale()
    {
        return Result();
    }

}
