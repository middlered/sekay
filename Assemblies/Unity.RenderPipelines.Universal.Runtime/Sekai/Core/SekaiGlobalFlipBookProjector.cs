// Sekai.Core.SekaiGlobalFlipBookProjector
namespace Sekai.Core;

class SekaiGlobalFlipBookProjector
{
    static SekaiGlobalFlipBookProjector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        return Result();
    }

    public SekaiGlobalFlipBookProjector()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnValidate()
    {
        TailCall(Sekai.Rendering.FlipBookProjector.SekaiGlobalFlipBookProjection.Set);
    }

    public static void SetFlipBookActive(bool active)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B4;
        TailCall(UnityEngine.Shader.EnableKeyword);

    B4:
        TailCall(UnityEngine.Shader.DisableKeyword);
    }

    public void SetOpacity(float opacity)
    {
        TailCall(Sekai.Rendering.FlipBookProjector.SekaiGlobalFlipBookProjection.Set);
    }

    public static void SetTime(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Shader.SetGlobalFloat);
    }

    public void Setup()
    {
        TailCall(Sekai.Rendering.FlipBookProjector.SekaiGlobalFlipBookProjection.Set);
    }

    private void Update()
    {
        TailCall(Sekai.Rendering.FlipBookProjector.SekaiGlobalFlipBookProjection.Set);
    }

    public Vector3 get_CenterPosition()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public Color get_FlipBookColor_Character()
    {
        return Result();
    }

    public Color get_FlipBookColor_Stage()
    {
        return Result();
    }

    public float get_FlipBookFPS()
    {
        return Result();
    }

    public float get_FlipBookFadeFallOff()
    {
        return Result();
    }

    public float get_FlipBookFadeRadius()
    {
        return Result();
    }

    public int get_FlipBookFrameCountX()
    {
        return Result();
    }

    public int get_FlipBookFrameCountY()
    {
        return Result();
    }

    public float get_FlipBookLowerDotMaskOpacity_Character()
    {
        return Result();
    }

    public float get_FlipBookLowerDotMaskOpacity_Stage()
    {
        return Result();
    }

    public float get_FlipBookMaskFallOff_Character()
    {
        return Result();
    }

    public float get_FlipBookMaskFallOff_Stage()
    {
        return Result();
    }

    public float get_FlipBookMaskThreshold_Character()
    {
        return Result();
    }

    public float get_FlipBookMaskThreshold_Stage()
    {
        return Result();
    }

    public float get_FlipBookOpacity()
    {
        return Result();
    }

    public float get_FlipBookScale_Character()
    {
        return Result();
    }

    public float get_FlipBookScale_Stage()
    {
        return Result();
    }

    public Texture get_FlipBookTex()
    {
        return Result();
    }

    public Vector2 get_FlipBookUVScroll()
    {
        return Result();
    }

    public float get_FlipBookUpperDotMaskOpacity_Character()
    {
        return Result();
    }

    public float get_FlipBookUpperDotMaskOpacity_Stage()
    {
        return Result();
    }

    public float get_ScrollSpeed_Stage()
    {
        return Result();
    }

    public float get_SrollSpeed_Character()
    {
        return Result();
    }

}
