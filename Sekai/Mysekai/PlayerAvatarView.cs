// Sekai.Mysekai.PlayerAvatarView
namespace Sekai.Mysekai;

class PlayerAvatarView
{
    public PlayerAvatarView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UniTask ActivateAsync(CancellationToken ct)
    {
        // Async MoveNext: 1384 bytes, 86 blocks, 33 conditional branches.
        // Async call: Sekai.Mysekai.PlayerAvatarView.CreatePlayerAvatarAsync x1
        // Async call: UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.AddComponent<object> x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1396 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ChangeAdditionalCollisionBox(float x, float z)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiCollisionBox2D>(/* … */);
        TailCall(Unresolved);
    }

    public void ChangeMotion(MasterAvatarMotion motion)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;
        // cmp x8, x19
        if (ArmCondition.EQ) goto B10;

    B6:
        if (x0 == 0) goto B11;

    B7:
        TailCall(Sekai.Avatar.AvatarBase.ChangeMotion);

    B8:
        return;

    B9:
        UnresolvedCall();
        // cmp x8, x19
        if (ArmCondition.NE) goto B6;

    B10:
        if (x0 != 0) goto B7;

    B11:
        UnresolvedCall();
    }

    public void ChangeMotion(MasterAvatarMotion motion, float fadeTime = 0.25, PlayableAnimatorLoopType loopType = (PlayableAnimatorLoopType)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;
        // cmp x8, x20
        if (ArmCondition.EQ) goto B10;

    B6:
        if (x0 == 0) goto B11;

    B7:
        TailCall(Sekai.Avatar.AvatarBase.ChangeMotion);

    B8:
        return;

    B9:
        UnresolvedCall();
        // cmp x8, x20
        if (ArmCondition.NE) goto B6;

    B10:
        if (x0 != 0) goto B7;

    B11:
        UnresolvedCall();
    }

    public void ClearAvatarItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.PlayerAvatarView.UpdateAvatarItem(/* … */);
        TailCall(Sekai.Mysekai.PlayerAvatarView.UpdateAvatarItem);
    }

    public void ClearStepItemObject()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B9:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B8:
        return;
    }

    private void CreateHeadTopObject()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B6;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B6;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B6;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.GameObject.transform;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private UniTask CreatePlayerAvatarAsync(AvatarData data, CancellationToken ct)
    {
        // Async MoveNext: 1732 bytes, 103 blocks, 35 conditional branches.
        // Async call: Sekai.Avatar.AvatarBase.SetAnimatorCullingMode x1
        // Async call: Sekai.Avatar.AvatarBase.SetPlayableUpdateMode x1
        // Async call: Sekai.Core.VirtualLive.AvatarCameraRoot.set_HeightRoot x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.ChangeMotion x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.SetAvatarAlpha x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.UpdateAnimationSpeed x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.set_Avatar x1
        // Async call: Sekai.Utility.AvatarUtility.CreateMysekaiPlayerAvatarAsync x1
        // Async call: System.Action..ctor x1
        // Async call: System.Delegate.Combine x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.Collider.set_enabled x1
        // Async call: UnityEngine.LayerMask.NameToLayer x1
        // Generated implementations: 2, 1744 bytes total.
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

    public UniTask DeleteEmoticon()
    {
        // Async MoveNext: 528 bytes, 23 blocks, 10 conditional branches.
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach x1
        // Generated implementations: 3, 748 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask DisplaySiteWarpEffectIfRequired(bool showsAvatar)
    {
        // Async MoveNext: 1280 bytes, 75 blocks, 25 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.Avatar.AvatarBase.SetVisible x1
        // Async call: Sekai.Mysekai.EffectManager.Emit x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 2, 1292 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B6:
        if (x0 == 0) goto B11;
        Mysekai.PlayerAvatar.Dispose(/* … */);

    B12:
        Mysekai.PlayerAvatarView.UnloadStepItemAssetBundle(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B14;
        TailCall(UnityEngine.Object.Destroy);

    B14:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B11:
        UnresolvedCall();
    }

    public void ForceSetPosition(Vector3 position)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B11;
        _ = UnityEngine.AI.NavMeshAgent.updatePosition;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B11;
        UnityEngine.AI.NavMeshAgent.Warp(/* … */);
        goto B8;

    B5:
        return;

    B6:
        if (x0 == 0) goto B11;
        UnityEngine.Transform.set_position(/* … */);

    B8:
        if (x0 == 0) goto B11;
        CP.Realtime.NetworkTransformView.Warp(/* … */);
        if (x0 == 0) goto B11;
        TailCall(CP.Realtime.NetworkTransformView.ForceSend);

    B11:
        UnresolvedCall();
    }

    public float GetAnimationTime(string animationName)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Avatar.AvatarBase.GetAnimationTime);

    B5:
        UnresolvedCall();
    }

    private void GetArm()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        Extensions.TransformExtensions.FindDeep(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        Extensions.TransformExtensions.FindDeep(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public Transform GetAvatarHead()
    {
        return Result();
    }

    public Transform GetAvatarHip()
    {
        return Result();
    }

    public float GetCurrentAnimationDuration()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Avatar.AvatarBase.get_AnimationLength);

    B5:
        UnresolvedCall();
    }

    public string GetCurrentAnimationName()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Avatar.AvatarBase.get_CurrentAnimationName);

    B5:
        UnresolvedCall();
    }

    public float GetDitherValue()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatar.GetDitherValue);

    B5:
        UnresolvedCall();
    }

    private void GetFoot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        Extensions.TransformExtensions.FindDeep(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        Extensions.TransformExtensions.FindDeep(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        Extensions.TransformExtensions.FindDeep(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void GetHead()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        Extensions.TransformExtensions.FindDeep(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void GetHip()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        Extensions.TransformExtensions.FindDeep(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private ObstacleAvoidanceType GetNavMeshObstacleAvoidance()
    {
        // cmp w8, #0
        return Result();
    }

    private void GetSpine()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        Extensions.TransformExtensions.FindDeep(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private bool IsPlayArrivalSe()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B14:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        goto B11;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B16:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private void OnAnimationFinished()
    {
        return;
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Mysekai.PlayerAvatarView.Dispose);
    }

    public void OnEnterCollision(ICollisionObject mysekaiCollisionObject)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void OnExitCollision(ICollisionObject mysekaiCollisionObject)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    public void PlayAnimation(MasterAvatarMotion motion, float fadeTime = 0.25, float animationSpeed = 1)
    {
        if (x0 == 0) goto B3;
        Avatar.AvatarBase.set_AnimationSpeed(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Avatar.AvatarBase.ChangeMotion);

    B3:
        UnresolvedCall();
    }

    public void PlayAnimation(string animationName, float fadeTime = 0.25, float animationSpeed = 1)
    {
        if (x0 == 0) goto B3;
        Avatar.AvatarBase.set_AnimationSpeed(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Avatar.AvatarBase.ChangeMotion);

    B3:
        UnresolvedCall();
    }

    public UniTask PlaySiteMovingEffect(float moveSiteDuration, CancellationToken cancellationToken)
    {
        // Async MoveNext: 964 bytes, 52 blocks, 18 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.ParticleSystem.Play x1
        // Async call: UnityEngine.ParticleSystem.Stop x1
        // Generated implementations: 2, 976 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SendTransformForce()
    {
        if (x0 == 0) goto B3;
        CP.Realtime.NetworkTransformView.Warp(/* … */);
        if (x0 == 0) goto B3;
        TailCall(CP.Realtime.NetworkTransformView.ForceSend);

    B3:
        UnresolvedCall();
    }

    public void SetAvatarAlpha(float alpha)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Avatar.AvatarBase.SetAvatarAlpha);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetAvatarVisibilityIfInSamePlace()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if ((w9 & (1UL << 0)) == 0) goto B6;
        goto B17;

    B6:
        if (x0 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w22, w8

    B17:
        if (x19 == 0) goto B13;
        TailCall(Sekai.Avatar.AvatarBase.SetVisible);

    B13:
        UnresolvedCall();
    }

    public void SetEnableObstacleAvoidance(bool enable)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        // cmp w8, #0
        TailCall(UnityEngine.AI.NavMeshAgent.set_obstacleAvoidanceType);

    B8:
        UnresolvedCall();
    }

    public void SetLeftPenlightColor(PenlightColorData colorData)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B4;
        Mysekai.PlayerAvatar.ChangeLeftPenlightColor(/* … */);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void SetNavMeshAgentActive(bool isActive)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B6:
        if (w20 == 0) goto B11;
        if (x0 == 0) goto B25;
        UnityEngine.AI.NavMeshAgent.set_speed(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.AI.NavMeshAgent.set_angularSpeed(/* … */);
        if (x0 == 0) goto B25;
        goto B15;

    B11:
        if (x0 == 0) goto B25;
        UnityEngine.AI.NavMeshAgent.set_speed(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.AI.NavMeshAgent.set_angularSpeed(/* … */);
        if (x0 == 0) goto B25;

    B15:
        UnityEngine.AI.NavMeshAgent.set_acceleration(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.AI.NavMeshAgent.set_radius(/* … */);
        if (x0 == 0) goto B25;
        UnityEngine.AI.NavMeshAgent.set_updateRotation(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (w9 == 0) goto B29;

    B27:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B20:
        return;

    B28:
        UnresolvedCall();
        if (w9 != 0) goto B27;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B23:
        if (x0 == 0) goto B25;
        // cmp w8, #0
        TailCall(UnityEngine.AI.NavMeshAgent.set_obstacleAvoidanceType);

    B25:
        UnresolvedCall();
    }

    public void SetNavMeshAgentSpeed(float speedWeight)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.AI.NavMeshAgent.set_speed);

    B5:
        UnresolvedCall();
    }

    private void SetNavMeshObstacleAvoidance()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        // cmp w8, #0
        TailCall(UnityEngine.AI.NavMeshAgent.set_obstacleAvoidanceType);

    B8:
        UnresolvedCall();
    }

    public void SetParent(Transform parent, bool worldPositionStays = true)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.SetParent);

    B2:
        UnresolvedCall();
    }

    public void SetParent(Transform parent, bool worldPositionStays, Vector3 localPosition)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.set_localPosition);

    B3:
        UnresolvedCall();
    }

    public void SetRightPenlightColor(PenlightColorData colorData)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B4;
        Mysekai.PlayerAvatar.ChangeRightPenlightColor(/* … */);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void SetUpAdditionalCollisionBox()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiCollisionBox2D>(/* … */);
        TailCall(Unresolved);
    }

    public void SetVisible(bool isVisible)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Avatar.AvatarBase.SetVisible);

    B5:
        UnresolvedCall();
    }

    public UniTask SetupAsync(string uuid, MysekaiAudienceAvatarInfo avatarInfo, CancellationToken ct)
    {
        // Async MoveNext: 1672 bytes, 111 blocks, 39 conditional branches.
        // Async call: Sekai.Avatar.AvatarInfoBase.get_NickName x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetMysekaiAgentTypeId x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.ActivateAsync x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.CreateHeadTopObject x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.GetArm x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.GetFoot x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.GetHead x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.GetHip x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.GetSpine x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.SetUpAdditionalCollisionBox x1
        // Async call: System.String.Concat x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.AI.NavMeshAgent.set_agentTypeID x1
        // Async call: UnityEngine.AI.NavMeshAgent.set_height x1
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject.AddComponent<object> x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.set_name x1
        // Async call: UnityEngine.TextMesh.set_text x1
        // Generated implementations: 2, 1684 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Avatar.AvatarBase.SetVisible);

    B3:
        UnresolvedCall();
    }

    public void ShowEmoticon(AvatarEmoticonSpriteView emoticonSpriteView, Camera camera, bool isPlaySE = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B6;
        Mysekai.AvatarEmoticonSpriteView.Setup(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public UniTask ShowWarpEffect(bool showsAvatar)
    {
        // Async MoveNext: 1776 bytes, 105 blocks, 33 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x2
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x2
        // Async call: Sekai.Avatar.AvatarBase.SetVisible x1
        // Async call: Sekai.Mysekai.EffectManager.Emit x1
        // Async call: Sekai.Mysekai.GameStateManager.get_CurrentType x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.IsPlayArrivalSe x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.TimeSpan.FromSeconds x2
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 2, 1788 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void StopSiteMovingEffect()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.ParticleSystem.Stop);

    B5:
        UnresolvedCall();
    }

    private void UnloadStepItemAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        AssetBundleUtility.UnloadAssetBundle(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();
        goto B5;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x19 == 0) goto B21;
        UnresolvedCall();
        if (w0 == 0) goto B20;
        // cmp w2, #1
        if (ArmCondition.LT) goto B19;
        System.Array.Clear(/* … */);

    B19:
        return;

    B20:
        return;

    B21:
        UnresolvedCall();
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateAnimationSpeed(float speed)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Avatar.AvatarBase.set_AnimationSpeed);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public UniTask UpdateAvatar(AvatarData data)
    {
        // Async MoveNext: 1076 bytes, 74 blocks, 30 conditional branches.
        // Async call: Sekai.Core.VirtualLive.AvatarCameraRoot.set_HeightRoot x1
        // Async call: Sekai.Mysekai.PlayerAvatar.UpdateAvatarAsync x1
        // Generated implementations: 2, 1088 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void UpdateAvatarItem(string handDirection, AvatarItem item, string assetBundleName, string fileName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B5:
        UnresolvedCall();
        if (w22 != 0) goto B24;
        goto B23;

    B7:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;

    B10:
        UnresolvedCall();
        if (w22 != 0) goto B25;
        goto B23;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        if (w22 == 0) goto B23;

    B24:
        goto B26;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        if (w22 == 0) goto B23;

    B25:

    B26:
        Utility.AvatarUtility.CreateMysekaiAvatarItem(/* … */);
        TailCall(Unresolved);

    B23:
        return;
    }

    public void UpdateDitherValue(float value)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatar.UpdateDitherValue);

    B5:
        UnresolvedCall();
    }

    public void UpdateStepItemObject(string assetBundleName, string fileName)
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
        UnresolvedCall();

    B2:
        Mysekai.PlayerAvatarView.ClearStepItemObject(/* … */);
        if (x0 == 0) goto B29;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B30;

    B7:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B9:
        if (w8 == 0) goto B27;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B30:
        CP.GameObjectUtility.Instantiate(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x0 == 0) goto B29;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B29;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x0 == 0) goto B29;
        TailCall(UnityEngine.Transform.set_localRotation);

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B29:
        UnresolvedCall();
    }

    public MysekaiCollisionBox2D get_AdditionalCollisionBox()
    {
        return Result();
    }

    public Animator get_Animator()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatar.get_Animator);

    B5:
        UnresolvedCall();
    }

    public PlayerAvatar get_Avatar()
    {
        return Result();
    }

    private MysekaiAudienceAvatarInfo get_AvatarInfo()
    {
        return Result();
    }

    public Transform get_AvatarRoot()
    {
        return Result();
    }

    public Collider get_GestureCollider()
    {
        return Result();
    }

    public Transform get_Head()
    {
        return Result();
    }

    public bool get_IsAnimation()
    {
        return Result();
    }

    public bool get_IsMine()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsVisible()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x8 == 0) goto B7;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public Transform get_LeftArm()
    {
        return Result();
    }

    private Transform get_LeftFoot()
    {
        return Result();
    }

    private float get_MoveSpeedWeight()
    {
        return Result();
    }

    public NavMeshAgent get_NavMeshAgent()
    {
        return Result();
    }

    public float get_NpcRepulsionForce()
    {
        return Result();
    }

    public Action<PlayerAvatarView> get_OnClick()
    {
        return Result();
    }

    public Action<PlayerAvatar> get_OnUpdateAvatar()
    {
        return Result();
    }

    public MysekaiPlayerHUD get_PlayerHud()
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
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.AI.NavMeshAgent.get_radius);

    B2:
        return Result();
    }

    public Transform get_RightArm()
    {
        return Result();
    }

    private Transform get_RightFoot()
    {
        return Result();
    }

    public Quaternion get_Rotation()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.get_rotation);

    B2:
        UnresolvedCall();
    }

    public Transform get_Spine()
    {
        return Result();
    }

    public Transform get_Step()
    {
        return Result();
    }

    public GameObject get_StepItemObject()
    {
        return Result();
    }

    public Transform get_Transform()
    {
        return Result();
    }

    public string get_UUID()
    {
        return Result();
    }

    public string get_UserId()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public PlayerAvatarView get_ViewObject()
    {
        return Result();
    }

    private void set_AdditionalCollisionBox(MysekaiCollisionBox2D value)
    {
        TailCall(Unresolved);
    }

    public void set_Avatar(PlayerAvatar value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        return;
    }

    private void set_AvatarInfo(MysekaiAudienceAvatarInfo value)
    {
        TailCall(Unresolved);
    }

    private void set_GestureCollider(Collider value)
    {
        TailCall(Unresolved);
    }

    private void set_Head(Transform value)
    {
        TailCall(Unresolved);
    }

    private void set_LeftArm(Transform value)
    {
        TailCall(Unresolved);
    }

    private void set_LeftFoot(Transform value)
    {
        TailCall(Unresolved);
    }

    private void set_MoveSpeedWeight(float value)
    {
        return;
    }

    private void set_NavMeshAgent(NavMeshAgent value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClick(Action<PlayerAvatarView> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdateAvatar(Action<PlayerAvatar> value)
    {
        TailCall(Unresolved);
    }

    public void set_PlayerHud(MysekaiPlayerHUD value)
    {
        TailCall(Unresolved);
    }

    public void set_Position(Vector3 value)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_position);

    B2:
        UnresolvedCall();
    }

    private void set_RightArm(Transform value)
    {
        TailCall(Unresolved);
    }

    private void set_RightFoot(Transform value)
    {
        TailCall(Unresolved);
    }

    public void set_Rotation(Quaternion value)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_rotation);

    B2:
        UnresolvedCall();
    }

    private void set_Spine(Transform value)
    {
        TailCall(Unresolved);
    }

    private void set_Step(Transform value)
    {
        TailCall(Unresolved);
    }

    private void set_Transform(Transform value)
    {
        TailCall(Unresolved);
    }

}
