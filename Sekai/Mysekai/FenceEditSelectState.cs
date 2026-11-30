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
        if (x8 == 0) goto B91;
        if (x20 == 0) goto B91;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B91;
        UnresolvedCall();
        if (w0 == 0) goto B10;
        // cmp w2, #1
        if (ArmCondition.LT) goto B11;
        System.Array.Clear(/* … */);
        goto B11;

    B10:

    B11:
        if (x8 == 0) goto B91;
        if (x21 == 0) goto B91;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.FieldUtility.CreateGridBound(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B90;
        // cmp w8, #1
        if (ArmCondition.LT) goto B90;
        goto B21;

    B20:
        // cmp w9, w8
        if (ArmCondition.EQ) goto B90;

    B21:
        goto B24;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        // cmp w20, w8
        if (ArmCondition.EQ) goto B20;

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x0 == 0) goto B91;
        Mysekai.FenceEditState.GetTileData(/* … */);
        if (w8 == 0) goto B30;
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B23;
        goto B31;

    B30:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B31:
        if (w8 == 0) goto B34;
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B23;
        goto B35;

    B34:
        UnresolvedCall();
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B23;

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
        CallConstructor<Mysekai.FenceEditSelectState.<>c__DisplayClass8_0>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B44;
        goto B45;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B45;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B61;
        UnresolvedCall();
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B63;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B64;
        Mysekai.FixtureManager.GetFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B39;
        if (x23 == 0) goto B65;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B54;
        UnresolvedCall();

    B54:
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
        if (w0 == 0) goto B39;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B67;
        if (x23 == 0) goto B66;
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        if (x0 == 0) goto B66;
        UnresolvedCall();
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

    B87:
        // cmp w1, #1
        if (ArmCondition.NE) goto B93;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B23;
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
        if (x23 == 0) goto B22;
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
        TailCall(Sekai.Mysekai.FenceEditSelectState.SelectMultiTile);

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
        if (x0 == 0) goto B8;
        _ = Mysekai.FenceEditState.SelectedTarget;
        if (x0 == 0) goto B6;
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
        if (x0 == 0) goto B4;
        Mysekai.FenceEditState.RemovePlannedData(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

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
        if (w8 == 0) goto B11;
        // cmp w8, #2
        if (ArmCondition.NE) goto B55;
        if (x0 == 0) goto B56;
        Mysekai.LayoutEditorStateBase.LockCamera(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B56;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B56;
        Mysekai.ScreenLayerSiteEditMode.SwitchRectangleSprite(/* … */);
        TailCall(Sekai.Mysekai.FenceEditSelectState.SelectMultiTile);

    B11:
        if (x0 == 0) goto B56;
        _ = Mysekai.FenceEditState.SelectedTarget;
        if (x0 == 0) goto B31;
        if (w8 != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        Mysekai.SiteLayoutUtility.HideLongTouchGauge(/* … */);
        if (x0 == 0) goto B56;
        Mysekai.LayoutEditorStateBase.SelectFixtureIfNeeded(/* … */);
        if (x0 == 0) goto B56;
        _ = Mysekai.FenceEditState.SelectedTarget;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B56;
        _ = Mysekai.FenceEditState.SelectedTarget;
        if (x0 == 0) goto B56;
        if (x0 == 0) goto B56;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (x0 == 0) goto B56;
        _ = Mysekai.FenceEditState.SelectedTarget;
        if (x0 == 0) goto B56;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B56;
        if (x21 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x21 == 0) goto B56;
        UnresolvedCall();
        if (w0 == 0) goto B36;
        // cmp w2, #1
        if (ArmCondition.LT) goto B37;
        System.Array.Clear(/* … */);
        goto B37;

    B31:
        if (w8 != 0) goto B15;
        goto B14;

    B33:
        if (x0 == 0) goto B56;
        Mysekai.LayoutEditorStateBase.LockCamera(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        SoundManager.PlaySEOneShot(/* … */);
        Mysekai.FenceEditSelectState.ShowMultiSelectArea(/* … */);
        goto B55;

    B36:

    B37:
        if (x8 == 0) goto B56;
        if (x21 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x0 == 0) goto B56;
        UnresolvedCall();
        if (x0 == 0) goto B56;
        Mysekai.FenceEditState.ChangeSubState(/* … */);
        if (x8 == 0) goto B56;
        if (x20 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();
        UnresolvedCall();

    B47:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        goto B51;

    B49:
        if (x8 == 0) goto B56;
        // cmp w8, #1

    B51:
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        Mysekai.FenceEditModel.GetSelectedFixtureCenterPosition(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        Mysekai.EventDispatcher.Publish(/* … */);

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
        if (w8 == 0) goto B5;
        return;

    B5:
        if (x0 == 0) goto B11;
        _ = Mysekai.FenceEditState.SelectedTarget;
        if (x0 == 0) goto B9;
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
        if (x0 == 0) goto B11;
        _ = Mysekai.FenceEditState.SelectedTarget;
        if (x0 == 0) goto B9;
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
        if (x0 == 0) goto B11;
        _ = Mysekai.FenceEditState.SelectedTarget;
        if (x0 == 0) goto B9;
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
        if (x19 == 0) goto B23;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B12;
        if (w8 != 0) goto B11;
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        _ = Mysekai.FenceEditState.SelectedTarget;
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B23;
        _ = Mysekai.FenceEditState.SelectedTarget;
        if (x0 == 0) goto B23;
        // cmp x21, #0
        // ccmp x8, x21, #4, ne
        if (ArmCondition.NE) goto B20;

    B11:
        return;

    B12:
        if (x0 == 0) goto B23;
        _ = Mysekai.FenceEditState.SelectedTarget;
        if (x0 == 0) goto B17;
        if (w8 != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        TailCall(Sekai.Mysekai.SiteLayoutUtility.HideLongTouchGauge);

    B17:
        if (w8 != 0) goto B16;
        goto B15;

    B19:
        if (x21 == 0) goto B11;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        Mysekai.SiteLayoutUtility.ShowLongTouchGauge(/* … */);
        return;

    B23:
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
        if (x8 == 0) goto B30;
        if (x20 == 0) goto B29;
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B29;
        Mysekai.FenceEditSelectState.SetFocusMultiTarget(/* … */);
        if (x8 == 0) goto B30;
        if (x21 == 0) goto B30;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x8 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if (x21 == 0) goto B30;
        if (x8 == 0) goto B30;
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B30;
        Mysekai.FenceEditState.SetEditTarget(/* … */);

    B17:
        if (x0 == 0) goto B30;
        Mysekai.FenceEditState.ChangeSubState(/* … */);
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

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    private void SetFocusMultiTarget()
    {
        // Generated implementations: 1, 80 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B13;
        if (x8 == 0) goto B13;
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.SetFocus);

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
        if (x23 == 0) goto B24;
        if (x8 == 0) goto B24;
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x21 == 0) goto B24;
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
