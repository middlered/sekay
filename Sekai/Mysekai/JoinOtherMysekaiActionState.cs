// Sekai.Mysekai.JoinOtherMysekaiActionState
namespace Sekai.Mysekai;

class JoinOtherMysekaiActionState
{
    public JoinOtherMysekaiActionState()
    {
        TailCall(System.Object..ctor);
    }

    private void Finish(PlayerAvatarPresenter player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B16;
        _ = Mysekai.PlayerAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = Mysekai.PlayerAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B16;
        UnityEngine.AI.NavMeshAgent.set_updatePosition(/* … */);
        if (x0 == 0) goto B16;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        Mysekai.PlayerAvatarPresenter.ChangeState(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B16;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B14;

    B13:

    B14:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        return;

    B16:
        UnresolvedCall();
    }

    private void HideOtherMysekaiNameNotice()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x19 == 0) goto B12;
        Mysekai.ScreenLayerMysekaiNotice.HideOtherMysekaiNameNotice(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public UniTask JoinMysekaiEndAction(CancellationToken token)
    {
        // Async MoveNext: 1404 bytes, 79 blocks, 34 conditional branches.
        // Async call: CP.SystemUtility.DelayCall x1
        // Async call: Sekai.Mysekai.MysekaiMissionUtility.SetNoticeWait x1
        // Async call: Sekai.Mysekai.MysekaiUtility.EnableGestureLayer x1
        // Async call: Sekai.Mysekai.MysekaiUtility.EnableJoyStick x1
        // Async call: Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Generated implementations: 2, 1416 bytes total.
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

    private void MoveToStartPoint(PlayerAvatarPresenter player, Vector3 startPoint, Transform gateViewTransform)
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

    public UniTask OnJoinMysekaiActionCore(CancellationToken token)
    {
        // Async MoveNext: 1664 bytes, 101 blocks, 35 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.LiveTransitioner.SafeFinish x1
        // Async call: Sekai.Mysekai.FieldCamera.ChangeState x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x3
        // Async call: Sekai.Mysekai.FixtureManager.GetGateFixture x1
        // Async call: Sekai.Mysekai.JoinOtherMysekaiActionState.Finish x1
        // Async call: Sekai.Mysekai.JoinOtherMysekaiActionState.MoveToStartPoint x1
        // Async call: Sekai.Mysekai.JoinOtherMysekaiActionState.PlayWarpAction x1
        // Async call: Sekai.Mysekai.JoinOtherMysekaiActionState.ShowOtherMysekaiNameNotice x1
        // Async call: Sekai.Mysekai.JoinOtherMysekaiActionState.StartMysekaiTransition x1
        // Async call: Sekai.Mysekai.MysekaiTransitioner.SafeFinish x1
        // Async call: Sekai.Mysekai.MysekaiUtility.HideMysekaiMultiplayUI x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.SetVisible x1
        // Async call: UnityEngine.GameObject.get_transform x3
        // Async call: UnityEngine.Transform.get_forward x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 2, 1676 bytes total.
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
        // Async MoveNext: 1336 bytes, 81 blocks, 36 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiUtility.EnableGestureLayer x1
        // Async call: Sekai.Mysekai.MysekaiUtility.EnableJoyStick x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Generated implementations: 2, 1348 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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

    private void ShowOtherMysekaiNameNotice()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x19 == 0) goto B12;
        Mysekai.ScreenLayerMysekaiNotice.ShowOtherMysekaiNameNotice(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private UniTask<bool> StartMysekaiTransition(CancellationToken token)
    {
        // Async MoveNext: 796 bytes, 29 blocks, 9 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.LiveTransitioner.SafeFinish x1
        // Async call: Sekai.Mysekai.MysekaiTransitioner.SafeFinish x1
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
        return Result();
    }

}
