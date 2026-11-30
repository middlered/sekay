// Sekai.Core.Streaming.FormationIdSetter
namespace Sekai.Core.Streaming;

class FormationIdSetter
{
    public FormationIdSetter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Start()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Core.Streaming.FormationIdSetter.UpdateFormationId);
    }

    public void UpdateFormationId()
    {
        if (x8 == 0) goto B11;
        goto B3;

    B2:
        if (x8 == 0) goto B12;

    B3:
        // cmp w21, w9
        if (ArmCondition.GE) goto B11;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B2;

    B8:
        if (x0 == 0) goto B12;
        UnityEngine.Material.SetInt(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B8;
        goto B2;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

}
