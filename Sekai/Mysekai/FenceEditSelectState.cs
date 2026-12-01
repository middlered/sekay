// Sekai.Mysekai.FenceEditSelectState
namespace Sekai.Mysekai;

class FenceEditSelectState
{
    public FenceEditSelectState(FenceEditState editState)
    {
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void CreatePlannedLayoutDataList()
    {
        // Generated implementations: 1, 168 bytes total.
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

    B2:
        if (x8 == 0) goto B91;
        if (x0 == 0) goto B91;
        Mysekai.FenceEditModel.ClearPlanningData(/* … */);
        if (x8 == 0) goto B91;
        if (x0 == 0) goto B91;
        Mysekai.FenceEditModel.CreateGridBound(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B90;
        // cmp w8, #1
        if (ArmCondition.LT) goto B90;
        goto B115;

    B114:
        // cmp w9, w8
        if (ArmCondition.EQ) goto B90;

    B115:
        goto B15;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B116:
        // cmp w28, w8
        if (ArmCondition.EQ) goto B114;

    B15:
        if (w8 != 0) goto B117;
        UnresolvedCall();

    B117:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x8 == 0) goto B91;
        if (x8 == 0) goto B91;
        if (x0 == 0) goto B91;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 == 0) goto B30;
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B116;
        goto B31;

    B30:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B116;

    B31:
        if (w8 == 0) goto B34;
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B116;
        goto B35;

    B34:
        UnresolvedCall();
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B116;

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        _ = Mysekai.TileData.JointFixtureUIDs;
        if (x0 == 0) goto B91;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B118;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B119;

    B118:
        if ((w9 & (1UL << 0)) != 0) goto B119;

    B44:
        UnresolvedCall();

    B119:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B62;
        UnresolvedCall();
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B61;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        Mysekai.FixtureManager.GetFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;
        if (x21 == 0) goto B65;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
        if (w0 == 0) goto B39;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutPlanningData>(/* … */);
        if (x8 == 0) goto B66;
        if (x0 == 0) goto B67;
        Mysekai.FenceEditModel.AddPlanningData(/* … */);
        goto B39;

    B61:
        UnresolvedCall();
        goto B92;

    B62:
        UnresolvedCall();
        goto B92;

    B63:
        UnresolvedCall();
        goto B92;

    B64:
        UnresolvedCall();
        goto B92;

    B65:
        UnresolvedCall();
        goto B92;

    B66:
        UnresolvedCall();
        goto B92;

    B67:
        UnresolvedCall();
        goto B92;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;
        goto B87;

    B87:
        // cmp w1, #1
        if (ArmCondition.NE) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B116;
        UnresolvedCall();

    B90:
        return;

    B91:
        UnresolvedCall();

    B92:

    B93:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnClickCameraRotationButton()
    {
        return;
    }

    public void OnClickCancelButton()
    {
        return;
    }

    public void OnClickDecideButton()
    {
        return;
    }

    public void OnDrag(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.NE) goto B31;
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        Mysekai.SiteLayoutUtility.GetTouchedTile(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;
        if (x8 == 0) goto B22;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x21 == 0) goto B22;
        Mysekai.FenceEditModel.SetDragEnd(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B22;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        Mysekai.ScreenLayerSiteEditMode.DrawMultiSelectArea(/* … */);

    B31:
        return;

    B22:
        UnresolvedCall();
    }

    public void OnDragEnd(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B12;
        Mysekai.ScreenLayerSiteEditMode.SwitchRectangleSprite(/* … */);
        TailCall(Sekai.Mysekai.FenceEditSelectState.SelectMultiTile);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void OnDragStart(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x9 == 0) goto B8;
        if (x9 == 0) goto B6;
        if (w8 == 0) goto B7;

    B5:
        TailCall(Sekai.Mysekai.SiteLayoutUtility.HideLongTouchGauge);

    B6:
        if (w8 != 0) goto B5;

    B7:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.SiteLayoutUtility.HideLongTouchGauge);

    B8:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        if (x20 == 0) goto B4;
        if (x0 == 0) goto B4;
        Mysekai.FenceEditModel.ClearPlanningData(/* … */);
        if (x0 == 0) goto B4;
        Mysekai.FenceEditView.ClearPlannedFixtureList(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.FenceEditModel.ClearTargetData);

    B4:
        UnresolvedCall();
    }

    public void OnExit()
    {
        return;
    }

    public void OnLongTap(GestureEventData eventData, Ray ray)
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

