// Sekai.Mysekai.JoinMysekaiActionState
namespace Sekai.Mysekai;

class JoinMysekaiActionState
{
    public JoinMysekaiActionState()
    {
        TailCall(System.Object..ctor);
    }

    private void Finish(PlayerAvatarPresenter player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B18;
        _ = Mysekai.PlayerAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = Mysekai.PlayerAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B18;
        UnityEngine.AI.NavMeshAgent.set_updatePosition(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.PlayerAvatarView.PlayAnimation(/* … */);
        Mysekai.PlayerAvatarPresenter.ChangeState(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.MysekaiUtility.EnableGestureLayer(/* … */);
        Mysekai.MysekaiUtility.EnableJoyStick(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B18;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        TailJumpIndirect(x3);

    B18:
        UnresolvedCall();
    }

    private UniTask HideSiteEnvironment()
    {
        // Async MoveNext: 612 bytes, 35 blocks, 14 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiNotice.HideSiteEnvironmentInfo x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 624 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool IsRefresh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Mysekai.MysekaiTopicsManager.HasTopic(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x19 == 0) goto B9;
        TailCall(Sekai.UserDataManager.ContainsTemporaryCache);

    B9:
        UnresolvedCall();
    }

    private UniTask JoinMysekaiActionCore(CancellationToken token)
    {
        // Async MoveNext: 2840 bytes, 172 blocks, 71 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: CP.LogUtility.LogError x2
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.LiveTransitioner.SafeFinish x1
        // Async call: Sekai.Mysekai.FieldCamera.ChangeState x1
        // Async call: Sekai.Mysekai.FixtureManager.GetHouseView x1
        // Async call: Sekai.Mysekai.JoinMysekaiActionState.Finish x1
        // Async call: Sekai.Mysekai.JoinMysekaiActionState.MoveToEntrance x1
        // Async call: Sekai.Mysekai.MysekaiTransitioner.SafeFinish x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.Hide x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 2852 bytes total.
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

    public UniTask JoinMysekaiEndAction(CancellationToken token)
    {
        // Async MoveNext: 1988 bytes, 125 blocks, 53 conditional branches.
        // Async call: CP.SystemUtility.DelayCall x1
        // Async call: Sekai.Mysekai.JoinMysekaiActionState.IsRefresh x1
        // Async call: Sekai.Mysekai.JoinMysekaiActionState.Refresh x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Generated implementations: 3, 2144 bytes total.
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

    private void MoveToEntrance(PlayerAvatarPresenter player, Transform startPoint)
    {
        if (x1 == 0) goto B8;
        if (x2 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        if (x21 == 0) goto B8;
        Mysekai.PlayerAvatarView.ForceSetPosition(/* … */);
        _ = Mysekai.PlayerAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = Mysekai.PlayerAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B8;
        UnityEngine.AI.NavMeshAgent.set_updatePosition(/* … */);
        _ = UnityEngine.Transform.forward;
        UnityEngine.Quaternion.LookRotation(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Transform.set_rotation);

    B8:
        UnresolvedCall();
    }

    public UniTask OnJoinMysekaiActionCore(CancellationToken token)
    {
        // Async MoveNext: 1544 bytes, 100 blocks, 45 conditional branches.
        // Async call: Sekai.Mysekai.JoinMysekaiActionState.JoinMysekaiActionCore x1
        // Async call: Sekai.Mysekai.JoinMysekaiActionState.ReturnMysekaiAction x1
        // Generated implementations: 2, 1556 bytes total.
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

    public UniTask OnJoinMysekaiPreAction(CancellationToken token)
    {
        // Async MoveNext: 1276 bytes, 79 blocks, 35 conditional branches.
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Generated implementations: 2, 1288 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayExitMyRoomAction(PlayerAvatarPresenter player, CancellationToken token)
    {
        // Async MoveNext: 1552 bytes, 99 blocks, 40 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.FixtureManager.GetHomeFixture x1
        // Async call: Sekai.Mysekai.FixtureManager.GetHouseView x1
        // Async call: Sekai.Mysekai.HouseView.SetAnimationTrigger x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.Show x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_UserId x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1564 bytes total.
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

    private UniTask<bool> PlayWarpAction(PlayerAvatarPresenter player, CancellationToken token)
    {
        // Async MoveNext: 796 bytes, 32 blocks, 10 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 888 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    private UniTask Refresh()
    {
        // Async MoveNext: 2064 bytes, 135 blocks, 49 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x6
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: Sekai.Mysekai.JoinMysekaiActionState.HideSiteEnvironment x1
        // Async call: Sekai.Mysekai.JoinMysekaiActionState.RefreshStaminaOnJoin x1
        // Async call: Sekai.Mysekai.JoinMysekaiActionState.<>c__DisplayClass15_0..ctor x1
        // Async call: Sekai.Mysekai.MysekaiMissionUtility.ShowMissionStart x1
        // Async call: Sekai.Mysekai.MysekaiTopicsManager.HasTopic x1
        // Async call: Sekai.Mysekai.MysekaiTopicsManager.RemoveTopic x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UserDataManager.ContainsTemporaryCache x1
        // Async call: Sekai.UserDataManager.RemoveTemporaryCache x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Generated implementations: 3, 2120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask RefreshStaminaOnJoin(HarvestPlayerHeadUpDisplay staminaView, CancellationToken token)
    {
        // Async MoveNext: 1624 bytes, 104 blocks, 47 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.Mysekai.HarvestPlayerHeadUpDisplay.Init x1
        // Async call: Sekai.Mysekai.HarvestPlayerHeadUpDisplay.RefreshStaminaViewAsync x1
        // Generated implementations: 2, 1636 bytes total.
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

    private UniTask ReturnMysekaiAction(CancellationToken token)
    {
        // Async MoveNext: 1988 bytes, 117 blocks, 44 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.LiveTransitioner.SafeFinish x1
        // Async call: Sekai.Mysekai.FieldCamera.ChangeState x1
        // Async call: Sekai.Mysekai.FixtureController.get_GlobalPosition x3
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.FixtureManager.GetGateFixture x1
        // Async call: Sekai.Mysekai.JoinMysekaiActionState.Finish x1
        // Async call: Sekai.Mysekai.JoinMysekaiActionState.PlayWarpAction x1
        // Async call: Sekai.Mysekai.JoinMysekaiActionState.ShowSiteEnvironment x1
        // Async call: Sekai.Mysekai.JoinMysekaiActionState.StartMysekaiTransition x1
        // Async call: Sekai.Mysekai.JoinMysekaiActionState.WarpMoveToStartPoint x1
        // Async call: Sekai.Mysekai.MysekaiTransitioner.SafeFinish x1
        // Async call: Sekai.Mysekai.MysekaiUtility.EnableGestureLayer x1
        // Async call: Sekai.Mysekai.MysekaiUtility.EnableJoyStick x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.SetVisible x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Generated implementations: 2, 2000 bytes total.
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

    private UniTask ShowSiteEnvironment()
    {
        // Async MoveNext: 620 bytes, 35 blocks, 14 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiNotice.ShowSiteEnvironmentInfo x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 632 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask StartMysekaiTransition(CancellationToken token)
    {
        // Async MoveNext: 1108 bytes, 62 blocks, 28 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.LiveTransitioner.SafeFinish x1
        // Async call: Sekai.Mysekai.MysekaiTransitioner.SafeFinish x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void WarpMoveToStartPoint(PlayerAvatarPresenter player, Vector3 startPoint, Transform gateViewTransform)
    {
        if (x1 == 0) goto B8;
        if (x0 == 0) goto B8;
        Mysekai.PlayerAvatarView.ForceSetPosition(/* … */);
        _ = Mysekai.PlayerAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = Mysekai.PlayerAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B8;
        UnityEngine.AI.NavMeshAgent.set_updatePosition(/* … */);
        if (x20 == 0) goto B8;
        _ = UnityEngine.Transform.forward;
        UnityEngine.Quaternion.LookRotation(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Transform.set_rotation);

    B8:
        UnresolvedCall();
    }

}
