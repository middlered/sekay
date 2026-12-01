// Sekai.ScreenLayerStampMission
namespace Sekai;

class ScreenLayerStampMission
{
    public ScreenLayerStampMission()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    public UserPanelMissionSheet CreateDummyData(MasterPanelMissionSheet masterSheet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserPanelMissionSheet>(/* … */);
        if (x20 == 0) goto B16;
        if (x19 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B16;
        // cmp w8, #1
        if (x21 == 0) goto B12;
        if (ArmCondition.LT) goto B13;

    B8:
        UnresolvedCall();
        CallConstructor<UserPanelMission>(/* … */);
        if (x27 == 0) goto B16;
        if (x20 == 0) goto B16;
        UnresolvedCall();
        // cmp w24, w8
        if (ArmCondition.LT) goto B8;
        goto B13;

    B12:
        if (ArmCondition.GE) goto B14;

    B13:
        return Result();

    B14:
        UnresolvedCall();
        CallConstructor<UserPanelMission>(/* … */);
        if (x20 == 0) goto B16;
        if (x19 != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

    private void CreateSelectedCardData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B41:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UserDataManager.GetPanelMissionCampaign(/* … */);
        UnresolvedCall();
        ScreenLayerStampMission.SetupInitialSelectedSheetCache(/* … */);
        if (x8 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        ScreenLayerStampMission.LoadSheetData(/* … */);
        if (x8 == 0) goto B27;

    B33:
        // cmp x28, x8
        if (ArmCondition.GE) goto B39;
        if (x8 == 0) goto B20;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x22 == 0) goto B27;
        // cmp x28, w8, sxtw
        if (ArmCondition.GT) goto B20;
        // cmp x28, x8
        if (ArmCondition.HS) goto B29;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<StampCardData>(/* … */);
        if (x8 == 0) goto B27;
        if (x9 == 0) goto B27;
        if (x9 == 0) goto B27;
        // cmp x28, x10
        if (ArmCondition.HS) goto B29;
        if (x23 == 0) goto B27;
        StampCardData.Setup(/* … */);
        goto B37;

    B20:
        UnresolvedCall();
        CallConstructor<StampCardData>(/* … */);
        if (x8 == 0) goto B27;
        if (x23 == 0) goto B27;
        StampCardData.Setup(/* … */);

    B37:
        if (x27 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        // cmp x28, x8
        if (ArmCondition.HS) goto B29;
        UnresolvedCall();
        if (x8 != 0) goto B33;

    B27:
        UnresolvedCall();

    B39:
        return;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void HideUICover()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void Initialize()
    {
        ScreenLayerStampMission.SetupBG(/* … */);
        if (x0 == 0) goto B2;
        StampMissionEndAtNode.UpdateView(/* … */);
        ScreenLayerStampMission.SetupStartAnimation(/* … */);
        ScreenLayerStampMission.SetupButtons(/* … */);
        ScreenLayerStampMission.CreateSelectedCardData(/* … */);
        ScreenLayerStampMission.SetupConfirmButton(/* … */);
        ScreenLayerStampMission.SetupBalloon(/* … */);
        TailCall(Sekai.ScreenLayerStampMission.InitializePageChanger);

    B2:
        UnresolvedCall();
    }

    private void InitializePageChanger()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        AssetBundleNames.GetStampMissionCardCell(/* … */);
        if (x20 != 0) goto B6;
        goto B23;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        AssetBundleNames.GetStampMissionCardCell(/* … */);
        if (x20 == 0) goto B23;

    B6:
        AssetBundleLoader.GetFullAssetName(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        UI.PageChanger.Setup(/* … */);
        if (x0 == 0) goto B23;
        UI.PageChanger.SetPage(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B23;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x0 == 0) goto B23;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        // cmp w8, #1
        UI.PageChanger.PageCarouselSetActive(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    private bool IsCardSelectFinished()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return Result();

    B5:
        if (x8 == 0) goto B14;
        if (w8 == 0) goto B9;
        if (x20 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    private bool IsProgress()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B5:
        UnresolvedCall();
        TailCall(Sekai.TimeUtility.IsWithinCurrentTime);

    B6:
        UnresolvedCall();
    }

    private UserPanelMissionSheet[] LoadSheetData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B12;

    B4:
        StampMissionSelectCardLocalCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B27;
        if (x1 == 0) goto B11;
        if (x8 == 0) goto B27;
        // cmp w9, w8
        if (ArmCondition.NE) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x0 != 0) goto B15;
        goto B27;

    B11:
        return Result();

    B12:
        if (x8 == 0) goto B27;
        return Result();

    B14:
        if (x0 == 0) goto B27;

    B15:
        UnresolvedCall();
        if (x8 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B27;
        // cmp w8, #1
        if (x0 == 0) goto B23;
        if (ArmCondition.LT) goto B24;
        goto B21;

    B20:
        UserDataManager.ChangeDummyPanelMissionData(/* … */);
        // cmp x22, x8
        if (ArmCondition.GE) goto B24;

    B21:
        if (x3 == 0) goto B20;
        goto B20;

    B23:
        if (ArmCondition.GE) goto B25;

    B24:
        return Result();

    B25:
        if (x8 == 0) goto B27;

    B27:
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

    public void OnClickCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w9, w10
        if (ArmCondition.HS) goto B11;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        // cmp w8, #0
        if (ArmCondition.LE) goto B14;
        return;

    B14:
        TailCall(Sekai.ScreenLayerStampMission.ShowCardSelectLayer);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    public void OnClickChangeCardButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (w8 == 0) goto B6;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        TailCall(Sekai.ScreenLayerStampMission.ShowCardSelectLayer);

    B6:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        TailCall(Sekai.ScreenLayerStampMission.ShowGoToTitleDialog);

    B8:
        UnresolvedCall();
    }

    public void OnClickConfirmButton()
    {
        // Generated implementations: 1, 508 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserPanelMissionCampaignRequest>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B34;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B31;
        if (x0 == 0) goto B32;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B30;
        MasterDataManager.GetMasterPanelMissionSheet(/* … */);
        if (x0 == 0) goto B19;
        if (x20 != 0) goto B20;
        goto B28;

    B19:
        if (x20 == 0) goto B28;

    B20:
        UnresolvedCall();
        goto B6;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B34;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x20 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x19 == 0) goto B34;
        StampCardSelectConfirmDialog.Setup(/* … */);
        return;

    B28:
        UnresolvedCall();
        goto B33;

    B29:
        UnresolvedCall();
        goto B33;

    B30:
        UnresolvedCall();
        goto B33;

    B31:
        UnresolvedCall();
        goto B33;

    B32:
        UnresolvedCall();

    B33:

    B34:
        UnresolvedCall();
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;
        goto B50;

    B50:
        // cmp w1, #1
        if (ArmCondition.NE) goto B53;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B22;
        UnresolvedCall();

    B53:
        UnresolvedCall();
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        // cmp w9, w21
        if (ArmCondition.LS) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B8;
        // cmp w11, w10
        if (ArmCondition.LO) goto B8;
        // cmp x9, x8
        if (ArmCondition.NE) goto B8;
        TailCall(Sekai.StampCard.Setup);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        AssetManager.Dispose(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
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
        // cmp w0, #0x101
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

    private void OnFinishAPI(APICore<UserPanelMissionCampaignRequest, SuiteUserCommonResponse> apiCore)
    {
        // Generated implementations: 2, 52 bytes total.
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
        if (x20 == 0) goto B20;
        if (x8 == 0) goto B20;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x9 == 0) goto B20;
        if (x8 == 0) goto B20;
        // cmp w9, w10
        if (ArmCondition.HS) goto B21;
        if (x20 == 0) goto B20;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UserDataManager.GetPanelMissionCampaign(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        ScreenLayerStampMission.Initialize(/* … */);
        StampMissionSelectCardLocalCacheData.Delete(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.length;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CP.SystemUtility.DelayCall(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B19:
        TailCall(Sekai.ScreenLayerStampMission.HideUICover);

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    protected override void OnInitComponent()
    {
        // Async MoveNext: 2004 bytes, 118 blocks, 44 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.AssetBundleNames.GetStampMissionAssetName x1
        // Async call: Sekai.AssetManager.LoadAssetBundleAsync x1
        // Async call: Sekai.ScreenLayerStampMission.Initialize x1
        // Async call: Sekai.ScreenLayerStampMission.SetUpBGM x1
        // Async call: Sekai.StampMissionRuleSlideLocalCacheData.LoadFromStorage x1
        // Async call: Sekai.StampMissionRuleSlideLocalCacheData.SaveToStorage x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 4, 2040 bytes total.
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

    public void OnSelectedCard(StampCardData card)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        ScreenLayerStampMission.CreateDummyData(/* … */);
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B15;
        StampCardData.Setup(/* … */);
        if (x24 == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        // cmp w22, w8
        if (ArmCondition.HS) goto B17;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UserDataManager.ChangeDummyPanelMissionData(/* … */);
        UnresolvedCall();
        CallConstructor<StampMissionSelectCardLocalCacheData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UserDataManager.GetPanelMissionCampaign(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B15;
        UnresolvedCall();
        if (x8 == 0) goto B15;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.StampMissionSelectCardLocalCacheData.SaveToStorage);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();

    B17:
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
        UnresolvedCall();

    B2:
        ScreenLayer.ScreenWillExitDone(/* … */);
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B26;
        if (w8 == 0) goto B9;
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (w0 != 0) goto B10;
        goto B15;

    B9:
        UnresolvedCall();
        TimeUtility.IsWithinCurrentTime(/* … */);
        if (w0 == 0) goto B15;

    B10:
        ScreenLayerStampMission.IsCardSelectFinished(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B26;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x101
        if (ArmCondition.NE) goto B16;

    B15:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B16:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B26;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B26;
        UnresolvedCall();
        if (x21 == 0) goto B26;
        if (x0 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B23:
        if (w8 == 0) goto B27;
        UnresolvedCall();
        if (x20 == 0) goto B26;
        Common2ButtonDialog.SetWordingText(/* … */);
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
    }

    private int SelectedCardCount()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return Result();

    B5:
        if (w8 == 0) goto B8;
        if (x20 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        TailCall(ImprovedLinq.Count<__Il2CppFullySharedGenericType>);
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
        // cmp w0, #0x101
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

    public void Setup(MasterPanelMissionCampaign master)
    {
        TailCall(Unresolved);
    }

    private void SetupBG()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        AssetBundleLoader.GetFullAssetName(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        if (w8 == 0) goto B8;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B8:
        if (x0 == 0) goto B11;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B11:
        UnresolvedCall();
    }

    private void SetupBalloon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerStampMission.SelectedCardCount(/* … */);
        if (x8 == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        if (x8 == 0) goto B21;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        TimeUtility.IsWithinCurrentTime(/* … */);
        // cmp w8, #0
        // ccmp w23, #1, #8, ne
        if (ArmCondition.GE) goto B10;
        if (x0 == 0) goto B21;
        TailCall(Sekai.UIPartsBalloon.set_Enable);

    B10:
        if (x0 == 0) goto B21;
        UIPartsBalloon.set_Enable(/* … */);
        // cmp w21, #1
        if (ArmCondition.LT) goto B16;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 != 0) goto B20;
        goto B21;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B21;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B21;

    B20:
        UIPartsBalloon.set_MessageText(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    private void SetupButtons()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        // cmp w23, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B28;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        // cmp w23, #1
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B28;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B28;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B28;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        // cmp w8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B28;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B28:
        UnresolvedCall();
    }

    private void SetupConfirmButton()
    {
        // Generated implementations: 2, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B4:
        if (x0 != 0) goto B15;
        goto B35;

    B6:
        if (x8 == 0) goto B35;
        if (w8 == 0) goto B10;
        if (x21 != 0) goto B14;
        goto B11;

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B35;

    B15:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.SetActive(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B32;
        if (x8 == 0) goto B35;
        if (w8 == 0) goto B37;
        if (x1 != 0) goto B39;
        goto B22;

    B37:
        UnresolvedCall();
        if (x1 != 0) goto B39;

    B22:
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B35;
        // cmp w0, w9
        if (ArmCondition.NE) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if (x8 == 0) goto B35;

    B40:
        if (w9 != 0) goto B42;
        UnresolvedCall();

    B42:
        TimeUtility.IsWithinCurrentTime(/* … */);
        goto B33;

    B32:

    B33:
        if (x0 == 0) goto B35;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B35:
        UnresolvedCall();
    }

    private void SetupEndAtTimeNode()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.StampMissionEndAtNode.UpdateView);

    B5:
        UnresolvedCall();
    }

    private void SetupInitialSelectedSheetCache(UserPanelMissionCampaign campaign)
    {
        // Generated implementations: 4, 368 bytes total.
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
        if (x8 == 0) goto B60;
        if (w8 == 0) goto B6;
        if (x1 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x1 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        if (x1 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x1 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x1 != 0) goto B23;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B60;
        if (x8 == 0) goto B54;
        if (x20 == 0) goto B27;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B54;

    B27:
        StampMissionSelectCardLocalCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B60;
        if (x9 == 0) goto B32;
        if (x8 == 0) goto B60;
        // cmp w9, w10
        if (ArmCondition.NE) goto B33;
        goto B54;

    B32:
        if (x8 == 0) goto B60;

    B33:
        if (ArmCondition.MI) goto B45;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B41;
        if (x20 == 0) goto B62;

    B37:
        ScreenLayerStampMission.CreateDummyData(/* … */);
        if (x0 == 0) goto B39;
        UnresolvedCall();
        if (x0 == 0) goto B61;

    B39:
        // cmp x8, x9
        if (ArmCondition.HS) goto B59;
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.LT) goto B37;

    B41:
        UnresolvedCall();
        CallConstructor<UserPanelMissionCampaign>(/* … */);
        if (x8 == 0) goto B60;
        if (x21 == 0) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<StampMissionSelectCardLocalCacheData>(/* … */);
        if (x19 == 0) goto B60;
        UnresolvedCall();
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.StampMissionSelectCardLocalCacheData.SaveToStorage);

    B45:
        UnresolvedCall();
        if (x8 == 0) goto B60;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B55;
        if ((w8 & (1UL << 0)) == 0) goto B56;

    B48:
        if (w8 == 0) goto B57;

    B49:
        if ((w8 & (1UL << 0)) != 0) goto B51;

    B50:
        UnresolvedCall();

    B51:
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        CP.LogUtility.LogError(/* … */);

    B54:
        return;

    B55:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B48;

    B56:
        UnresolvedCall();
        if (w8 != 0) goto B49;

    B57:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B50;
        goto B51;

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        UnresolvedCall();

    B62:
        ScreenLayerStampMission.CreateDummyData(/* … */);
        UnresolvedCall();
    }

    private void SetupStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B17;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #0
        if (ArmCondition.LE) goto B7;
        return;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetStampMissionStartAnimation(/* … */);
        if (x20 == 0) goto B17;
        AssetBundleLoader.GetFullAssetName(/* … */);
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.transform;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private void ShowCardSelectLayer()
    {
        // Generated implementations: 1, 48 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x8 == 0) goto B14;
        UnresolvedCall();
        if (x21 == 0) goto B14;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x9 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w9, w10
        if (ArmCondition.HS) goto B15;
        if (x20 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    private void ShowGoToTitleDialog()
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

    private UniTask ShowTutorialSlide(MasterPanelMissionCampaign masterPanelMissionCampaign)
    {
        // Async MoveNext: 1732 bytes, 99 blocks, 37 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownload x1
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: Sekai.MasterDataManager.GetMasterRuleSlideByType x1
        // Async call: Sekai.TutorialUtility.ShowTutorialSlide x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x1
        // Async call: System.String.Format x1
        // Generated implementations: 4, 1764 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ShowUICover()
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B3:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.GetLayerObject(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.GameObject.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        TailCall(Sekai.UIPartsFillCover.set_FillColor);

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

}
