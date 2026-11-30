// Sekai.SekaiAmbientLight
namespace Sekai;

class SekaiAmbientLight
{
    public SekaiAmbientLight()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Reset()
    {
        return;
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Shader.SetGlobalColor(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        TailCall(UnityEngine.Shader.SetGlobalFloat);
    }

    public Color get_AmbientColor()
    {
        return Result();
    }

    public float get_GlowIntensity()
    {
        return Result();
    }

    public float get_Intensity()
    {
        return Result();
    }

    public void set_AmbientColor(Color value)
    {
        return;
    }

    public void set_GlowIntensity(float value)
    {
        return;
    }

    public void set_Intensity(float value)
    {
        return;
    }

}
