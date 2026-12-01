// Sekai.Mysekai.NPCAvatarChangeSiteState
namespace Sekai.Mysekai;

class NPCAvatarChangeSiteState
{
    public NPCAvatarChangeSiteState(NPCAvatarPresenter presenter, NPCAvatarModel model, CancellationToken ct)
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

    private UniTask ChangeSiteSetupAsync()
    {
        // Async MoveNext: 4484 bytes, 285 blocks, 119 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Mysekai.AvatarDataStore.FindPlayer x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.NPCAvatarModel.SetSiteChangingFlag x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetChangeSiteData x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetMeshRendererUpdateWhenOffScreen x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_TargetMoveSiteType x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x5
        // Generated implementations: 2, 4496 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask DelayOpenDoorAsync(HouseView homeObjView, CancellationToken ct)
    {
        // Async MoveNext: 964 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.Mysekai.HouseView.PlayAnimationAsync x1
        // Generated implementations: 2, 976 bytes total.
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

    private UniTask FloorEnter(CancellationToken ct)
    {
        // Async MoveNext: 7976 bytes, 519 blocks, 210 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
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
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: UnityEngine.Transform.get_forward x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 2, 7988 bytes total.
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

    private UniTask FloorExit(CancellationToken ct)
    {
        // Async MoveNext: 2436 bytes, 171 blocks, 63 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x2
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetRotateTime x1
        // Async call: Sekai.Mysekai.NPCAvatarModel.get_CurrentSiteType x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DoLookAtAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.PlayAnimation x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetEnableTransformView x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_CurrentSiteType x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_Position x1
        // Async call: Sekai.Mysekai.RoomController.CloseDoorAsync x1
        // Async call: Sekai.Mysekai.RoomController.OpenDoorAsync x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x2
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: UnityEngine.Transform.get_forward x1
        // Generated implementations: 2, 2448 bytes total.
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

    private UniTask HomeSiteEnter(CancellationToken ct)
    {
        // Async MoveNext: 5232 bytes, 323 blocks, 130 conditional branches.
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
        // Generated implementations: 2, 5244 bytes total.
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

    private UniTask HomeSiteExit(CancellationToken ct)
    {
        // Async MoveNext: 2300 bytes, 142 blocks, 55 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel x1
        // Async call: Sekai.Mysekai.FixtureManager.GetHouseView x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetRotateTime x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.DoLookAtAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.PlayAnimation x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetEnableTransformView x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_CurrentSiteType x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_Position x1
        // Async call: UnityEngine.Transform.get_forward x1
        // Generated implementations: 2, 2312 bytes total.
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

    protected override void OnEnd()
    {
        Extensions.CancellationTokenSourceExtensions.SafeCancel(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarModel.SetSiteChangingFlag(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarPresenter.SetMeshRendererUpdateWhenOffScreen(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarPresenter.SetEnableTransformView(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetTransparencyEnabled);

    B5:
        UnresolvedCall();
    }

    protected override void OnEnter()
    {
        Extensions.CancellationTokenSourceExtensions.SafeCreate(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
        goto B5;
        goto B5;

    B5:
        // cmp w1, #1
        if (ArmCondition.NE) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B8;
        UnresolvedCall();
        return;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask OnEntrySite()
    {
        // Async MoveNext: 1156 bytes, 74 blocks, 30 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ResetFacial x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetImmediatelyExecuteNextObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_CurrentStateType x1
        // Generated implementations: 2, 1168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    protected override void OnUpdateState()
    {
        return;
    }

    private UniTask PlayKnockDoorSE(CancellationToken ct)
    {
        // Async MoveNext: 1200 bytes, 68 blocks, 26 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.SoundManager.GetPlayback x1
        // Async call: Sekai.SoundManager.PlaySE x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1336 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowAfterOneFrame()
    {
        // Async MoveNext: 980 bytes, 63 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetTransparencyEnabled x1
        // Generated implementations: 2, 992 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowTweet()
    {
        // Async MoveNext: 3760 bytes, 241 blocks, 90 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x6
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.MasterDataManager.GetAllMasterMysekaiCharacterTalkTweetHousingRoomSiteEntry x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiCharacterTalkTweet x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiCharacterTalkTweetWithoutRelatedTalkByCharacterUnitId x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindPlayer x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetRotateTime x1
        // Async call: Sekai.Mysekai.NPCAvatarChangeSiteState.CanShowEntryReaction x1
        // Async call: Sekai.Mysekai.NPCAvatarChangeSiteState.HideTweet x1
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
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Transform.get_position x2
        // Generated implementations: 4, 3916 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask WaitForNotMoveModeEnd(CancellationToken ct)
    {
        // Async MoveNext: 1000 bytes, 54 blocks, 23 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 2, 1012 bytes total.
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

    private UniTask WaitForOtherNPCLeaveDoor(CancellationToken ct)
    {
        // Async MoveNext: 1248 bytes, 64 blocks, 25 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 5, 1724 bytes total.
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

    private UniTask WaitForPlayerLeaveDoor(CancellationToken ct)
    {
        // Async MoveNext: 1344 bytes, 76 blocks, 30 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindPlayer x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1568 bytes total.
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

    public override bool get_CanIntercept()
    {
        return Result();
    }

    public override NPCActionStateType get_CurrentActionStateType()
    {
        return Result();
    }

}
