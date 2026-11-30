// Sekai.Mysekai.MyRoomToHomeActionState
namespace Sekai.Mysekai;

class MyRoomToHomeActionState
{
    public MyRoomToHomeActionState()
    {
        TailCall(System.Object..ctor);
    }

    private UniTask AutoMoveEntrance(ChangeSiteEventData eventData, CancellationToken token)
    {
        // Async MoveNext: 4056 bytes, 292 blocks, 115 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.FieldCamera.ChangeState x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayPlayerController.HideOtherPlayersFromPlace x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeStateAutoMove x1
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x2
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetLookAtTarget x1
        // Async call: Sekai.Mysekai.RoomController.OpenDoorAsync x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.Init x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Quaternion.LookRotation x1
        // Async call: UnityEngine.Transform.get_forward x1
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.set_rotation x1
        // Generated implementations: 3, 4112 bytes total.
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

    private void ChangeEnvironment(ChangeSiteEventData eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B36;
        if (x20 == 0) goto B36;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B36;
        if (x0 == 0) goto B36;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        Mysekai.SiteEnvironmentManager.CrossFade(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B11:
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B13:
        if (w8 == 0) goto B30;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        goto B27;

    B19:
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B21:
        if (w8 == 0) goto B34;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:

    B27:
        TailCall(CP.LogUtility.LogError);

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B29:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B36:
        UnresolvedCall();
    }

    private void Finish(PlayerAvatarPresenter player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        _ = Mysekai.PlayerAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B13;
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = Mysekai.PlayerAvatarPresenter.NavMeshAgent;
        if (x0 == 0) goto B13;
        UnityEngine.AI.NavMeshAgent.set_updatePosition(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.PlayerStateActionData.SetInterceptFlag(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.PlayerAvatarView.PlayAnimation(/* … */);
        Mysekai.PlayerAvatarPresenter.ChangeState(/* … */);
        if (w8 == 0) goto B11;
        if (w8 == 0) goto B12;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.MysekaiTutorialManager.TryExecuteProcess);

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        return;

    B13:
        UnresolvedCall();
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

    public UniTask OnMoveActionCore(ChangeSiteEventData eventData, CancellationToken token)
    {
        // Async MoveNext: 3676 bytes, 223 blocks, 88 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x5
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.LiveTransitioner.SafeFinish x1
        // Async call: Sekai.Mysekai.FieldCamera.ChangeState x2
        // Async call: Sekai.Mysekai.FixtureManager.GetHouseView x1
        // Async call: Sekai.Mysekai.HomeSiteController.ExecuteNPCRandomFixtureAction x1
        // Async call: Sekai.Mysekai.MyRoomToHomeActionState.ChangeEnvironment x1
        // Async call: Sekai.Mysekai.MyRoomToHomeActionState.Finish x1
        // Async call: Sekai.Mysekai.MyRoomToHomeActionState.MoveToEntrance x1
        // Async call: Sekai.Mysekai.MyRoomToHomeActionState.PlayExitMyRoomAction x1
        // Async call: Sekai.Mysekai.MyRoomToHomeActionState.ShowFadeInAnimation x1
        // Async call: Sekai.Mysekai.MyRoomToHomeActionState.StartMysekaiTransition x1
        // Async call: Sekai.Mysekai.MysekaiBGMManager.PlayBGMAsync x1
        // Async call: Sekai.Mysekai.MysekaiTransitioner.SafeFinish x1
        // Async call: Sekai.Mysekai.MysekaiTutorialManager.TryExecuteProcess x1
        // Async call: Sekai.Mysekai.MysekaiTutorialUtility.FileterNavigateIcon x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.Hide x1
        // Async call: Sekai.Mysekai.Site.SiteManager.ChangeSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.Mysekai.SiteEnvironmentUtility.GetSiteEnvironmentId x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 3688 bytes total.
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

    public UniTask OnSiteMoveEndAction(ChangeSiteEventData eventData, CancellationToken token)
    {
        // Async MoveNext: 1580 bytes, 107 blocks, 45 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Sekai.Mysekai.HomeSiteController.SetupLockAtCameraBounds x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x2
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x3
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1592 bytes total.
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

    public UniTask OnSiteMovePreAction(ChangeSiteEventData eventData, CancellationToken token)
    {
        // Async MoveNext: 2968 bytes, 201 blocks, 87 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MyRoomToHomeActionState.AutoMoveEntrance x1
        // Async call: Sekai.Mysekai.MyRoomToHomeActionState.ShowFadeOutAnimation x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeSubState x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 2980 bytes total.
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

    private UniTask PlayExitMyRoomAction(PlayerAvatarPresenter player, CancellationToken token)
    {
        // Async MoveNext: 1780 bytes, 118 blocks, 46 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.FixtureManager.GetHomeFixture x1
        // Async call: Sekai.Mysekai.FixtureManager.GetHouseView x1
        // Async call: Sekai.Mysekai.HouseView.AddIgnoreSe x1
        // Async call: Sekai.Mysekai.HouseView.ClearIgnoreSe x1
        // Async call: Sekai.Mysekai.HouseView.SetAnimationTrigger x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeSubState x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.Show x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_UserId x1
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1792 bytes total.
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

    private void ShowFadeInAnimation()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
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
        if (w8 == 0) goto B14;
        if (w8 == 0) goto B15;

    B10:
        if (w8 == 0) goto B16;
        if (x20 == 0) goto B17;

    B12:
        if (x19 == 0) goto B20;

    B13:
        TailCall(Sekai.Scripts.Mysekai.Site.DoorTransitioner.FadeIn);

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B15:
        UnresolvedCall();
        goto B10;

    B16:
        UnresolvedCall();
        if (x20 != 0) goto B12;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B13;

    B20:
        UnresolvedCall();
    }

    private void ShowFadeOutAnimation()
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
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
        if (w8 == 0) goto B14;
        if (w8 == 0) goto B15;

    B10:
        if (w8 == 0) goto B16;
        if (x20 == 0) goto B17;

    B12:
        if (x19 == 0) goto B20;

    B13:
        TailCall(Sekai.Scripts.Mysekai.Site.DoorTransitioner.FadeOut);

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B15:
        UnresolvedCall();
        goto B10;

    B16:
        UnresolvedCall();
        if (x20 != 0) goto B12;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B13;

    B20:
        UnresolvedCall();
    }

    private UniTask StartMysekaiTransition(CancellationToken token)
    {
        // Async MoveNext: 1060 bytes, 59 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.LiveTransitioner.SafeFinish x1
        // Async call: Sekai.Mysekai.MysekaiTransitioner.SafeFinish x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1072 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
