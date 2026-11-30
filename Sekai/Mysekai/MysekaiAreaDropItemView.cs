// Sekai.Mysekai.MysekaiAreaDropItemView
namespace Sekai.Mysekai;

class MysekaiAreaDropItemView
{
    public MysekaiAreaDropItemView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void Init(MysekaiUniqueID uid)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.ObjectCollisionManager.RegisterTarget);

    B4:
        UnresolvedCall();
    }

    public void MoveItemTowardsPlayer(Action<MysekaiAreaDropItemView> itemsToCollect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        _ = ClientConfig.Mysekai.DropItemApproachDistance;
        _ = ClientConfig.Mysekai.DropItemApproachDistance;
        // fcmp s9, s0
        if (ArmCondition.PL) goto B10;
        if (x20 == 0) goto B10;
        CallIndirect(x8);

    B10:
        if (w8 == 0) goto B26;
        _ = UnityEngine.Time.deltaTime;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        _ = ClientConfig.Mysekai.DropItemApproachSpeed;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        // fcmp s10, #0.0
        if (ArmCondition.EQ) goto B24;
        // fcmp s14, #0.0
        if (ArmCondition.LT) goto B21;
        // fcmp s10, s0
        if (ArmCondition.LS) goto B24;

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:

    B24:
        if (x20 == 0) goto B27;
        TailCall(UnityEngine.Transform.set_position);

    B26:
        return;

    B27:
        UnresolvedCall();
    }

    public UniTask MoveItemTowardsPlayerAsync(Action itemsToCollect, CancellationToken ct)
    {
        // Async MoveNext: 1428 bytes, 93 blocks, 32 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.ClientConfig.Mysekai.get_DropItemApproachDistance x2
        // Async call: Sekai.ClientConfig.Mysekai.get_DropItemApproachSpeed x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_Position x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Component.get_transform x3
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Async call: UnityEngine.Transform.get_position x3
        // Async call: UnityEngine.Transform.set_position x1
        // Generated implementations: 2, 1440 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void OnPlayerCollisionEnter()
    {
        return;
    }

    public void OnPlayerCollisionExit()
    {
        return;
    }

    private UniTask PlayDeliveryDropAnimationAsync(Vector3 createPosition)
    {
        // Async MoveNext: 2360 bytes, 111 blocks, 25 conditional branches.
        // Async call: DG.Tweening.DOTween.Sequence x3
        // Async call: DG.Tweening.ShortcutExtensions.DOMove x1
        // Async call: DG.Tweening.ShortcutExtensions.DOMoveY x4
        // Async call: DG.Tweening.ShortcutExtensions.DOScale x1
        // Async call: DG.Tweening.TweenCallback..ctor x2
        // Async call: DG.Tweening.TweenSettingsExtensions.Append x1
        // Async call: DG.Tweening.TweenSettingsExtensions.AppendCallback x2
        // Async call: DG.Tweening.TweenSettingsExtensions.Insert x3
        // Async call: DG.Tweening.TweenSettingsExtensions.Join x4
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x6
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Component.get_transform x9
        // Async call: UnityEngine.Physics.Raycast x1
        // Async call: UnityEngine.Quaternion.Internal_FromEulerRad x1
        // Async call: UnityEngine.Random.Range x2
        // Async call: UnityEngine.RaycastHit.get_point x1
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.set_localScale x1
        // Async call: UnityEngine.Transform.set_rotation x1
        // Generated implementations: 2, 2372 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayDropAnimationAsync(Vector3 createPosition, int siteId)
    {
        // Async MoveNext: 2408 bytes, 143 blocks, 60 conditional branches.
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x2
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.String.Format x2
        // Generated implementations: 2, 2420 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayHarvestDropAnimationAsync(Vector3 createPosition)
    {
        // Async MoveNext: 2104 bytes, 97 blocks, 22 conditional branches.
        // Async call: DG.Tweening.DOTween.Sequence x3
        // Async call: DG.Tweening.ShortcutExtensions.DOMove x1
        // Async call: DG.Tweening.ShortcutExtensions.DOMoveY x4
        // Async call: DG.Tweening.TweenCallback..ctor x2
        // Async call: DG.Tweening.TweenSettingsExtensions.Append x1
        // Async call: DG.Tweening.TweenSettingsExtensions.AppendCallback x2
        // Async call: DG.Tweening.TweenSettingsExtensions.Insert x3
        // Async call: DG.Tweening.TweenSettingsExtensions.Join x3
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x5
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Component.get_transform x7
        // Async call: UnityEngine.Physics.Raycast x1
        // Async call: UnityEngine.Quaternion.Internal_FromEulerRad x1
        // Async call: UnityEngine.Random.Range x2
        // Async call: UnityEngine.RaycastHit.get_point x1
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.set_rotation x1
        // Generated implementations: 2, 2116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ResumeCurrentDropEffect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.ParticleSystem.Play);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ShowRareDropEffect(MysekaiMaterialRarityType mysekaiMaterialRarityType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #3
        if (ArmCondition.HI) goto B25;
        TailJumpIndirect(x10);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B23;
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B23;
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;
        goto B23;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B14:
        if (x0 == 0) goto B24;
        UnityEngine.ParticleSystem.Play(/* … */);
        goto B22;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B17:
        if (x0 == 0) goto B24;
        UnityEngine.ParticleSystem.Play(/* … */);
        goto B22;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B20:
        if (x0 == 0) goto B24;
        UnityEngine.ParticleSystem.Play(/* … */);

    B22:
        TailCall(Unresolved);

    B23:
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void StopAllDropEffect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B3:
        if (w8 == 0) goto B13;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B5:
        if (w8 == 0) goto B16;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B7:
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.ParticleSystem.Stop);

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B11:
        if (x0 == 0) goto B18;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (w8 != 0) goto B4;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B14:
        if (x0 == 0) goto B18;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (w8 != 0) goto B6;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public MysekaiCollisionType get_CollisionType()
    {
        return Result();
    }

    public bool get_IsAttractToPlayer()
    {
        return Result();
    }

    public ParticleSystem get_NormalDropEffect()
    {
        return Result();
    }

    public Vector3 get_Position()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.get_position);

    B2:
        UnresolvedCall();
    }

    public float get_Radius()
    {
        return Result();
    }

    public ParticleSystem get_RareDropEffect()
    {
        return Result();
    }

    public ParticleSystem get_UltraRareDropEffect()
    {
        return Result();
    }

    public MysekaiUniqueID get_UniqueId()
    {
        return Result();
    }

    public void set_CollisionType(MysekaiCollisionType value)
    {
        return;
    }

    public void set_IsAttractToPlayer(bool value)
    {
        return;
    }

    public void set_NormalDropEffect(ParticleSystem value)
    {
        TailCall(Unresolved);
    }

    public void set_Radius(float value)
    {
        return;
    }

    public void set_RareDropEffect(ParticleSystem value)
    {
        TailCall(Unresolved);
    }

    public void set_UltraRareDropEffect(ParticleSystem value)
    {
        TailCall(Unresolved);
    }

    private void set_UniqueId(MysekaiUniqueID value)
    {
        TailCall(Unresolved);
    }

}
