// Sekai.Mysekai.SiteMoveActionExecutor
namespace Sekai.Mysekai;

class SiteMoveActionExecutor
{
    public SiteMoveActionExecutor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

    private ISiteMoveActionState CaseDeliverySite(ChangeSiteEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B19;
        // cmp w8, #8
        if (ArmCondition.HI) goto B18;
        // tst w8, w9
        if (ArmCondition.EQ) goto B6;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    private ISiteMoveActionState CaseHarvestSite(ChangeSiteEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B19;
        // cmp w8, #8
        if (ArmCondition.HI) goto B18;
        // tst w8, w9
        if (ArmCondition.EQ) goto B6;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    private ISiteMoveActionState CaseHomeSite(ChangeSiteEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmn w8, #4
        if (ArmCondition.HI) goto B6;
        // cmp w8, #4
        if (ArmCondition.HI) goto B8;
        goto B7;

    B6:

    B7:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private ISiteMoveActionState CaseMyRoomSite(ChangeSiteEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B34;
        // cmp w8, #3
        if (ArmCondition.LE) goto B41;
        // cmp w9, #4
        if (ArmCondition.HS) goto B43;
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B7:
        if (w8 == 0) goto B18;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:

    B13:
        CP.LogUtility.LogError(/* … */);

    B40:
        return Result();

    B41:
        // cmp w9, #3
        if (ArmCondition.HS) goto B42;
        UnresolvedCall();
        CallConstructor<Mysekai.MyRoomToMyRoomActionState>(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B42:
        if (w8 != 0) goto B40;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();

    B43:
        // cmp w8, #8
        if (ArmCondition.NE) goto B40;
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B24:
        if (w8 == 0) goto B32;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        goto B13;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B34:
        UnresolvedCall();
    }

    private UniTask<ISiteController> ChangeSiteCore(ISiteMoveActionState actionState, ChangeSiteEventData eventData, CancellationToken token)
    {
        // Async MoveNext: 3132 bytes, 203 blocks, 85 conditional branches.
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x3
        // Generated implementations: 2, 3224 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ChangeSiteProcessAsync(ISiteMoveActionState actionState, ChangeSiteEventData data, CancellationToken token)
    {
        // Async MoveNext: 2148 bytes, 108 blocks, 42 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x1
        // Async call: Sekai.Mysekai.SiteMoveActionExecutor.ChangeSiteCore x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw x1
        // Generated implementations: 2, 2160 bytes total.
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

    private ISiteMoveActionState GetActionState(ChangeSiteEventData data)
    {
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B15;
        // cmp w8, #3
        if (ArmCondition.LE) goto B18;
        // cmp w9, #4
        if (ArmCondition.HS) goto B20;
        TailCall(Sekai.Mysekai.SiteMoveActionExecutor.CaseHarvestSite);

    B18:
        // cmp w9, #3
        if (ArmCondition.HS) goto B19;
        TailCall(Sekai.Mysekai.SiteMoveActionExecutor.CaseMyRoomSite);

    B19:
        if (w8 != 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if (x19 == 0) goto B15;
        // cmn w8, #4
        if (ArmCondition.HI) goto B13;
        // cmp w8, #4
        if (ArmCondition.HI) goto B23;
        goto B21;

    B20:
        // cmp w8, #8
        if (ArmCondition.NE) goto B22;
        TailCall(Sekai.Mysekai.SiteMoveActionExecutor.CaseDeliverySite);

    B13:

    B21:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);

    B22:
        return Result();

    B23:
        return Result();

    B15:
        UnresolvedCall();
    }

    private UniTask OnChangeSite(MysekaiEventDataBase eventData)
    {
        // Async MoveNext: 1224 bytes, 79 blocks, 33 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.Mysekai.SiteMoveActionExecutor.ChangeSiteProcessAsync x1
        // Async call: Sekai.Mysekai.SiteMoveActionExecutor.GetActionState x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1236 bytes total.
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

    protected override void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        TailCall(CP.SingletonMonoBehaviour<object>.OnDestroy);
    }

    public override void OnFinalize()
    {
        // Generated implementations: 1, 196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B4:
        UnresolvedCall();
    }

    protected override void OnInitialize()
    {
        // Generated implementations: 1, 196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        Mysekai.MysekaiSingletonMonoBehaviour<object>.OnInitialize(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B4:
        UnresolvedCall();
    }

    private void StopStackCheck()
    {
        return;
    }

    private UniTask TryStackCheck(MysekaiSiteType beforeSite, CancellationToken token)
    {
        // Async MoveNext: 1364 bytes, 72 blocks, 24 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x1
        // Async call: Sekai.Mysekai.Site.SiteManager.ChangeSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.Mysekai.SiteMoveActionExecutor.WaitForPlayerIdleOrTimeout x1
        // Generated implementations: 2, 1376 bytes total.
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

    private UniTask<bool> WaitForPlayerIdleOrTimeout(CancellationToken token, PlayerAvatarPresenter player)
    {
        // Async MoveNext: 2016 bytes, 137 blocks, 53 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_CurrentState x1
        // Async call: System.TimeSpan.FromSeconds x2
        // Async call: UnityEngine.Component.get_transform x3
        // Async call: UnityEngine.Transform.get_position x3
        // Generated implementations: 2, 2108 bytes total.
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
        UnresolvedCall();
        return Result();
    }

}
