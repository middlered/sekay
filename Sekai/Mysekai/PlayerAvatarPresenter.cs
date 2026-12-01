// Sekai.Mysekai.PlayerAvatarPresenter
namespace Sekai.Mysekai;

class PlayerAvatarPresenter
{
    public PlayerAvatarPresenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.PlayerStateActionData>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    public void ChangeAnimation(MasterAvatarMotion motion)
    {
        if (x20 == 0) goto B2;
        if (x0 == 0) goto B2;
        Avatar.AvatarBase.set_AnimationSpeed(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Avatar.AvatarBase.ChangeMotion);

    B2:
        UnresolvedCall();
    }

    public void ChangeAnimation(MasterAvatarMotion motion, float fadeTime = 0.25)
    {
        if (x20 == 0) goto B2;
        if (x0 == 0) goto B2;
        Avatar.AvatarBase.set_AnimationSpeed(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Avatar.AvatarBase.ChangeMotion);

    B2:
        UnresolvedCall();
    }

    public void ChangeAnimation(string animationName, float fadeTime = 0.25, float animationSpeed = 1)
    {
        if (x20 == 0) goto B2;
        if (x0 == 0) goto B2;
        Avatar.AvatarBase.set_AnimationSpeed(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Avatar.AvatarBase.ChangeMotion);

    B2:
        UnresolvedCall();
    }

