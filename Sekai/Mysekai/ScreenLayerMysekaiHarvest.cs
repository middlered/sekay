// Sekai.Mysekai.ScreenLayerMysekaiHarvest
namespace Sekai.Mysekai;

class ScreenLayerMysekaiHarvest
{
    public ScreenLayerMysekaiHarvest()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public void CancelBulkHarvestLongPress()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.BulkHarvestActionButton.CancelPress);

    B2:
        UnresolvedCall();
    }

    private void CheckAndNotifyMaxBreakPoint()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        _ = Mysekai.HarvestUserDataManager.Instance;
        if (x0 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;
        EventBreakTimeUtility.IsEventBreakPointOverMaxValueWithTimeDecrease(/* … */);
        if (w0 == 0) goto B23;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.FindObjectOfType<object>(/* … */);
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;
        if (x19 == 0) goto B16;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiNotice.NoticeEventBreakTimeMaxPoint);

    B23:
        return;

    B16:
        UnresolvedCall();
    }

    public UniTask ClickHarvestButton(ToolDataModel selectToolData, MysekaiSiteHarvestFixtureType fixtureType, StaminaData staminaData, HarvestToolState harvestToolState = (HarvestToolState)3)
    {
        // Async MoveNext: 1104 bytes, 69 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.ClientConfig.Mysekai.get_BoostStaminaAnimationSpeed x1
        // Async call: Sekai.Mysekai.HarvestUtility.GetHarvestActionTime x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1116 bytes total.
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

    private void Dispose()
    {
        if (x0 == 0) goto B3;
        Mysekai.ToolSelectorViewController.Dispose(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.SelectedToolView.Dispose(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.BulkHarvestActionButton.Dispose);

    B3:
        UnresolvedCall();
    }

    public void EnableMysekaiHarvestButton(bool enable)
    {
        if (x0 == 0) goto B5;
        Mysekai.MysekaiMenuUIContent.SetInteractableMenuButton(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.MysekaiMenuUIContent.SetInteractableMissionButton(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.MysekaiMenuUIContent.SetInteractableSiteMap(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.SelectedToolView.SetInteractable);

    B5:
        UnresolvedCall();
    }

    private void HideDashButton()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiDashActionButton.HideWithAnimation);

    B5:
        UnresolvedCall();
    }

    public void HideHarvestUI()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.BulkHarvestActionButton.SetToolSelectorOpen(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.SelectedToolView.Hide(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.HarvestActionButton.SetActive);

    B5:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Exsits;
        if (w0 == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B13;
        if (x9 == 0) goto B15;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B15:
        UnresolvedCall();
        goto B16;

    B10:

    B16:
        CallIndirect(x9);

    B12:
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B13:
        UnresolvedCall();
    }

    private void OnBulkHarvestLongPressCancel()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnBulkHarvestLongPressComplete()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnBulkHarvestLongPressStart()
    {
        if (x0 == 0) goto B7;
        _ = Mysekai.HarvestActionButton.IsLongTap;
        if (w0 == 0) goto B4;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.BulkHarvestActionButton.CancelPress);

    B4:
        if (x8 == 0) goto B6;
        TailJumpIndirect(x2);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnClickBulkHarvestActionCannotButton()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnClickHarvestActionButton()
    {
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B2;
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;

    B5:
        UnresolvedCall();
    }

    private void OnClickHarvestActionCannotButton()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B3;
        Mysekai.ToolSelectorViewController.Dispose(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.SelectedToolView.Dispose(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.BulkHarvestActionButton.Dispose);

    B3:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if (x0 == 0) goto B3;
        Mysekai.ToolSelectorViewController.Dispose(/* … */);
        if (x0 == 0) goto B3;
        Mysekai.SelectedToolView.Dispose(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.BulkHarvestActionButton.Dispose);

    B3:
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        return;
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) == 0) goto B21;
        Mysekai.ScreenLayerMysekaiHarvest.Setup(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B20:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;

    B3:
        if (w8 == 0) goto B10;

    B4:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B23;
        goto B17;

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.ScreenLayerMysekaiHarvest.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B22:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        Mysekai.MysekaiTutorialManager.TryExecuteProcess(/* … */);
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B17;

    B23:
        _ = ScreenManager.OnExecuteMysekaiBackKeyProcess;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B24;
        // cmp x9, x1
        if (ArmCondition.NE) goto B14;

    B24:
        TailCall(Sekai.ScreenManager.set_OnExecuteMysekaiBackKeyProcess);

    B17:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.BulkHarvestActionButton.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B9;
        Mysekai.BulkHarvestActionButton.RegisterActions(/* … */);
        Mysekai.ScreenLayerMysekaiHarvest.CheckAndNotifyMaxBreakPoint(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.SelectedToolView.Setup(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.ToolSelectorViewController.SetUp(/* … */);
        Mysekai.ScreenLayerMysekaiHarvest.HideHarvestUI(/* … */);
        if (x8 == 0) goto B17;
        TailJumpIndirect(x2);

    B17:
        return;

    B9:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B12:
        _ = ScreenManager.OnExecuteMysekaiBackKeyProcess;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B13;
        // cmp x9, x1
        if (ArmCondition.NE) goto B6;

    B13:
        ScreenManager.set_OnExecuteMysekaiBackKeyProcess(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B12;

    B9:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public void SetBulkHarvestActionButtonExecutable(bool isExecutable)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.BulkHarvestActionButton.SetExecutable);

    B2:
        UnresolvedCall();
    }

    public void SetToolSelectorOpen(bool isOpen)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.BulkHarvestActionButton.SetToolSelectorOpen);

    B2:
        UnresolvedCall();
    }

    private void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMenuUIContent.ContentData>(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.MysekaiMenuUIContent.Setup(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x0 == 0) goto B10;
        Mysekai.ActionButton.MysekaiDashActionButton.ShowWithAnimation(/* … */);
        if (w8 == 0) goto B9;
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI);

    B9:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI);

    B10:
        UnresolvedCall();
    }

    private void SetupCommonUIContent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMenuUIContent.ContentData>(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiMenuUIContent.Setup);

    B4:
        UnresolvedCall();
    }

    public void ShowBulkHarvestActionButton(bool isShow)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.BulkHarvestActionButton.SetAvailable);

    B2:
        UnresolvedCall();
    }

    public UniTask ShowBulkHarvestCannotBalloonAsync(string message)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.BulkHarvestActionButton.ShowCannotBalloonAsync);

    B2:
        UnresolvedCall();
    }

    private void ShowDashButton()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.ActionButton.MysekaiDashActionButton.ShowWithAnimation);

    B5:
        UnresolvedCall();
    }

    public UniTask ShowHarvestUI(ToolDataModel toolDataModel, int targetToolCount, MysekaiSiteHarvestFixtureType materialType, CancellationToken ct)
    {
        // Async MoveNext: 1016 bytes, 66 blocks, 27 conditional branches.
        // Async call: Sekai.Mysekai.HarvestActionButton.SetActive x1
        // Async call: Sekai.Mysekai.HarvestActionButton.UpdateToolIcon x1
        // Async call: Sekai.Mysekai.ScreenLayerMysekaiHarvest.UpdateToolView x1
        // Generated implementations: 2, 1028 bytes total.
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

    private void UpdateToolView(ToolDataModel toolDataModel, int targetToolCount, MysekaiSiteHarvestFixtureType materialType)
    {
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.BulkHarvestActionButton.SetToolSelectorOpen(/* … */);
        Mysekai.HarvestUtility.IsToolRequiredForHarvest(/* … */);
        if (x21 == 0) goto B10;
        if (w0 == 0) goto B10;
        // cmp w8, #0
        if (ArmCondition.LE) goto B10;
        if (x0 == 0) goto B14;
        Mysekai.SelectedToolView.UpdateContent(/* … */);
        if (x0 == 0) goto B14;
        Mysekai.SelectedToolView.Show(/* … */);
        // cmp w19, #2
        if (ArmCondition.GE) goto B12;
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.SelectedToolView.HideArrowImage);

    B10:
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.SelectedToolView.Hide);

    B12:
        if (x0 == 0) goto B14;
        TailCall(Sekai.Mysekai.SelectedToolView.ShowArrowImage);

    B14:
        UnresolvedCall();
    }

    public float get_BulkHarvestLongPressProgress()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.BulkHarvestActionButton.get_PressProgress);

    B2:
        UnresolvedCall();
    }

    public HarvestActionButton get_HarvestActionButton()
    {
        return Result();
    }

    public CustomButton get_HarvestActionCannotButton()
    {
        return Result();
    }

    public bool get_IsBulkHarvestLongPressing()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsCoolDown()
    {
        return Result();
    }

    public Action get_OnScreenStartAction()
    {
        return Result();
    }

    public SelectedToolView get_SelectedToolView()
    {
        return Result();
    }

    public UIPartsBalloon get_ToolNotHaveBalloon()
    {
        return Result();
    }

    public ToolSelectorViewController get_ToolSelectorViewController()
    {
        return Result();
    }

    public Action get_onBulkHarvestLongPressCancel()
    {
        return Result();
    }

    public Action get_onBulkHarvestLongPressComplete()
    {
        return Result();
    }

    public Action get_onBulkHarvestLongPressStart()
    {
        return Result();
    }

    public Action get_onClickBulkHarvestActionCannotButton()
    {
        return Result();
    }

    public Action get_onClickHarvestActionButton()
    {
        return Result();
    }

    public Action get_onClickHarvestActionCannotButton()
    {
        return Result();
    }

    public void set_OnScreenStartAction(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_onBulkHarvestLongPressCancel(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_onBulkHarvestLongPressComplete(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_onBulkHarvestLongPressStart(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_onClickBulkHarvestActionCannotButton(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_onClickHarvestActionButton(Action value)
    {
        TailCall(Unresolved);
    }

    public void set_onClickHarvestActionCannotButton(Action value)
    {
        TailCall(Unresolved);
    }

}
