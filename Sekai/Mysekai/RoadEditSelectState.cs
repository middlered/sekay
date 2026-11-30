// Sekai.Mysekai.RoadEditSelectState
namespace Sekai.Mysekai;

class RoadEditSelectState
{
    public RoadEditSelectState(RoadEditState editState)
    {
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    private void CreatePlannedLayoutDataList()
    {
        // Generated implementations: 1, 140 bytes total.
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
        if (x8 == 0) goto B94;
        if (x0 == 0) goto B94;
        Mysekai.RoadEditModel.ClearPlanningData(/* … */);
        if (x8 == 0) goto B94;
        if (x0 == 0) goto B94;
        Mysekai.RoadEditModel.CreateGridBound(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B93;
        // cmp w8, #1
        if (ArmCondition.LT) goto B93;
        goto B10;

    B9:
        // cmp w9, w8
        if (ArmCondition.EQ) goto B93;

    B10:
        goto B13;

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B12:
        // cmp w28, w8
        if (ArmCondition.EQ) goto B9;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x8 == 0) goto B94;
        if (x8 == 0) goto B94;
        if (x0 == 0) goto B94;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 == 0) goto B21;
        // tst x23, #0xff
        if (ArmCondition.NE) goto B22;
        goto B12;

    B21:
        UnresolvedCall();
        // tst x23, #0xff
        if (ArmCondition.EQ) goto B12;

    B22:
        if (w8 == 0) goto B25;
        if (w24 != 0) goto B26;
        goto B12;

    B25:
        UnresolvedCall();
        if (w24 == 0) goto B12;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x0 == 0) goto B94;
        Mysekai.TileDataPool.IsKeyExist(/* … */);
        if (w0 == 0) goto B12;
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x0 == 0) goto B94;
        Mysekai.TileDataPool.IsJointValueExist(/* … */);
        if (w0 == 0) goto B12;
        if (w8 == 0) goto B38;
        if (w8 == 0) goto B39;

    B36:
        if (x8 != 0) goto B40;
        goto B94;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B36;

    B39:
        UnresolvedCall();
        if (x8 == 0) goto B94;

    B40:
        if (x8 == 0) goto B94;
        // cmp w24, w9
        if (ArmCondition.HS) goto B95;
        if (x0 == 0) goto B94;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B44:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B49;
        goto B50;

    B48:
        if ((w9 & (1UL << 0)) != 0) goto B50;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B63;
        UnresolvedCall();
        if (x8 == 0) goto B64;
        if (x0 == 0) goto B65;
        _ = Mysekai.RoadEditModel.PlanningDataList;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        Mysekai.FixtureManager.GetFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B44;
        if (x23 == 0) goto B67;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if (w0 == 0) goto B44;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutPlanningData>(/* … */);
        if (x8 == 0) goto B68;
        if (x0 == 0) goto B69;
        Mysekai.RoadEditModel.AddPlanningData(/* … */);
        goto B44;

    B63:
        UnresolvedCall();
        goto B96;

    B64:
        UnresolvedCall();
        goto B96;

    B65:
        UnresolvedCall();
        goto B96;

    B66:
        UnresolvedCall();
        goto B96;

    B67:
        UnresolvedCall();
        goto B96;

    B68:
        UnresolvedCall();
        goto B96;

    B69:
        UnresolvedCall();
        goto B96;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;
        goto B90;

    B90:
        // cmp w1, #1
        if (ArmCondition.NE) goto B97;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B12;
        UnresolvedCall();

    B93:
        return;

    B94:
        UnresolvedCall();

    B95:
        UnresolvedCall();

    B96:

    B97:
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
        if (w8 == 0) goto B21;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.SiteLayoutUtility.GetTouchedTile(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x8 == 0) goto B22;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x21 == 0) goto B22;
        Mysekai.RoadEditModel.SetDragEnd(/* … */);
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

    B21:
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
        if (w8 == 0) goto B11;
        if (x0 == 0) goto B12;
        Mysekai.LayoutEditorStateBase.LockCamera(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B12;
        Mysekai.ScreenLayerSiteEditMode.SwitchRectangleSprite(/* … */);
        TailCall(Sekai.Mysekai.RoadEditSelectState.SelectMultiTile);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void OnDragStart(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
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
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        Mysekai.RoadEditModel.ClearPlanningData(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.RoadEditModel.ClearSelectedTile(/* … */);
        if (x0 == 0) goto B7;
        Mysekai.RoadEditView.RemovePlannedData(/* … */);
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.RoadEditModel.ClearTargetData);

    B7:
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
        if (x21 == 0) goto B37;
        if (w8 == 0) goto B11;
        // cmp w8, #2
        if (ArmCondition.NE) goto B32;
        if (x0 == 0) goto B37;
        Mysekai.LayoutEditorStateBase.LockCamera(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B37;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B37;
        Mysekai.ScreenLayerSiteEditMode.SwitchRectangleSprite(/* … */);
        TailCall(Sekai.Mysekai.RoadEditSelectState.SelectMultiTile);

    B11:
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B33;
        if (w8 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        Mysekai.SiteLayoutUtility.HideLongTouchGauge(/* … */);
        if (x0 == 0) goto B37;
        Mysekai.LayoutEditorStateBase.SelectFixtureIfNeeded(/* … */);
        if (x0 == 0) goto B37;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B37;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutPlanningData>(/* … */);
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        Mysekai.RoadEditModel.ClearPlanningData(/* … */);
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        Mysekai.RoadEditModel.AddPlanningData(/* … */);
        if (x19 == 0) goto B37;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x0 == 0) goto B37;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x20 == 0) goto B37;
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        Mysekai.EventDispatcher.Publish(/* … */);

    B32:
        return;

    B33:
        if (w8 != 0) goto B15;
        goto B14;

    B35:
        Mysekai.LayoutEditorStateBase.LockCamera(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        SoundManager.PlaySEOneShot(/* … */);
        Mysekai.RoadEditSelectState.ShowMultiSelectArea(/* … */);
        return;

    B37:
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
        if (w8 == 0) goto B5;
        return;

    B5:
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
        if (w8 == 0) goto B5;
        return;

    B5:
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
        if (w8 == 0) goto B5;
        return;

    B5:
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
        if (ArmCondition.EQ) goto B10;
        if (w8 != 0) goto B9;
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B17;
        // cmp x21, #0
        // ccmp x8, x21, #4, ne
        if (ArmCondition.NE) goto B18;

    B9:
        return;

    B10:
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        TailCall(Sekai.Mysekai.SiteLayoutUtility.HideLongTouchGauge);

    B15:
        if (w8 != 0) goto B14;
        goto B13;

    B17:
        if (x21 == 0) goto B9;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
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

    B2:
        Mysekai.RoadEditSelectState.CreatePlannedLayoutDataList(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = Mysekai.RoadEditModel.PlanningDataList;
        if (x0 == 0) goto B14;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B14;
        if (x20 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B15;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.RoadEditModel.GetSelectedFixtureCenterPosition(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        Mysekai.EventDispatcher.Publish(/* … */);

    B14:
        return;

    B15:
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
        if (w8 == 0) goto B23;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.SiteLayoutUtility.GetTouchedTile(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if (x8 == 0) goto B24;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x21 == 0) goto B24;
        Mysekai.RoadEditModel.SetDragStart(/* … */);
        if (x8 == 0) goto B24;
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x21 == 0) goto B24;
        Mysekai.RoadEditModel.SetDragEnd(/* … */);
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

    B23:
        return;

    B24:
        UnresolvedCall();
    }

}
