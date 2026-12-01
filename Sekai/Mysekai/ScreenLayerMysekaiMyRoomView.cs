// Sekai.Mysekai.ScreenLayerMysekaiMyRoomView
namespace Sekai.Mysekai;

class ScreenLayerMysekaiMyRoomView
{
    public ScreenLayerMysekaiMyRoomView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CloseUnderButtonRoot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B4:
        UnresolvedCall();
    }

    private MysekaiMenuUIContent.ContentData CreateMenuContentData(ScreenLayerMysekaiMyRoomModel model, Action onClickChangeSite)
    {
        // Generated implementations: 2, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.MysekaiMultiplayController.SubmitEntryData;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMenuUIContent.ContentData>(/* … */);
        goto B12;

    B10:
        if (x8 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMenuUIContent.ContentData>(/* … */);

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public void HideUI()
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiCustomButton.SetActive);

    B4:
        UnresolvedCall();
    }

    public void Initialize()
    {
        return;
    }

    private void OnDisable()
    {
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

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B4:
        UnresolvedCall();
    }

    private void OnReceiveTutorialSetupHomeButton(MysekaiEventDataBase eventDataBase)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B14;

    B5:
        return;

    B14:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();

    B10:
        _ = Mysekai.MysekaiMenuUIContent.TutorialEnableEdit;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
    }

    public void OpenUnderButtonRoot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.SetEase<object>);

    B4:
        UnresolvedCall();
    }

    public void ReviewStatusChanged()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.HeaderMenuView.ReviewStatusChanged);

    B5:
        UnresolvedCall();
    }

    public void SetOnClickBackButton(Action onClickBackButton)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiMenuUIContent.SetOnClickBackButton);

    B5:
        UnresolvedCall();
    }

    public void SetOnClickEndBirthdayPartyButton(Action action)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiCustomButton.RemoveAllAndAddListener);

    B5:
        UnresolvedCall();
    }

    private void SetUIForBirthday()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        Mysekai.GameStateManager.GetContext<object>(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, #2
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B22;
        Mysekai.MysekaiMenuUIContent.VisibleMissionPanel(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.MysekaiMenuUIContent.RefreshMissionContent(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.MysekaiCustomButton.SetActive(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.MysekaiMenuUIContent.HideWorldMapButton(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.MysekaiMenuUIContent.EnableMenuButton(/* … */);
        goto B20;

    B13:
        return;

    B14:
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.MysekaiCustomButton.SetActive(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B22;
        Mysekai.MysekaiMenuUIContent.HideWorldMapButton(/* … */);

    B20:
        if (x0 == 0) goto B22;
        TailCall(Sekai.Mysekai.MysekaiMenuUIContent.VisibleMissionPanel);

    B22:
        UnresolvedCall();
    }

    public void SetUIForMysekaiHousingCompetition()
    {
        if (x0 == 0) goto B9;
        Mysekai.MysekaiMenuUIContent.VisibleMissionPanel(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.MysekaiMenuUIContent.RefreshMissionContent(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.MysekaiCustomButton.SetActive(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.MysekaiMenuUIContent.HideBackButton(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.MysekaiMenuUIContent.EnableMenuButton(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.MysekaiMenuUIContent.HideWorldMapButton);

    B9:
        UnresolvedCall();
    }

    private void SetUIForNormal(bool isOwner)
    {
        if (x0 == 0) goto B13;
        Mysekai.MysekaiMenuUIContent.VisibleMissionPanel(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.MysekaiMenuUIContent.RefreshMissionContent(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.MysekaiCustomButton.SetActive(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.MysekaiMenuUIContent.HideBackButton(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.MysekaiMenuUIContent.EnableMenuButton(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.MysekaiMenuUIContent.HideWorldMapButton(/* … */);
        if (w19 == 0) goto B10;
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.GameObject.SetActive);

    B13:
        UnresolvedCall();
    }

    public void SetUpEditModeButton(bool isActive, Action onClick)
    {
        if (x0 == 0) goto B9;
        Mysekai.MysekaiCustomButton.SetActive(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.MysekaiCustomButton.RemoveAllAndAddListener(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        _ = Mysekai.MysekaiMenuUIContent.TutorialEnableEdit;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        return;

    B9:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerMysekaiMyRoomModel model, Action changeSite, Action onClickEditMode, Action onShowEntryDetail, Action onChangeReviewStatus)
    {
        Mysekai.ScreenLayerMysekaiMyRoomView.CreateMenuContentData(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.MysekaiMenuUIContent.Setup(/* … */);
        if (x22 == 0) goto B20;
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsCapturing(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B4:
        goto B22;

    B21:

    B22:
        Mysekai.ScreenLayerMysekaiMyRoomView.SetUpEditModeButton(/* … */);
        Mysekai.ScreenLayerMysekaiMyRoomView.ShowUI(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if ((w0 & (1UL << 0)) == 0) goto B17;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        _ = Mysekai.MysekaiMultiplayController.SubmitEntryData;
        if (x22 == 0) goto B19;
        if (x0 == 0) goto B20;
        Mysekai.MysekaiHousingCompetition.HeaderMenu.HeaderMenuView.Show(/* … */);
        if (x0 == 0) goto B20;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.HeaderMenuView.Setup);

    B17:
        if (x0 == 0) goto B20;

    B18:
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.HeaderMenuView.Hide);

    B19:
        if (x0 != 0) goto B18;

    B20:
        UnresolvedCall();
    }

    public void SetupCommonUIContent(ScreenLayerMysekaiMyRoomModel model, Action onClickChangeSite)
    {
        Mysekai.ScreenLayerMysekaiMyRoomView.CreateMenuContentData(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.MysekaiMenuUIContent.Setup);

    B2:
        UnresolvedCall();
    }

    private void SetupMysekaiHousingCompetitionHeaderMenuView(SubmitEntryData submitEntryData, Action onShowEntryDetail, Action onChangeReviewStatus)
    {
        if (x1 == 0) goto B4;
        if (x0 == 0) goto B6;
        Mysekai.MysekaiHousingCompetition.HeaderMenu.HeaderMenuView.Show(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.HeaderMenuView.Setup);

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.HeaderMenuView.Hide);

    B6:
        UnresolvedCall();
    }

    public void ShowUI(bool isOwner)
    {
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;

    B3:
        _ = Mysekai.MysekaiMenuUIContent.TutorialEnableEdit;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.MysekaiCustomButton.SetActive);

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B19:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        Mysekai.GameStateManager.HasContext(/* … */);
        if (w0 == 0) goto B12;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiMyRoomView.SetUIForBirthday);

    B12:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsVisiting(/* … */);
        if (w0 == 0) goto B14;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiMyRoomView.SetUIForMysekaiHousingCompetition);

    B14:
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiMyRoomView.SetUIForNormal);

    B15:
        UnresolvedCall();
    }

    private void Update()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.SelectFixtureHeadUpDisplayView.UpdateFollowTargetPos);

    B5:
        UnresolvedCall();
    }

    public void VisibleEditButton(bool isVisible)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void VisibleEndBirthdayPartyButton(bool isVisible)
    {
        if (x0 == 0) goto B5;
        Mysekai.MysekaiCustomButton.SetActive(/* … */);
        if (w20 == 0) goto B4;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public MysekaiActionButtonsView get_ActionButtonsView()
    {
        return Result();
    }

    public CustomButton get_EditModeButton()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MysekaiMissionHomePanel get_MissionPanel()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public SelectFixtureHeadUpDisplayView get_SelectFixtureHeadUpDisplayView()
    {
        return Result();
    }

}
