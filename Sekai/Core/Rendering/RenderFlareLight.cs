// Sekai.Core.Rendering.RenderFlareLight
namespace Sekai.Core.Rendering;

class RenderFlareLight
{
    public RenderFlareLight()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        return;
    }

    private void LateUpdate()
    {
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B2;
        // fcmp s0, s1

    B2:
        return;
    }

    public void Reset()
    {
        return;
    }

    public void ResetRate(float rate)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        return;
    }

    public void SetSwitchPreParameter()
    {
        return;
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B22;

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x20 != 0) goto B10;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x20 == 0) goto B5;

    B10:
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B15;
        UnityEngine.AnimationCurve.Evaluate(/* … */);
        goto B16;

    B15:

    B16:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B20;
        if (x8 == 0) goto B20;
        return;

    B20:
        UnresolvedCall();
    }

    public Color get_Color()
    {
        return Result();
    }

    public float get_Intensity()
    {
        return Result();
    }

    public float get_IntensityFactorByCamera()
    {
        return Result();
    }

    public AnimationCurve get_IntensityFactorCurve()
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

    public void set_IntensityFactorByCamera(float value)
    {
        return;
    }

    public void set_IntensityFactorCurve(AnimationCurve value)
    {
        TailCall(Unresolved);
    }

    public void set_Size(float value)
    {
        return;
    }

}
