// Sekai.Core.SekaiCharacterRimLight
namespace Sekai.Core;

class SekaiCharacterRimLight
{
    static SekaiCharacterRimLight()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public SekaiCharacterRimLight()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private Vector3 GetRimLightDirection(SekaiCharacterRimLight.RimDirectionMode mode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        // cmp w19, #1
        if (ArmCondition.EQ) goto B36;
        if (w19 != 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Transform.forward;
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B36:
        if (x8 == 0) goto B28;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Transform.localToWorldMatrix;
        UnityEngine.Matrix4x4.op_Multiply(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B43;
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        // fcmp s2, s0
        if (ArmCondition.LE) goto B45;
        goto B46;

    B45:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:

    B46:
        return Result();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnDrawGizmos()
    {
        _ = UnityEngine.Gizmos.color;
        UnityEngine.Gizmos.set_color(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Gizmos.DrawCube(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        UnityEngine.Gizmos.DrawRay(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.up;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.right;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        UnityEngine.Gizmos.DrawRay(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.up;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.right;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        UnityEngine.Gizmos.DrawRay(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.up;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.right;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        UnityEngine.Gizmos.DrawRay(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.up;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.right;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.forward;
        UnityEngine.Gizmos.DrawRay(/* … */);
        TailCall(UnityEngine.Gizmos.set_color);

    B27:
        UnresolvedCall();
    }

    public void Reset()
    {
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Transform.set_localRotation);

    B4:
        UnresolvedCall();
    }

    public void Setup(int formationId, Camera mainCamera, float range = 9)
    {
        UnresolvedCall();
        return;
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.SekaiCharacterRimLight.GetRimLightDirection(/* … */);
        if (x21 == 0) goto B20;
        // cmp w22, w8
        if (ArmCondition.HS) goto B21;
        if (x11 == 0) goto B20;
        // cmp w21, w10
        if (ArmCondition.HS) goto B21;
        // cmp w12, #1
        if (ArmCondition.NE) goto B24;
        goto B25;

    B24:

    B25:
        if (x11 == 0) goto B20;
        // cmp w21, w15
        if (ArmCondition.HS) goto B21;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Mathf.GammaToLinearSpace(/* … */);
        if (x22 == 0) goto B20;
        // cmp w21, w8
        if (ArmCondition.HS) goto B21;
        if (x9 == 0) goto B20;
        // cmp w10, w11
        if (ArmCondition.HS) goto B21;
        UnityEngine.Shader.SetGlobalVectorArray(/* … */);
        UnityEngine.Shader.SetGlobalVectorArray(/* … */);
        UnityEngine.Shader.SetGlobalVectorArray(/* … */);
        UnityEngine.Shader.SetGlobalVectorArray(/* … */);
        TailCall(UnityEngine.Shader.SetGlobalFloatArray);

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    public Color get_Color()
    {
        return Result();
    }

    public float get_Emission()
    {
        return Result();
    }

    public Color get_ShadowRimColor()
    {
        return Result();
    }

    public void set_Color(Color value)
    {
        return;
    }

    public void set_Emission(float value)
    {
        return;
    }

    public void set_ShadowRimColor(Color value)
    {
        return;
    }

}
