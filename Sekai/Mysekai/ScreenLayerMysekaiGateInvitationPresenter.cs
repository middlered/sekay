// Sekai.Mysekai.ScreenLayerMysekaiGateInvitationPresenter
namespace Sekai.Mysekai;

class ScreenLayerMysekaiGateInvitationPresenter
{
    public ScreenLayerMysekaiGateInvitationPresenter()
    {
        TailCall(System.Object..ctor);
    }

    private void ApplyNPCVisitCount(int characterUnitId, int visitCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetVisitCount);

    B5:
        UnresolvedCall();
    }

    private UniTask CancelReserveProcessAsync()
    {
        // Async MoveNext: 912 bytes, 46 blocks, 18 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiGateUtility.ExecuteMysekaiGateReserveCancelApiAsync x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.ShowCancelInvitationCompleteDialog x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.ShowNotCancelInvitationExpiredPassDialog x1
        // Async call: Sekai.Mysekai.MysekaiUtility.HasMysekaiColorfulPass x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiGateInvitationModel.Refresh x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiGateInvitationView.Refresh x1
        // Async call: System.Action..ctor x1
        // Generated implementations: 2, 924 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void Close()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if (x0 == 0) goto B5;
        Mysekai.ScreenLayerMysekaiGateInvitationView.Dispose(/* … */);
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B4;
        TailCall(Sekai.ScreenLayerMysekaiGateInvitationViewModel.Dispose);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void OnCancelReserve()
    {
        // Generated implementations: 1, 172 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B11;

    B9:
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B3:
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Mysekai.MysekaiGateUtility.ShowCancelInvitationConfirmDialog);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B11:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Mysekai.MysekaiGateUtility.ShowNotCancelInvitationExpiredPassDialog);

    B8:
        UnresolvedCall();
    }

    private void OnClickInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

    private UniTask OnEndCutScene(UserMysekaiGateCharacterVisitResponse response)
    {
        // Async MoveNext: 3232 bytes, 215 blocks, 77 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x6
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.AvatarDataStore.DisposeNPC x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x2
        // Async call: Sekai.Mysekai.FixtureController.get_ActionPoints x1
        // Async call: Sekai.Mysekai.FixtureManager.GetGateFixture x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayNPCController.CreateNPC x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceUpdateObjective x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.Show x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective x1
        // Async call: Sekai.ScreenManager.WhiteOut x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Linq.Enumerable.First<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Quaternion.Internal_FromEulerRad x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 5, 3520 bytes total.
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

    private void OnRefreshReserveWaitingTime()
    {
        if (x20 == 0) goto B5;
        Mysekai.MysekaiGateUtility.GetReserveWaitingTime(/* … */);
        if (x0 == 0) goto B6;
        ScreenLayerMysekaiGateInvitationViewModel.SetReserveWaitingTime(/* … */);

    B6:
        if (x19 == 0) goto B5;
        Mysekai.ScreenLayerMysekaiGateInvitationView.RefreshReserveWaitingTimeBalloon(/* … */);
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGateInvitationView.RefreshUnitTabListVisible);

    B5:
        UnresolvedCall();
    }

    private void OnReserve()
    {
        // Generated implementations: 1, 204 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B11;

    B9:
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B3:
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Mysekai.MysekaiGateUtility.ShowSendInvitationConfirmDialog);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B11:
        UnresolvedCall();
        Mysekai.MysekaiUtility.HasMysekaiColorfulPass(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B12:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Mysekai.MysekaiGateUtility.ShowNotInvitationExpiredPassDialog);

    B8:
        UnresolvedCall();
    }

    private void OnSelectCharacter(int gameCharacterUnitId)
    {
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B3;
        ScreenLayerMysekaiGateInvitationViewModel.SetSelectedGameCharacterUnitId(/* … */);

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGateInvitationView.RefreshSelectCharacter);

    B5:
        UnresolvedCall();
    }

    private void OnSwitchUnit(int index)
    {
        if (x21 == 0) goto B15;
        if (x0 == 0) goto B3;
        ScreenLayerMysekaiGateInvitationViewModel.SetSelectedGameCharacterUnitId(/* … */);
        if (x21 == 0) goto B15;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if ((w20 & (1UL << 31)) != 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x8 == 0) goto B15;
        // cmp w8, w20
        if (ArmCondition.LE) goto B12;
        Mysekai.ScreenLayerMysekaiGateInvitationModel.ApplyCurrentUnit(/* … */);

    B12:
        if (x0 == 0) goto B15;
        Mysekai.ScreenLayerMysekaiGateInvitationView.Refresh(/* … */);
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGateInvitationView.PlayViewInAnimationWithSE);

    B15:
        UnresolvedCall();
    }

    private UniTask PlayInviteCutSceneAsync(int selectedGameCharacterUnitId, Func<UniTask> onEndCutScene)
    {
        // Async MoveNext: 1528 bytes, 96 blocks, 38 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiCutScene x1
        // Async call: Sekai.Mysekai.CutSceneExecutor.PlayAsync x1
        // Async call: Sekai.Mysekai.FixtureController.get_ViewObject x1
        // Async call: Sekai.Mysekai.FixtureManager.GetGateFixture x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Generated implementations: 2, 1540 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void PlayViewInAnimationWithSE()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGateInvitationView.PlayViewInAnimationWithSE);

    B2:
        UnresolvedCall();
    }

    private void Refresh()
    {
        if (x0 == 0) goto B3;
        Mysekai.ScreenLayerMysekaiGateInvitationModel.Refresh(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGateInvitationView.Refresh);

    B3:
        UnresolvedCall();
    }

    private UniTask ReserveProcessAsync(CancellationToken ct)
    {
        // Async MoveNext: 6512 bytes, 394 blocks, 159 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.Mysekai.AvatarDataStore.IsExistNPC x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.ExecutePostUserMysekaiGateReserveApi x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.ShowNotInvitationExpiredPassDialog x1
        // Async call: Sekai.Mysekai.MysekaiGateUtility.ShowSendInvitationDialog x1
        // Async call: Sekai.Mysekai.MysekaiTalkDataStore.UpdateTalkList x1
        // Async call: Sekai.Mysekai.MysekaiUtility.HasMysekaiColorfulPass x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiGateInvitationModel.Refresh x2
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiGateInvitationView.Refresh x2
        // Async call: Sekai.MysekaiBootData.AddGateCharacters x1
        // Async call: Sekai.ScreenLayerMysekaiGateInvitationViewModel.SetSelectedGameCharacterUnitId x2
        // Async call: Sekai.ScreenManager.WhiteIn x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture x1
        // Async call: System.Runtime.ExceptionServices.ExceptionDispatchInfo.Throw x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Generated implementations: 3, 6720 bytes total.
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

    public void Setup(ScreenLayerMysekaiGateInvitationView view, CancellationToken ct)
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B9;
        Mysekai.ScreenLayerMysekaiGateInvitationModel.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B9;
        Mysekai.ScreenLayerMysekaiGateInvitationModel.CreateViewModel(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiGateInvitationView.Setup);

    B9:
        UnresolvedCall();
    }

    public void SetupAnimation()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiGateInvitationPostView.RefreshAnimation);

    B3:
        UnresolvedCall();
    }

    public void ShowTutorialSlide(bool ignoreTopic)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.TutorialUtility.ShowTutorialSlideByType);
    }

}
