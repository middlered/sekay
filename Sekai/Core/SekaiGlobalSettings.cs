// Sekai.Core.SekaiGlobalSettings
namespace Sekai.Core;

class SekaiGlobalSettings
{
    public SekaiGlobalSettings()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ResetFog()
    {
        return;
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Shader.set_globalMaximumLOD(/* … */);
        // fcmp s1, s0
        if (ArmCondition.PL) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        goto B9;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:

    B9:
        UnityEngine.Shader.SetGlobalVector(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Shader.SetGlobalColor(/* … */);
        TailCall(UnityEngine.Shader.SetGlobalFloat);
    }

    public Color get_FogColor()
    {
        return Result();
    }

    public float get_FogEnd()
    {
        return Result();
    }

    public float get_FogStart()
    {
        return Result();
    }

    public float get_Intensity()
    {
        return Result();
    }

    public SekaiGlobalSettings.GraphicsQuality get_Quality()
    {
        return Result();
    }

    public void set_FogColor(Color value)
    {
        return;
    }

    public void set_FogEnd(float value)
    {
        return;
    }

    public void set_FogStart(float value)
    {
        return;
    }

    public void set_Intensity(float value)
    {
        return;
    }

    public void set_Quality(SekaiGlobalSettings.GraphicsQuality value)
    {
        return;
    }

}
