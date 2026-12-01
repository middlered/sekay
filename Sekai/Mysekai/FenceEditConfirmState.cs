// Sekai.Mysekai.FenceEditConfirmState
namespace Sekai.Mysekai;

class FenceEditConfirmState
{
    public FenceEditConfirmState(FenceEditState editState)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private bool CanDrag()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.GridPosition.op_Equality(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool CanDragEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.GridPosition.op_Equality(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool CanDragStart(Ray ray)
    {
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        CallIndirect(x9);
        // cmp x0, #0
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool CanPutFence(FixtureLayoutData layout, int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x24 == 0) goto B38;
        Mysekai.GridSize.op_Implicit(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B35;
        // cmp w22, #1
        if (ArmCondition.LT) goto B35;

    B6:
        goto B44;

    B43:
        // cmp w22, w26
        if (ArmCondition.EQ) goto B33;

    B44:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x8 == 0) goto B38;
        if (x9 == 0) goto B38;
        if (x8 == 0) goto B38;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B36;
        if (w8 == 0) goto B17;
        _ = Mysekai.TileData.IsExists;
        if (w0 != 0) goto B18;
        goto B23;

    B17:
        UnresolvedCall();
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B23;

    B18:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        _ = Mysekai.TileData.FixtureId;
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
        if (w0 == 0) goto B36;

    B23:
        if (w8 == 0) goto B26;
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B43;
        goto B27;

    B26:
        UnresolvedCall();
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B43;

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        _ = Mysekai.TileData.JointFixtureUIDs;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B43;
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w0, w8
        if (ArmCondition.EQ) goto B43;
        goto B36;

    B33:
        // cmp w23, w0
        if (ArmCondition.NE) goto B6;
        goto B37;

    B35:
        goto B37;

    B36:

    B37:
        return Result();

    B38:
        UnresolvedCall();
    }

    private UniTask DelayUpdateHUD()
    {
        // Async MoveNext: 1984 bytes, 127 blocks, 43 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.ActionSelectorVisibility..ctor x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x2
        // Async call: Sekai.Mysekai.FenceEditModel.GetSelectedFixtureCenterPosition x1
        // Async call: Sekai.Mysekai.FenceEditModel.IsSingleTarget x1
        // Async call: Sekai.Mysekai.FenceEditModel.get_PlanningDataList x1
        // Async call: Sekai.Mysekai.UpdateEditActionSelectorEventData..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.All<__Il2CppFullySharedGenericType> x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 3, 2092 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void OnClickCameraRotationButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    public void OnClickCancelButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        Mysekai.FenceEditConfirmState.ResetCore(/* … */);
        if (x19 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B7;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        Mysekai.EventDispatcher.Publish(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void OnClickDecideButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.FenceEditConfirmState.Replace(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.FenceEditState.UpdatePlacedFenceList(/* … */);
        if (x20 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        Mysekai.SiteLayoutUtility.UpdateConnectFence(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B10;
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.SetFocus);

    B10:
        UnresolvedCall();
    }

    public void OnDrag(Ray ray)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B72;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B72;

    B6:
        if (x8 == 0) goto B72;
        if (w8 == 0) goto B10;
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B66;

    B10:
        UnresolvedCall();
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;

    B11:
        if (x0 == 0) goto B72;
        Mysekai.FenceEditState.GetSelectTile(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;
        if (w8 == 0) goto B18;
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        goto B66;

    B18:
        UnresolvedCall();
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;

    B19:
        if (x8 == 0) goto B72;
        if (x8 == 0) goto B72;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        if (x8 == 0) goto B72;
        if (x0 == 0) goto B72;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        if (x0 == 0) goto B72;
        if (x9 == 0) goto B90;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B90:
        UnresolvedCall();
        goto B91;

    B31:

    B91:
        CallIndirect(x9);

    B33:
        if (x24 == 0) goto B67;
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        if (x24 == 0) goto B69;
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        goto B48;

    B47:

    B48:
        CallIndirect(x8);
        if (x0 == 0) goto B70;
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x0 == 0) goto B68;
        Mysekai.FixtureController.SetGridPosition(/* … */);
        goto B33;

    B53:
        if (x22 == 0) goto B61;

    B54:
        if (x9 == 0) goto B58;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B56;

    B58:
        UnresolvedCall();
        goto B60;

    B59:

    B60:
        CallIndirect(x8);

    B61:
        if (x21 != 0) goto B73;
        // cmp w23, #7
        if (ArmCondition.EQ) goto B64;
        if (w23 != 0) goto B66;

    B64:
        Mysekai.FenceEditConfirmState.SetFocusMultiTarget(/* … */);
        if (x0 == 0) goto B72;
        Mysekai.FenceEditState.UpdateConnectPreview(/* … */);

    B66:
        return;

    B67:
        UnresolvedCall();
        goto B71;

    B68:
        UnresolvedCall();
        goto B71;

    B69:
        UnresolvedCall();
        goto B71;

    B70:
        UnresolvedCall();

    B71:

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;
        goto B81;

    B81:
        // cmp w1, #1
        if (ArmCondition.NE) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B54;
        goto B61;

    B85:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnDragEnd(Ray ray)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B77;
        Mysekai.LayoutEditorStateBase.LockCamera(/* … */);
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B77;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B77;
        Mysekai.FenceEditModel.IsSingleTarget(/* … */);
        if (w0 == 0) goto B16;
        if (x8 == 0) goto B77;
        if (x9 == 0) goto B77;
        goto B18;

    B16:
        if (x8 == 0) goto B77;

    B18:
        if (x0 == 0) goto B77;
        Mysekai.FenceEditModel.GetSelectedFixtureCenterPosition(/* … */);
        CallConstructor<Mysekai.ActionSelectorVisibility>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        Mysekai.EventDispatcher.Publish(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x8 == 0) goto B77;
        if (x8 == 0) goto B77;
        if (w8 == 0) goto B27;
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        goto B73;

    B27:
        UnresolvedCall();
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B73;

    B28:
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B77;
        Mysekai.FenceEditModel.ClearDragStart(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x8 == 0) goto B77;
        if (x0 == 0) goto B77;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        if (x0 == 0) goto B77;
        if (x9 == 0) goto B101;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B103;
        if (ArmCondition.NE) goto B40;

    B101:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B45;
        goto B63;

    B103:
        CallIndirect(x9);
        if (x0 == 0) goto B63;

    B45:

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B64;
        if (x19 == 0) goto B75;
        if (x9 == 0) goto B58;

    B56:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B56;

    B58:
        UnresolvedCall();
        goto B60;

    B59:

    B60:
        CallIndirect(x8);
        if (x0 == 0) goto B74;
        if (x0 == 0) goto B74;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (x19 != 0) goto B46;

    B63:
        UnresolvedCall();
        goto B76;

    B64:
        if (x20 == 0) goto B72;

    B65:
        if (x9 == 0) goto B69;

    B67:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B70;
        if (ArmCondition.NE) goto B67;

    B69:
        UnresolvedCall();
        goto B71;

    B70:

    B71:
        CallIndirect(x8);

    B72:
        if (x19 != 0) goto B78;

    B73:
        return;

    B74:
        UnresolvedCall();
        goto B76;

    B75:
        UnresolvedCall();

    B76:

    B77:
        UnresolvedCall();

    B78:
        UnresolvedCall();
        goto B88;
        goto B88;
        goto B88;
        goto B88;

    B88:
        // cmp w1, #1
        if (ArmCondition.NE) goto B90;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B65;
        goto B72;

    B90:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnDragStart(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x0 == 0) goto B20;
        if (x8 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        CallIndirect(x9);
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B20;
        Mysekai.FenceEditState.GetSelectTile(/* … */);
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x0 == 0) goto B20;
        Mysekai.LayoutEditorStateBase.LockCamera(/* … */);
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        Mysekai.FenceEditModel.SetDragStart(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutEditEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        Mysekai.EventDispatcher.Publish(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        Mysekai.FenceEditModel.ClearDragStart(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.FenceEditState.UpdatePlacedFenceList(/* … */);
        if (x19 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w9 == 0) goto B21;
        TailCall(Sekai.Mysekai.SiteLayoutUtility.UpdateConnectFence);

    B21:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.SiteLayoutUtility.UpdateConnectFence);

    B10:
        UnresolvedCall();
    }

    public void OnExit()
    {
        Mysekai.FenceEditConfirmState.ResetCore(/* … */);
        if (x20 == 0) goto B2;
        if (x0 == 0) goto B2;
        Mysekai.FenceEditModel.ClearPlanningData(/* … */);
        if (x0 == 0) goto B2;
        Mysekai.FenceEditView.ClearPlannedFixtureList(/* … */);
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);

    B2:
        UnresolvedCall();
    }

    public void OnLongTap(GestureEventData eventData, Ray ray)
    {
        return;
    }

    public void OnPushLayoutCheckButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        Mysekai.FenceEditConfirmState.ResetCore(/* … */);
        if (x19 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B7;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        Mysekai.EventDispatcher.Publish(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void OnReceiveDuoDragEventData(GestureEventData data)
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B29;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        if (w8 != 0) goto B49;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B9:
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        Mysekai.FenceEditModel.IsSingleTarget(/* … */);
        if (w0 == 0) goto B23;
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B29;
        goto B25;

    B23:
        if (x8 == 0) goto B29;

    B25:
        if (x0 == 0) goto B29;
        Mysekai.FenceEditModel.GetSelectedFixtureCenterPosition(/* … */);
        CallConstructor<Mysekai.ActionSelectorVisibility>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        Mysekai.EventDispatcher.Publish(/* … */);

    B49:
        return;

    B29:
        UnresolvedCall();
    }

    public void OnReceiveDuoTapEventData(GestureEventData data)
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B8;
        if (w8 != 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B8:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        Mysekai.FenceEditModel.GetSelectedFixtureCenterPosition(/* … */);
        CallConstructor<Mysekai.ActionSelectorVisibility>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        Mysekai.EventDispatcher.Publish(/* … */);

    B27:
        return;

    B16:
        UnresolvedCall();
    }

    public void OnReceivePinchInOutEventData(GestureEventData data)
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B29;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B9;
        if (w8 != 0) goto B49;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B9:
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        Mysekai.FenceEditModel.IsSingleTarget(/* … */);
        if (w0 == 0) goto B23;
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B29;
        goto B25;

    B23:
        if (x8 == 0) goto B29;

    B25:
        if (x0 == 0) goto B29;
        Mysekai.FenceEditModel.GetSelectedFixtureCenterPosition(/* … */);
        CallConstructor<Mysekai.ActionSelectorVisibility>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        Mysekai.EventDispatcher.Publish(/* … */);

    B49:
        return;

    B29:
        UnresolvedCall();
    }

    public void OnTap(GestureEventData eventData, Ray ray)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B83;
        // cmp w8, #2
        if (ArmCondition.NE) goto B78;
        if (x0 == 0) goto B83;
        if (x8 == 0) goto B83;
        // cmp w8, #1
        if (ArmCondition.NE) goto B78;
        Mysekai.FenceEditState.GetSelectTile(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B78;
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        Mysekai.FenceEditModel.GetSelectedFixtureCenterPosition(/* … */);
        if (w8 != 0) goto B100;
        UnresolvedCall();

    B100:
        CallConstructor<Mysekai.FieldPosition>(/* … */);
        Mysekai.FieldPosition.ToGridPosition(/* … */);
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        if (x0 == 0) goto B83;
        if (x9 == 0) goto B109;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B111;
        if (ArmCondition.NE) goto B21;

    B109:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B26;
        goto B47;

    B111:
        CallIndirect(x9);
        if (x0 == 0) goto B47;

    B26:

    B27:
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
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if (x23 == 0) goto B81;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);
        if (x0 == 0) goto B80;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x0 == 0) goto B79;
        Mysekai.FixtureController.SetGridPosition(/* … */);
        if (x0 == 0) goto B79;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (x23 != 0) goto B27;

    B47:
        UnresolvedCall();
        goto B82;

    B48:
        if (x21 == 0) goto B56;

    B49:
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        goto B55;

    B54:

    B55:
        CallIndirect(x8);

    B56:
        if (x20 != 0) goto B84;
        // cmp w22, #7
        if (ArmCondition.EQ) goto B59;
        if (w22 != 0) goto B78;

    B59:
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        Mysekai.FenceEditModel.IsSingleTarget(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B72;
        if (x8 == 0) goto B83;
        if (x9 == 0) goto B83;
        goto B74;

    B72:
        if (x8 == 0) goto B83;

    B74:
        if (x0 == 0) goto B83;
        Mysekai.FenceEditModel.GetSelectedFixtureCenterPosition(/* … */);
        CallConstructor<Mysekai.ActionSelectorVisibility>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B83;
        Mysekai.EventDispatcher.Publish(/* … */);
        Mysekai.FenceEditConfirmState.SetFocusMultiTarget(/* … */);
        if (x0 == 0) goto B83;
        Mysekai.FenceEditState.UpdateConnectPreview(/* … */);

    B78:
        return;

    B79:
        UnresolvedCall();
        goto B82;

    B80:
        UnresolvedCall();
        goto B82;

    B81:
        UnresolvedCall();

    B82:

    B83:
        UnresolvedCall();

    B84:
        UnresolvedCall();
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;
        goto B92;

    B92:
        // cmp w1, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B49;
        goto B56;

    B96:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

    private void Replace()
    {
        Mysekai.FenceEditConfirmState.ReplaceFence(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.FenceEditState.UpdatePlacedFenceList(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.FenceEditState.RemoveOverlapFence(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.FenceEditState.UpdatePlacedFenceList(/* … */);
        if (x20 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        Mysekai.SiteLayoutUtility.UpdateConnectFence(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        Mysekai.LayoutEditorStateBase.SetFocus(/* … */);
        if (x19 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B9;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B9:
        UnresolvedCall();
    }

    private void ReplaceFence()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B96;
        if (x0 == 0) goto B96;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        if (x0 == 0) goto B96;
        if (x9 == 0) goto B134;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B134:
        UnresolvedCall();
        goto B135;

    B10:

    B135:
        CallIndirect(x9);

    B12:
        if (x22 == 0) goto B85;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if (x22 == 0) goto B91;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B93;
        if (x23 == 0) goto B90;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B94;
        Mysekai.GridSize.op_Implicit(/* … */);
        _ = Mysekai.FixtureController.UId;
        if (x22 == 0) goto B92;
        Mysekai.FenceEditState.RemovePutData(/* … */);
        goto B12;

    B32:
        if (x21 == 0) goto B40;

    B33:
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);

    B40:
        if (x20 != 0) goto B97;
        if (x8 == 0) goto B96;
        if (x0 == 0) goto B96;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        if (x0 == 0) goto B96;
        if (x9 == 0) goto B139;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B141;
        if (ArmCondition.NE) goto B46;

    B139:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B51;
        goto B70;

    B141:
        CallIndirect(x9);
        if (x0 == 0) goto B70;

    B51:

    B52:
        if (x9 == 0) goto B56;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B71;
        if (x20 == 0) goto B88;
        if (x9 == 0) goto B64;

    B62:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B65;
        if (ArmCondition.NE) goto B62;

    B64:
        UnresolvedCall();
        goto B66;

    B65:

    B66:
        CallIndirect(x8);
        if (x0 == 0) goto B87;
        if (x0 == 0) goto B89;
        Mysekai.FenceEditState.RemoveOldFence(/* … */);
        if (x0 == 0) goto B86;
        Mysekai.FenceEditState.UpdateTileData(/* … */);
        if (x20 != 0) goto B52;

    B70:
        UnresolvedCall();
        goto B95;

    B71:
        if (x21 == 0) goto B79;

    B72:
        if (x9 == 0) goto B76;

    B74:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B77;
        if (ArmCondition.NE) goto B74;

    B76:
        UnresolvedCall();
        goto B78;

    B77:

    B78:
        CallIndirect(x8);

    B79:
        if (x20 != 0) goto B97;
        // cmp w22, #7
        if (ArmCondition.EQ) goto B144;
        if (w22 != 0) goto B84;

    B144:
        if (x19 == 0) goto B96;
        if (x0 == 0) goto B96;
        Mysekai.FenceEditModel.ClearPlanningData(/* … */);
        if (x0 == 0) goto B96;
        Mysekai.FenceEditView.ClearPlannedFixtureList(/* … */);

    B84:
        return;

    B85:
        UnresolvedCall();
        goto B95;

    B86:
        UnresolvedCall();
        goto B95;

    B87:
        UnresolvedCall();
        goto B95;

    B88:
        UnresolvedCall();
        goto B95;

    B89:
        UnresolvedCall();
        goto B95;

    B90:
        UnresolvedCall();
        goto B95;

    B91:
        UnresolvedCall();
        goto B95;

    B92:
        UnresolvedCall();
        goto B95;

    B93:
        UnresolvedCall();
        goto B95;

    B94:
        UnresolvedCall();

    B95:

    B96:
        UnresolvedCall();

    B97:
        UnresolvedCall();
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B128;
        goto B126;
        goto B126;
        goto B126;
        goto B126;
        goto B126;
        goto B126;
        goto B128;
        goto B126;
        goto B128;
        goto B126;
        goto B128;

    B126:
        // cmp w1, #1
        if (ArmCondition.NE) goto B127;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B72;
        goto B79;

    B127:
        UnresolvedCall();
        goto B125;

    B128:
        // cmp w1, #1
        if (ArmCondition.NE) goto B131;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B33;
        goto B40;

    B131:
        UnresolvedCall();

    B125:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ResetCore()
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
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        if (x0 == 0) goto B54;
        if (x9 == 0) goto B80;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B80:
        UnresolvedCall();
        goto B81;

    B10:

    B81:
        CallIndirect(x9);

    B12:
        if (x21 == 0) goto B49;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x21 == 0) goto B51;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        if (x0 == 0) goto B52;
        if (x8 == 0) goto B50;
        Mysekai.FixtureController.SetGridPosition(/* … */);
        goto B12;

    B30:
        if (x21 == 0) goto B38;

    B31:
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);

    B38:
        if (x20 != 0) goto B55;
        if (x0 == 0) goto B54;
        Mysekai.FenceEditState.UpdatePlacedFenceList(/* … */);
        if (x20 == 0) goto B54;
        if ((w8 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();

    B85:
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w9 != 0) goto B89;
        UnresolvedCall();

    B89:
        Mysekai.SiteLayoutUtility.UpdateConnectFence(/* … */);
        if (x20 == 0) goto B54;
        if (x0 == 0) goto B54;
        Mysekai.FenceEditModel.ClearPlanningData(/* … */);
        if (x0 == 0) goto B54;
        Mysekai.FenceEditView.ClearPlannedFixtureList(/* … */);
        if (x0 == 0) goto B54;
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B54;
        Mysekai.LayoutEditorStateBase.SetFocus(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B54;
        Mysekai.EventDispatcher.Publish(/* … */);
        return;

    B49:
        UnresolvedCall();
        goto B53;

    B50:
        UnresolvedCall();
        goto B53;

    B51:
        UnresolvedCall();
        goto B53;

    B52:
        UnresolvedCall();

    B53:

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B31;
        goto B38;

    B70:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ResetToSelectMode()
    {
        Mysekai.FenceEditConfirmState.ResetCore(/* … */);
        if (x19 == 0) goto B2;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B2;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private void SetFocusMultiTarget()
    {
        // Generated implementations: 2, 132 bytes total.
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
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = Mysekai.FenceEditModel.PlanningDataList;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x1 != 0) goto B18;
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.SetFocus);

    B15:
        UnresolvedCall();
    }

}
