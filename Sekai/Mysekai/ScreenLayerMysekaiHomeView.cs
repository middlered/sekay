// Sekai.Mysekai.ScreenLayerMysekaiHomeView
namespace Sekai.Mysekai;

class ScreenLayerMysekaiHomeView
{
    public ScreenLayerMysekaiHomeView()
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

    private MysekaiMenuUIContent.ContentData CreateMenuContentData(ScreenLayerMysekaiHomeModel model, Action onClickChangeSite)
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
        if (x20 == 0) goto B14;
        // cmp w11, w10
        if (ArmCondition.LO) goto B14;
        // cmp x9, x8
        if (ArmCondition.NE) goto B14;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B9:
        _ = Mysekai.MysekaiMenuUIContent.TutorialEnableEdit;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B14;
        if (x0 == 0) goto B15;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B14:
        return;

    B15:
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
        if (x0 == 0) goto B15;
        Mysekai.MysekaiMenuUIContent.VisibleMissionPanel(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.MysekaiMenuUIContent.RefreshMissionContent(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.MysekaiCustomButton.SetActive(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.MysekaiMenuUIContent.HideBackButton(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.MysekaiMenuUIContent.EnableMenuButton(/* … */);
        if (w20 == 0) goto B11;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.MysekaiMenuUIContent.ShowWorldMapButton);

    B11:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.MysekaiMenuUIContent.HideWorldMapButton);

    B15:
        UnresolvedCall();
    }

    public void SetUpEditModeButton(bool isActive, Action onClick)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiHomeSiteEditButton.Setup);

    B5:
        UnresolvedCall();
    }

    public void Setup(ScreenLayerMysekaiHomeModel model, Action changeSite, Action onClickEditMode, Action onShowEntryDetail, Action onChangeReviewStatus)
    {
        Mysekai.ScreenLayerMysekaiHomeView.CreateMenuContentData(/* … */);
        if (x0 == 0) goto B24;
        Mysekai.MysekaiMenuUIContent.Setup(/* … */);
        if (x23 == 0) goto B24;
        Mysekai.ScreenLayerMysekaiHomeView.ShowUI(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B24;
        _ = UnityEngine.Transform.position;
        DG.Tweening.ShortcutExtensions.DOMove(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        _ = Mysekai.MysekaiMultiplayController.SubmitEntryData;
        if (x0 == 0) goto B25;
        goto B12;

    B25:

    B12:
        if (x0 == 0) goto B24;
        Mysekai.MysekaiHomeSiteEditButton.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();

    B15:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if ((w0 & (1UL << 0)) == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        _ = Mysekai.MysekaiMultiplayController.SubmitEntryData;
        if (x22 == 0) goto B23;
        if (x0 == 0) goto B24;
        Mysekai.MysekaiHousingCompetition.HeaderMenu.HeaderMenuView.Show(/* … */);
        if (x0 == 0) goto B24;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.HeaderMenuView.Setup);

    B21:
        if (x0 == 0) goto B24;

    B22:
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.HeaderMenuView.Hide);

    B23:
        if (x0 != 0) goto B22;

    B24:
        UnresolvedCall();
    }

    public void SetupCommonUIContent(ScreenLayerMysekaiHomeModel model, Action onClickChangeSite)
    {
        Mysekai.ScreenLayerMysekaiHomeView.CreateMenuContentData(/* … */);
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
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B20:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;

    B3:
        _ = Mysekai.MysekaiMenuUIContent.TutorialEnableEdit;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B8;
        if (x0 == 0) goto B18;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B8:
        if (x0 == 0) goto B18;
        TailCall(Sekai.Mysekai.MysekaiCustomButton.SetActive);

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B22:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        Mysekai.GameStateManager.HasContext(/* … */);
        if (w0 == 0) goto B15;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomeView.SetUIForBirthday);

    B15:
        Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsVisiting(/* … */);
        if (w0 == 0) goto B17;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomeView.SetUIForMysekaiHousingCompetition);

    B17:
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHomeView.SetUIForNormal);

    B18:
        UnresolvedCall();
    }

    public void VisibleEditButton(bool isVisible)
    {
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w20 == 0) goto B5;
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        return;

    B6:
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

    public MysekaiCustomButton get_EditButton()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public MysekaiCustomButton get_MapButton()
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
