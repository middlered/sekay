// Sekai.EventBreakTimeController
namespace Sekai;

class EventBreakTimeController
{
    public EventBreakTimeController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private bool DetermineInitialVisibility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        // cmp w8, #8
        if (ArmCondition.NE) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B8;
        goto B12;

    B8:
        EventBreakTimeUtility.IsSetEventBreakTimeMaster(/* … */);
        if (w0 == 0) goto B12;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        return Result();

    B12:
        return Result();

    B13:
        if (x19 == 0) goto B18;
        if (x8 == 0) goto B17;
        EventBreakTimeModel.CalculateDisplayCurrentPoint(/* … */);
        if (x8 == 0) goto B18;
        // cmp w0, w8
        return Result();

    B17:
        return Result();

    B18:
        UnresolvedCall();
    }

    private UniTask FetchLatestBreakTimeDataFromServer()
    {
        // Async MoveNext: 1392 bytes, 87 blocks, 34 conditional branches.
        // Async call: Sekai.EventBreakTimeController.UpdateView x1
        // Async call: Sekai.EventBreakTimeModel.Refresh x1
        // Async call: Sekai.Service.EventBreakTimeDataService..ctor x1
        // Async call: Sekai.Service.EventBreakTimeDataService.LoadEventBreakTimeData x1
        // Generated implementations: 2, 1404 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private EventBreakTimeViewData GetLatestViewData()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B5;
        EventBreakTimeModel.Refresh(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.EventBreakTimeModel.CreateViewData);

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    private void HandleAutoDisplayToggle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B33;
        // cmp w8, #8
        if (ArmCondition.NE) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B8:
        if (w8 != 0) goto B32;
        if (x20 == 0) goto B33;
        if (x8 == 0) goto B37;
        EventBreakTimeModel.CalculateDisplayCurrentPoint(/* … */);
        if (x8 == 0) goto B33;
        // cmp w0, w8

    B37:
        // cmp w9, w8
        if (ArmCondition.NE) goto B14;

    B32:
        return;

    B14:
        if (x8 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B44;
        if (w9 == 0) goto B45;

    B40:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;
        goto B26;

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B46;
        if (w9 == 0) goto B47;

    B43:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;
        goto B30;

    B44:
        UnresolvedCall();
        if (w9 != 0) goto B40;

    B45:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B26:
        if (x0 == 0) goto B33;
        TailCall(Sekai.UI.UIPartsEventBreakTimeGauge.Show);

    B46:
        UnresolvedCall();
        if (w9 != 0) goto B43;

    B47:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B30:
        if (x0 == 0) goto B33;
        TailCall(Sekai.UI.UIPartsEventBreakTimeGauge.Hide);

    B33:
        UnresolvedCall();
    }

    public void HideGauge(bool useAnimation = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.UIPartsEventBreakTimeGauge.Hide);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void Initialize(bool useInfoButton = false, bool useAnimation = true, EventBreakTimeDisplayMode displayMode = (EventBreakTimeDisplayMode)0)
    {
        EventBreakTimeUtility.IsSetEventBreakTimeMaster(/* … */);
        if (w0 == 0) goto B3;
        EventBreakTimeController.InitializeModel(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        TailCall(Sekai.EventBreakTimeController.SetupGaugeView);

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B6:
        return;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B9:
        if (x0 == 0) goto B11;
        UI.UIPartsEventBreakTimeGauge.Hide(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private bool InitializeModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;

    B4:
        EventBreakTimeModel.Initialize(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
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
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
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
        UnresolvedCall();
    }

    private bool IsMysekaiTutorial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        // cmp w8, #8
        if (ArmCondition.NE) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        return Result();

    B11:
        return Result();

    B8:
        UnresolvedCall();
    }

    private void SetupDisplaySettings(EventBreakTimeDisplayMode displayMode)
    {
        return;
    }

    private void SetupGaugeView(bool useInfoButton, bool useAnimation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (x0 == 0) goto B13;
        EventBreakTimeModel.CreateViewData(/* … */);
        EventBreakTimeController.DetermineInitialVisibility(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B13;
        UI.UIPartsEventBreakTimeGauge.SetupView(/* … */);
        if ((w22 & (1UL << 0)) != 0) goto B12;
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B8:
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.UIPartsEventBreakTimeGauge.Hide);

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private bool ShouldShowGauge()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        // cmp w8, #8
        if (ArmCondition.NE) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        return Result();

    B10:
        if (x19 == 0) goto B15;
        if (x8 == 0) goto B14;
        EventBreakTimeModel.CalculateDisplayCurrentPoint(/* … */);
        if (x8 == 0) goto B15;
        // cmp w0, w8
        return Result();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    private void ShowGauge(bool useAnimation = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.UIPartsEventBreakTimeGauge.Show);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ShowGaugeWithRefresh(bool useAnimation, bool useEffect)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        EventBreakTimeUtility.IsSetEventBreakTimeMaster(/* … */);
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B14;
        EventBreakTimeModel.Refresh(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B6:
        if (w20 == 0) goto B13;

    B7:
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.UIPartsEventBreakTimeGauge.ShowBlinkEffect);

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B11:
        if (x0 == 0) goto B14;
        UI.UIPartsEventBreakTimeGauge.Show(/* … */);
        if (w20 != 0) goto B7;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void ShowNotification()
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
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiNotice.NoticeEventBreakTimeReachBorder);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void StopUpdate()
    {
        return;
    }

    private void Update()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        EventBreakTimeUtility.IsSetEventBreakTimeMaster(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        EventBreakTimeController.UpdateBreakTimeData(/* … */);
        TailCall(Sekai.EventBreakTimeController.UpdateBalloonIfNeeded);

    B3:
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B11;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B9:
        if (x0 == 0) goto B13;
        UI.UIPartsEventBreakTimeGauge.Hide(/* … */);

    B11:

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private void UpdateBalloonIfNeeded()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B6:
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B8;

    B7:
        return;

    B8:
        _ = UnityEngine.Time.time;
        if (x0 == 0) goto B10;
        EventBreakTimeModel.Refresh(/* … */);
        TailCall(Sekai.EventBreakTimeController.UpdateView);

    B10:
        UnresolvedCall();
    }

    private void UpdateBreakTimeData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B18;
        EventBreakTimeModel.Refresh(/* … */);
        if (x20 == 0) goto B18;
        EventBreakTimeModel.CalculateDecreaseCount(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B13;
        EventBreakTimeModel.UpdateBreakTimeData(/* … */);
        if (x0 == 0) goto B18;
        EventBreakTimeModel.DetectPointChange(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = UnityEngine.Application.internetReachability;
        if (w0 == 0) goto B17;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B16;

    B13:
        if (x0 == 0) goto B18;
        EventBreakTimeModel.DetectPointChange(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        EventBreakTimeController.UpdateView(/* … */);

    B16:
        EventBreakTimeController.HandleAutoDisplayToggle(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void UpdateView()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        EventBreakTimeModel.CreateViewData(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.UI.UIPartsEventBreakTimeGauge.UpdateView);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

}
