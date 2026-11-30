// Sekai.Core.SekaiFlareLight
namespace Sekai.Core;

class SekaiFlareLight
{
    public SekaiFlareLight()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;

    B3:
        _ = UnityEngine.Transform.position;
        return;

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

    public void Reset()
    {
        return;
    }

    public Color get_Color()
    {
        return Result();
    }

    public float get_Intensity()
    {
        return Result();
    }

    public float get_Size()
    {
        return Result();
    }

    public void set_Color(Color value)
    {
        return;
    }

    public void set_Intensity(float value)
    {
        return;
    }

    public void set_Size(float value)
    {
        return;
    }

}
