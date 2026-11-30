// Sekai.Mysekai.HomeToMyRoomActionState
namespace Sekai.Mysekai;

class HomeToMyRoomActionState
{
    public HomeToMyRoomActionState()
    {
        TailCall(System.Object..ctor);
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

    private UniTask MoveMyRoom(ChangeSiteEventData eventData, CancellationToken token)
    {
        // Async MoveNext: 4628 bytes, 328 blocks, 126 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x7
        // Async call: CP.SystemUtility.DelayCall x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x3
        // Async call: Sekai.Mysekai.FieldCamera.ChangeState x1
        // Async call: Sekai.Mysekai.HomeToMyRoomActionState.ChangeEnvironment x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x2
        // Async call: Sekai.Mysekai.MysekaiBGMManager.PlayBGMAsync x1
        // Async call: Sekai.Mysekai.MysekaiTransitioner.SafeFinish x1
        // Async call: Sekai.Mysekai.MysekaiTutorialManager.TryExecuteProcess x1
        // Async call: Sekai.Mysekai.MysekaiTutorialUtility.FileterNavigateIcon x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeSubState x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.Show x1
        // Async call: Sekai.Mysekai.PlayerAvatarView.ForceSetPosition x1
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x2
        // Async call: Sekai.Mysekai.RoomController.CloseDoorAsync x1
        // Async call: Sekai.Mysekai.RoomController.OpenDoorAsync x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.Mysekai.SiteEnvironmentUtility.GetSiteEnvironmentId x1
        // Async call: Sekai.Scripts.Mysekai.Site.DoorTransitioner.FadeIn x1
        // Async call: System.Action..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x3
        // Async call: System.TimeSpan.FromSeconds x2
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Quaternion.LookRotation x1
        // Async call: UnityEngine.Transform.get_forward x1
        // Async call: UnityEngine.Transform.get_position x1
        // Async call: UnityEngine.Transform.set_rotation x1
        // Generated implementations: 4, 4772 bytes total.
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

    private UniTask MoveToEntrance(PlayerAvatarPresenter player, Vector3 position, CancellationToken token)
    {
        // Async MoveNext: 1272 bytes, 74 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeStateAutoMove x1
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Generated implementations: 3, 1328 bytes total.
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

    public UniTask OnMoveActionCore(ChangeSiteEventData eventData, CancellationToken token)
    {
        // Async MoveNext: 6056 bytes, 370 blocks, 150 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.FixtureManager.GetHouseView x1
        // Async call: Sekai.Mysekai.HomeToMyRoomActionState.MoveMyRoom x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeSubState x1
        // Async call: Sekai.Mysekai.Site.SiteManager.ChangeSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.SetupRoom x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x2
        // Async call: Sekai.Scripts.Mysekai.Site.DoorTransitioner.FadeOut x1
        // Async call: Sekai.Scripts.Mysekai.Site.DoorTransitionerManager.Init x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x4
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.set_layer x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Transform.get_forward x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 4, 6088 bytes total.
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
        // Async MoveNext: 1456 bytes, 100 blocks, 41 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FieldCamera.ChangeState x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x2
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x3
        // Generated implementations: 2, 1468 bytes total.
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
        // Async MoveNext: 1180 bytes, 73 blocks, 32 conditional branches.
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Generated implementations: 2, 1192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayEnterMyRoomAction(ChangeSiteEventData eventData, PlayerAvatarPresenter player, Vector3 dir, CancellationToken token)
    {
        // Async MoveNext: 1748 bytes, 112 blocks, 45 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.FixtureManager.GetHomeFixture x1
        // Async call: Sekai.Mysekai.FixtureManager.GetHouseView x1
        // Async call: Sekai.Mysekai.HouseView.SetAnimationTrigger x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiTutorialUtility.HideNavigationIcon x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_UserId x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Quaternion.LookRotation x1
        // Async call: UnityEngine.Transform.set_rotation x1
        // Generated implementations: 2, 1760 bytes total.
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

}
