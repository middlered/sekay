// Sekai.Mysekai.MysekaiAreaStoneView
namespace Sekai.Mysekai;

class MysekaiAreaStoneView
{
    public MysekaiAreaStoneView()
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

    public void BoostOrEnhanceStaminaDamageEffect(int effectId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.HarvestUtility.IsSustainableToolLevel(/* … */);
        // cmp w0, #0
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B28;
        Mysekai.EffectManager.Emit(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B6:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Transform.position;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (x0 == 0) goto B28;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B31;
        goto B21;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B17:
        return;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:

    B21:
        if (x19 == 0) goto B28;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B28;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        UnityEngine.Quaternion.LookRotation(/* … */);
        if (x19 == 0) goto B28;
        TailCall(UnityEngine.Transform.set_rotation);

    B28:
        UnresolvedCall();
    }

    public override UniTask ChangeAfterObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B18;
        Mysekai.EffectManager.Emit(/* … */);
        if (w9 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B21:
        if (w9 == 0) goto B25;

    B22:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;

    B9:
        if (w8 == 0) goto B17;

    B10:
        return Result();

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B12:
        if (x0 == 0) goto B18;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (w9 != 0) goto B22;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B15:
        if (x0 == 0) goto B18;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (w8 != 0) goto B10;

    B17:
        UnresolvedCall();
        return Result();

    B18:
        UnresolvedCall();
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

    public void OnHarvestAreaEnter()
    {
        return;
    }

    public void OnHarvestAreaExit()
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

    public void PlayDamageLastAttackEffect()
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

    public void PlayDamageNormalEffect(int effectID)
    {
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B43:
        // cmp w21, #2
        if (ArmCondition.LE) goto B47;
        // cmp w21, #3
        if (ArmCondition.EQ) goto B12;
        // cmp w21, #4
        if (ArmCondition.EQ) goto B12;
        // cmp w21, #5
        if (ArmCondition.NE) goto B50;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B42;
        goto B49;

    B47:
        // cmp w21, #1
        if (ArmCondition.EQ) goto B15;
        // cmp w21, #2
        if (ArmCondition.NE) goto B50;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B42;
        goto B49;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B42;
        goto B49;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B42;

    B49:
        Mysekai.EffectManager.Emit(/* … */);

    B50:
        if (w8 == 0) goto B30;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B20:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.position;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        if (x0 == 0) goto B42;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B52;
        goto B35;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B31:
        return;

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:

    B35:
        if (x20 == 0) goto B42;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.position;
        if (x19 == 0) goto B42;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        UnityEngine.Quaternion.LookRotation(/* … */);
        if (x19 == 0) goto B42;
        TailCall(UnityEngine.Transform.set_rotation);

    B42:
        UnresolvedCall();
    }

    public void PlayHitSE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

    public void PlayLastAttackSE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

    public void PlayRareObjectBreakSE()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B4:
        UnresolvedCall();
    }

    public void PostStartAction()
    {
        return;
    }

    private void RefreshParticle(MysekaiAreaStoneView.StoneViewType type)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B11;

    B3:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B12;
        if (w20 != 0) goto B17;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.ParticleSystem.Stop);

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B3;

    B11:
        return;

    B12:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.ParticleSystem.Play);

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RefreshStoneMaterial(MysekaiAreaStoneView.StoneViewType type)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B12;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B24;
        if (w8 == 0) goto B31;

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 != 0) goto B4;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B13:
        // cmp w21, #1
        if (ArmCondition.EQ) goto B19;
        if (w21 != 0) goto B33;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        goto B35;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B34;

    B22:
        if (x0 == 0) goto B32;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        return;

    B24:
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B28;
        goto B30;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B28:
        if (x0 == 0) goto B32;
        _ = UnityEngine.Renderer.sharedMaterial;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B31:
        UnresolvedCall();
        goto B11;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Setup(MysekaiUniqueID uid, bool isRareFixture, Action<ICollisionObject> onPlayerCollisionEnterFunction, Action<ICollisionObject> onPlayerCollisionExitFunction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        Mysekai.HarvestBaseView.Setup(/* … */);
        Mysekai.HarvestBaseView.SetupScaleRandom(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B14;
        UnityEngine.ParticleSystem.Play(/* … */);

    B7:
        Mysekai.MysekaiAreaStoneView.RefreshStoneMaterial(/* … */);
        Mysekai.MysekaiAreaStoneView.RefreshParticle(/* … */);
        return;
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B15;
        UnresolvedCall();
        if (x19 == 0) goto B14;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogError);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void TrySetView(MysekaiAreaStoneView.StoneViewType type)
    {
        Mysekai.MysekaiAreaStoneView.RefreshStoneMaterial(/* … */);
        TailCall(Sekai.Mysekai.MysekaiAreaStoneView.RefreshParticle);
    }

    public Material get_DefaultStoneMaterial()
    {
        return Result();
    }

    public ParticleSystem get_ObjectParticle()
    {
        return Result();
    }

    public Material get_RareMaterial()
    {
        return Result();
    }

    public ParticleSystem get_RareParticleSystem()
    {
        return Result();
    }

    public GameObject get_StoneObject()
    {
        return Result();
    }

    public void set_DefaultStoneMaterial(Material value)
    {
        TailCall(Unresolved);
    }

    public void set_ObjectParticle(ParticleSystem value)
    {
        TailCall(Unresolved);
    }

    public void set_RareMaterial(Material value)
    {
        TailCall(Unresolved);
    }

    public void set_RareParticleSystem(ParticleSystem value)
    {
        TailCall(Unresolved);
    }

    public void set_StoneObject(GameObject value)
    {
        TailCall(Unresolved);
    }

}
