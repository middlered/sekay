// Sekai.Core.SekaiCharacterRimLight
namespace Sekai.Core;

class SekaiCharacterRimLight
{
    static SekaiCharacterRimLight()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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
        if (w8 == 0) goto B6;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B7;

    B2:
        if (w20 != 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Transform.forward;
        if (w8 != 0) goto B18;
        goto B17;

    B6:
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.NE) goto B2;

    B7:
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Transform.localToWorldMatrix;
        UnityEngine.Matrix4x4.op_Multiply(/* … */);
        if (w8 == 0) goto B26;
        if (w8 == 0) goto B27;

    B11:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B14;
        if (w8 != 0) goto B18;
        goto B17;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        // fcmp s2, s0
        if (ArmCondition.LE) goto B22;
        goto B25;

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:

    B25:
        return Result();

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B27:
        UnresolvedCall();
        goto B11;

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
        if (w8 != 0) goto B3;
        UnresolvedCall();

    B3:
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
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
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
        if (w12 == 0) goto B11;
        if (x11 != 0) goto B12;
        goto B20;

    B11:
        if (x11 == 0) goto B20;

    B12:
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
