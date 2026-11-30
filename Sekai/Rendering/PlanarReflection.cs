// Sekai.Rendering.PlanarReflection
namespace Sekai.Rendering;

class PlanarReflection
{
    public PlanarReflection()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void SetupMaterial(Renderer renderer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (x0 == 0) goto B5;
        UnityEngine.Material.SetOverrideTag(/* … */);
        TailCall(UnityEngine.Material.set_renderQueue);

    B5:
        UnresolvedCall();
    }

    private void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B8;

    B6:
        UnresolvedCall();
        Rendering.PlanarReflection.SetupMaterial(/* … */);

    B7:
        // cmp x23, x8
        if (ArmCondition.GE) goto B19;

    B8:
        if (x21 == 0) goto B7;
        // cmp w9, w11
        if (ArmCondition.LO) goto B11;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B15;

    B11:
        // cmp w9, w11
        if (ArmCondition.LO) goto B7;

    B12:
        // cmp x8, x10
        if (ArmCondition.NE) goto B7;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x22 != 0) goto B6;
        goto B20;

    B15:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.MeshFilter.sharedMesh;
        if (x22 == 0) goto B20;
        UnresolvedCall();
        Rendering.PlanarReflection.SetupMaterial(/* … */);
        // cmp w9, w11
        if (ArmCondition.LO) goto B7;
        goto B12;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void Update()
    {
        _ = Rendering.PlanarReflectionPass.Instance;
        if (x0 == 0) goto B4;
        _ = Rendering.PlanarReflectionPass.Instance;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B5;
        UnresolvedCall();
        _ = Rendering.PlanarReflectionPass.Instance;
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

}
