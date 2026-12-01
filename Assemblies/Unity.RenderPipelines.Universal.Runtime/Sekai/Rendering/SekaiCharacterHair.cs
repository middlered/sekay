// Sekai.Rendering.SekaiCharacterHair
namespace Sekai.Rendering;

class SekaiCharacterHair
{
    static SekaiCharacterHair()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

    public SekaiCharacterHair()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnDrawGizmos()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        UnityEngine.Transform.TransformPoint(/* … */);
        TailCall(UnityEngine.Gizmos.DrawWireSphere);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Renderer.sharedMaterials;
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B14;

    B6:
        if (x0 == 0) goto B15;
        UnityEngine.Transform.TransformPoint(/* … */);
        if (x20 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x19 == 0) goto B15;
        UnityEngine.Material.SetVector(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B10;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void PopulateMaterials()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B4;
        _ = UnityEngine.Renderer.sharedMaterials;
        UnresolvedCall();
        return;

    B4:
        UnresolvedCall();
    }

    public void Setup(Transform headTrans, bool useHairShadow)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Renderer.sharedMaterials;
        UnresolvedCall();
        if (x20 == 0) goto B17;
        // cmp w8, #1
        if (w19 == 0) goto B12;
        if (ArmCondition.LT) goto B16;

    B9:
        if (x19 == 0) goto B17;
        UnityEngine.Material.EnableKeyword(/* … */);
        UnityEngine.Material.EnableKeyword(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B9;
        goto B16;

    B12:
        if (ArmCondition.LT) goto B16;

    B14:
        if (x19 == 0) goto B17;
        UnityEngine.Material.DisableKeyword(/* … */);
        UnityEngine.Material.DisableKeyword(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B14;

    B16:
        return;

    B17:
        UnresolvedCall();
    }

}
