// Sekai.Mysekai.MoveSiteUseCannonActionState
namespace Sekai.Mysekai;

class MoveSiteUseCannonActionState
{
    public MoveSiteUseCannonActionState()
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
        if (x0 == 0) goto B40;
        if (x21 == 0) goto B40;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B40;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x21 == 0) goto B15;
        if (x0 == 0) goto B23;
        if (x8 != 0) goto B10;
        Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource(/* … */);
        UnresolvedCall();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B15:
        if (x8 == 0) goto B32;
        if ((w8 & (1UL << 0)) == 0) goto B33;

    B17:
        if (w8 == 0) goto B34;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        goto B50;

    B23:
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B25:
        if (w8 == 0) goto B38;

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:

    B50:
        TailCall(CP.LogUtility.LogError);

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B33:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B26;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B40:
        UnresolvedCall();
    }

    private UniTask<SiteMoveCannon> CreateCannon(Transform transform, CancellationToken token)
    {
        // Async MoveNext: 1700 bytes, 91 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleNames.GetMysekaiSiteMoveObjectAssetBundleName x1
        // Async call: Sekai.AssetManager.LoadAssetBundleAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Component.get_transform x3
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.Instantiate<object> x1
        // Async call: UnityEngine.Transform.set_localPosition x1
        // Async call: UnityEngine.Transform.set_localRotation x1
        // Async call: UnityEngine.Transform.set_parent x1
        // Generated implementations: 3, 1808 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private Transform FindParentSiteController(Transform child)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        _ = UnityEngine.Transform.parent;
        if (w9 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return Result();

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B10;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.Transform.parent;
        if (x21 != 0) goto B5;
        Mysekai.MoveSiteUseCannonActionState.FindParentSiteController(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    private float FrameToTime(int frame)
    {
        return Result();
    }

    private Vector3 GetArrivePosition(MysekaiSiteModel nextSiteModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B63:
        if (x20 == 0) goto B73;
        _ = Mysekai.MysekaiSiteModel.SiteCategory;
        if (w0 == 0) goto B10;
        _ = Mysekai.Site.SiteManager.Instance;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (x19 == 0) goto B73;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        _ = Mysekai.MysekaiSiteModel.SiteCategory;
        // cmp w0, #3
        if (ArmCondition.NE) goto B68;
        if (x19 == 0) goto B71;
        // cmp w11, w10
        if (ArmCondition.LO) goto B16;
        // cmp x10, x9
        if (ArmCondition.NE) goto B16;
        Mysekai.DeliverySiteController.GetArrivePosition(/* … */);
        return Result();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        Mysekai.FixtureManager.GetHouseView(/* … */);
        if (x0 == 0) goto B73;
        if (x0 == 0) goto B73;
        _ = UnityEngine.Transform.position;
        return Result();

    B68:
        if (x19 == 0) goto B71;

    B16:
        if (x9 == 0) goto B69;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B72;
        if (ArmCondition.NE) goto B18;

    B69:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B73;

    B70:
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        return Result();

    B71:
        _ = Mysekai.MysekaiSiteModel.SiteType;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B34;
        if ((w8 & (1UL << 0)) == 0) goto B35;

    B24:
        if (w8 == 0) goto B36;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        CP.LogUtility.LogError(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B61;
        UnresolvedCall();

    B61:
        return Result();

    B72:
        CallIndirect(x8);
        if (x0 != 0) goto B70;

    B73:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B35:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;
    }

    private PlayerActionState GetEnterSiteCharacterState(MysekaiSiteModel nextSiteModel)
    {
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B11;
        Mysekai.Site.SiteManager.IsInHarvestSite(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x19 == 0) goto B11;
        _ = Mysekai.MysekaiSiteModel.SiteCategory;
        // cmp w0, #2
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B11;
        Mysekai.Site.SiteManager.IsDeliverySite(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x19 == 0) goto B11;
        _ = Mysekai.MysekaiSiteModel.SiteCategory;
        // cmp w0, #3
        if (ArmCondition.NE) goto B10;
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private PlayerActionState GetExitSiteCharacterState(MysekaiSiteModel nextSiteModel)
    {
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B11;
        Mysekai.Site.SiteManager.IsInHarvestSite(/* … */);
        if (w0 == 0) goto B4;
        if (x19 == 0) goto B11;
        _ = Mysekai.MysekaiSiteModel.SiteCategory;
        // cmp w0, #2
        if (ArmCondition.NE) goto B9;

    B4:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B11;
        Mysekai.Site.SiteManager.IsDeliverySite(/* … */);
        if (w0 == 0) goto B8;
        if (x19 == 0) goto B11;
        _ = Mysekai.MysekaiSiteModel.SiteCategory;
        // cmp w0, #3
        if (ArmCondition.NE) goto B10;

    B8:
        return Result();

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private void HideTutorialNavigateIcon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.Mysekai.MysekaiTutorialUtility.HideNavigationIcon);

    B4:
        return;
    }

    public UniTask OnMoveActionCore(ChangeSiteEventData eventData, CancellationToken token)
    {
        // Async MoveNext: 7620 bytes, 513 blocks, 160 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x13
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x7
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x7
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: DG.Tweening.DOVirtual.Float x1
        // Async call: DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.Mysekai.EffectManager.Emit x2
        // Async call: Sekai.Mysekai.FieldCamera.ChangeState x2
        // Async call: Sekai.Mysekai.FieldCameraEffectController.SetConcentrationLineActive x2
        // Async call: Sekai.Mysekai.FixtureManager.HideAllTransparentBlock x1
        // Async call: Sekai.Mysekai.MoveSiteUseCannonActionState.ChangeEnvironment x1
        // Async call: Sekai.Mysekai.MoveSiteUseCannonActionState.CreateCannon x1
        // Async call: Sekai.Mysekai.MoveSiteUseCannonActionState.GetArrivePosition x1
        // Async call: Sekai.Mysekai.MoveSiteUseCannonActionState.GetEnterSiteCharacterState x1
        // Async call: Sekai.Mysekai.MoveSiteUseCannonActionState.GetExitSiteCharacterState x1
        // Async call: Sekai.Mysekai.MoveSiteUseCannonActionState.SetRenderingEnabled x2
        // Async call: Sekai.Mysekai.MysekaiBGMManager.PlayBGMAsync x1
        // Async call: Sekai.Mysekai.MysekaiPlayerHUD.SetNameTextVisible x2
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SitePosition x1
        // Async call: Sekai.Mysekai.MysekaiTutorialUtility.FileterNavigateIcon x1
        // Async call: Sekai.Mysekai.MysekaiUtility.HideMysekaiMultiplayUI x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeAnimation x4
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x3
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.GetAnimationTime x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.GetViewTransform x3
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.LookAt x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.Move x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.OnMoveFinish x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.SetMoveEnabled x2
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.Mysekai.SiteEnvironmentUtility.GetSiteEnvironmentId x1
        // Async call: Sekai.Mysekai.SiteEnvironmentViewManager.get_ViewControllerTransform x1
        // Async call: Sekai.Mysekai.SiteMoveCannon.PlayAnimation x2
        // Async call: Sekai.SoundManager.PlaySEOneShot x4
        // Async call: System.Object..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.TimeSpan.FromSeconds x7
        // Async call: UnityEngine.Random.Range x1
        // Async call: UnityEngine.Transform.get_position x5
        // Async call: UnityEngine.Transform.set_position x1
        // Generated implementations: 3, 7712 bytes total.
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

    public UniTask OnSiteMoveEndAction(ChangeSiteEventData eventData, CancellationToken token)
    {
        // Async MoveNext: 4024 bytes, 270 blocks, 108 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.Mysekai.HarvestUtility.ShowHarvestPointSummary x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteCategory x1
        // Async call: Sekai.Mysekai.Site.SiteManager.CanRemoveSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.ChangeCurrentSiteOnlyData x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.RemoveSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x6
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 4036 bytes total.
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

    public UniTask OnSiteMovePreAction(ChangeSiteEventData eventData, CancellationToken token)
    {
        // Async MoveNext: 3104 bytes, 223 blocks, 89 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.EffectManager.Stop x1
        // Async call: Sekai.Mysekai.HarvestUtility.GetCurrentEventPoint x1
        // Async call: Sekai.Mysekai.HarvestUtility.SaveHarvestPoint x1
        // Async call: Sekai.Mysekai.MysekaiDropItemManager.AllCollectCollisionDropItemAsync x1
        // Async call: Sekai.Mysekai.MysekaiDropItemManager.get_Instance x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteCategory x2
        // Async call: Sekai.Mysekai.MysekaiTutorialUtility.HideNavigationIcon x1
        // Async call: Sekai.Mysekai.Site.SiteManager.AddSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x3
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x2
        // Generated implementations: 2, 3116 bytes total.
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

    private void SetRenderingEnabled(ISiteController site, bool enabled)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B25;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B25;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B25;

    B10:
        _ = UnityEngine.Component.transform;
        Mysekai.MoveSiteUseCannonActionState.FindParentSiteController(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B24;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B14:
        if (x20 == 0) goto B25;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        goto B20;

    B19:
        // cmp w22, w8
        if (ArmCondition.GE) goto B24;

    B20:
        if (x21 == 0) goto B25;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B25;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        UnityEngine.Renderer.set_enabled(/* … */);
        goto B19;

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    private void ShowTutorialNavigateIcon(MysekaiSiteType siteType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        TailCall(Sekai.Mysekai.MysekaiTutorialUtility.FileterNavigateIcon);

    B9:
        return;
    }

}
