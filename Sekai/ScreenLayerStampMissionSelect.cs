// Sekai.ScreenLayerStampMissionSelect
namespace Sekai;

class ScreenLayerStampMissionSelect
{
    public ScreenLayerStampMissionSelect()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void CreateStampCardData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B18;
        if (x9 == 0) goto B18;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterPanelMissionSheetGroup(/* … */);
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w22, #1
        if (ArmCondition.LT) goto B17;

    B9:
        if (x8 == 0) goto B18;
        // cmp x24, x9
        if (ArmCondition.HS) goto B19;
        UnresolvedCall();
        CallConstructor<StampCardData>(/* … */);
        if (x8 == 0) goto B18;
        if (x22 == 0) goto B18;
        StampCardData.Setup(/* … */);
        if (x23 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B20;
        // cmp x24, x8
        if (ArmCondition.HS) goto B19;
        UnresolvedCall();
        // cmp x24, x26
        if (ArmCondition.NE) goto B9;

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InitializeCardRoot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B19;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B19;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B19;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x0 == 0) goto B19;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.Transform.set_localScale);

    B19:
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B6:
        if (x8 == 0) goto B13;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        if (x0 == 0) goto B14;
        // cmp x8, x9
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();

    B13:
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void OnClickConfirmButton()
    {
        // Generated implementations: 2, 276 bytes total.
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
        if (x23 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B7;
        goto B8;

    B7:
        UnresolvedCall();

    B8:
        if (x27 != 0) goto B12;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B12:
        if (x21 == 0) goto B23;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterPanelMissionSheet(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B23;
        if (x0 == 0) goto B23;
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B20:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        if (x21 == 0) goto B23;
        TailCall(Sekai.Common2ButtonDialog.SetWordingText);

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickInformationButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        _ = NewsUtility.ValidateData;
        if (x8 == 0) goto B9;
        if (x20 == 0) goto B9;
        TailCall(Sekai.NewsDialog.Setup);

    B9:
        UnresolvedCall();
    }

    private void OnClickLeftButton()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.PageChanger.Prev);

    B5:
        UnresolvedCall();
    }

    private void OnClickRightButton()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.PageChanger.Next);

    B5:
        UnresolvedCall();
    }

    private void OnCreateCell(PageChangerCell cell, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        // cmp w9, w20
        if (ArmCondition.LS) goto B11;
        if (x21 == 0) goto B10;
        // cmp w12, w11
        if (ArmCondition.LO) goto B10;
        // cmp x10, x9
        if (ArmCondition.NE) goto B10;
        StampSelectCard.Setup(/* … */);
        if (x8 == 0) goto B10;
        // cmp w9, w20
        if (ArmCondition.LS) goto B11;
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerStampMissionSelect.UpdateView);

    B10:
        UnresolvedCall();

    B11:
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
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x100
        if (ArmCondition.NE) goto B13;
        return;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B12;
        TailCall(Sekai.OutGameController.PlayBgm);

    B12:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        // Async MoveNext: 2784 bytes, 166 blocks, 55 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.AssetBundleLoader.GetFullAssetName x1
        // Async call: Sekai.AssetBundleNames.GetStampMissionAssetName x1
        // Async call: Sekai.AssetBundleNames.GetStampMissionSelectCardCell x1
        // Async call: Sekai.AssetManager.LoadAssetBundleAsync x1
        // Async call: Sekai.ScreenLayerStampMissionSelect.InitializeCardRoot x1
        // Async call: Sekai.ScreenLayerStampMissionSelect.OnSelectCellTabList x1
        // Async call: Sekai.ScreenLayerStampMissionSelect.SetUpBGM x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.StampMissionEndAtNode.UpdateView x1
        // Async call: Sekai.UIPartsBalloon.set_Enable x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Events.UnityAction..ctor x2
        // Async call: UnityEngine.Events.UnityEvent.AddListener x2
        // Async call: UnityEngine.Events.UnityEventBase.RemoveAllListeners x2
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 6, 3032 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnSelectCellTabList(UIPartsLeftTabListCellBase.ViewData data)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x21 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B9;
        UnresolvedCall();
        ScreenLayerStampMissionSelect.CreateStampCardData(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.PageChanger.Setup(/* … */);
        if (x0 == 0) goto B12;
        UI.PageChanger.SetPage(/* … */);
        return;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        // Generated implementations: 2, 24 bytes total.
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

    B2:
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TimeUtility.IsWithinCurrentTime(/* … */);
        ScreenLayer.ScreenWillExitDone(/* … */);
        if (w20 == 0) goto B10;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B15;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x100
        if (ArmCondition.NE) goto B11;

    B10:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B11:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B15;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    private void SetUpBGM()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B6:
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0x100
        if (ArmCondition.NE) goto B8;
        return;

    B8:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        AssetBundleNames.GetStampMissionSoundAssetName(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B14;
        TailCall(Sekai.OutGameController.PlayMenuBGM);

    B14:
        UnresolvedCall();
    }

    public void Setup(MasterPanelMissionCampaign master, StampCardData[] selectedList, Action<StampCardData> action)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void SetupEndAtTimeNode()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.StampMissionEndAtNode.UpdateView);

    B5:
        UnresolvedCall();
    }

    private void ShowGoToHomeDialog()
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    private void UpdateView()
    {
        // Generated implementations: 2, 104 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x20 != 0) goto B21;
        goto B23;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterPanelMissionSheetGroup(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w22, #0
        if (ArmCondition.LE) goto B18;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B23;
        UIPartsBalloon.set_MessageText(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B23;

    B21:
        UIPartsBalloon.set_MessageText(/* … */);
        if (x0 == 0) goto B23;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B23:
        UnresolvedCall();
    }

}
