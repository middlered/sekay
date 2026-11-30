// Sekai.Core.Live.StageSpecularActiveMixerBehaviour
namespace Sekai.Core.Live;

class StageSpecularActiveMixerBehaviour
{
    public StageSpecularActiveMixerBehaviour()
    {
        TailCall(UnityEngine.Playables.PlayableBehaviour..ctor);
    }

    public void Initialize(GameObject targetObject)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x20 == 0) goto B36;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B36;
        // cmp w8, #1
        if (ArmCondition.LT) goto B34;
        goto B12;

    B10:
        UnresolvedCall();

    B11:
        // cmp w25, w8
        if (ArmCondition.GE) goto B34;

    B12:
        if (x22 == 0) goto B36;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;
        goto B17;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B17:
        _ = UnityEngine.Renderer.sharedMaterial;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Material.shader;
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;
        goto B22;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B22:
        _ = UnityEngine.Renderer.sharedMaterial;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B36;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B11;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x22 == 0) goto B36;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Material.GetInt(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B11;
        if (x20 != 0) goto B10;
        goto B36;

    B34:
        if (x20 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        TailCall(Unresolved);

    B36:
        UnresolvedCall();
    }

    public override void ProcessFrame(Playable playable, FrameData info, object playerData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        UnityEngine.Playables.PlayableExtensions.GetInputCount<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B17;
        UnityEngine.Playables.PlayableExtensions.GetInputWeight<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x8 == 0) goto B29;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B19;
        // cmp w9, #1
        if (ArmCondition.LT) goto B28;
        goto B11;

    B9:
        UnityEngine.Material.EnableKeyword(/* … */);

    B10:
        // cmp x21, x8
        if (ArmCondition.GE) goto B28;

    B11:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;
        goto B15;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B15:
        if (x19 != 0) goto B9;
        goto B29;

    B17:
        if (x8 == 0) goto B29;

    B19:
        // cmp w9, #1
        if (ArmCondition.LT) goto B28;
        goto B22;

    B21:
        // cmp x21, x8
        if (ArmCondition.GE) goto B28;

    B22:
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;
        goto B26;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B26:
        if (x19 == 0) goto B29;
        UnityEngine.Material.DisableKeyword(/* … */);
        goto B21;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

}
