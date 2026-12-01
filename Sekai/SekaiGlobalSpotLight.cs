// Sekai.SekaiGlobalSpotLight
namespace Sekai;

class SekaiGlobalSpotLight
{
    public SekaiGlobalSpotLight()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public bool CheckInsideOnHorizontal(Vector3 pos)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        _ = UnityEngine.GameObject.activeInHierarchy;
        if (w0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.position;
        // fcmp s0, s1
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public void Reset()
    {
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Transform.set_position);

    B4:
        UnresolvedCall();
    }

    public void SetEnabled(bool isEnable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B5;
        TailCall(Sekai.Core.Rendering.RenderUtility.SetGlobalSpotLightEnabled);

    B5:
        UnresolvedCall();
        TailCall(Sekai.Core.Rendering.RenderUtility.SetGlobalSpotLightEnabled);

    B6:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;

    B3:
        _ = UnityEngine.Transform.position;
        UnityEngine.Shader.SetGlobalVector(/* … */);
        UnityEngine.Shader.SetGlobalColor(/* … */);
        UnityEngine.Shader.SetGlobalFloat(/* … */);
        TailCall(UnityEngine.Shader.SetGlobalFloat);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public Color get_OuterColor()
    {
        return Result();
    }

    public float get_RadiusFar()
    {
        return Result();
    }

    public float get_RadiusNear()
    {
        return Result();
    }

    public void set_OuterColor(Color value)
    {
        return;
    }

    public void set_RadiusFar(float value)
    {
        return;
    }

    public void set_RadiusNear(float value)
    {
        return;
    }

}
