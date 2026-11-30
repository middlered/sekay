// Sekai.LivePerformance.ScreenChangeEffectInstanceData
namespace Sekai.LivePerformance;

class ScreenChangeEffectInstanceData
{
    public ScreenChangeEffectInstanceData()
    {
        TailCall(System.Object..ctor);
    }

    public void DestroyInstance()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x21 == 0) goto B11;
        UnresolvedCall();
        if (w0 == 0) goto B10;
        // cmp w2, #1
        if (ArmCondition.LT) goto B11;
        System.Array.Clear(/* … */);
        goto B11;

    B10:

    B11:
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (w0 == 0) goto B18;
        // cmp w2, #1
        if (ArmCondition.LT) goto B15;
        System.Array.Clear(/* … */);

    B15:
        if (w8 != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B18:
        if (w8 != 0) goto B17;
        goto B16;
    }

    public void SetInstance(GameObject effectInstance)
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
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B6:
        if (x20 == 0) goto B13;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B4;
        if (w8 == 0) goto B4;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B4;
        if (w8 == 0) goto B4;
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        return;

    B13:
        UnresolvedCall();
    }

    public GameObject get_EffectInstance()
    {
        return Result();
    }

    public List<ParticleSystem> get_ParticleSystems()
    {
        return Result();
    }

    public List<Renderer> get_Renderers()
    {
        return Result();
    }

    public ParticleSystem get_RootParticleSystem()
    {
        return Result();
    }

}
