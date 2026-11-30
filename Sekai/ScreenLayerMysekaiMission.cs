// Sekai.ScreenLayerMysekaiMission
namespace Sekai;

class ScreenLayerMysekaiMission
{
    public ScreenLayerMysekaiMission()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMissionService>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void CheckAndShowRuleSlide()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B14;
        _ = ClientConfig.Mysekai.MissionCanvas;
        // cmp w19, w0
        if (ArmCondition.NE) goto B6;
        TutorialUtility.ShowTutorialSlideByType(/* … */);
        goto B12;

    B6:
        _ = ClientConfig.Mysekai.MissionGoods;
        // cmp w19, w0
        if (ArmCondition.NE) goto B8;
        TutorialUtility.ShowTutorialSlideByType(/* … */);
        goto B12;

    B8:
        _ = ClientConfig.Mysekai.MissionPhoto;
        // cmp w19, w0
        if (ArmCondition.NE) goto B10;
        TutorialUtility.ShowTutorialSlideByType(/* … */);
        goto B12;

    B10:
        _ = ClientConfig.Mysekai.MissionSketch;
        // cmp w19, w0
        if (ArmCondition.NE) goto B12;
        TutorialUtility.ShowTutorialSlideByType(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
        goto B30;

    B14:
        UnresolvedCall();
        goto B30;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        TailCall(CP.LogUtility.LogException);

    B29:
        UnresolvedCall();
        UnresolvedCall();

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask ContinueNextMission(CancellationToken ct)
    {
        // Async MoveNext: 1072 bytes, 70 blocks, 30 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiMissionUtility.ShowMissionStart x1
        // Async call: Sekai.ScreenLayerMysekaiMission.CheckAndShowRuleSlide x1
        // Async call: Sekai.ScreenLayerMysekaiMission.UpdateCurrentPageStatus x1
        // Generated implementations: 2, 1084 bytes total.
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

    private List<MysekaiMissionListViewData> CreateMissionAllList()
    {
        // Generated implementations: 1, 28 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterMysekaiNormalMissionSheets(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B11;
        if (x21 == 0) goto B12;

    B5:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B17;

    B11:
        UnresolvedCall();
        if (x21 != 0) goto B5;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B6;

    B15:
        UnresolvedCall();

    B16:

    B17:
        CallIndirect(x8);

    B18:
        if (x20 == 0) goto B64;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B89;
        if (x20 == 0) goto B65;
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        if (x0 == 0) goto B66;
        Mysekai.MysekaiMissionUtility.GetParentMission(/* … */);
        Mysekai.MysekaiMissionUtility.CreateViewData(/* … */);
        Mysekai.MysekaiMissionUtility.GetChildMissions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x22 == 0) goto B43;

    B36:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.MysekaiMissionUtility.CreateViewData(/* … */);
        UnresolvedCall();
        goto B36;

    B43:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B50;

    B44:

    B45:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B68;
        // cmp w23, #7
        if (ArmCondition.EQ) goto B48;
        if (w23 != 0) goto B89;

    B48:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMissionListViewData>(/* … */);
        if (x19 == 0) goto B69;
        UnresolvedCall();
        goto B18;

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.MysekaiMissionUtility.CreateViewData(/* … */);
        UnresolvedCall();
        goto B70;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;

    B62:
        // cmp w23, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        goto B45;

    B64:
        UnresolvedCall();
        goto B70;

    B65:
        UnresolvedCall();
        goto B70;

    B66:
        UnresolvedCall();
        goto B70;

    B67:
        UnresolvedCall();
        goto B70;

    B68:
        UnresolvedCall();
        goto B70;

    B69:
        UnresolvedCall();

    B70:

    B71:
        UnresolvedCall();
        goto B87;
        goto B86;
        goto B76;
        goto B86;
        goto B86;

    B76:
        goto B87;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;
        goto B86;

    B86:

    B87:
        // cmp w23, #1
        if (ArmCondition.NE) goto B100;
        UnresolvedCall();
        UnresolvedCall();

    B89:
        if (x20 == 0) goto B97;
        if (x9 == 0) goto B94;

    B92:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B95;
        if (ArmCondition.NE) goto B92;

    B94:
        UnresolvedCall();
        goto B96;

    B95:

    B96:
        CallIndirect(x8);

    B97:
        if (x0 != 0) goto B99;
        return Result();

    B99:
        UnresolvedCall();

    B100:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private int GetNextPageIndex()
    {
        return Result();
    }

    private void InitializePage()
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
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B26;
        Mysekai.MysekaiMissionPage.Setup(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B27;
        Mysekai.MysekaiMissionPage.SetX(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        Mysekai.MysekaiMissionPage.SetX(/* … */);
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B27;
        Mysekai.MysekaiMissionUtility.GetCurrentMissionSheetId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B27;
        Mysekai.MysekaiMissionView.Initialize(/* … */);
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.HideMysekaiMultiplayUI(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnClickBulkReceiveButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        Mysekai.MysekaiMissionUtility.GetCurrentMissionSheetId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiMissionService.BulkReceive);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnClickMissionListButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        ScreenLayerMysekaiMission.CreateMissionAllList(/* … */);
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerMysekaiMission.CreateMissionAllList(/* … */);
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiMissionListDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private void OnClickMysekaiMissionCell(MysekaiMissionViewData viewData, bool isAchieved)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B8;
        if (x19 == 0) goto B18;
        if (x8 == 0) goto B18;
        // cmp w8, #0x29
        if (ArmCondition.NE) goto B13;
        if (w8 == 0) goto B16;
        if (w8 == 0) goto B17;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B18;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B18;
        TailCall(Sekai.Mysekai.MysekaiMissionDetailDialog.SetupProgress);

    B13:
        Mysekai.MysekaiMissionUtility.GetCurrentMissionSheetId(/* … */);
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B18;
        TailCall(Sekai.Mysekai.MysekaiMissionService.Receive);

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B17:
        TailCall(Sekai.ScreenLayerMysekaiMission.OnClickBulkReceiveButton);

    B18:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        Mysekai.MysekaiMissionPage.Dispose(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        AssetManager.ForceDispose(/* … */);
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B18;
        goto B18;

    B18:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFinishReceive(bool isSuccess, UserMysekaiNormalMissionRewardResponse response)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        ScreenLayerMysekaiMission.ShowRewards(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B4:
        return;
    }

    private void OnFinishReceiveDialog(bool isComplete)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B12;
        Mysekai.MysekaiMissionUtility.IsAllCompleted(/* … */);
        if (w0 != 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B43;
        UserDataManager.ContainsTemporaryCache(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;
        TailCall(Sekai.ScreenManager.BackUIScreen);

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;
        ScreenManager.DisableTapScreen(/* … */);
        if (x8 == 0) goto B43;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x20 == 0) goto B43;
        if (x20 == 0) goto B43;
        if (x0 == 0) goto B43;
        Mysekai.MysekaiMissionView.CreateMissionList(/* … */);
        if (x0 == 0) goto B43;
        Mysekai.MysekaiMissionView.Refresh(/* … */);
        ScreenLayerMysekaiMission.UpdateCurrentPageStatus(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B43;
        ScreenManager.EnableTapScreen(/* … */);
        if (w8 == 0) goto B26;
        if (w8 == 0) goto B27;

    B25:
        return;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B27:
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B43;
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        Mysekai.MysekaiMissionUtility.GetCurrentMissionSheetId(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B43;
        Mysekai.MysekaiMissionService.Receive(/* … */);
        return;

    B40:
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B43:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerMysekaiMission.InitializePage(/* … */);
        ScreenLayerMysekaiMission.SetupEvent(/* … */);
        if (x20 == 0) goto B18;
        if (x0 == 0) goto B18;
        Mysekai.MysekaiMissionView.CreateMissionList(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.MysekaiMissionView.Refresh(/* … */);
        ScreenLayerMysekaiMission.UpdateCurrentPageStatus(/* … */);
        ScreenLayerMysekaiMission.SetupTutorial(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B18;
        UserDataManager.TryGetTemporaryCache<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B17;

    B11:
        if (x19 == 0) goto B18;

    B12:
        UserDataManager.RemoveTemporaryCache(/* … */);

    B13:
        return;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B11;

    B17:
        UnresolvedCall();
        if (x19 != 0) goto B12;

    B18:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    public override void OnWillExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.ShowMysekaiMultiplayUI(/* … */);
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void RefreshScreenView(MysekaiMissionPage page)
    {
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B4;
        Mysekai.MysekaiMissionView.CreateMissionList(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiMissionView.Refresh);

    B4:
        UnresolvedCall();
    }

    private void SetupEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B7:
        UnresolvedCall();
    }

    private void SetupSiteExpand(MysekaiMissionService service)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B23;
        if (x8 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B26;
        Mysekai.MysekaiRankUtility.GetSiteExpandUnlock(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B27;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B28;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        goto B14;

    B13:

    B14:
        CallIndirect(x8);
        if (x19 == 0) goto B29;
        // cmp w8, #2
        if (ArmCondition.HS) goto B22;
        if (x0 == 0) goto B30;
        _ = Mysekai.MysekaiSiteModel.SiteCategory;
        // cmp w0, w8
        if (ArmCondition.NE) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if (x19 == 0) goto B31;
        UserDataManager.AddTemporaryCache(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
        goto B50;

    B24:
        UnresolvedCall();
        goto B50;

    B25:
        UnresolvedCall();
        goto B50;

    B26:
        UnresolvedCall();
        goto B50;

    B27:
        UnresolvedCall();
        goto B50;

    B28:
        UnresolvedCall();
        goto B50;

    B29:
        UnresolvedCall();
        goto B50;

    B30:
        UnresolvedCall();
        goto B50;

    B31:
        UnresolvedCall();
        goto B50;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;

    B44:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        CP.LogUtility.LogException(/* … */);
        return;

    B49:
        UnresolvedCall();
        UnresolvedCall();

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupTutorial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B7;
        if (w8 != 0) goto B8;
        goto B18;

    B7:
        UnresolvedCall();
        if (w8 == 0) goto B18;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        // cmp w8, #2
        if (ArmCondition.NE) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B18;
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B19;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    private UniTask ShowMissionComplete(int missionSheetId)
    {
        // Async MoveNext: 1064 bytes, 69 blocks, 30 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiMissionUtility.ShowMissionComoplete x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1076 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask ShowRewards(UserMysekaiNormalMissionRewardResponse response, MysekaiMissionService service, Action<bool> onFinished, CancellationToken ct)
    {
        // Async MoveNext: 5060 bytes, 373 blocks, 131 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x6
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: MysekaiUserDataUtility.GetFixtureMaxCount x2
        // Async call: MysekaiUserDataUtility.GetMaterialMaxCount x2
        // Async call: Sekai.ChainDialogPlayer.Play x2
        // Async call: Sekai.ChainDialogPlayer.get_DialogCount x2
        // Async call: Sekai.Mysekai.MysekaiMissionService.get_IsCompleteSheet x2
        // Async call: Sekai.Mysekai.MysekaiMissionService.get_IsFixturePossessionLevelUp x1
        // Async call: Sekai.Mysekai.MysekaiMissionService.get_IsMaterialPossessionLevelUp x1
        // Async call: Sekai.Mysekai.MysekaiMissionService.get_IsSekaiRankUp x1
        // Async call: Sekai.Mysekai.MysekaiMissionService.get_IsTracdeMachineLevelUp x1
        // Async call: Sekai.Mysekai.MysekaiRankUtility.OpenMysekaiRankReleaseDialogAsync x1
        // Async call: Sekai.Mysekai.MysekaiRankUtility.OpenMysekaiRankUpDialogAsync x1
        // Async call: Sekai.Mysekai.MysekaiResourceUtility.CreateChainPlayerStatusUpdateDialog x3
        // Async call: Sekai.ScreenLayerMysekaiMission.SetupSiteExpand x1
        // Async call: Sekai.ScreenManager.CreateChainDialogPlayer x1
        // Async call: Sekai.ScreenManager.GetActiveDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.UIUtility.ShowRewardDialog x1
        // Async call: Sekai.UserDataManager.GetUnreadTopics x1
        // Async call: Sekai.WordingManager.Get x2
        // Async call: System.Action..ctor x3
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Int32.ToString x6
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 6, 5260 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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

    private UniTask StartNextMission(CancellationToken ct)
    {
        // Async MoveNext: 1660 bytes, 111 blocks, 49 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiMissionUtility.ShowMissionStart x1
        // Async call: Sekai.ScreenLayerMysekaiMission.CheckAndShowRuleSlide x1
        // Async call: Sekai.ScreenLayerMysekaiMission.TurnPage x1
        // Async call: Sekai.ScreenLayerMysekaiMission.UpdateCurrentPageStatus x1
        // Generated implementations: 2, 1672 bytes total.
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

    private UniTask TurnPage(CancellationToken ct)
    {
        // Async MoveNext: 2952 bytes, 199 blocks, 73 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: DG.Tweening.ShortcutExtensions.DOScale x2
        // Async call: DG.Tweening.ShortcutExtensions46.DOAnchorPosX x2
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x2
        // Async call: Sekai.Mysekai.MysekaiMissionPage.SetX x1
        // Async call: Sekai.Mysekai.MysekaiMissionUtility.GetCurrentMissionSheetId x1
        // Async call: Sekai.Mysekai.MysekaiMissionView.Initialize x1
        // Async call: Sekai.ScreenLayerMysekaiMission.GetNextPageIndex x2
        // Async call: Sekai.ScreenLayerMysekaiMission.RefreshScreenView x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x2
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x2
        // Async call: UnityEngine.Component.get_gameObject x3
        // Async call: UnityEngine.Component.get_transform x2
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Transform.set_localScale x2
        // Generated implementations: 2, 2964 bytes total.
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

    private void UpdateCurrentPageStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        Mysekai.MysekaiMissionView.GetReceivableMissionAll(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        if (x0 == 0) goto B8;
        // cmp w8, #0
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        UnresolvedCall();
    }

}
