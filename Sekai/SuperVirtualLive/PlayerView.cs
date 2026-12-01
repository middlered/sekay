// Sekai.SuperVirtualLive.PlayerView
namespace Sekai.SuperVirtualLive;

class PlayerView
{
    public PlayerView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Activate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        // cmp w20, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        SuperVirtualLive.PlayerView.GetDefaultNavMeshAgentTypeId(/* … */);
        if (x20 == 0) goto B16;
        UnityEngine.AI.NavMeshAgent.set_agentTypeID(/* … */);
        goto B20;

    B9:
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnityEngine.AI.NavMeshObstacle.set_size(/* … */);

    B20:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public void ActivateGestureHandler(bool isActive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B6;
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B6:
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B9;
        TailCall(UnityEngine.Events.UnityEvent.RemoveListener);

    B9:
        UnresolvedCall();
    }

    private float CalcJumpPowerMax(int jumpCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        // cmp w19, #2
        // cmp w19, #1
        return Result();
    }

    public void ChangeMotion(MasterAvatarMotion motion)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B61;
        if ((w8 & (1UL << 0)) == 0) goto B61;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B25;
        if (w8 == 0) goto B12;
        // cmp x9, x19
        if (ArmCondition.NE) goto B13;
        goto B61;

    B12:
        UnresolvedCall();
        // cmp x9, x19
        if (ArmCondition.EQ) goto B61;

    B13:
        if (w9 == 0) goto B16;
        // cmp x9, x19
        if (ArmCondition.NE) goto B17;
        goto B61;

    B16:
        UnresolvedCall();
        // cmp x9, x19
        if (ArmCondition.EQ) goto B61;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        // cmp x8, x19
        if (ArmCondition.EQ) goto B61;
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        DG.Tweening.DOTween.Sequence(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();

    B57:
        DG.Tweening.ShortcutExtensions.DOLocalRotate(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) == 0) goto B61;
        if (x0 == 0) goto B53;
        _ = UnityEngine.Transform.parent;
        if (w8 == 0) goto B59;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B33:
        if (w8 == 0) goto B38;

    B34:
        if (x8 != 0) goto B39;
        goto B53;

    B59:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B38:
        UnresolvedCall();
        if (x8 == 0) goto B53;

    B39:
        if (w8 == 0) goto B42;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        goto B61;

    B42:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B61;

    B43:
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B61:
        return;

    B47:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        // cmp x8, x19
        if (ArmCondition.EQ) goto B52;
        if (x0 == 0) goto B53;

    B62:
        TailCall(Sekai.Avatar.AvatarBase.ChangeMotion);

    B52:
        if (x0 != 0) goto B62;

