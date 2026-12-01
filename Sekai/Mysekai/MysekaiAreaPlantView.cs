// Sekai.Mysekai.MysekaiAreaPlantView
namespace Sekai.Mysekai;

class MysekaiAreaPlantView
{
    public MysekaiAreaPlantView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void BoostOrEnhanceStaminaDamageEffect()
    {
        return;
    }

    public override UniTask ChangeAfterObject()
    {
        // Async MoveNext: 608 bytes, 41 blocks, 16 conditional branches.
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Inequality x2
        // Async call: UnityEngine.ParticleSystem.Stop x2
        // Generated implementations: 2, 620 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void ForceChangeAfterObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B5:
        if (w8 == 0) goto B12;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B7:
        if (x0 == 0) goto B14;
        TailCall(UnityEngine.ParticleSystem.Stop);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B10:
        if (x0 == 0) goto B14;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void OnCollisionEnter()
    {
        return;
    }

    public void OnCollisionExit()
    {
        return;
    }

    public override UniTask OnPlayerActionStart(float animationSpeed)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public void PlayDamageEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.position;
        if (x19 == 0) goto B5;
        TailCall(Sekai.Mysekai.EffectManager.Emit);

    B5:
        UnresolvedCall();
    }

    public void PlaySE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        // cmp w10, #0
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

    public UniTask PostStartAction()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        return Result();
    }

    public override void Setup(MysekaiUniqueID uid, bool isRareFixture, Action<ICollisionObject> onPlayerCollisionEnterFunction, Action<ICollisionObject> onPlayerCollisionExitFunction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();

    B29:
        Mysekai.HarvestBaseView.Setup(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x21 == 0) goto B20;
        _ = UnityEngine.Renderer.material;
        UnresolvedCall();
        if (w20 == 0) goto B25;
        Mysekai.MysekaiMaterialExtension.SetRareType(/* … */);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B25:
        if (w9 == 0) goto B28;

    B26:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;
        goto B18;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B15:
        if (x0 == 0) goto B20;
        UnityEngine.ParticleSystem.Play(/* … */);
        if (w9 != 0) goto B26;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B18:
        if (x0 == 0) goto B20;
        UnityEngine.ParticleSystem.Play(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    public ParticleSystem get_ObjectParticle()
    {
        return Result();
    }

    public GameObject get_PlantBeforeObject()
    {
        return Result();
    }

    public ParticleSystem get_RareParticleSystem()
    {
        return Result();
    }

    public void set_ObjectParticle(ParticleSystem value)
    {
        TailCall(Unresolved);
    }

    public void set_PlantBeforeObject(GameObject value)
    {
        TailCall(Unresolved);
    }

    public void set_RareParticleSystem(ParticleSystem value)
    {
        TailCall(Unresolved);
    }

}
