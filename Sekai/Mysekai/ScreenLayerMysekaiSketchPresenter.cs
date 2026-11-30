// Sekai.Mysekai.ScreenLayerMysekaiSketchPresenter
namespace Sekai.Mysekai;

class ScreenLayerMysekaiSketchPresenter
{
    public ScreenLayerMysekaiSketchPresenter()
    {
        TailCall(System.Object..ctor);
    }

    public void Dispose()
    {
        if (x20 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        Mysekai.ActionButton.MysekaiActionInternalButton.SetActive(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.MysekaiSketchFixtureSelectorIcon.SetSketchSelectorIconVisible(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.ScreenLayerMysekaiSketchView.Dispose(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiSketchModel.UpdateFixtureControllers);

    B7:
        UnresolvedCall();
    }

    private void OnCancel()
    {
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiSketchPresenter.SetUIView);
    }

    private void OnClickChangeTargetLeft()
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.PL) goto B7;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B13;
        _ = Mysekai.FixtureController.FixtureId;
        if (x21 == 0) goto B13;
        if (x0 == 0) goto B13;
        Mysekai.ScreenLayerMysekaiSketchView.ChangeTarget(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.ActionButton.SelectFixtureHeadUpDisplayPresenter.ChangeSelectSketchFixture(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void OnClickChangeTargetRight()
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B10;
        // cmp w10, w9
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B11;
        _ = Mysekai.FixtureController.FixtureId;
        if (x21 == 0) goto B11;
        if (x0 == 0) goto B11;
        Mysekai.ScreenLayerMysekaiSketchView.ChangeTarget(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.ActionButton.SelectFixtureHeadUpDisplayPresenter.ChangeSelectSketchFixture(/* … */);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void OnClickSketchButton(UserResource resource)
    {
        // Generated implementations: 2, 296 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B30;
        UnresolvedCall();
        if (x8 == 0) goto B30;
        if (x9 == 0) goto B30;
        // cmp w9, #0
        if (ArmCondition.LE) goto B16;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (x19 == 0) goto B30;
        if (x8 == 0) goto B30;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B30;
        _ = Mysekai.FixtureController.FixtureId;
        Mysekai.SketchUtility.IsFixtureCanSketch(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if (x8 == 0) goto B30;
        Mysekai.SketchUtility.HasTargetBluePrint(/* … */);
        if (w0 == 0) goto B23;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        goto B20;

    B16:
        TailCall(Sekai.Mysekai.SketchUtility.ShowBluePrintEmptyDialogIfNeed);

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:

    B20:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B30;
        Mysekai.ScreenLayerMysekaiSketchView.OpenSketchResultSubWindowDialog(/* … */);

    B22:
        return;

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B30;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B30;
        MysekaiSketchDialog.Setup(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B30:
        UnresolvedCall();
    }

    private void OnEnterCollisionFixture(ICollisionObject obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B10;

    B8:
        return;

    B9:
        CallIndirect(x8);
        if (w0 != 0) goto B8;

    B10:
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiSketchPresenter.UpdateTarget);

    B11:
        UnresolvedCall();
    }

    private UniTask OnExecuteSketch(FixtureController target)
    {
        // Async MoveNext: 1704 bytes, 87 blocks, 34 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.Mysekai.MysekaiMissionUtility.SetNoticeWait x2
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiSketchPresenter.SetUIView x1
        // Async call: Sekai.Mysekai.SketchUtility.ExecutePostUserMysekaiSketchApi x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x2
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 1940 bytes total.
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

    private void OnExitCollisionObject(ICollisionObject obj)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B10;

    B8:
        return;

    B9:
        CallIndirect(x8);
        if (w0 != 0) goto B8;

    B10:
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiSketchPresenter.UpdateTarget);

    B11:
        UnresolvedCall();
    }

    private void OnSketchingTapScreen()
    {
        return;
    }

    private UniTask OnSuccessApi(FixtureController target, int sketchTargetBpId)
    {
        // Async MoveNext: 3696 bytes, 246 blocks, 97 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x6
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAny x1
        // Async call: Sekai.Mysekai.FieldCamera.ChangeState x2
        // Async call: Sekai.Mysekai.FieldCamera.get_CurrentState x1
        // Async call: Sekai.Mysekai.MysekaiMissionUtility.SetNoticeWait x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.ChangeState x2
        // Async call: Sekai.Mysekai.PlayerAvatarView.ClearAvatarItem x1
        // Async call: Sekai.Mysekai.PlayerStateActionData.SetInterceptFlag x2
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiSketchPresenter.UpdateInfo x1
        // Async call: Sekai.Mysekai.SketchUtility.ShowSketchResultDialog x1
        // Async call: Sekai.UI.CustomButton.SetActive x3
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.TimeSpan.FromSeconds x3
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Generated implementations: 4, 3724 bytes total.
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

    private void SetUIView(bool enable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        Mysekai.MysekaiUtility.EnableJoyStick(/* … */);
        if (w20 == 0) goto B11;

    B3:
        HeaderUtility.ShowBackUIScreen(/* … */);
        if (x21 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        DG.Tweening.DOTween.Kill(/* … */);
        goto B17;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        Mysekai.MysekaiUtility.EnableJoyStick(/* … */);
        if (w20 != 0) goto B3;

    B11:
        HeaderUtility.HideBackUIScreen(/* … */);
        if (x21 == 0) goto B18;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        DG.Tweening.DOTween.Kill(/* … */);

    B17:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        TailCall(Unresolved);

    B18:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerMysekaiSketchView view)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        Mysekai.ScreenLayerMysekaiSketchPresenter.SetupModel(/* … */);
        Mysekai.ScreenLayerMysekaiSketchPresenter.SetupView(/* … */);
        Mysekai.ScreenLayerMysekaiSketchPresenter.SetupCollisionAction(/* … */);
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<Mysekai.ActionButton.SelectFixtureHeadUpDisplayPresenter>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ActionButton.SelectFixtureHeadUpDisplayPresenter.SetupSelectFixtureHeadUpDisplay);

    B5:
        UnresolvedCall();
    }

    private void SetupCollisionAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.SetupCollisionEvent);

    B5:
        UnresolvedCall();
    }

    private void SetupModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiItemModel>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void SetupView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B8;
        Mysekai.ScreenLayerMysekaiSketchView.Setup(/* … */);
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B8;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void ShowNotTargetFixtureSubWindow(Action onClose)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B6;

    B3:
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiSketchView.OpenSketchResultSubWindowDialog);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void Update()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.ActionButton.SelectFixtureHeadUpDisplayPresenter.Update);