    B53:
        UnresolvedCall();
    }

    public void ChenckBenchDuplicate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B23;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B23;

    B6:
        if (x0 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        if (x8 == 0) goto B23;
        // cmp w9, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B9;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B9;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B23;
        SuperVirtualLive.PlayerManager.IsExistSittingBenchOtherPlayer(/* … */);
        if (w0 == 0) goto B27;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B27:

    B9:
        return;

    B23:
        UnresolvedCall();
    }

    public void ChenckSwingDuplicate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B25;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B25;

    B6:
        if (x0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        if (x8 == 0) goto B25;
        // cmp w9, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B25;
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B9;
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B9;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.LE) goto B9;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x20 == 0) goto B25;
        SuperVirtualLive.PlayerManager.IsExistSittingSwingOtherPlayer(/* … */);
        if (w0 == 0) goto B32;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B32:

    B9:
        return;

    B25:
        UnresolvedCall();
    }

    private UniTask CreateAvatarAsync(AvatarData data)
    {
        // Async MoveNext: 2452 bytes, 158 blocks, 53 conditional branches.
        // Async call: Sekai.Avatar.AudienceAvatar.ChangeLeftPenlightColor x1
        // Async call: Sekai.Avatar.AudienceAvatar.ChangeRightPenlightColor x1
        // Async call: Sekai.Avatar.AvatarBase.SetAnimatorCullingMode x1
        // Async call: Sekai.Avatar.AvatarBase.SetAvatarAlpha x1
        // Async call: Sekai.Avatar.AvatarBase.SetPlayableUpdateMode x1
        // Async call: Sekai.Avatar.AvatarBase.set_AnimationSpeed x1
        // Async call: Sekai.Core.VirtualLive.AvatarCameraRoot.set_HeightRoot x1
        // Async call: Sekai.SuperVirtualLive.PlayerView.ChangeMotion x1
        // Async call: Sekai.SuperVirtualLive.PlayerView.SetCurrentArea x1
        // Async call: Sekai.SuperVirtualLive.PlayerView.SetSittingBench x1
        // Async call: Sekai.SuperVirtualLive.PlayerView.SetSittingSwing x1
        // Async call: Sekai.SuperVirtualLive.PlayerView.UpdateFloat x1
        // Async call: Sekai.SuperVirtualLive.PlayerView.UpdatePlayerPlace x1
        // Async call: Sekai.Utility.AvatarUtility.CreateAudienceAvatarAsync x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.LayerMask.NameToLayer x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 2464 bytes total.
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

    public void FinishJumpMode()
    {
        if (x8 == 0) goto B7;
        return;

    B7:
        UnresolvedCall();
    }

    private int GetDefaultNavMeshAgentTypeId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.AI.NavMesh.GetSettingsCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B6;

    B4:
        UnityEngine.AI.NavMesh.GetSettingsByIndex(/* … */);
        _ = UnityEngine.AI.NavMeshBuildSettings.agentTypeID;
        UnityEngine.AI.NavMesh.GetSettingsNameFromID(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        UnityEngine.AI.NavMesh.GetSettingsCount(/* … */);
        // cmp w19, w0
        if (ArmCondition.LT) goto B4;

    B6:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B8:
        if (w8 == 0) goto B17;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        CP.LogUtility.LogError(/* … */);

    B14:
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B17:
        UnresolvedCall();
        goto B9;
    }

    public bool IsPositionOnNavMesh()
    {
        if (x0 == 0) goto B2;
        _ = UnityEngine.Transform.position;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool Jump(float power)
    {
        if (x8 == 0) goto B3;
        if (x20 == 0) goto B3;
        if (w8 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        // fcmp s0, #0.0
        if (ArmCondition.EQ) goto B8;

    B16:
        return Result();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B29;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B29:
        goto B20;

    B19:

    B20:
        // fcmp s8, s1
        // fcmp s8, #0.0
        return Result();

    B3:
        UnresolvedCall();
    }

    private void OnClickPlayer()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    private void OnEndGround()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #8
        if (ArmCondition.NE) goto B20;
        TailCall(Sekai.SuperVirtualLive.PlayerView.OnGround);

    B20:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = UnityEngine.Transform.position;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B18;
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 == 0) goto B19;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        if (x8 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        SuperVirtualLive.PlayerView.UpdateFootStamp(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private void OnGround()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.GT) goto B35;
        if (w8 == 0) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B5:
        if (w8 == 0) goto B38;

    B31:
        // cmp w22, #2
        // cmp w22, #1
        if (x21 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:

    B35:
        SuperVirtualLive.PlayerView.Jump(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B29;
        UnresolvedCall();
        if (x8 == 0) goto B29;
        // cmp w9, #2
        if (ArmCondition.NE) goto B25;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        goto B22;

    B21:

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B29;
        SoundManager.PlayVirtualLive3DSE(/* … */);

    B25:
        if (x8 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.NE) goto B37;
        TailCall(CP.NativePlugin.Haptic.Light);

    B37:
        return;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B31;

    B38:
        UnresolvedCall();
        goto B31;

    B29:
        UnresolvedCall();
    }

    private void PlayFloat(bool isStart = true)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        DG.Tweening.TweenExtensions.Kill(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        // cmp w20, #0
        DG.Tweening.ShortcutExtensions.DOLocalMoveY(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMoveY(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);
    }

    private void PlayRipple()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        // cmp w9, #2
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        goto B10;

    B8:
        return;

    B9:

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B13;
        TailCall(Sekai.SoundManager.PlayVirtualLive3DSE);

    B13:
        UnresolvedCall();
    }

    public void RefreshSitting()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        SuperVirtualLive.PlayerView.SetSittingBench(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.SuperVirtualLive.PlayerView.SetSittingSwing);

    B7:
        UnresolvedCall();
    }

    private void ResetLobbyAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        UnityEngine.Behaviour.set_enabled(/* … */);
        SuperVirtualLive.PlayerView.SetNavMeshAgentActive(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.ParticleSystem.Stop(/* … */);
        SuperVirtualLive.PlayerView.UpdateFootPrintType(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Transform.parent;
        if (x8 == 0) goto B20;
        if (w9 == 0) goto B23;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B24;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B10:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.Transform.SetParent(/* … */);

    B24:
        DG.Tweening.TweenExtensions.Kill(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x20 == 0) goto B20;
        UnityEngine.Transform.set_localPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x19 == 0) goto B20;
        TailCall(UnityEngine.Transform.set_localEulerAngles);

    B20:
        UnresolvedCall();
    }

    public void SetActiveObstacle(bool enabled)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Behaviour.set_enabled);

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

    public void SetCurrentArea(NavigationPropertyConst.AreaType areaType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        CallIndirect(x9);

    B4:
        SuperVirtualLive.PlayerView.SetOnPuddle(/* … */);
        SuperVirtualLive.PlayerView.UpdateJumpLoop(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        return;

    B7:
        UnresolvedCall();
    }

    public void SetFixedPosition(bool isFixed, Transform transform)
    {
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B7;
        if (x20 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B8;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Transform.rotation;
        if (x21 == 0) goto B8;
        UnityEngine.Transform.set_rotation(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void SetLeftPenlightColor(PenlightColorData colorData)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B4;
        Avatar.AudienceAvatar.ChangeLeftPenlightColor(/* … */);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void SetNavMeshAgentActive(bool isActive)
    {
        if (x8 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        _ = SuperVirtualLive.PlayerView.IsSitting;
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        if (x0 == 0) goto B19;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B4:
        if (w20 == 0) goto B12;
        if (x0 == 0) goto B19;
        UnityEngine.AI.NavMeshAgent.set_speed(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.AI.NavMeshAgent.set_angularSpeed(/* … */);
        if (x0 == 0) goto B19;
        goto B16;

    B9:
        return;

    B12:
        if (x0 == 0) goto B19;
        UnityEngine.AI.NavMeshAgent.set_speed(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.AI.NavMeshAgent.set_angularSpeed(/* … */);
        if (x0 == 0) goto B19;

    B16:
        UnityEngine.AI.NavMeshAgent.set_acceleration(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.AI.NavMeshAgent.set_radius(/* … */);
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.AI.NavMeshAgent.set_updateRotation);

    B19:
        UnresolvedCall();
    }

    public void SetNavMeshAgentSpeed(float speedWeight)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.AI.NavMeshAgent.set_speed);

    B5:
        UnresolvedCall();
    }

    private void SetOnPuddle(NavigationPropertyConst.AreaType preArea)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #7
        if (ArmCondition.NE) goto B7;

    B6:
        TailCall(Sekai.SuperVirtualLive.PlayerView.UpdateFootPrintType);

    B7:
        // cmp w20, #7
        if (ArmCondition.NE) goto B13;
        if (x8 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.position;
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B13;
        goto B6;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void SetRightPenlightColor(PenlightColorData colorData)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B4;
        Avatar.AudienceAvatar.ChangeRightPenlightColor(/* … */);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void SetSittingBench(int benchId)
    {
        // Generated implementations: 2, 280 bytes total.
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
        // cmp w8, w20
        if (ArmCondition.EQ) goto B12;
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        if (x21 == 0) goto B63;
        if ((w8 & (1UL << 0)) == 0) goto B92;
        if (w9 == 0) goto B93;

    B89:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 != 0) goto B94;

    B90:
        if (w9 == 0) goto B70;

    B68:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B12:
        // cmn w20, #1
        if (ArmCondition.NE) goto B109;
        _ = SuperVirtualLive.PlayerView.IsSitting;
        if ((w0 & (1UL << 0)) != 0) goto B109;
        if (x0 == 0) goto B63;
        TailJumpIndirect(x2);

    B92:
        UnresolvedCall();
        if (w9 != 0) goto B89;

    B93:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B90;

    B94:
        if (x8 == 0) goto B63;
        if (w9 != 0) goto B68;

    B70:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B12;

    B21:
        if (x8 == 0) goto B63;
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (x0 == 0) goto B63;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B25:
        if (x0 == 0) goto B63;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B28;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B28:
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        DG.Tweening.ShortcutExtensions.DOLocalJump(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        _ = SuperVirtualLive.PlayerView.IsSitting;
        if (w8 == 0) goto B41;
        if (w9 != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x21 == 0) goto B63;
        Avatar.AvatarBase.ChangeMotion(/* … */);
        SuperVirtualLive.PlayerView.UpdateFootStamp(/* … */);
        if (x21 == 0) goto B63;
        if ((w8 & (1UL << 0)) == 0) goto B102;
        if (w9 == 0) goto B103;

    B99:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B104;
        goto B63;

    B41:
        if (w9 != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x21 == 0) goto B63;
        Avatar.AvatarBase.ChangeMotion(/* … */);
        if (x0 == 0) goto B63;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B63;
        _ = UnityEngine.Transform.forward;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B101;
        UnresolvedCall();

    B101:
        goto B83;

    B102:
        UnresolvedCall();
        if (w9 != 0) goto B99;

    B103:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B63;

    B104:
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B63;
        if (x8 == 0) goto B63;
        // cmp w9, w20
        if (ArmCondition.LS) goto B64;
        if (x22 == 0) goto B63;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnityEngine.Quaternion.LookRotation(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        DG.Tweening.ShortcutExtensions.DORotate(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B108;
        UnresolvedCall();

    B108:

    B83:
        DG.Tweening.ShortcutExtensions.DOLocalRotate(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B63;
        UnresolvedCall();
        UnresolvedCall();

    B109:
        return;

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
    }

    public void SetSittingSlide(bool isSlide)
    {
        // Generated implementations: 2, 328 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B61;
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

    B61:
        if ((w8 & (1UL << 0)) != 0) goto B85;
        if (w20 == 0) goto B85;
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B85;
        if (x23 == 0) goto B59;
        if ((w8 & (1UL << 0)) == 0) goto B86;
        if (w8 == 0) goto B87;

    B82:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B88;

    B83:
        if (w8 == 0) goto B90;

    B84:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B85:
        return;

    B86:
        UnresolvedCall();
        if (w8 != 0) goto B82;

    B87:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B83;

    B88:
        if (x8 == 0) goto B59;
        if (w8 != 0) goto B84;

    B90:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B85;

    B18:
        if (x8 == 0) goto B59;
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        if (x0 == 0) goto B59;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B22:
        if (x0 == 0) goto B59;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x20 == 0) goto B59;
        Avatar.AvatarBase.ChangeMotion(/* … */);
        if (x0 == 0) goto B59;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B59;
        if ((w8 & (1UL << 0)) == 0) goto B96;
        if (w9 == 0) goto B97;

    B94:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B98;
        goto B59;

    B96:
        UnresolvedCall();
        if (w9 != 0) goto B94;

    B97:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B59;

    B98:
        if (x8 == 0) goto B59;
        if (x8 == 0) goto B59;
        if (x0 == 0) goto B59;
        _ = SuperVirtualLive.LobbySlide.Center;
        if ((w8 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();

    B72:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B73;
        goto B100;

    B73:
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:

    B100:
        if (x23 == 0) goto B59;
        if ((w8 & (1UL << 0)) == 0) goto B105;
        if (w8 == 0) goto B106;

    B103:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B107;
        goto B59;

    B105:
        UnresolvedCall();
        if (w8 != 0) goto B103;

    B106:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B59;

    B107:
        if (x8 == 0) goto B59;
        if (x8 == 0) goto B59;
        if (x8 == 0) goto B59;
        UnityEngine.Quaternion.LookRotation(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (w8 != 0) goto B109;
        UnresolvedCall();

    B109:
        DG.Tweening.DOTween.Sequence(/* … */);
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DORotate(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMoveY(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DORotate(/* … */);
        DG.Tweening.TweenSettingsExtensions.Insert(/* … */);
        DG.Tweening.ShortcutExtensions.DOLocalMoveY(/* … */);
        DG.Tweening.TweenSettingsExtensions.Insert(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.InsertCallback(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B59:
        UnresolvedCall();
    }

    public void SetSittingSwing(int swingId)
    {
        // Generated implementations: 3, 1624 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B89;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B89:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B87;
        UnresolvedCall();
        // cmp w8, w20
        if (ArmCondition.EQ) goto B14;
        if (x8 == 0) goto B87;
        if (x0 == 0) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B13;
        if (x20 == 0) goto B87;
        if ((w8 & (1UL << 0)) == 0) goto B114;
        if (w9 == 0) goto B115;

    B112:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 != 0) goto B116;

    B113:
        if (w9 == 0) goto B95;

    B94:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B23;

    B13:

    B14:
        // cmn w20, #1
        if (ArmCondition.NE) goto B84;
        _ = SuperVirtualLive.PlayerView.IsSitting;
        if ((w0 & (1UL << 0)) != 0) goto B84;
        if (x0 == 0) goto B87;
        TailJumpIndirect(x2);

    B114:
        UnresolvedCall();
        if (w9 != 0) goto B112;

    B115:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B113;

    B116:
        if (x8 == 0) goto B87;
        if (w9 != 0) goto B94;

    B95:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;

    B23:
        if (x8 == 0) goto B87;
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        if (x0 != 0) goto B28;
        goto B87;

    B27:
        if (x0 == 0) goto B87;

    B28:
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B87;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (x8 == 0) goto B87;
        if (x0 == 0) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B123;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B87;
        UnresolvedCall();
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x21 == 0) goto B87;
        Avatar.AvatarBase.ChangeMotion(/* … */);
        SuperVirtualLive.PlayerView.UpdateFootStamp(/* … */);
        if (x21 == 0) goto B87;
        if ((w8 & (1UL << 0)) == 0) goto B129;
        if (w9 == 0) goto B130;

    B121:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B131;
        goto B87;

    B123:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B87;
        UnresolvedCall();
        if (x21 == 0) goto B87;
        if ((w8 & (1UL << 0)) == 0) goto B133;
        if (w9 == 0) goto B134;

    B127:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B135;
        goto B87;

    B129:
        UnresolvedCall();
        if (w9 != 0) goto B121;

    B130:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B87;

    B131:
        if (x8 == 0) goto B87;
        if (x8 == 0) goto B87;
        if (x9 == 0) goto B87;
        if (x8 == 0) goto B87;
        // cmp w9, w10
        if (ArmCondition.HS) goto B88;
        UnresolvedCall();
        if (x0 == 0) goto B99;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B99:
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B87;
        _ = SuperVirtualLive.LobbySwing.SitPosition;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        if (x22 == 0) goto B87;
        _ = UnityEngine.Transform.localPosition;
        DG.Tweening.ShortcutExtensions.DOLocalJump(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if (x8 == 0) goto B87;
        UnityEngine.Quaternion.LookRotation(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        DG.Tweening.ShortcutExtensions.DORotate(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B102;
        UnresolvedCall();

    B102:
        DG.Tweening.ShortcutExtensions.DOLocalRotate(/* … */);
        DG.Tweening.TweenSettingsExtensions.Join(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        if (x8 != 0) goto B82;
        goto B87;

    B133:
        UnresolvedCall();
        if (w9 != 0) goto B127;

    B134:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B87;

    B135:
        if (x8 == 0) goto B87;
        if (x8 == 0) goto B87;
        if (x8 == 0) goto B87;
        // cmp w9, w10
        if (ArmCondition.HS) goto B88;
        UnresolvedCall();
        if (x0 == 0) goto B75;
        DG.Tweening.TweenExtensions.Complete(/* … */);

    B75:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x8 == 0) goto B87;
        // cmp w9, #1
        if (ArmCondition.NE) goto B80;
        if ((w8 & (1UL << 0)) != 0) goto B80;
        if (x0 == 0) goto B87;
        SuperVirtualLive.PlayerManager.IsExistSittingSwingOtherPlayer(/* … */);
        if (w0 == 0) goto B85;

    B80:
        if (x22 == 0) goto B87;
        CallIndirect(x8);
        if (x8 == 0) goto B87;

    B82:
        if (x0 == 0) goto B87;
        UnresolvedCall();
        UnresolvedCall();

    B84:
        return;

    B85:
        if (x0 == 0) goto B87;
        SuperVirtualLive.LobbySwing.StopSwing(/* … */);
        if (x8 != 0) goto B82;

    B87:
        UnresolvedCall();

    B88:
        UnresolvedCall();
    }

    public void SetVisible(bool isVisible, bool isSettingShowName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B19;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B16;
        Avatar.AvatarBase.SetVisible(/* … */);
        if (w19 == 0) goto B9;
        if (w21 == 0) goto B9;
        if (x8 == 0) goto B19;

    B9:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B16;
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B16:
        return;

    B17:
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.Collider.set_enabled);

    B19:
        UnresolvedCall();
    }

    public void Setup(AudienceAvatarInfo modelInfo, NetworkView networkView, PlayerManager manager)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        if (x24 == 0) goto B17;
        CP.Realtime.NetworkTransformView.set_SyncInterval(/* … */);
        if (x0 == 0) goto B17;
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B9;
        CP.Realtime.NetworkTransformView.set_SyncInterval(/* … */);

    B9:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B17;
        _ = CP.Realtime.NetworkView.OwnerUserId;
        System.String.Concat(/* … */);
        if (x23 == 0) goto B17;
        UnityEngine.Object.set_name(/* … */);
        if (x20 == 0) goto B17;
        _ = Avatar.AvatarInfoBase.NickName;
        if (x21 == 0) goto B17;
        // cmp x0, #0
        UnityEngine.TextMesh.set_text(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.position;
        SuperVirtualLive.PlayerView.Activate(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public void Setup(AudienceAvatarInfo modelInfo, PlayerManager manager)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B9;
        System.String.Concat(/* … */);
        if (x22 == 0) goto B9;
        UnityEngine.Object.set_name(/* … */);
        _ = Avatar.AvatarInfoBase.NickName;
        if (x22 == 0) goto B9;
        // cmp x0, #0
        UnityEngine.TextMesh.set_text(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Transform.position;
        TailCall(Sekai.SuperVirtualLive.PlayerView.Activate);

    B9:
        UnresolvedCall();
    }

    public void StartJumpMode(float maxHeight, float powerMin, float powerMax, float gravity, bool isInfinite, bool isShared, bool doInitialJump = true)
    {
        if (x8 == 0) goto B11;
        if (x23 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();

    B82:
        if (w21 == 0) goto B18;
        goto B83;

    B18:

    B83:
        if (w20 == 0) goto B85;
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B67;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B11;
        _ = ApplicationLocalSettings.VirtualLiveAutoAction;
        if (w0 == 0) goto B85;
        if (x20 == 0) goto B11;
        if (w8 == 0) goto B85;
        if ((w8 & (1UL << 0)) != 0) goto B62;
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B85;

    B62:
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();

    B64:
        // cmp w8, #1
        if (ArmCondition.NE) goto B75;
        if ((w9 & (1UL << 0)) == 0) goto B76;
        goto B78;

    B67:
        UnityEngine.Random.Range(/* … */);
        if (x20 == 0) goto B11;
        if (w8 == 0) goto B85;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B85;

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        // cmp w8, #1
        if (ArmCondition.NE) goto B71;
        if ((w9 & (1UL << 0)) == 0) goto B72;
        goto B74;

    B71:
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B72:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B74:
        goto B47;

    B46:

    B47:
        // fcmp s8, s1
        // fcmp s8, #0.0
        goto B52;

    B75:
        if ((w8 & (1UL << 0)) != 0) goto B50;

    B76:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B78:
        goto B51;

    B50:

    B51:

    B52:

    B85:
        return;

    B11:
        UnresolvedCall();
    }

    private void StopFloat()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        DG.Tweening.TweenExtensions.Kill(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        DG.Tweening.ShortcutExtensions.DOLocalMoveY(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);
    }

    public void SwingPenlights()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B9;
        // cmp w8, #0
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Avatar.AvatarConfig.GetGestureMotion(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.Avatar.AvatarBase.GestureMotion);

    B8:
        return;

    B9:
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

    public void UpdateArea()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        SuperVirtualLive.PlayerView.UpdatePianoArea(/* … */);
        SuperVirtualLive.PlayerView.UpdatePuddleArea(/* … */);
        if (x8 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B16;
        UnityEngine.AI.NavMeshAgent.Raycast(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        _ = UnityEngine.AI.NavMeshHit.mask;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        SuperVirtualLive.NavigationPropertyConst.GetAreaType(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w20
        if (ArmCondition.EQ) goto B15;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public UniTask UpdateAvatar(AvatarData data)
    {
        // Async MoveNext: 1076 bytes, 74 blocks, 30 conditional branches.
        // Async call: Sekai.Avatar.AudienceAvatar.UpdateAvatarAsync x1
        // Async call: Sekai.Core.VirtualLive.AvatarCameraRoot.set_HeightRoot x1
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

    public void UpdateBench()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B53;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B53;

    B6:
        if (x0 == 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        if (x8 == 0) goto B53;
        // cmp w9, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B9;
        if (x20 == 0) goto B53;
        if ((w8 & (1UL << 0)) == 0) goto B71;
        if (w9 == 0) goto B72;

    B69:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B73;
        goto B53;

    B71:
        UnresolvedCall();
        if (w9 != 0) goto B69;

    B72:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B53;

    B73:
        if (x8 == 0) goto B53;
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B53;
        _ = UnityEngine.Transform.forward;
        if (x22 == 0) goto B53;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        goto B30;

    B28:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.LE) goto B50;

    B29:
        // cmp x20, x8
        if (ArmCondition.GE) goto B9;

    B30:
        if (x0 == 0) goto B53;
        SuperVirtualLive.PlayerManager.IsExistSittingBenchOtherPlayer(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        // cmp x20, x8
        if (ArmCondition.HS) goto B54;
        if (x28 == 0) goto B53;
        // fcmp s0, s1
        if (ArmCondition.GT) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        // fcmp s3, s4
        if (ArmCondition.MI) goto B63;
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        // fcmp s0, s1
        if (ArmCondition.GT) goto B29;

    B63:
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        // fcmp s0, s1
        if (ArmCondition.MI) goto B50;
        // fcmp s0, s1
        // fcmp s0, s2
        if (w8 != 0) goto B28;
        UnresolvedCall();
        goto B28;

    B50:
        if (x8 == 0) goto B53;
        if (x0 == 0) goto B53;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B9:
        return;

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
    }

    public void UpdateCameraRootSettings()
    {
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B3;
        _ = ApplicationLocalSettings.StreamingLiveCameraShake;
        if (x19 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void UpdateFloat()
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
        if (x8 == 0) goto B68;
        if (x0 == 0) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B111;
        if (x20 == 0) goto B68;
        if ((w8 & (1UL << 0)) == 0) goto B88;
        if (w9 == 0) goto B89;

    B86:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 != 0) goto B90;

    B87:
        if (w9 == 0) goto B73;

    B72:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        goto B111;

    B88:
        UnresolvedCall();
        if (w9 != 0) goto B86;

    B89:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B87;

    B90:
        if (x8 == 0) goto B68;
        if (w9 != 0) goto B72;

    B73:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B111;

    B17:
        if (x8 == 0) goto B68;
        if (x0 == 0) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #7
        if (ArmCondition.NE) goto B46;
        if (x20 == 0) goto B68;
        if ((w8 & (1UL << 0)) == 0) goto B97;
        if (w9 == 0) goto B98;

    B95:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B99;
        goto B68;

    B97:
        UnresolvedCall();
        if (w9 != 0) goto B95;

    B98:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B68;

    B99:
        if (x8 == 0) goto B68;
        if (x8 == 0) goto B68;
        // cmp w8, #1
        if (ArmCondition.NE) goto B46;
        if (x0 == 0) goto B68;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B68;
        if ((w8 & (1UL << 0)) == 0) goto B106;
        if (w9 == 0) goto B107;

    B104:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B108;
        goto B68;

    B106:
        UnresolvedCall();
        if (w9 != 0) goto B104;

    B107:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B68;

    B108:
        if (x8 == 0) goto B68;
        if (x8 == 0) goto B68;
        if (x20 == 0) goto B68;
        // cmp w8, #1
        if (ArmCondition.LT) goto B46;

    B43:
        if (x0 == 0) goto B68;
        SuperVirtualLive.LobbyFloatPoint.IsOn(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B80;
        // cmp w21, w8
        if (ArmCondition.LT) goto B43;

    B46:
        if (w8 == 0) goto B111;
        TailCall(Sekai.SuperVirtualLive.PlayerView.StopFloat);

    B80:
        if ((w8 & (1UL << 0)) != 0) goto B111;
        if (x8 == 0) goto B68;
        if (x0 == 0) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        // cmp x20, x8
        if (ArmCondition.EQ) goto B59;
        if (x8 == 0) goto B68;
        if (x0 == 0) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        // cmp x20, x8
        if (ArmCondition.NE) goto B66;

    B59:
        if (x8 == 0) goto B68;
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        if (x20 == 0) goto B68;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        if (x8 == 0) goto B68;
        if (x0 == 0) goto B68;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B66:
        SuperVirtualLive.PlayerView.UpdateFootStamp(/* … */);
        SuperVirtualLive.PlayerView.PlayFloat(/* … */);

    B111:
        return;

    B68:
        UnresolvedCall();
    }

    private void UpdateFootPrintType(PlayerView.FootPrintType footPrintType)
    {
        // cmp w1, #1
        if (ArmCondition.EQ) goto B10;
        if (w1 != 0) goto B18;
        if (x0 == 0) goto B19;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B19;
        UnityEngine.ParticleSystem.Play(/* … */);

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if (w0 == 0) goto B18;
        if (x0 != 0) goto B17;
        goto B19;

    B10:
        if (x0 == 0) goto B19;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if (w0 == 0) goto B14;
        if (x0 == 0) goto B19;
        UnityEngine.ParticleSystem.Play(/* … */);

    B14:
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if (w0 == 0) goto B18;
        if (x0 == 0) goto B19;

    B17:
        TailCall(UnityEngine.ParticleSystem.Stop);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public void UpdateFootStamp(bool isEmit)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B8;
        if (w19 == 0) goto B9;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.ParticleSystem.Play);

    B8:
        return;

    B9:
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.ParticleSystem.Stop);

    B11:
        UnresolvedCall();
    }

    private void UpdateJumpLoop()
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
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #8
        // cmp w9, w10
        if (ArmCondition.EQ) goto B33;
        // cmp w8, #8
        if (ArmCondition.NE) goto B24;
        if (x20 == 0) goto B33;
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B33;
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B33;
        if (w8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B10:
        if (w8 == 0) goto B36;

    B42:
        // cmp w21, #2
        // cmp w21, #1
        SuperVirtualLive.PlayerView.StartJumpMode(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B37;
        UnresolvedCall();
        if (x8 == 0) goto B37;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x20 == 0) goto B37;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        SuperVirtualLive.PlayerView.UpdateFootStamp(/* … */);
        if (x8 == 0) goto B37;
        // cmp w9, #2
        if (ArmCondition.NE) goto B30;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        goto B27;

    B24:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B37;
        TailCall(Unresolved);

    B26:

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B37;
        SoundManager.PlayVirtualLive3DSE(/* … */);

    B30:
        if (x8 == 0) goto B37;
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        CP.NativePlugin.Haptic.Light(/* … */);

    B33:
        return;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B42;

    B36:
        UnresolvedCall();
        goto B42;

    B37:
        UnresolvedCall();
    }

    public void UpdateNameLabel(bool isShowName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #3
        if (ArmCondition.NE) goto B25;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (w20 == 0) goto B9;
        if (x8 == 0) goto B26;
        goto B10;

    B9:

    B10:
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B25;
        if (x8 == 0) goto B26;
        System.Int64.TryParse(/* … */);
        if (x0 == 0) goto B20;
        FriendUtility.GetApprovalStatusTypeOf(/* … */);
        // cmp w0, #2
        if (ArmCondition.NE) goto B20;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        goto B23;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:

    B23:
        ColorUtility.Create(/* … */);
        if (x19 == 0) goto B26;
        UnityEngine.TextMesh.set_color(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
    }

    private void UpdatePianoArea()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #9
        if (ArmCondition.NE) goto B19;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        if (w8 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnityEngine.Physics.Raycast(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        _ = UnityEngine.RaycastHit.collider;
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        if (x20 == 0) goto B37;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B29;

    B51:
        UnresolvedCall();

    B28:
        return;

    B19:
        TailCall(Unresolved);

    B29:
        if (x20 == 0) goto B37;
        UnresolvedCall();
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        if (x8 == 0) goto B35;
        goto B36;

    B35:

    B36:
        _ = UnityEngine.RaycastHit.point;
        SuperVirtualLive.LobbyPianoKey.Play(/* … */);
        goto B28;

    B37:
        UnresolvedCall();
    }

    public void UpdatePlayableAnimationLevel(Vector3 basePosition)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Avatar.AudienceAvatar.UpdatePlayableAnimatorLevel);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void UpdatePlayerNameText()
    {
        if (x0 == 0) goto B4;
        _ = Avatar.AvatarInfoBase.NickName;
        if (x0 == 0) goto B4;
        UnityEngine.TextMesh.set_text(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.SuperVirtualLive.LobbyPlayerHUD.UpdatePlayerNameText);

    B4:
        UnresolvedCall();
    }

    public void UpdatePlayerPlace(PlayerPropertyConst.Place place)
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
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B81:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B81;

    B6:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B37;
        // cmp w20, #3
        if (ArmCondition.EQ) goto B84;
        // cmp w20, #4
        if (ArmCondition.NE) goto B81;
        if (x0 == 0) goto B79;
        UnityEngine.Collider.set_enabled(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        Avatar.AudienceAvatar.SetPenlightReflection(/* … */);
        if (x8 == 0) goto B79;
        // cmp w8, #1
        if (ArmCondition.NE) goto B27;
        if (x0 == 0) goto B79;
        Avatar.AudienceAvatar.DestroyFirstPersonMode(/* … */);
        if (x8 == 0) goto B79;
        if (x0 == 0) goto B79;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        if (x8 == 0) goto B79;
        if (x0 == 0) goto B79;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        if (x8 == 0) goto B79;
        if (x0 == 0) goto B79;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        if (x8 == 0) goto B79;
        if (x0 == 0) goto B79;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B79;
        if (x0 == 0) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B79;
        if (x8 == 0) goto B79;
        if (x20 == 0) goto B79;
        MasterDataManager.GetMasterPenlightColor(/* … */);
        UnresolvedCall();
        CallConstructor<MasterPenlightColorModel>(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CallConstructor<Core.VirtualLive.PenlightColorData>(/* … */);
        if (x0 == 0) goto B79;
        Avatar.AudienceAvatar.ChangeLeftPenlightColor(/* … */);
        if (x0 == 0) goto B79;
        Avatar.AudienceAvatar.ChangeRightPenlightColor(/* … */);
        SuperVirtualLive.PlayerView.ResetLobbyAction(/* … */);
        return;

    B84:
        if (x0 == 0) goto B79;
        UnityEngine.Collider.set_enabled(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        Avatar.AudienceAvatar.SetPenlightReflection(/* … */);
        if (x8 == 0) goto B79;
        // cmp w8, #1
        if (ArmCondition.NE) goto B59;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.ChangeLayer(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B79;
        if (x20 == 0) goto B79;
        Avatar.AudienceAvatar.SetupFirstPersonMode(/* … */);
        return;

    B37:
        if (x8 == 0) goto B79;
        if (x0 == 0) goto B79;
        UnityEngine.Collider.set_enabled(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B79;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B79;
        Avatar.AudienceAvatar.SetPenlightReflection(/* … */);
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        CP.GameObjectUtility.ChangeLayer(/* … */);
        if (x8 == 0) goto B79;
        // cmp w8, #1
        if (ArmCondition.NE) goto B63;
        TailCall(Sekai.SuperVirtualLive.PlayerView.SetNavMeshAgentActive);

    B59:
        if ((w8 & (1UL << 0)) == 0) goto B67;
        if (w8 == 0) goto B68;

    B61:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B69;
        goto B71;

    B63:
        if ((w8 & (1UL << 0)) == 0) goto B100;
        if (w9 == 0) goto B101;

    B96:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B81;
        goto B77;

    B67:
        UnresolvedCall();
        if (w8 != 0) goto B61;

    B68:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B71;

    B69:
        if (x0 == 0) goto B79;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B71:
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B99;
        UnresolvedCall();

    B99:
        TailCall(CP.GameObjectUtility.ChangeLayer);

    B100:
        UnresolvedCall();
        if (w9 != 0) goto B96;

    B101:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B81;

    B77:
        if (x0 == 0) goto B79;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B79:
        UnresolvedCall();
    }

    private void UpdatePuddleArea()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #7
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Transform.position;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B11;
        _ = UnityEngine.Time.deltaTime;
        if (w8 == 0) goto B12;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B13;

    B11:
        return;

    B12:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.MI) goto B11;

    B13:
        TailCall(Sekai.SuperVirtualLive.PlayerView.PlayRipple);

    B14:
        UnresolvedCall();
    }

    public void UpdateSlide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B44;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B44;
        if (x8 == 0) goto B25;
        // cmp w9, #1
        if (ArmCondition.NE) goto B44;
        if (x0 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B44;
        if (x20 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B40;
        if (w9 == 0) goto B41;

    B38:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B42;
        goto B25;

    B40:
        UnresolvedCall();
        if (w9 != 0) goto B38;

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B42:
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        SuperVirtualLive.LobbySlide.CanPlay(/* … */);
        if (w0 == 0) goto B44;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);

    B44:
        return;

    B25:
        UnresolvedCall();
    }

    public void UpdateSwing()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B30;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B30;

    B6:
        if (x0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B35;

    B8:
        return;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if (x8 == 0) goto B30;
        // cmp w9, #1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B30;
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B8;
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B30;
        _ = SuperVirtualLive.PlayerManager.LobbyFieldView;
        if (x0 == 0) goto B30;
        if (x21 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        goto B22;

    B21:
        // cmp x20, x8
        if (ArmCondition.GE) goto B8;

    B22:
        if (x0 == 0) goto B30;
        SuperVirtualLive.PlayerManager.IsExistSittingSwingOtherPlayer(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        // cmp x20, x8
        if (ArmCondition.HS) goto B31;
        if (x0 == 0) goto B30;
        SuperVirtualLive.LobbySwing.CanSit(/* … */);
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

    public void UpdateView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        _ = SuperVirtualLive.PlayerView.IsSitting;
        if ((w0 & (1UL << 0)) == 0) goto B29;
        goto B11;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        if (x0 == 0) goto B27;
        Avatar.AudienceAvatar.UpdatePenlightReflectionParam(/* … */);
        _ = SuperVirtualLive.PlayerView.IsSitting;
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        if (x0 == 0) goto B14;
        DG.Tweening.TweenExtensions.IsPlaying(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B14:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.localPosition;
        if (x0 == 0) goto B27;
        SuperVirtualLive.PlayerView.PlayerJumpSimulator.UpdateJump(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        if (w9 == 0) goto B34;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B11;

    B34:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B21:
        _ = SuperVirtualLive.PlayerView.IsFixedPosition;
        if (w0 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B27;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.rotation;
        if (x20 == 0) goto B27;
        TailCall(UnityEngine.Transform.set_rotation);

    B11:
        return;

    B27:
        UnresolvedCall();
    }

    public AudienceAvatar get_Avatar()
    {
        return Result();
    }

    public Transform get_AvatarRoot()
    {
        return Result();
    }

    public AvatarCameraRoot get_CameraRoot()
    {
        return Result();
    }

    public Collider get_GestureCollider()
    {
        return Result();
    }

    public EventSystemGestureHandler get_GestureHandler()
    {
        return Result();
    }

    public LobbyPlayerHUD get_Hud()
    {
        return Result();
    }

    public bool get_IsFixedPosition()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B5:
        if (w8 == 0) goto B22;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B13:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Behaviour.enabled;
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B22:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();
    }

    public bool get_IsFloating()
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        if (x0 == 0) goto B4;
        TailCall(DG.Tweening.TweenExtensions.IsPlaying);

    B4:
        return Result();
    }

    public bool get_IsGround()
    {
        if (x8 == 0) goto B6;
        // fcmp s0, #0.0
        if (ArmCondition.NE) goto B6;
        // fcmp s0, #0.0
        return Result();

    B6:
        return Result();
    }

    public bool get_IsJumpLoop()
    {
        return Result();
    }

    public bool get_IsSitting()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B18;

    B6:
        if (x0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 31)) != 0) goto B15;

    B20:
        return Result();

    B15:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B18:
        UnresolvedCall();
    }

    public bool get_IsSittingAction()
    {
        return Result();
    }

    public bool get_IsSittingBench()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsSittingSwing()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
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

    public AudienceAvatarInfo get_ModelInfo()
    {
        return Result();
    }

    public float get_MoveSpeedWeight()
    {
        return Result();
    }

    public NavMeshAgent get_NavMeshAgent()
    {
        return Result();
    }

    public Action<PlayerView> get_OnClick()
    {
        return Result();
    }

    public Action<AudienceAvatar> get_OnUpdateAvatar()
    {
        return Result();
    }

    public Transform get_Transform()
    {
        return Result();
    }

    public NetworkTransformView get_TransformView()
    {
        return Result();
    }

    private void set_Avatar(AudienceAvatar value)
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

    private void set_GestureCollider(Collider value)
    {
        TailCall(Unresolved);
    }

    public void set_Hud(LobbyPlayerHUD value)
    {
        TailCall(Unresolved);
    }

    private void set_IsJumpLoop(bool value)
    {
        return;
    }

    private void set_IsSittingAction(bool value)
    {
        return;
    }

    private void set_ModelInfo(AudienceAvatarInfo value)
    {
        TailCall(Unresolved);
    }

    private void set_MoveSpeedWeight(float value)
    {
        return;
    }

    public void set_OnClick(Action<PlayerView> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnUpdateAvatar(Action<AudienceAvatar> value)
    {
        TailCall(Unresolved);
    }

    private void set_Transform(Transform value)
    {
        TailCall(Unresolved);
    }

    private void set_TransformView(NetworkTransformView value)
    {
        TailCall(Unresolved);
    }

}