    B2:
        if (x21 == 0) goto B56;
        if (w8 == 0) goto B62;
        // cmp w8, #2
        if (ArmCondition.NE) goto B55;
        if (x8 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B56;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B56;
        Mysekai.ScreenLayerSiteEditMode.SwitchRectangleSprite(/* … */);
        TailCall(Sekai.Mysekai.FenceEditSelectState.SelectMultiTile);

    B62:
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B78;
        if (w8 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        Mysekai.SiteLayoutUtility.HideLongTouchGauge(/* … */);
        if (x0 == 0) goto B56;
        Mysekai.LayoutEditorStateBase.SelectFixtureIfNeeded(/* … */);
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B79;
        if (x0 == 0) goto B56;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutPlanningData>(/* … */);
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        Mysekai.FenceEditModel.ClearPlanningData(/* … */);
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        Mysekai.FenceEditModel.AddPlanningData(/* … */);
        if (x20 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x0 == 0) goto B56;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        Mysekai.FenceEditModel.IsSingleTarget(/* … */);
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        Mysekai.FenceEditModel.GetSelectedFixtureCenterPosition(/* … */);
        CallConstructor<Mysekai.ActionSelectorVisibility>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        Mysekai.EventDispatcher.Publish(/* … */);
        goto B55;

    B78:
        if (w8 != 0) goto B15;
        goto B14;

    B79:
        if ((w8 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();

    B81:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        if (x8 == 0) goto B56;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        SoundManager.PlaySEOneShot(/* … */);
        Mysekai.FenceEditSelectState.ShowMultiSelectArea(/* … */);

    B55:
        return;

    B56:
        UnresolvedCall();
    }

    public void OnPushLayoutCheckButton()
    {
        return;
    }

    public void OnReceiveDuoDragEventData(GestureEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (w8 == 0) goto B12;
        return;

    B12:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B9;
        if (w8 == 0) goto B10;

    B8:
        TailCall(Sekai.Mysekai.SiteLayoutUtility.HideLongTouchGauge);

    B9:
        if (w8 != 0) goto B8;

    B10:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.SiteLayoutUtility.HideLongTouchGauge);

    B11:
        UnresolvedCall();
    }

    public void OnReceiveDuoTapEventData(GestureEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (w8 == 0) goto B12;
        return;

    B12:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B9;
        if (w8 == 0) goto B10;

    B8:
        TailCall(Sekai.Mysekai.SiteLayoutUtility.HideLongTouchGauge);

    B9:
        if (w8 != 0) goto B8;

    B10:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.SiteLayoutUtility.HideLongTouchGauge);

    B11:
        UnresolvedCall();
    }

    public void OnReceivePinchInOutEventData(GestureEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        if (w8 == 0) goto B12;
        return;

    B12:
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B9;
        if (w8 == 0) goto B10;

    B8:
        TailCall(Sekai.Mysekai.SiteLayoutUtility.HideLongTouchGauge);

    B9:
        if (w8 != 0) goto B8;

    B10:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.SiteLayoutUtility.HideLongTouchGauge);

    B11:
        UnresolvedCall();
    }

    public void OnTap(GestureEventData eventData, Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B21;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B26;
        if (w8 != 0) goto B11;
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B30;
        // cmp x0, #0
        // ccmp x8, x0, #4, ne
        if (ArmCondition.NE) goto B31;

    B11:
        return;

    B26:
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B17;
        if (w8 != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        TailCall(Sekai.Mysekai.SiteLayoutUtility.HideLongTouchGauge);

    B17:
        if (w8 != 0) goto B16;
        goto B15;

    B30:
        if (x0 == 0) goto B11;

    B31:
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        Mysekai.SiteLayoutUtility.ShowLongTouchGauge(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

    private void SelectMultiTile()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.FenceEditSelectState.CreatePlannedLayoutDataList(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        if (x0 == 0) goto B43;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B43;
        Mysekai.FenceEditSelectState.SetFocusMultiTarget(/* … */);
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        Mysekai.FenceEditModel.IsSingleTarget(/* … */);
        if (w0 == 0) goto B13;
        if (x21 == 0) goto B30;
        if (x0 == 0) goto B30;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B30;
        Mysekai.FenceEditState.SetEditTarget(/* … */);

    B13:
        if (x21 == 0) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x0 == 0) goto B30;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B25;
        goto B30;

    B24:
        CallIndirect(x8);
        if (x8 == 0) goto B30;

    B25:
        if (x8 == 0) goto B30;
        // cmp w0, #1
        Mysekai.FenceEditModel.GetSelectedFixtureCenterPosition(/* … */);
        CallConstructor<Mysekai.ActionSelectorVisibility>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        Mysekai.EventDispatcher.Publish(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        Mysekai.EventDispatcher.Publish(/* … */);

    B43:
        return;

    B30:
        UnresolvedCall();
    }

    private void SetFocusMultiTarget()
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B16;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B13;
        if (x8 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        return;

    B21:
        if (x1 == 0) goto B13;
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.HUD.MysekaiGridController.SetFocus);

    B13:
        UnresolvedCall();
    }

    private void ShowMultiSelectArea(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        Mysekai.SiteLayoutUtility.GetTouchedTile(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (x8 == 0) goto B24;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x21 == 0) goto B24;
        Mysekai.FenceEditModel.SetDragStart(/* … */);
        if (x8 == 0) goto B24;
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x21 == 0) goto B24;
        Mysekai.FenceEditModel.SetDragEnd(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B24;
        Mysekai.ScreenLayerSiteEditMode.InitializeMultiSelectArea(/* … */);
        Mysekai.ScreenLayerSiteEditMode.SwitchRectangleSprite(/* … */);
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        Mysekai.ScreenLayerSiteEditMode.DrawMultiSelectArea(/* … */);

    B34:
        return;

    B24:
        UnresolvedCall();
    }

}
