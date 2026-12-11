// Sekai.Mysekai.ChangeSiteLowerState
namespace Sekai.Mysekai;

class ChangeSiteLowerState
{
    public ChangeSiteLowerState(NPCAvatarPresenter presenter, NPCAvatarModel model, NPCUpperStateResult arrivalContext)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private bool CanShowEntryReaction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #0xb
        return Result();

    B7:
        UnresolvedCall();
    }

    private void CancelPerforming()
    {
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        return;
    }

    private UniTask DelayOpenDoorAsync(HouseView homeObjView, CancellationToken ct)
    {
        // Async MoveNext: 964 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.Mysekai.HouseView.PlayAnimationAsync x1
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

    private UniTask FloorEnterAsync(CancellationToken ct)
    {
        // Async MoveNext: 7920 bytes, 512 blocks, 208 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel x1
        // Async call: Sekai.Mysekai.NPCAvatarModel.get_CurrentSiteType x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeBrightnessAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DoLookAtAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceSetPosition x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.PlayAnimation x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetTransparencyEnabled x3
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.Stop x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.UpdateCurrentSiteType x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_Position x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_TargetMoveSiteType x4
        // Async call: Sekai.Mysekai.RoomController.CloseDoorAsync x1
        // Async call: Sekai.Mysekai.RoomController.OpenDoorAsync x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x2
        // Async call: UnityEngine.Transform.get_forward x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 2, 7932 bytes total.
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

    private UniTask FloorExitAsync(CancellationToken ct)
    {
        // Async MoveNext: 2276 bytes, 158 blocks, 59 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetRotateTime x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DoLookAtAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.PlayAnimation x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetEnableTransformView x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_CurrentSiteType x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_Position x1
        // Async call: Sekai.Mysekai.RoomController.CloseDoorAsync x1
        // Async call: Sekai.Mysekai.RoomController.OpenDoorAsync x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: UnityEngine.Transform.get_forward x1
        // Generated implementations: 2, 2288 bytes total.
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

    private void HideTweet()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B7;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        UnresolvedCall();
        CallConstructor<Mysekai.TweetHUDEvent>(/* … */);
        if (x19 == 0) goto B7;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B7:
        UnresolvedCall();
    }

    private UniTask HomeSiteEnterAsync(CancellationToken ct)
    {
        // Async MoveNext: 5268 bytes, 323 blocks, 130 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel x1
        // Async call: Sekai.Mysekai.FixtureManager.GetHouseView x1
        // Async call: Sekai.Mysekai.HouseView.SetAnimationTrigger x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetRotateTime x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DoLookAtAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceSetPosition x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.PlayAnimation x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetTransparencyEnabled x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.Stop x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.UpdateCurrentSiteType x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_Position x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_TargetMoveSiteType x2
        // Async call: UnityEngine.Transform.get_forward x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 2, 5280 bytes total.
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

    private UniTask HomeSiteExitAsync(CancellationToken ct)
    {
        // Async MoveNext: 3028 bytes, 191 blocks, 70 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel x1
        // Async call: Sekai.Mysekai.ChangeSiteLowerState.DelayOpenDoorAsync x1
        // Async call: Sekai.Mysekai.FixtureManager.GetHouseView x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetRotateTime x1
        // Async call: Sekai.Mysekai.NPCAvatarModel.GetMoveSpeed x1
        // Async call: Sekai.Mysekai.NPCAvatarMoveExecutor.NoUseNavmeshMoveAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DoLookAtAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.PlayAnimation x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetEnableTransformView x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_CurrentSiteType x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_Position x2
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: UnityEngine.Quaternion.Internal_FromEulerRad x1
        // Async call: UnityEngine.Transform.get_eulerAngles x1
        // Async call: UnityEngine.Transform.get_forward x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 2, 3040 bytes total.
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

    protected override void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        Mysekai.NPCAvatarPresenter.ChangeStateTypeOnly(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        Mysekai.EventDispatcher.Register(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    private UniTask OnEntrySiteAsync(CancellationToken ct)
    {
        // Async MoveNext: 1064 bytes, 75 blocks, 30 conditional branches.
        // Async call: Sekai.Mysekai.ChangeSiteLowerState.ShowTweetAsync x1
        // Async call: Sekai.Mysekai.NPCActionModel.SetSkipNextRest x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ResetFacial x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_ActionModel x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_CurrentStateType x1
        // Generated implementations: 2, 1076 bytes total.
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

    protected override void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B9;
        Mysekai.EventDispatcher.Remove(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarModel.SetSiteChangingFlag(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarPresenter.SetMeshRendererUpdateWhenOffScreen(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarPresenter.SetEnableTransformView(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetTransparencyEnabled);

    B9:
        UnresolvedCall();
    }

    private void OnPlayerChangeSite(MysekaiEventDataBase eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B18;
        _ = Mysekai.NPCAvatarModel.CurrentSiteType;
        if (x0 == 0) goto B18;
        _ = Mysekai.NPCAvatarPresenter.TargetMoveSiteType;
        // cmp w21, w0
        if (ArmCondition.EQ) goto B17;
        if (x20 == 0) goto B17;
        // cmp w11, w10
        if (ArmCondition.LO) goto B12;
        // cmp x9, x8
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B18;
        _ = Mysekai.NPCAvatarPresenter.TargetMoveSiteType;
        // cmp w21, w0
        if (ArmCondition.EQ) goto B12;
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);

    B12:
        // cmp w11, w10
        if (ArmCondition.LO) goto B17;
        // cmp x9, x8
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B18;
        _ = Mysekai.NPCAvatarPresenter.TargetMoveSiteType;
        // cmp w20, w0
        if (ArmCondition.EQ) goto B17;
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    protected override void OnUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    private UniTaskVoid PerformChangeSiteAsync()
    {
        // Async MoveNext: 2324 bytes, 170 blocks, 66 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Mysekai.AvatarDataStore.FindPlayer x1
        // Async call: Sekai.Mysekai.ChangeSiteLowerState.FloorEnterAsync x1
        // Async call: Sekai.Mysekai.ChangeSiteLowerState.HomeSiteEnterAsync x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.NPCAvatarModel.SetSiteChangingFlag x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetChangeSiteData x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetMeshRendererUpdateWhenOffScreen x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_TargetMoveSiteType x2
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 2, 2336 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private UniTask PlayKnockDoorSEAsync(CancellationToken ct)
    {
        // Async MoveNext: 1200 bytes, 68 blocks, 26 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.ChangeSiteLowerState.<>c__DisplayClass23_0..ctor x1
        // Async call: Sekai.SoundManager.GetPlayback x1
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1336 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowAfterOneFrameAsync(CancellationToken ct)
    {
        // Async MoveNext: 964 bytes, 60 blocks, 25 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetTransparencyEnabled x1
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

    private UniTask ShowTweetAsync(CancellationToken ct)
    {
        // Async MoveNext: 3744 bytes, 236 blocks, 89 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x6
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetAllMasterMysekaiCharacterTalkTweetHousingRoomSiteEntry x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiCharacterTalkTweet x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiCharacterTalkTweetWithoutRelatedTalkByCharacterUnitId x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindPlayer x1
        // Async call: Sekai.Mysekai.ChangeSiteLowerState.CanShowEntryReaction x1
        // Async call: Sekai.Mysekai.ChangeSiteLowerState.HideTweet x1
        // Async call: Sekai.Mysekai.ChangeSiteLowerState.<>c__DisplayClass25_0..ctor x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetRotateTime x1
        // Async call: Sekai.Mysekai.NPCAvatarModel.get_CurrentSiteType x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeEyePattern x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeLipSyncPattern x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DoLookAtAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.GetViewTransform x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ShowEmoticonAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.Stop x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.GetViewTransform x2
        // Async call: Sekai.Mysekai.TweetHUDEvent..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Transform.get_position x2
        // Generated implementations: 4, 3900 bytes total.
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

    private UniTask WaitForNotMoveModeEndAsync(CancellationToken ct)
    {
        // Async MoveNext: 1000 bytes, 54 blocks, 23 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1012 bytes total.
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

    private UniTask WaitForOtherNPCLeaveDoorAsync(CancellationToken ct)
    {
        // Async MoveNext: 1248 bytes, 64 blocks, 25 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.ChangeSiteLowerState.<>c__DisplayClass20_0..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 5, 1724 bytes total.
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

    private UniTask WaitForPlayerLeaveDoorAsync(CancellationToken ct)
    {
        // Async MoveNext: 1344 bytes, 76 blocks, 30 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindPlayer x1
        // Async call: Sekai.Mysekai.ChangeSiteLowerState.<>c__DisplayClass19_0..ctor x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1596 bytes total.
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

    public override bool get_CanInterrupt()
    {
        // cmp w8, #0
        return Result();
    }

}
