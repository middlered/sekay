// Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState
namespace Sekai.Mysekai;

class PlayerAvatarUseTimelineFixtureState
{
    public PlayerAvatarUseTimelineFixtureState(PlayerAvatarPresenter presenter, PlayerStateActionData data)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag);

    B2:
        UnresolvedCall();
    }

    private UniTask AutoMoveTargetAsync(FixtureAttachPoint actionPoint, CancellationToken ct)
    {
        // Async MoveNext: 3232 bytes, 222 blocks, 92 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.CalcVelocity x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.get_PlayerNavMeshAgent x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.SetNavMeshAgentActive x1
        // Async call: System.Exception..ctor x3
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.AI.NavMesh.SamplePosition x1
        // Async call: UnityEngine.AI.NavMeshAgent.SetDestination x2
        // Async call: UnityEngine.AI.NavMeshAgent.get_isOnNavMesh x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_velocity x2
        // Async call: UnityEngine.AI.NavMeshAgent.set_velocity x1
        // Async call: UnityEngine.AI.NavMeshHit.get_position x1
        // Async call: UnityEngine.Component.get_transform x6
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Async call: UnityEngine.Quaternion.Internal_FromEulerRad x1
        // Async call: UnityEngine.Quaternion.Internal_MakePositive x1
        // Async call: UnityEngine.Quaternion.Internal_ToEulerRad x1
        // Async call: UnityEngine.Quaternion.LookRotation x1
        // Async call: UnityEngine.Quaternion.Slerp x1
        // Async call: UnityEngine.Time.get_deltaTime x2
        // Async call: UnityEngine.Transform.get_position x3
        // Async call: UnityEngine.Transform.get_rotation x2
        // Async call: UnityEngine.Transform.set_rotation x2
        // Generated implementations: 2, 3244 bytes total.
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

    private Vector3 CalcVelocity(Vector3 position)
    {
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = UnityEngine.AI.NavMeshAgent.steeringTarget;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B9;
        goto B12;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:

    B12:
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = UnityEngine.AI.NavMeshAgent.speed;
        // fcmp s11, s0
        return Result();

    B16:
        UnresolvedCall();
    }

    private void ChangeFixtureTimelineLoopFlag(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    public void ChangeFixtureTimelineLoopFlag()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    private UniTask ChangeFixtureTimelineLoopFlagAsync()
    {
        // Async MoveNext: 2128 bytes, 140 blocks, 59 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_UserId x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.get_IsMine x1
        // Async call: Sekai.Mysekai.Timeline.PlayerFixtureTimelineView.ChangeLoopFlag x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Generated implementations: 4, 2168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ChangeStateIdle()
    {
        if (x0 == 0) goto B5;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        Mysekai.PlayerAvatarStateMachine.ChangeStatus(/* … */);
        return;

    B4:
        UnresolvedCall();
        goto B14;

    B5:
        UnresolvedCall();
        goto B14;
        goto B7;

    B7:
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B13;
        UnresolvedCall();
        if (x19 == 0) goto B15;
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        UnresolvedCall();

    B14:

    B15:
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask<bool> CheckLastUseTimelineFixtureRequest()
    {
        // Async MoveNext: 2576 bytes, 157 blocks, 49 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x2
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x2
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_UserId x2
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.get_IsMine x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.<>c__DisplayClass53_0..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Concat x1
        // Async call: System.String.op_Equality x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 3, 2908 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    public override void Dispose()
    {
        TailCall(Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.PlayFixtureTimelineFinally);
    }

    private void DisposeSound()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        SoundManager.UnloadSoundBundleRefCount(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B17;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);
        goto B18;

    B17:

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private FixturePlayerActionLocateData GetFixtureActionLocateData(FixtureController fixture)
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.position;
        if (x19 == 0) goto B5;
        _ = Mysekai.FixtureController.UId;
        TailCall(Sekai.Mysekai.FixtureController.GetNearestPlayerLocatorIndex);

    B5:
        UnresolvedCall();
    }

    public override void Initialize()
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (w8 == 0) goto B4;
        TailCall(Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.Setup);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private bool IsPositionUnchangedTimeOut()
    {
        // fcmp s0, s1
        return Result();
    }

    private void LoadSound()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        SoundManager.LoadSoundBundleRefCount(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
        goto B18;
        goto B18;
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask MoveEndPoint(Transform avatarTransform)
    {
        // Async MoveNext: 964 bytes, 46 blocks, 16 conditional branches.
        // Async call: Sekai.Mysekai.MoveUtility.NoUseNavmeshMoveAsync x1
        // Async call: System.Exception..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: UnityEngine.AI.NavMesh.SamplePosition x1
        // Async call: UnityEngine.AI.NavMeshHit.get_position x1
        // Generated implementations: 2, 976 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask NoUseNavmeshMoveLerpAsync(FixtureAttachPoint actionPoint, CancellationToken ct)
    {
        // Async MoveNext: 1220 bytes, 69 blocks, 24 conditional branches.
        // Async call: Sekai.Mysekai.MoveUtility.NoUseNavmeshMoveLerpAsync x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.GetViewTransform x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_DefaultMoveSpeed x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_Position x1
        // Async call: System.Exception..ctor x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Transform.get_position x2
        // Generated implementations: 2, 1232 bytes total.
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

    private UniTask PlayFixtureTimelineAsync()
    {
        // Async MoveNext: 2052 bytes, 135 blocks, 63 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.MasterDataManager.GetMasterFixture x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_UserId x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.SetupAndPlayTimelineAsync x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.get_IsMine x1
        // Async call: System.Exception..ctor x1
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 2064 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PlayFixtureTimelineFinally()
    {
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B50:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        Mysekai.PlayerAvatarUseTimelineFixtureState.DisposeSound(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        if (x8 == 0) goto B56;
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        AssetBundleUtility.UnloadAssetBundle(/* … */);
        UnresolvedCall();

    B56:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        if (x20 == 0) goto B45;
        if (x8 == 0) goto B45;
        Mysekai.PlayerAvatarView.PlayAnimation(/* … */);
        if (x0 == 0) goto B45;
        Mysekai.PlayerStateActionData.SetTargetUniqueID(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        goto B19;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B15:
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B19:
        if (x0 == 0) goto B45;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        Mysekai.MysekaiUtility.EnableJoyStick(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B25;

    B25:
        if (w8 == 0) goto B28;
        if (x0 == 0) goto B28;
        Mysekai.Timeline.PlayerFixtureTimelineView.ChangeLoopFlag(/* … */);

    B28:
        if (x0 == 0) goto B30;
        Mysekai.Timeline.PlayerFixtureTimelineView.Dispose(/* … */);

    B30:
        if (x0 == 0) goto B34;
        Mysekai.FixtureController.SetActionSlotFromLocateIndex(/* … */);
        if (x0 == 0) goto B37;
        Mysekai.FixtureController.SetPlayerActionPointUsingState(/* … */);

    B33:
        UnresolvedCall();

    B34:
        if (w8 == 0) goto B36;
        TailCall(Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.RetryFixtureTimeline);

    B36:
        return;

    B37:
        UnresolvedCall();
        goto B47;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B46;
        UnresolvedCall();
        if (x21 == 0) goto B45;
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        CP.LogUtility.LogError(/* … */);
        goto B33;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask PlayerAvatarUseTimelineFixtureEnd()
    {
        // Async MoveNext: 2020 bytes, 114 blocks, 43 conditional branches.
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.GetViewTransform x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.SetParent x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.TryMoveEndPoint x1
        // Async call: Sekai.Mysekai.Timeline.PlayerFixtureTimelineView.WaitPlayEndForPlayer x1
        // Async call: System.Exception..ctor x1
        // Async call: System.OperationCanceledException..ctor x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.AI.NavMesh.SamplePosition x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 2, 2032 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ResetTimePositionUnchanged()
    {
        return;
    }

    public UniTask RestorePlayerAvatarUseTimelineFixtureState()
    {
        // Async MoveNext: 1676 bytes, 100 blocks, 45 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x2
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.RetryFixtureTimeline x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Generated implementations: 4, 1752 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void RetryFixtureTimeline()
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        Mysekai.AvatarDataStore.FindPlayer(/* … */);
        if (x0 == 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        _ = CP.Realtime.MultiplayCore<object>.IsConnected;
        if (w0 == 0) goto B32;
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        if (x0 == 0) goto B33;
        _ = CP.Realtime.Room.MyPlayer;
        if (x0 == 0) goto B33;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B33;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x9);
        if (x23 == 0) goto B32;
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        Mysekai.MysekaiUniqueID.Build(/* … */);
        if (x24 == 0) goto B33;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B30;
        Mysekai.FixtureController.SetActionSlotFromLocateIndex(/* … */);
        Mysekai.FixtureController.SetPlayerActionPointUsingState(/* … */);

    B30:
        if (x0 == 0) goto B33;
        Mysekai.PlayerAvatarStateMachine.ChangeStatus(/* … */);
        Mysekai.PlayerAvatarPresenter.ChangeStateUseTimelineFixture(/* … */);

    B32:
        return;

    B33:
        UnresolvedCall();
    }

    private void SetEnableNavMeshAgent(bool state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B12:
        UnresolvedCall();
    }

    private void SetStartLocPosition(FixtureAttachPoint actionPoint)
    {
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.parent;
        UnresolvedCall();
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x22 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.PlayerAvatarView.SetParent(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.rotation;
        if (x19 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Transform.set_rotation);

    B15:
        UnresolvedCall();
    }

    private void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B15;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B15;

    B8:
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        Mysekai.PlayerAvatarView.SetNavMeshAgentActive(/* … */);
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnityEngine.AI.NavMeshAgent.SetDestination(/* … */);

    B15:
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B19:
        UnresolvedCall();
        goto B31;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B30;
        UnresolvedCall();
        if (x20 == 0) goto B29;
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);
        if (x0 == 0) goto B29;
        Mysekai.PlayerAvatarPresenter.ChangeState(/* … */);
        return;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask SetupAndPlayTimelineAsync()
    {
        // Async MoveNext: 3908 bytes, 249 blocks, 101 conditional branches.
        // Async call: Sekai.Mysekai.FixtureController.SetActionSlotFromLocateIndex x1
        // Async call: Sekai.Mysekai.FixtureController.SetPlayerActionPointUsingState x1
        // Async call: Sekai.Mysekai.FixtureController.get_ActionPoints x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeAnimation x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.AutoMoveTargetAsync x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.NoUseNavmeshMoveLerpAsync x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.SetEnableNavMeshAgent x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.SetStartLocPosition x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.SetupPlayFixtureTimelineAsync x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.TimelineExtractFixtureName x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.WaitMoveAsync x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.get_IsMine x1
        // Async call: Sekai.Mysekai.Timeline.PlayerFixtureTimelineView.PlayForPlayer x1
        // Async call: System.Exception..ctor x1
        // Async call: System.String.Concat x3
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Quaternion.Internal_MakePositive x1
        // Async call: UnityEngine.Quaternion.Internal_ToEulerRad x1
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.get_rotation x1
        // Generated implementations: 2, 3920 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetupMulti(FixtureController targetFixture, FixturePlayerActionLocateData payloadLocateData)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B3;
        _ = Mysekai.FixtureController.UId;
        if (x21 == 0) goto B3;
        Mysekai.PlayerStateActionData.SetTargetUniqueID(/* … */);
        TailCall(Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.Setup);

    B3:
        UnresolvedCall();
    }

    private UniTask SetupPlayFixtureTimelineAsync(string timelineAssetBundleName, string timelineFileName, CancellationToken ct)
    {
        // Async MoveNext: 1860 bytes, 99 blocks, 31 conditional branches.
        // Async call: CP.GameObjectUtility.Instantiate x1
        // Async call: Sekai.AssetBundleUtility.LoadOrDownloadAsync x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.LoadSound x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.UnloadExistingAssetBundle x2
        // Async call: Sekai.Mysekai.Timeline.PlayerFixtureTimelineView.BindFixture x1
        // Async call: Sekai.Mysekai.Timeline.PlayerFixtureTimelineView.BindPlayer x1
        // Async call: Sekai.Mysekai.Timeline.PlayerFixtureTimelineView.CollectSeBundle x1
        // Async call: Sekai.Mysekai.Timeline.PlayerFixtureTimelineView.Setup x1
        // Async call: System.Exception..ctor x2
        // Async call: System.String.Concat x2
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: UnityEngine.GameObject.TryGetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1872 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static string TimelineExtractFixtureName(string fixtureTimelineAssetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B9;
        if (x19 == 0) goto B10;
        System.String.IndexOf(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B9;
        System.String.IndexOf(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B9;
        System.String.IndexOf(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B9;
        System.String.IndexOf(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B9;
        TailCall(System.String.Substring);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private UniTask TryMoveEndPoint(NavMeshHit hitPos, Transform avatarTransform)
    {
        // Async MoveNext: 1880 bytes, 124 blocks, 52 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions.DORotate x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeAnimation x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.GetViewTransform x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_IsMine x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.MoveEndPoint x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.WaitMoveAsync x1
        // Async call: UnityEngine.AI.NavMeshHit.get_position x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 2, 1892 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask TryPlayFixtureTimelineAsync(MysekaiUniqueID uniqueID)
    {
        // Async MoveNext: 3292 bytes, 203 blocks, 77 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.FixtureController.IsUsingActionSlotFromLocateIndex x1
        // Async call: Sekai.Mysekai.FixtureManager.GetFixture x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.ChangeStateIdle x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.CheckLastUseTimelineFixtureRequest x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.GetFixtureActionLocateData x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.PlayFixtureTimelineAsync x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.PlayFixtureTimelineFinally x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.PlayerAvatarUseTimelineFixtureEnd x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.get_IsMine x1
        // Async call: System.Exception..ctor x5
        // Async call: System.String.Format x4
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: System.ValueType.Equals x1
        // Generated implementations: 2, 3304 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UnloadExistingAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleUtility.UnloadAssetBundle(/* … */);
        TailCall(Unresolved);

    B6:
        return;
    }

    public override void UpdateState()
    {
        return;
    }

    private void UpdateTimePositionUnchanged()
    {
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        if (w8 == 0) goto B8;
        if (w8 == 0) goto B9;

    B5:
        // fcmp s1, s2
        if (ArmCondition.PL) goto B7;
        _ = UnityEngine.Time.deltaTime;

    B7:
        return;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B9:
        UnresolvedCall();
        goto B5;

    B10:
        UnresolvedCall();
    }

    private UniTask WaitMoveAsync()
    {
        // Async MoveNext: 1324 bytes, 79 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_Position x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask WaitMoveAsync(FixtureAttachPoint actionPoint, CancellationToken ct)
    {
        // Async MoveNext: 1440 bytes, 87 blocks, 36 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_Position x1
        // Async call: Sekai.Mysekai.PlayerAvatarUseTimelineFixtureState.<>c__DisplayClass57_0..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Transform.get_position x1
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

    public override PlayerActionState get_CurrentActionState()
    {
        return Result();
    }

    private bool get_IsMine()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    private NavMeshAgent get_PlayerNavMeshAgent()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 6.
}