    B2:
        UnresolvedCall();
    }

    private void UpdateInfo(FixtureController target)
    {
        // Generated implementations: 1, 68 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiItemModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x9 == 0) goto B13;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B13;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.ScreenLayerMysekaiSketchView.ChangeTarget(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.ActionButton.SelectFixtureHeadUpDisplayPresenter.ChangeSelectSketchFixture(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private void UpdateTarget()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.SketchUtility.GetCollideFixtureControllers(/* … */);
        if (x20 == 0) goto B28;
        Mysekai.ScreenLayerMysekaiSketchModel.UpdateFixtureControllers(/* … */);
        if (x8 == 0) goto B28;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B14;
        if (x8 == 0) goto B28;
        if (x20 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        Mysekai.ActionButton.MysekaiActionInternalButton.SetActive(/* … */);
        if (x0 == 0) goto B28;
        Mysekai.MysekaiSketchFixtureSelectorIcon.SetSketchSelectorIconVisible(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        Mysekai.MysekaiSketchFixtureSelectorIcon.SetActiveChangeTargetButton(/* … */);
        if (x0 == 0) goto B28;
        TailCall(Sekai.Mysekai.ActionButton.SelectFixtureHeadUpDisplayPresenter.ResetFollowTarget);

    B14:
        if (x8 == 0) goto B28;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B28;
        _ = Mysekai.FixtureController.FixtureId;
        if (x21 == 0) goto B28;
        if (x0 == 0) goto B28;
        Mysekai.ScreenLayerMysekaiSketchView.ChangeTarget(/* … */);
        if (x0 == 0) goto B28;
        Mysekai.ActionButton.SelectFixtureHeadUpDisplayPresenter.ChangeSelectSketchFixture(/* … */);
        if (x20 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        Mysekai.ActionButton.MysekaiActionInternalButton.SetActive(/* … */);
        if (x0 == 0) goto B28;
        Mysekai.MysekaiSketchFixtureSelectorIcon.SetSketchSelectorIconVisible(/* … */);
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B28;
        if (x0 == 0) goto B28;
        // cmp w8, #1
        Mysekai.MysekaiSketchFixtureSelectorIcon.SetActiveChangeTargetButton(/* … */);
        return;

    B28:
        UnresolvedCall();
    }

}
