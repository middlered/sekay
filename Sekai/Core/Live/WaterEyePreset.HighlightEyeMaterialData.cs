// Sekai.Core.Live.WaterEyePreset.HighlightEyeMaterialData
namespace Sekai.Core.Live;

class WaterEyePreset.HighlightEyeMaterialData
{
    public HighlightEyeMaterialData()
    {
        TailCall(System.Object..ctor);
    }

    public void CopyFrom(Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 == 0) goto B6;

    B3:
        UnityEngine.Material.GetTexture(/* … */);
        UnresolvedCall();
        UnityEngine.Material.GetFloat(/* … */);
        UnityEngine.Material.GetFloat(/* … */);
        UnityEngine.Material.GetFloat(/* … */);
        UnityEngine.Material.GetFloat(/* … */);
        UnityEngine.Material.GetFloat(/* … */);
        UnityEngine.Material.GetFloat(/* … */);
        UnityEngine.Material.GetFloat(/* … */);
        UnityEngine.Material.GetFloat(/* … */);
        UnityEngine.Material.GetFloat(/* … */);
        UnityEngine.Material.GetFloat(/* … */);
        UnityEngine.Material.GetFloat(/* … */);
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public float get_DistortionFPS()
    {
        return Result();
    }

    public float get_DistortionIntensity()
    {
        return Result();
    }

    public float get_DistortionIntensityX()
    {
        return Result();
    }

    public float get_DistortionIntensityY()
    {
        return Result();
    }

    public float get_DistortionOffsetX()
    {
        return Result();
    }

    public float get_DistortionOffsetY()
    {
        return Result();
    }

    public float get_DistortionScrollSpeed()
    {
        return Result();
    }

    public float get_DistortionScrollX()
    {
        return Result();
    }

    public float get_DistortionScrollY()
    {
        return Result();
    }

    public Texture get_DistortionTex()
    {
        return Result();
    }

    public float get_DistortionTexTilingX()
    {
        return Result();
    }

    public float get_DistortionTexTilingY()
    {
        return Result();
    }

    public void set_DistortionFPS(float value)
    {
        return;
    }

    public void set_DistortionIntensity(float value)
    {
        return;
    }

    public void set_DistortionIntensityX(float value)
    {
        return;
    }

    public void set_DistortionIntensityY(float value)
    {
        return;
    }

    public void set_DistortionOffsetX(float value)
    {
        return;
    }

    public void set_DistortionOffsetY(float value)
    {
        return;
    }

    public void set_DistortionScrollSpeed(float value)
    {
        return;
    }

    public void set_DistortionScrollX(float value)
    {
        return;
    }

    public void set_DistortionScrollY(float value)
    {
        return;
    }

    public void set_DistortionTex(Texture value)
    {
        TailCall(Unresolved);
    }

    public void set_DistortionTexTilingX(float value)
    {
        return;
    }

    public void set_DistortionTexTilingY(float value)
    {
        return;
    }

}
