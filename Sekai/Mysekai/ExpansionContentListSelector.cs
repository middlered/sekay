// Sekai.Mysekai.ExpansionContentListSelector
namespace Sekai.Mysekai;

class ExpansionContentListSelector
{
    public ExpansionContentListSelector()
    {
        TailCall(Sekai.Mysekai.ContentList.ContentListSelector..ctor);
    }

    private void ChangeEditLayoutType()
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
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (w8 == 0) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B8:
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B28;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B14;
        goto B25;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.NE) goto B25;

    B14:
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B16;
        // cmp w11, w10
        if (ArmCondition.HS) goto B19;

    B16:
        if (w8 == 0) goto B20;

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        goto B27;

    B19:
        // cmp x9, x8
        if (w8 != 0) goto B17;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B28;
        _ = Mysekai.ContentList.FixtureContentList.SelectTabId;
        if (x20 == 0) goto B28;
        MasterDataManager.GetMysekaiFixtureMainGenre(/* … */);
        if (x0 == 0) goto B27;
        // cmp w8, #2

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.ChangeSiteEditStateEventData>(/* … */);
        if (x19 == 0) goto B28;
        Mysekai.EventDispatcher.Publish(/* … */);
        return;

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    private static Vector2 GetLocalPosition(Vector3 position, Transform transform)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B7;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.Camera.main;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.RectTransformUtility.ScreenPointToLocalPointInRectangle(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    private float GetPositionX()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B3;
        _ = UnityEngine.RectTransform.sizeDelta;
        return Result();

    B3:
        UnresolvedCall();
    }

    public void HideSelector()
    {
        TailCall(Sekai.Mysekai.ExpansionContentListSelector.SetTweenTargetPosition);
    }

    public bool IsHideSelectTab()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B3;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s0, s1
        return Result();

    B3:
        UnresolvedCall();
    }

    private void OnBeginDrag(BaseEventData baseEventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B10;
        // cmp w10, w9
        if (ArmCondition.LO) goto B11;
        // cmp x8, x1
        if (ArmCondition.NE) goto B11;
        Mysekai.ExpansionContentListSelector.GetLocalPosition(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private void OnClickListViewCell(object data, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        // cmp w11, w10
        if (ArmCondition.LO) goto B9;
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B10;
        // cmp w9, #4
        if (ArmCondition.EQ) goto B9;
        Mysekai.SiteEditModeUtility.CanPutFixtureInCurrentSite(/* … */);
        if (w0 == 0) goto B9;
        TailCall(Sekai.Mysekai.ExpansionContentListSelector.SetTweenTargetPosition);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnDrag(BaseEventData baseEventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        if (x20 == 0) goto B9;
        // cmp w10, w9
        if (ArmCondition.LO) goto B8;
        // cmp x8, x1
        if (ArmCondition.NE) goto B8;
        _ = UnityEngine.Component.transform;
        Mysekai.ExpansionContentListSelector.GetLocalPosition(/* … */);
        TailCall(Sekai.Mysekai.ExpansionContentListSelector.SetPositionX);

    B7:
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    private void OnEndDrag(BaseEventData baseEventData)
    {
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        // cmp w8, #0
        if (ArmCondition.LE) goto B3;
        return;

    B3:
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s1, s0
        if (ArmCondition.LE) goto B9;
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        Mysekai.ContentList.ContentListSelector.CalcColumnCount(/* … */);
        if (x20 == 0) goto B14;
        CallIndirect(x9);
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B14;
        TailJumpIndirect(x2);

    B9:
        // fcmp s1, s2
        if (ArmCondition.PL) goto B11;
        TailCall(Sekai.Mysekai.ExpansionContentListSelector.SetTweenTargetPosition);

    B11:
        // fcmp s1, s3
        if (ArmCondition.PL) goto B13;
        TailCall(Sekai.Mysekai.ExpansionContentListSelector.SetTweenTargetPosition);

    B13:
        TailCall(Sekai.Mysekai.ExpansionContentListSelector.SetTweenTargetPosition);

    B14:
        UnresolvedCall();
    }

    private void OnPointerClick(BaseEventData baseEventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #0
        if (ArmCondition.LE) goto B4;
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B10;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s1, s2
        if (ArmCondition.LE) goto B9;

    B9:
        TailCall(Sekai.Mysekai.ExpansionContentListSelector.SetTweenTargetPosition);

    B10:
        UnresolvedCall();
    }

    private void OnPointerDownHandle(BaseEventData baseEventData)
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    private void OnPointerUpHandle(BaseEventData baseEventData)
    {
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    private void OnSelectGenre(FixtureContentListGenreData genreData)
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        return;
    }

    protected override void OnSelectorCell(int index)
    {
        Mysekai.ContentList.ContentListSelector.OnSelectorCell(/* … */);
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B3;
        CallIndirect(x9);
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        Mysekai.ContentList.ContentListSelector.CalcColumnCount(/* … */);
        if (x20 == 0) goto B3;
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.ExpansionContentListSelector.ChangeEditLayoutType);

    B3:
        UnresolvedCall();
    }

    private bool OnTryShowSelector()
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B5;
        _ = UnityEngine.RectTransform.sizeDelta;
        // fcmp s8, s9
        if (ArmCondition.GT) goto B4;
        Mysekai.ExpansionContentListSelector.SetTweenTargetPosition(/* … */);

    B4:
        // fcmp s8, s9
        return Result();

    B5:
        UnresolvedCall();
    }

    protected override void PreInitializeContentList(ContentListBase contentList)
    {
        return;
    }

    private void ReCreateViewItem()
    {
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        Mysekai.ContentList.ContentListSelector.CalcColumnCount(/* … */);
        if (x19 == 0) goto B2;
        TailJumpIndirect(x3);

    B2:
        UnresolvedCall();
    }

    private void ResetWidth()
    {
        if (x8 == 0) goto B4;
        Mysekai.ExpansionContentListSelector.SetPositionX(/* … */);
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B5;
        Mysekai.ContentList.ContentListSelector.CalcColumnCount(/* … */);
        if (x20 == 0) goto B5;

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void SetCurrentTabType(Nullable<ContentListType> type)
    {
        return;
    }

    public void SetMissionTarget(int index, bool isMission)
    {
        if (x8 == 0) goto B4;
        // cmp w9, w1
        if (ArmCondition.LS) goto B5;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.ContentList.ContentListSelectorCell.SetMission);

    B4:
        UnresolvedCall();

    B5:
        UnresolvedCall();
    }

    private void SetPositionX(float targetPositionX)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B18;

    B5:
        if (w8 == 0) goto B19;

    B6:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B7:
        // fcmp s9, s8
        if (ArmCondition.GE) goto B23;

    B8:
        if (x20 == 0) goto B35;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B35;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        // fcmp s9, s8
        if (ArmCondition.PL) goto B15;
        if (x20 == 0) goto B35;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (w8 == 0) goto B30;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B31;
        goto B34;

    B15:
        // fcmp s0, s8
        if (ArmCondition.PL) goto B34;
        if (x19 == 0) goto B35;
        _ = UnityEngine.RectTransform.sizeDelta;
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B18:
        Mysekai.ContentList.FixtureContentList.HideSubTabList(/* … */);
        if (w8 != 0) goto B6;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B20:
        if (x0 == 0) goto B35;
        _ = UnityEngine.GameObject.transform;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x20 == 0) goto B35;
        UnityEngine.Transform.set_localRotation(/* … */);
        // fcmp s9, s8
        if (ArmCondition.LT) goto B8;

    B23:
        if (x20 == 0) goto B35;
        _ = UnityEngine.RectTransform.sizeDelta;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B35;
        _ = UnityEngine.RectTransform.anchoredPosition;
        if (x0 == 0) goto B35;
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        if (x0 == 0) goto B35;
        _ = UnityEngine.RectTransform.anchoredPosition;
        // fcmp s0, s8
        if (ArmCondition.PL) goto B34;
        if (x0 == 0) goto B35;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B34;

    B31:
        if (x0 == 0) goto B35;
        _ = UnityEngine.GameObject.transform;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x19 == 0) goto B35;
        TailCall(UnityEngine.Transform.set_localRotation);

    B34:
        return;

    B35:
        UnresolvedCall();
    }

    private void SetTweenTargetPosition(float targetPosition, float time = 0.25)
    {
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
        if (x0 == 0) goto B6;
        if (w8 == 0) goto B6;
        DG.Tweening.TweenExtensions.IsComplete(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        Extensions.DoTweenExtention.SafeKill(/* … */);

    B6:
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        DG.Tweening.DOTween.To(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        TailCall(DG.Tweening.TweenExtensions.Play<object>);
    }

    public override void Setup(ContentListType[] tabGroupTypes, Action<ContentListBase, object, int> onSelectContentCell, bool isCalcColumnCount = true, Action onSelectNull, Action onSelectGenreTab)
    {
        // Generated implementations: 4, 716 bytes total.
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
        if (x20 == 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;
        Mysekai.ExpansionContentListSelector.SetPositionX(/* … */);
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B37;
        Mysekai.ContentList.ContentListSelector.CalcColumnCount(/* … */);
        if (x22 == 0) goto B37;

    B7:
        Mysekai.ContentList.ContentListSelector.Initialize(/* … */);
        if (x8 == 0) goto B37;
        goto B12;

    B9:

    B10:
        UnresolvedCall();

    B11:
        if (x8 == 0) goto B37;

    B12:
        // cmp w27, w9
        if (ArmCondition.GE) goto B35;
        if (x26 != 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        if (x25 == 0) goto B37;
        UnresolvedCall();
        // cmp w9, w11
        if (ArmCondition.LO) goto B18;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B30;

    B18:
        // cmp x8, x10
        if (ArmCondition.EQ) goto B26;
        // cmp w9, w11
        if (ArmCondition.LO) goto B11;
        // cmp x8, x10
        if (ArmCondition.NE) goto B11;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Transform.parent;
        if (x8 == 0) goto B37;
        // cmp w27, w8
        Mysekai.ContentList.SiteEnvironmentContentList.ChangeTabParent(/* … */);
        if (x26 != 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        goto B10;

    B26:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Transform.parent;
        if (x8 == 0) goto B37;
        // cmp w27, w8
        Mysekai.ContentList.SiteEditContentList.ChangeTabParent(/* … */);
        if (x26 != 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        goto B9;

    B30:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Transform.parent;
        if (x8 == 0) goto B37;
        // cmp w27, w8
        Mysekai.ContentList.FixtureContentList.ChangeTabParent(/* … */);
        if (x26 != 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B34:
        goto B10;

    B35:
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        Mysekai.ContentList.ContentListSelector.CalcColumnCount(/* … */);
        if (x20 == 0) goto B37;
        CallIndirect(x9);
        Mysekai.ExpansionContentListSelector.SetupEventTrigger(/* … */);
        TailCall(Sekai.Mysekai.ExpansionContentListSelector.ChangeEditLayoutType);

    B37:
        UnresolvedCall();
    }

    private void SetupEventTrigger()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B27;
        _ = UnityEngine.EventSystems.EventTrigger.triggers;
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (w0 == 0) goto B11;
        // cmp w2, #1
        if (ArmCondition.LT) goto B12;
        System.Array.Clear(/* … */);
        goto B12;

    B11:

    B12:
        if (x0 == 0) goto B27;
        _ = UnityEngine.EventSystems.EventTrigger.triggers;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        Mysekai.MysekaiUtility.CreateEventTriggerEntry(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        _ = UnityEngine.EventSystems.EventTrigger.triggers;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiUtility.CreateEventTriggerEntry(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        _ = UnityEngine.EventSystems.EventTrigger.triggers;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiUtility.CreateEventTriggerEntry(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        _ = UnityEngine.EventSystems.EventTrigger.triggers;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiUtility.CreateEventTriggerEntry(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        _ = UnityEngine.EventSystems.EventTrigger.triggers;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiUtility.CreateEventTriggerEntry(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        _ = UnityEngine.EventSystems.EventTrigger.triggers;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.MysekaiUtility.CreateEventTriggerEntry(/* … */);
        if (x20 == 0) goto B27;
        TailCall(Unresolved);

    B27:
        UnresolvedCall();
    }

    public void ShowMaxSelector()
    {
        TailCall(Sekai.Mysekai.ExpansionContentListSelector.SetTweenTargetPosition);
    }

    public void ShowSelector()
    {
        TailCall(Sekai.Mysekai.ExpansionContentListSelector.SetTweenTargetPosition);
    }

    public ContentListType get_ContentListType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        if (w8 == 0) goto B8;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B8:
        _ = Mysekai.ContentList.ContentListSelector.SelectList;
        if (x0 == 0) goto B13;
        return Result();

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    public Action<FixtureContentListGenreData> get_OnSelectGenreAction()
    {
        return Result();
    }

    private string get_TabSe()
    {
        return Result();
    }

    public void set_OnSelectGenreAction(Action<FixtureContentListGenreData> value)
    {
        TailCall(Unresolved);
    }

    private void set_TabSe(string value)
    {
        TailCall(Unresolved);
    }

}
