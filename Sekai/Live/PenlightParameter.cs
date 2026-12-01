// Sekai.Live.PenlightParameter
namespace Sekai.Live;

class PenlightParameter
{
    static PenlightParameter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public PenlightParameter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void AnimKeyToMatrix(PenlightAnimationKey key, ref Matrix4x4 matrix)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private float GetWeightSum(PenlightKey[] penlightKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B6;

    B5:
        // cmp x21, w8, sxtw
        if (ArmCondition.GE) goto B14;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B10:
        // cmp x21, x8
        if (ArmCondition.HS) goto B16;
        if (x9 == 0) goto B15;
        goto B5;

    B13:

    B14:
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        Live.PenlightParameter.InitializeParameters(/* … */);
        TailCall(Sekai.Live.PenlightParameter.InitializeChildObjects);
    }

    private void InitializeChildObjects()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        goto B7;

    B44:
        UnityEngine.Object.DestroyImmediate(/* … */);

    B6:
        // cmp x23, x8
        if (ArmCondition.GE) goto B14;

    B7:
        _ = UnityEngine.Component.transform;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B11:
        if (x21 == 0) goto B41;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B44;
        UnresolvedCall();
        goto B44;

    B14:
        if (w8 != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        // cmp w20, w8
        if (ArmCondition.GE) goto B27;
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x20 == 0) goto B41;
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B41;
        UnityEngine.Transform.set_parent(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x28 == 0) goto B41;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B43;

    B24:
        // cmp w26, w8
        if (ArmCondition.HS) goto B42;
        UnresolvedCall();
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (w8 != 0) goto B16;
        goto B15;

    B27:
        if (w8 != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        // cmp w20, w8
        if (ArmCondition.GE) goto B40;
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x20 == 0) goto B41;
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B41;
        UnityEngine.Transform.set_parent(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x27 == 0) goto B41;
        if (x0 == 0) goto B37;
        UnresolvedCall();
        if (x0 == 0) goto B43;

    B37:
        // cmp w28, w8
        if (ArmCondition.HS) goto B42;
        UnresolvedCall();
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (w8 != 0) goto B29;
        goto B28;

    B40:
        return;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InitializeParameters()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        return;
    }

    private float NormalizeWeight(float weight, float sum)
    {
        // fcmp s1, #0.0
        return Result();
    }

    private void Reset()
    {
        Live.PenlightParameter.Initialize(/* … */);
        TailCall(Sekai.Live.PenlightParameter.Start);
    }

    private void SetPenlightPatternParameters()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w9, w8
        if (ArmCondition.EQ) goto B13;
        if (w8 == 0) goto B8;
        if (w9 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B30;
        UnityEngine.Material.EnableKeyword(/* … */);
        goto B12;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x20 == 0) goto B30;
        UnityEngine.Material.DisableKeyword(/* … */);

    B12:

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x20 == 0) goto B30;
        UnityEngine.Material.SetInt(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Material.SetVector(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Material.SetVector(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Material.SetFloat(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        System.Convert.ToInt32(/* … */);
        if (x20 == 0) goto B30;
        UnityEngine.Material.SetInt(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Material.SetFloat(/* … */);
        System.Convert.ToInt32(/* … */);
        if (x20 == 0) goto B30;
        UnityEngine.Material.SetInt(/* … */);
        System.Convert.ToInt32(/* … */);
        if (x20 == 0) goto B30;
        TailCall(UnityEngine.Material.SetInt);

    B30:
        UnresolvedCall();
    }

    private void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B9;
        _ = UnityEngine.Renderer.sharedMaterial;
        UnresolvedCall();
        _ = UnityEngine.Renderer.bounds;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B9;
        UnityEngine.Material.SetVector(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B70:
        goto B5;

    B3:

    B4:

    B5:
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        // cmp x26, x8
        if (ArmCondition.GE) goto B19;
        if (x8 == 0) goto B67;
        // cmp x26, x9
        if (ArmCondition.HS) goto B75;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;
        goto B14;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B14:
        if (x8 == 0) goto B67;
        // cmp x26, x9
        if (ArmCondition.HS) goto B75;
        Live.PenlightParameter.AnimKeyToMatrix(/* … */);
        if (x8 == 0) goto B67;
        // cmp x26, x9
        if (ArmCondition.LO) goto B3;

    B75:
        UnresolvedCall();

    B19:
        Live.PenlightParameter.GetWeightSum(/* … */);
        if (x8 == 0) goto B67;
        if (w9 == 0) goto B75;
        if (x8 == 0) goto B67;
        // fcmp s0, #0.0
        Live.PenlightParameter.GetWeightSum(/* … */);
        if (x8 == 0) goto B67;
        if (w9 == 0) goto B75;
        if (x8 == 0) goto B67;
        // fcmp s0, #0.0
        if (w8 != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        // cmp x20, x8
        if (ArmCondition.GE) goto B58;
        if (w8 != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        // fcmp s0, s9
        if (ArmCondition.LE) goto B39;
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        // cmp w9, w10
        if (ArmCondition.GE) goto B40;
        if (x8 == 0) goto B67;
        // cmp w9, w10
        if (ArmCondition.HS) goto B75;
        if (x8 == 0) goto B67;
        if (w8 != 0) goto B30;
        goto B29;

    B39:

    B40:
        if (x8 == 0) goto B67;
        // cmp w24, w9
        if (ArmCondition.HS) goto B75;
        if (x8 == 0) goto B67;
        if (w8 != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        // fcmp s0, s11
        if (ArmCondition.LE) goto B54;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        // cmp w8, w9
        if (ArmCondition.GE) goto B54;
        if (x9 == 0) goto B67;
        // cmp w8, w10
        if (ArmCondition.HS) goto B75;
        if (x9 == 0) goto B67;
        if (w8 != 0) goto B45;
        goto B44;

    B54:
        if (x8 == 0) goto B67;
        // cmp x20, x9
        if (ArmCondition.HS) goto B75;
        if (w8 != 0) goto B27;
        goto B26;

    B58:
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        if (x20 == 0) goto B67;
        UnityEngine.Material.SetVectorArray(/* … */);
        if (x0 == 0) goto B67;
        UnityEngine.Material.SetMatrixArray(/* … */);
        if (x0 == 0) goto B67;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B67;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B67;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B67;
        UnityEngine.Material.SetFloat(/* … */);
        TailCall(Sekai.Live.PenlightParameter.SetPenlightPatternParameters);

    B67:
        UnresolvedCall();
    }

}
