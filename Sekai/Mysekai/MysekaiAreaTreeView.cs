// Sekai.Mysekai.MysekaiAreaTreeView
namespace Sekai.Mysekai;

class MysekaiAreaTreeView
{
    public MysekaiAreaTreeView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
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

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B6:
        if (w8 == 0) goto B12;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B15;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B10:
        if (x0 == 0) goto B19;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (w8 != 0) goto B7;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B13:
        if (x0 == 0) goto B19;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        Mysekai.Site.SiteObjectManager.Unregister(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        return Result();

    B19:
        UnresolvedCall();
    }

    public override void Dispose()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B3;
        TailCall(System.Threading.CancellationTokenSource.Dispose);

    B3:
        return;
    }

    private UniTask FallDownAnimation()
    {
        // Async MoveNext: 1036 bytes, 71 blocks, 22 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: DG.Tweening.ShortcutExtensions.DOLocalRotate x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.Mysekai.MysekaiAreaTreeView.PlayFadeAsync x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.GameObject.SetActive x3
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Renderer.get_material x1
        // Generated implementations: 2, 1048 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private Transform FindUnderTree()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B5:
        if (x20 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B12;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B10:

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public override void ForceChangeAfterObject()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        Mysekai.MysekaiAreaTreeView.SwitchAfterFallDown(/* … */);
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B5:
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.ParticleSystem.Stop);

    B7:
        UnresolvedCall();
        Mysekai.MysekaiAreaTreeView.SwitchAfterFallDown(/* … */);
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        if (x0 == 0) goto B13;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B12:
        return;

    B13:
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
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        UnityEngine.Quaternion.LookRotation(/* … */);
        if (x20 == 0) goto B9;
        TailCall(Sekai.Mysekai.EffectManager.Emit);

    B9:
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

    private UniTask PlayFadeAnimation(Material material, float duration, CancellationToken ct)
    {
        // Async MoveNext: 1180 bytes, 73 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.Mysekai.MysekaiMaterialExtension.SetDitherAlpha x2
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 1192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayFadeAsync(Material material, float duration, CancellationToken ct)
    {
        // Async MoveNext: 1996 bytes, 125 blocks, 48 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Mysekai.EffectManager.Emit x1
        // Async call: Sekai.Mysekai.MysekaiAreaTreeView.PlayFadeAnimation x1
        // Async call: Sekai.Mysekai.MysekaiMaterialExtension.SetDitherAlpha x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.get_rotation x1
        // Generated implementations: 2, 2008 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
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

    public override void SetRendererActive(bool active)
    {
        Mysekai.HarvestBaseView.SetRendererActive(/* … */);
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Renderer.set_enabled);

    B2:
        UnresolvedCall();
    }

    public override void Setup(MysekaiUniqueID uid, bool isRareFixture, Action<ICollisionObject> onPlayerCollisionEnterFunction, Action<ICollisionObject> onPlayerCollisionExitFunction)
    {
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B40:
        Mysekai.HarvestBaseView.Setup(/* … */);
        Mysekai.HarvestBaseView.SetupScaleRandom(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Renderer.material;
        UnresolvedCall();
        if (x0 != 0) goto B6;
        goto B33;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B33;

    B6:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Renderer.material;
        UnresolvedCall();
        if (x0 != 0) goto B10;
        goto B12;

    B9:
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B10:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);

    B12:
        Mysekai.MysekaiAreaTreeView.FindUnderTree(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B14:
        if (w20 != 0) goto B20;
        goto B37;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B17:
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B33;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B37;

    B20:
        if (x0 == 0) goto B33;
        UnityEngine.ParticleSystem.Play(/* … */);
        if (x0 == 0) goto B23;
        Mysekai.MysekaiMaterialExtension.SetRareType(/* … */);

    B23:
        if (x0 == 0) goto B37;
        Mysekai.MysekaiMaterialExtension.SetRareType(/* … */);

    B37:
        if (w9 == 0) goto B39;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;
        goto B31;

    B39:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B29:
        if (x0 == 0) goto B33;
        UnityEngine.ParticleSystem.Play(/* … */);

    B31:
        if (x0 == 0) goto B33;
        _ = UnityEngine.GameObject.gameObject;
        Extensions.GameObjectExtensions.GetComponentOrAdd<object>(/* … */);
        UnresolvedCall();
        return;

    B33:
        UnresolvedCall();
    }

    private void SwitchAfterFallDown()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w9 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B7:
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B18:
        return;

    B12:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B30;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B6:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B30:
        if (w9 == 0) goto B33;

    B31:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B34;
        goto B28;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x8 == 0) goto B29;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B29;
        UnityEngine.Material.SetVector(/* … */);
        if (w9 != 0) goto B31;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B34:
        if (w9 == 0) goto B36;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x8 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B29;
        TailCall(UnityEngine.Material.SetVector);

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public ParticleSystem get_ObjectParticle()
    {
        return Result();
    }

    public ParticleSystem get_RareParticleSystem()
    {
        return Result();
    }

    public MeshRenderer get_WoodAfterMeshRenderer()
    {
        return Result();
    }

    public GameObject get_WoodBeforeObject()
    {
        return Result();
    }

    public Transform get_WoodDeleteEffectPosition()
    {
        return Result();
    }

    public void set_ObjectParticle(ParticleSystem value)
    {
        TailCall(Unresolved);
    }

    public void set_RareParticleSystem(ParticleSystem value)
    {
        TailCall(Unresolved);
    }

    public void set_WoodAfterMeshRenderer(MeshRenderer value)
    {
        TailCall(Unresolved);
    }

    public void set_WoodBeforeObject(GameObject value)
    {
        TailCall(Unresolved);
    }

    public void set_WoodDeleteEffectPosition(Transform value)
    {
        TailCall(Unresolved);
    }

}
