// Sekai.Core.Rendering.RenderStagePointLight
namespace Sekai.Core.Rendering;

class RenderStagePointLight
{
    public RenderStagePointLight()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Awake()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        _ = UnityEngine.Transform.position;
        return;

    B2:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B4;
        // fcmp s0, s1
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        // fcmp s13, s1
        // fcmp s13, #0.0
        TailCall(UnityEngine.Transform.set_position);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void Reset()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        UnityEngine.Transform.set_position(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public void ResetRate(float rate)
    {
        // fcmp s0, s1
        // fcmp s0, #0.0
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        UnityEngine.Transform.set_position(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    public void SetSwitchPreParameter()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        _ = UnityEngine.Transform.position;
        return;

    B2:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B26;

    B25:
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
        if (w8 != 0) goto B25;

    B26:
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
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        // cmp w21, w10
        if (ArmCondition.HS) goto B24;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Transform.position;
        if (x22 == 0) goto B23;
        // cmp w21, w8
        if (ArmCondition.HS) goto B24;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        // cmp w9, w10
        if (ArmCondition.HS) goto B24;
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    public float get_Far()
    {
        return Result();
    }

    public float get_Intensity()
    {
        return Result();
    }

    public Color get_LightColor()
    {
        return Result();
    }

    public int get_LightId()
    {
        return Result();
    }

    public float get_Near()
    {
        return Result();
    }

    public Vector3 get_Position()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.get_position);

    B2:
        UnresolvedCall();
    }

    public void set_Far(float value)
    {
        return;
    }

    public void set_Intensity(float value)
    {
        return;
    }

    public void set_LightColor(Color value)
    {
        return;
    }

    public void set_LightId(int value)
    {
        return;
    }

    public void set_Near(float value)
    {
        return;
    }

    public void set_Position(Vector3 value)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_position);

    B2:
        UnresolvedCall();
    }

}
