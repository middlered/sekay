// Sekai.Core.Rendering.RenderGlobalSettings
namespace Sekai.Core.Rendering;

class RenderGlobalSettings
{
    public RenderGlobalSettings()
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

    private void OnDrawGizmos()
    {
        _ = UnityEngine.Gizmos.color;
        UnityEngine.Gizmos.set_color(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Gizmos.DrawCube(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        UnityEngine.Gizmos.DrawRay(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.up;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.right;
        UnityEngine.Gizmos.DrawRay(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.up;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.right;
        UnityEngine.Gizmos.DrawRay(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.up;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.right;
        UnityEngine.Gizmos.DrawRay(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.up;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.right;
        UnityEngine.Gizmos.DrawRay(/* … */);
        TailCall(UnityEngine.Gizmos.set_color);

    B19:
        UnresolvedCall();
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
        if (w8 == 0) goto B19;

    B18:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B27;

    B25:
        if (x20 != 0) goto B28;
        goto B34;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B27:
        UnresolvedCall();
        if (x20 == 0) goto B34;

    B28:
        // cmp w11, w10
        if (ArmCondition.LO) goto B34;
        // cmp x9, x8
        if (ArmCondition.NE) goto B34;
        if ((w8 & (1UL << 0)) != 0) goto B34;
        if (x21 == 0) goto B17;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if (x8 == 0) goto B17;

    B34:
        return;

    B17:
        UnresolvedCall();
    }

    public float get_CharacterContrast()
    {
        return Result();
    }

    public float get_CharacterHue()
    {
        return Result();
    }

    public float get_CharacterSaturation()
    {
        return Result();
    }

    public float get_CharacterValue()
    {
        return Result();
    }

    public Vector3 get_DirectionalLightVector()
    {
        return Result();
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

    public float get_GlobalIntensity()
    {
        return Result();
    }

    public float get_GlobalScreenFade()
    {
        return Result();
    }

    public Color get_GlobalScreenFadeColor()
    {
        return Result();
    }

    public Color get_HeightFogColor()
    {
        return Result();
    }

    public float get_HeightFogFar()
    {
        return Result();
    }

    public float get_HeightFogNear()
    {
        return Result();
    }

    public float get_StageContrast()
    {
        return Result();
    }

    public float get_StageHue()
    {
        return Result();
    }

    public float get_StageSaturation()
    {
        return Result();
    }

    public float get_StageValue()
    {
        return Result();
    }

    public bool get_UseCharacterHsvc()
    {
        return Result();
    }

    public bool get_UseStageHsvc()
    {
        return Result();
    }

    public void set_CharacterContrast(float value)
    {
        return;
    }

    public void set_CharacterHue(float value)
    {
        return;
    }

    public void set_CharacterSaturation(float value)
    {
        return;
    }

    public void set_CharacterValue(float value)
    {
        return;
    }

    public void set_DirectionalLightVector(Vector3 value)
    {
        return;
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

    public void set_GlobalIntensity(float value)
    {
        return;
    }

    public void set_GlobalScreenFade(float value)
    {
        return;
    }

    public void set_GlobalScreenFadeColor(Color value)
    {
        return;
    }

    public void set_HeightFogColor(Color value)
    {
        return;
    }

    public void set_HeightFogFar(float value)
    {
        return;
    }

    public void set_HeightFogNear(float value)
    {
        return;
    }

    public void set_StageContrast(float value)
    {
        return;
    }

    public void set_StageHue(float value)
    {
        return;
    }

    public void set_StageSaturation(float value)
    {
        return;
    }

    public void set_StageValue(float value)
    {
        return;
    }

    public void set_UseCharacterHsvc(bool value)
    {
        return;
    }

    public void set_UseStageHsvc(bool value)
    {
        return;
    }

}
