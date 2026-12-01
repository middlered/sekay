// Sekai.Mysekai.FieldCameraEffectController
namespace Sekai.Mysekai;

class FieldCameraEffectController
{
    public FieldCameraEffectController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        return;
    }

    public void ChangeSiteEnvironmentEffect(GameObject prefab)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B5:
        return;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        Mysekai.SiteEnvironmentUtility.StopEffect(/* … */);
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B10:
        Mysekai.SiteEnvironmentUtility.EmitEffect(/* … */);
        TailCall(Unresolved);
    }

    public SiteEnvironmentEffector GetSiteEnvironmentEffect()
    {
        return Result();
    }

    public void SetConcentrationLineActive(bool isActive)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public void SetMysekaiParticleActive(bool isActive)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.ParticleSystem.Play);

    B5:
        UnresolvedCall();
    }

    public void Setup(Transform cameraRoot)
    {
        TailCall(Unresolved);
    }

}