    public void ChangeState(PlayerActionState state)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarStateMachine.ChangeStatus);

    B5:
        UnresolvedCall();
    }

    public void ChangeStateAutoMove(Vector3 targetPosition, float destinationThreshold)
    {
        if (x0 == 0) goto B4;
        Mysekai.PlayerStateActionData.SetDestinationThreshold(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.PlayerStateActionData.SetTargetPos(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.PlayerAvatarStateMachine.ChangeStatus);

    B4:
        UnresolvedCall();
    }

    public void ChangeStateAutoMove(Vector3 targetPosition, float destinationThreshold, bool isStoppedNoPositionChangeOverPeriod)
    {
        if (x0 == 0) goto B5;
        Mysekai.PlayerStateActionData.SetIsStoppedNoPositionChangeOverPeriod(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.PlayerStateActionData.SetDestinationThreshold(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.PlayerStateActionData.SetTargetPos(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarStateMachine.ChangeStatus);

    B5:
        UnresolvedCall();
    }

    public void ChangeStateUseTimelineFixture()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarStateMachine.ChangeStatus);

    B5:
        UnresolvedCall();
    }

    public void ChangeStateUseTimelineFixture(FixtureController fixture, FixturePlayerActionLocateData payloadLocateData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        Mysekai.PlayerAvatarStateMachine.GetStateBehaviour(/* … */);
        if (x0 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        TailCall(Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.SetupMulti);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public void ChangeStateUseTimelineFixtureEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        Mysekai.PlayerAvatarStateMachine.GetStateBehaviour(/* … */);
        if (x0 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.LO) goto B9;
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public void ChangeSubState(PlayerActionState state)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarStateMachine.ChangeSubStatus);

    B5:
        UnresolvedCall();
    }

    public void ClearAvatarItem()
    {
        if (x19 == 0) goto B2;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        Mysekai.PlayerAvatarView.UpdateAvatarItem(/* … */);
        TailCall(Sekai.Mysekai.PlayerAvatarView.UpdateAvatarItem);

    B2:
        UnresolvedCall();
    }

    private void CreateAvatarItem(AvatarItemUseAnimationEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        Mysekai.PlayerAvatarPresenter.GetFileNameForAvatarItem(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarView.UpdateAvatarItem);

    B5:
        UnresolvedCall();
    }

    private UniTask<PlayerAvatarView> DebugCreateViewObject(string path, Transform parent, CancellationToken ct)
    {
        TailCall(Sekai.Utility.AvatarUtility.DebugCreateAndSetupPlayerAvatarView);
    }

    public UniTask DebugSetupAsync(string path, MysekaiAudienceAvatarInfo audienceAvatarInfo, Transform parent, CancellationToken ct)
    {
        // Async MoveNext: 1408 bytes, 66 blocks, 23 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.Mysekai.AvatarDataStore.SetPlayer x1
        // Async call: Sekai.Mysekai.EventDispatcher.Register x1
        // Async call: Sekai.Mysekai.PlayerAvatarStateMachine.Setup x1
        // Async call: Sekai.Utility.AvatarUtility.DebugCreateAndSetupPlayerAvatarView x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x3
        // Async call: UnityEngine.AI.NavMeshAgent.set_obstacleAvoidanceType x1
        // Generated implementations: 2, 1420 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    public UniTask DisplaySiteWarpEffectIfRequired(bool showsAvatar)
    {
        // Async MoveNext: 1080 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1092 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        Mysekai.ObjectCollisionManager.UnregisterCollisionOwner(/* … */);

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B24;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B24;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B24;
        Mysekai.EventDispatcher.Remove(/* … */);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        Mysekai.HarvestPlayerPresenter.Dispose(/* … */);

    B13:
        if (x0 == 0) goto B29;
        Mysekai.PlayerAvatarStateMachine.Dispose(/* … */);

    B29:
        if (w9 == 0) goto B31;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B17:
        if (x0 == 0) goto B23;

    B18:
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B24;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B21:
        if (x0 == 0) goto B24;
        Mysekai.PlayerAvatarView.Dispose(/* … */);
        if (x0 != 0) goto B18;

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public void DoLookAt(Vector3 target, float duration, Ease ease = (Ease)1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOLookAt(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B4:
        UnresolvedCall();
    }

    private void EndFlyingEffect(MysekaiEventDataBase eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.EffectManager.Stop);

    B4:
        UnresolvedCall();
    }

    public float GetAnimationTime(string animationName)
    {
        if (x8 == 0) goto B2;
        if (x0 == 0) goto B2;
        TailCall(Sekai.Avatar.AvatarBase.GetAnimationTime);

    B2:
        UnresolvedCall();
    }

    public string GetCurrentAnimationName()
    {
        if (x8 == 0) goto B2;
        if (x0 == 0) goto B2;
        TailCall(Sekai.Avatar.AvatarBase.get_CurrentAnimationName);

    B2:
        UnresolvedCall();
    }

    public GridPosition GetCurrentSiteGridPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B17;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B10;
        if (x9 == 0) goto B19;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B6;

    B19:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B14;
        goto B17;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        return Result();

    B20:
        CallIndirect(x9);
        if (x0 == 0) goto B17;

    B14:
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.position;
        TailCall(Sekai.Mysekai.ValueObjectConvertExtensions.ToGridPosition);

    B17:
        UnresolvedCall();
    }

    public float GetDitherValue()
    {
        if (x8 == 0) goto B2;
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerAvatar.GetDitherValue);

    B2:
        UnresolvedCall();
    }

    private static string GetFileNameForAvatarItem(AvatarItem item)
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
        UnresolvedCall();

    B2:
        // cmp w8, #9
        return Result();
    }

    private Vector3 GetKeyMoveDirection()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Input.GetAxis(/* … */);
        UnityEngine.Input.GetAxis(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        _ = Mysekai.FieldCameraManager.View;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.forward;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B21;
        goto B12;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:

    B12:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.right;
        return Result();

    B16:
        UnresolvedCall();
    }

    private Vector3 GetMoveDirection(out bool isInput)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;

    B13:
        return Result();

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        return Result();
    }

    public PlayerAvatarStateBase GetStateBehaviour(PlayerActionState nextStatus)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarStateMachine.GetStateBehaviour);

    B5:
        UnresolvedCall();
    }

    public Transform GetViewTransform()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Component.get_transform);

    B5:
        UnresolvedCall();
    }

    public void Hide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B13;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B7:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B13:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.Avatar.AvatarBase.SetVisible);

    B12:
        UnresolvedCall();
    }

    public UniTask HideEmoticonAsync()
    {
        // Async MoveNext: 1064 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1076 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void LookAt(Vector3 target)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.LookAt);

    B3:
        UnresolvedCall();
    }

    public void Move(Vector3 position, float moveTime, Ease ease)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B4:
        UnresolvedCall();
    }

    public void OnAvatarItemUseEvent(AvatarItemUseAnimationEventData data)
    {
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = Mysekai.PlayerAvatar.Animator;
        if (x0 == 0) goto B9;
        UnityEngine.Animator.IsInTransition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B9;
        Mysekai.PlayerAvatarPresenter.GetFileNameForAvatarItem(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.PlayerAvatarView.UpdateAvatarItem);

    B9:
        UnresolvedCall();
    }

    public UniTask OnClickFixtureTimelineButtonAsync(MysekaiUniqueID uniqueID)
    {
        // Async MoveNext: 1168 bytes, 67 blocks, 29 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeStateUseTimelineFixtureEnd x1
        // Generated implementations: 2, 1180 bytes total.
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

    private void OnEnterCollision(ICollisionObject target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B17;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B10;
        goto B14;

    B9:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.NE) goto B14;

    B10:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B17;
        // cmp w8, #2
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B17;
        TailCall(Sekai.Mysekai.HarvestPlayerPresenter.OnCollisionEnter);

    B14:
        if (x8 == 0) goto B16;
        TailJumpIndirect(x3);

    B16:
        return;

    B17:
        UnresolvedCall();
    }

    private void OnExitCollision(ICollisionObject target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.NE) goto B11;

    B8:
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.HarvestPlayerPresenter.OnCollisionExit);

    B10:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B8;

    B11:
        if (x8 == 0) goto B13;
        TailJumpIndirect(x3);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void OnFootSEAnimationEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B91;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B91:
        if (x8 == 0) goto B90;
        // cmp w9, #1
        if (ArmCondition.NE) goto B89;
        if (x8 == 0) goto B90;
        // cmp w8, #1
        if (ArmCondition.NE) goto B89;
        if (x8 == 0) goto B90;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B90;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B90;
        if (x8 == 0) goto B90;
        if (x8 == 0) goto B90;
        if (x0 == 0) goto B90;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.NE) goto B89;

    B12:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B90;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B89;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B21;
        goto B89;

    B20:
        CallIndirect(x8);
        if (x0 == 0) goto B89;

    B21:
        if (x8 == 0) goto B90;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B29;
        goto B90;

    B28:
        CallIndirect(x8);
        if (x0 == 0) goto B90;

    B29:
        _ = Mysekai.MysekaiSiteModel.SiteCategory;
        // cmp w0, #1
        if (ArmCondition.HI) goto B51;
        if (x8 == 0) goto B90;
        if (x0 == 0) goto B90;
        _ = UnityEngine.Transform.position;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B90;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B90;
        if (x9 == 0) goto B97;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B98;
        if (ArmCondition.NE) goto B36;

    B97:
        UnresolvedCall();
        goto B99;

    B98:

    B99:
        CallIndirect(x9);
        if (x0 == 0) goto B90;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B90;
        _ = UnityEngine.Transform.position;
        if (x9 == 0) goto B100;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B101;
        if (ArmCondition.NE) goto B44;

    B100:
        UnresolvedCall();
        goto B102;

    B101:

    B102:
        CallIndirect(x8);
        if (x0 == 0) goto B90;
        Mysekai.FootSEController.GetGroundFixture(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B51;
        // cmp w23, #0x17
        Mysekai.PlayerAvatarPresenter.PlayFootFixtureSE(/* … */);
        goto B52;

    B51:
        // cmp w23, #0x17
        Mysekai.PlayerAvatarPresenter.PlayFootGroundSe(/* … */);

    B52:
        if (x0 == 0) goto B90;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B90;
        _ = UnityEngine.Transform.position;
        if (x8 == 0) goto B90;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B90;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B90;
        if (x9 == 0) goto B104;

    B59:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B105;
        if (ArmCondition.NE) goto B59;

    B104:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B64;
        goto B90;

    B105:
        CallIndirect(x9);
        if (x0 == 0) goto B90;

    B64:
        Mysekai.FootSEController.IsWater(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B90;
        Mysekai.EffectManager.Stop(/* … */);
        if (w20 == 0) goto B82;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B90;
        if (x8 == 0) goto B90;
        if (x0 == 0) goto B90;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B90;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B107;
        UnresolvedCall();

    B107:
        if ((w9 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        if (w8 != 0) goto B109;
        UnresolvedCall();

    B109:
        UnityEngine.Physics.Raycast(/* … */);
        if (w0 == 0) goto B89;
        if (x0 == 0) goto B90;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B90;
        _ = UnityEngine.Transform.position;
        _ = UnityEngine.RaycastHit.point;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B90;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B90;
        goto B88;

    B82:
        // cmp w23, #0x17
        if (ArmCondition.NE) goto B89;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B90;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();

    B86:
        if (x20 == 0) goto B90;

    B88:
        Mysekai.EffectManager.EmitFollowTargetTransForm(/* … */);

    B89:
        return;

    B90:
        UnresolvedCall();
    }

    public void OnMoveFinish()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarStateMachine.ChangeStatus);

    B5:
        UnresolvedCall();
    }

    private void OnReceiveFlyingEffect(MysekaiEventDataBase eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        if (w8 != 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.StartFlyingEffect);

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.EffectManager.Stop);

    B13:
        UnresolvedCall();
    }

    private void OnReceiveJoyStickEventData(MysekaiEventDataBase eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.OnTouchJoyStick);

    B9:
        return;
    }

    private void OnReceiveSaveLayoutEvent(MysekaiEventDataBase _)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private void OnTouchEndJoyStick(JoyStickEventData joyStickEventData)
    {
        return;
    }

    private void OnTouchJoyStick(JoyStickEventData JoyStickEventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        // cmp w8, #1
        if (ArmCondition.NE) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        _ = Mysekai.FieldCameraManager.View;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.forward;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        // fcmp s2, s1
        if (ArmCondition.LE) goto B28;
        goto B13;

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:

    B13:
        if (x20 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.right;

    B32:
        return;

    B19:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        Mysekai.PlayerAvatarPresenter.UpdateController(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.HarvestPlayerPresenter.OnUpdate);

    B2:
        return;
    }

    public UniTask PlayAnimation(string animationName, float animationSpeed = 1)
    {
        // Async MoveNext: 1096 bytes, 63 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.Avatar.AvatarBase.ChangeMotion x1
        // Async call: Sekai.Avatar.AvatarBase.set_AnimationSpeed x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1136 bytes total.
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

    private UniTask PlayFixtureTimelineAsync(MysekaiUniqueID uniqueID)
    {
        // Async MoveNext: 1708 bytes, 130 blocks, 47 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x2
        // Async call: Sekai.Mysekai.FixtureManager.GetFixture x1
        // Async call: Sekai.Mysekai.PlayerAvatarStateMachine.ChangeStatus x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x2
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1720 bytes total.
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

    private void PlayFixtureTimelineEndAsync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.ChangeStateUseTimelineFixtureEnd);

    B5:
        UnresolvedCall();
    }

    private void PlayFootFixtureSE(int fixtureId, bool isDash)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterMysekaiFixtureFootStep(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B10;
        goto B11;

    B8:
        if (x0 == 0) goto B10;
        goto B11;

    B10:

    B11:
        System.String.Concat(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if (w0 == 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void PlayFootGroundSe(ISiteController site, bool isDash)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B24;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B10;
        goto B24;

    B9:
        CallIndirect(x8);
        if (x8 == 0) goto B24;

    B10:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B24;
        Mysekai.FootSEController.GetNearestVertexColor(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        // fcmp s1, s2
        // fcmp s1, s2
        // fcmp s0, s2
        MasterDataManager.GetMasterMysekaiSiteFootStep(/* … */);
        if ((w19 & (1UL << 0)) == 0) goto B16;
        if (x0 == 0) goto B18;
        goto B19;

    B16:
        if (x0 == 0) goto B18;
        goto B19;

    B18:

    B19:
        System.String.Concat(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        CP.CRI.CriCore<object>.ExistsCueName(/* … */);
        if (w0 == 0) goto B23;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        TailCall(Sekai.SoundManager.PlaySEOneShot);

    B23:
        return;

    B24:
        UnresolvedCall();
    }

    public void RestorePlayerAvatarUseTimelineFixtureState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        Mysekai.PlayerAvatarStateMachine.GetStateBehaviour(/* … */);
        if (x0 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.LO) goto B9;
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public void SetDitherValue(float value)
    {
        if (x8 == 0) goto B2;
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerAvatar.UpdateDitherValue);

    B2:
        UnresolvedCall();
    }

    public void SetEnableObstacleAvoidance(bool enable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B10:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B3;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B14:
        if (x20 == 0) goto B8;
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

    public void SetIsJoyStickInputEnabled(bool isEnabled)
    {
        return;
    }

    public void SetMoveEnabled(bool state)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B3:
        UnresolvedCall();
    }

    public void SetNavMeshAgentActive(bool isActive)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarView.SetNavMeshAgentActive);

    B5:
        UnresolvedCall();
    }

    public void SetParent(Transform parent, bool worldPositionStays = true)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.SetParent);

    B3:
        UnresolvedCall();
    }

    public void SetParent(Transform parent, bool worldPositionStays, Vector3 localPosition)
    {
        if (x19 == 0) goto B2;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_localPosition);

    B2:
        UnresolvedCall();
    }

    public UniTask SetUp(MysekaiAudienceAvatarInfo audienceAvatarInfo, PlayerAvatarView playerView, Transform parent, CancellationToken ct)
    {
        // Async MoveNext: 1976 bytes, 119 blocks, 43 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x6
        // Async call: Sekai.Mysekai.AvatarDataStore.AddPlayer x1
        // Async call: Sekai.Mysekai.AvatarDataStore.SetPlayer x1
        // Async call: Sekai.Mysekai.EventDispatcher.Register x3
        // Async call: Sekai.Mysekai.HarvestPlayerPresenter..ctor x1
        // Async call: Sekai.Mysekai.PlayerAvatarStateMachine.Setup x1
        // Async call: Sekai.Utility.AvatarUtility.SetupPlayerAvatarView x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x5
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.AI.NavMeshAgent.set_obstacleAvoidanceType x1
        // Generated implementations: 2, 1988 bytes total.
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

    public void SetVisible(bool isVisible)
    {
        if (x8 == 0) goto B2;
        if (x0 == 0) goto B2;
        TailCall(Sekai.Avatar.AvatarBase.SetVisible);

    B2:
        UnresolvedCall();
    }

    public void SetupCollisionEvent(Action<ICollisionObject> enter, Action<ICollisionObject> exit)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Show()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B13;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B7:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B13:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(Sekai.Avatar.AvatarBase.SetVisible);

    B12:
        UnresolvedCall();
    }

    public UniTask ShowEmoticonAsync(string label, bool isPlaySE = true)
    {
        // Async MoveNext: 1360 bytes, 73 blocks, 29 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.EmoticonFactory.CreateEmoticonAsync x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.ShowEmoticon x1
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 1372 bytes total.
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

    public UniTask ShowWarpEffect(bool showsAvatar)
    {
        // Async MoveNext: 1080 bytes, 62 blocks, 26 conditional branches.
        // Generated implementations: 2, 1092 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void StartFlyingEffect(MysekaiEventDataBase eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B11;
        Mysekai.EffectManager.EmitFollowTargetTransForm(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.eulerAngles;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Transform.set_eulerAngles);

    B11:
        UnresolvedCall();
    }

    public UniTask TeleportIfCurrentPositionIsNotMovable()
    {
        // Async MoveNext: 984 bytes, 62 blocks, 22 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SitePosition x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_WalkableGridPositionList x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.TeleportToNearestMovablePosition x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.Mysekai.ValueObjectConvertExtensions.ToGridPosition x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 2, 996 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void TeleportToNearestMovablePosition()
    {
        // Generated implementations: 1, 140 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B34;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B34;
        if (x9 == 0) goto B36;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B6;

    B36:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B11;
        goto B34;

    B37:
        CallIndirect(x9);
        if (x0 == 0) goto B34;

    B11:
        _ = Mysekai.MysekaiSiteModel.WalkableGridPositionList;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B33;
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B34;
        _ = UnityEngine.Transform.position;
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        Mysekai.ValueObjectConvertExtensions.ToGridPosition(/* … */);
        if (x20 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (x22 == 0) goto B34;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B34;
        if (x20 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;

    B38:
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 != 0) goto B25;
        // cmp x22, x8
        if (ArmCondition.LT) goto B38;
        goto B33;

    B25:
        if (x8 == 0) goto B34;
        if (w8 == 0) goto B29;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        goto B33;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;

    B30:
        if (x8 == 0) goto B34;
        _ = UnityEngine.AI.NavMeshHit.position;
        if (x19 == 0) goto B34;
        UnityEngine.AI.NavMeshAgent.Warp(/* … */);

    B33:
        return;

    B34:
        UnresolvedCall();
    }

    public void UpdateAnimationSpeed(float animationSpeed)
    {
        if (x8 == 0) goto B2;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B2;
        TailCall(Sekai.Avatar.AvatarBase.set_AnimationSpeed);

    B7:
        return;

    B2:
        UnresolvedCall();
    }

    private void UpdateController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        if (x0 == 0) goto B14;
        Mysekai.PlayerAvatarStateMachine.OnUpdate(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B21;
        // cmp w8, #1
        goto B22;

    B21:

    B22:
        if (x0 == 0) goto B14;
        // cmp w9, #0x17
        if (ArmCondition.HI) goto B26;
        // tst w9, w10
        if (ArmCondition.EQ) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        TailCall(Sekai.Mysekai.PlayerAvatarStateMachine.ChangeStatus);

    B26:
        if (w8 == 0) goto B3;

    B16:
        TailCall(Sekai.Mysekai.PlayerAvatarStateMachine.MoveTo);

    B14:
        UnresolvedCall();
    }

    public void UpdatePlayerNameText()
    {
        if (x0 == 0) goto B4;
        _ = Avatar.AvatarInfoBase.NickName;
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiPlayerHUD.UpdatePlayerNameText);

    B4:
        UnresolvedCall();
    }

    public PlayerStateActionData get_ActionData()
    {
        return Result();
    }

    public Animator get_Animator()
    {
        if (x8 == 0) goto B2;
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerAvatar.get_Animator);

    B2:
        UnresolvedCall();
    }

    public MysekaiAudienceAvatarInfo get_AudienceAvatarInfo()
    {
        return Result();
    }

    public PlayerActionState get_CurrentState()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public PlayerActionState get_CurrentSubState()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public float get_DefaultMoveSpeed()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Vector3 get_Forward()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.get_forward);

    B3:
        UnresolvedCall();
    }

    public HarvestPlayerPresenter get_HarvestPlayerPresenter()
    {
        return Result();
    }

    public bool get_IsAnimation()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsDashMode()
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
        if (x8 == 0) goto B2;
        // cmp w9, #1
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B2;
        return Result();

    B7:
        return Result();

    B2:
        UnresolvedCall();
    }

    public NavMeshAgent get_NavMeshAgent()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public PlayerAvatarView get_PlayerAvatarView()
    {
        return Result();
    }

    public Vector3 get_Position()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.get_position);

    B3:
        UnresolvedCall();
    }

    public Vector3 get_Right()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.get_right);

    B3:
        UnresolvedCall();
    }

    public Quaternion get_Rotation()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.get_rotation);

    B3:
        UnresolvedCall();
    }

    public ITimelinePlayerView get_TimelinePlayerView()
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

    private void set_ActionData(PlayerStateActionData value)
    {
        TailCall(Unresolved);
    }

    private void set_HarvestPlayerPresenter(HarvestPlayerPresenter value)
    {
        TailCall(Unresolved);
    }

    public void set_IsDashMode(bool value)
    {
        return;
    }

    private void set_PlayerAvatarView(PlayerAvatarView value)
    {
        TailCall(Unresolved);
    }

    private void set_Position(Vector3 value)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.set_position);

    B3:
        UnresolvedCall();
    }

    public void set_Rotation(Quaternion value)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.set_rotation);

    B3:
        UnresolvedCall();
    }

}
