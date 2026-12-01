// Sekai.Core.Rendering.RenderStageAmbientLight
namespace Sekai.Core.Rendering;

class RenderStageAmbientLight
{
    public RenderStageAmbientLight()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Awake()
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
        if (w8 == 0) goto B17;

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x8 != 0) goto B10;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x8 == 0) goto B5;

    B10:
        // cmp w12, w11
        if (ArmCondition.LO) goto B5;
        // cmp x10, x9
        if (ArmCondition.NE) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B15;
        return;

    B15:
        UnresolvedCall();
    }

    public Color get_AmbientColor()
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

    public void set_Intensity(float value)
    {
        return;
    }

}
