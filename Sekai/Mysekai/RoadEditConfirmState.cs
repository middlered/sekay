// Sekai.Mysekai.RoadEditConfirmState
namespace Sekai.Mysekai;

class RoadEditConfirmState
{
    public RoadEditConfirmState(RoadEditState editState)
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

    private bool CanPutRoad(FixtureLayoutData layout)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B31;
        if (ArmCondition.EQ) goto B5;
        // cmp w9, #0x10, lsl #12
        if (ArmCondition.HS) goto B40;

    B5:
        goto B30;

    B40:

    B33:
        goto B10;

    B34:
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if (w0 == 0) goto B29;

    B9:
        if (ArmCondition.EQ) goto B48;

    B10:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (x8 == 0) goto B31;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (w8 == 0) goto B19;
        _ = Mysekai.TileData.IsExists;
        if ((w0 & (1UL << 0)) != 0) goto B9;
        goto B45;

    B19:
        UnresolvedCall();
        _ = Mysekai.TileData.IsExists;
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B45:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        _ = Mysekai.TileData.UId;
        if (x21 == 0) goto B31;
        Mysekai.FixtureManager.GetFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x21 == 0) goto B31;
        _ = Mysekai.FixtureController.FixtureId;
        if (w9 != 0) goto B34;
        UnresolvedCall();
        goto B34;

    B48:
        // cmp w23, w10
        if (ArmCondition.NE) goto B33;
        goto B30;

    B29:

    B30:
        return Result();

    B31:
        UnresolvedCall();
    }

    private UniTask DelayUpdateHUD()
    {
        // Async MoveNext: 2060 bytes, 132 blocks, 46 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.ActionSelectorVisibility..ctor x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x2
        // Async call: Sekai.Mysekai.RoadEditModel.GetSelectedFixtureCenterPosition x1
        // Async call: Sekai.Mysekai.UpdateEditActionSelectorEventData..ctor x2
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.All<__Il2CppFullySharedGenericType> x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 3, 2132 bytes total.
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
        Mysekai.RoadEditConfirmState.ResetCore(/* … */);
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
        Mysekai.RoadEditConfirmState.Replace(/* … */);
        if (x0 == 0) goto B8;
        Mysekai.RoadEditState.UpdatePlacedRoadList(/* … */);
        if (x19 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        Mysekai.SiteLayoutUtility.UpdateConnectRoad(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B8:
        UnresolvedCall();
    }

    public void OnDrag(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        // cmp w8, #1
        if (ArmCondition.NE) goto B61;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        if (x8 == 0) goto B62;
        // cmp w8, #1
        if (ArmCondition.NE) goto B61;
        if (x0 == 0) goto B62;
        Mysekai.RoadEditState.GetSelectTile(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B61;
        if (w8 == 0) goto B15;
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        goto B61;

    B15:
        UnresolvedCall();
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B61;

    B16:
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x22 == 0) goto B62;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);

    B30:
        if (x24 == 0) goto B63;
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
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if (x24 == 0) goto B65;
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);
        if (x0 == 0) goto B66;
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x0 == 0) goto B64;
        Mysekai.FixtureController.SetGridPosition(/* … */);
        goto B30;

    B50:
        if (x22 == 0) goto B58;

    B51:
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        CallIndirect(x8);

    B58:
        if (x21 != 0) goto B68;
        Mysekai.RoadEditConfirmState.SetFocusMultiTarget(/* … */);
        if (x0 == 0) goto B62;
        Mysekai.RoadEditState.UpdateConnectPreview(/* … */);

    B61:
        return;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        goto B67;

    B64:
        UnresolvedCall();
        goto B67;

    B65:
        UnresolvedCall();
        goto B67;

    B66:
        UnresolvedCall();

    B67:

    B68:
        UnresolvedCall();
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;

    B76:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B51;
        goto B58;

    B80:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnDragEnd(Ray ray)
    {
        // Generated implementations: 1, 60 bytes total.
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
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B71;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B71;
        if (x0 == 0) goto B71;
        Mysekai.RoadEditModel.GetSelectedFixtureCenterPosition(/* … */);
        CallConstructor<Mysekai.ActionSelectorVisibility>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B71;
        // cmp w8, #1
        if (ArmCondition.NE) goto B54;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        if (x8 == 0) goto B71;
        // cmp w8, #1
        if (ArmCondition.NE) goto B54;
        if (x8 == 0) goto B71;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B71;
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B71;
        if (x19 == 0) goto B71;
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

    B28:
        if (x19 == 0) goto B55;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if (x19 == 0) goto B56;
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);
        if (x0 == 0) goto B57;
        Mysekai.LayoutPlanningData.UpdateMoveToPosition(/* … */);
        goto B28;

    B45:
        if (x20 == 0) goto B53;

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

    B53:
        if (x19 != 0) goto B60;

    B54:
        return;

    B71:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        goto B58;

    B56:
        UnresolvedCall();
        goto B58;

    B57:
        UnresolvedCall();

    B58:

    B60:
        UnresolvedCall();
        goto B64;
        goto B64;
        goto B64;
        goto B64;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B68;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B46;
        goto B53;

    B68:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnDragStart(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        Mysekai.RoadEditState.GetSelectTile(/* … */);
        if (w8 == 0) goto B11;
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        goto B22;

    B11:
        UnresolvedCall();
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B12:
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        if (x8 == 0) goto B10;
        if (x20 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B4:
        if (x0 != 0) goto B11;
        goto B10;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B11:
        Mysekai.RoadEditState.UpdatePlacedRoadList(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.Mysekai.RoadEditState.UpdateConnectPreview);

    B10:
        UnresolvedCall();
    }

    public void OnExit()
    {
        Mysekai.RoadEditConfirmState.ResetCore(/* … */);
        if (x0 == 0) goto B2;
        Mysekai.RoadEditState.RemovePlannedData(/* … */);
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
        Mysekai.RoadEditConfirmState.ResetCore(/* … */);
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
        // Generated implementations: 1, 60 bytes total.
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
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        Mysekai.RoadEditModel.GetSelectedFixtureCenterPosition(/* … */);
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

    public void OnReceiveDuoTapEventData(GestureEventData data)
    {
        // Generated implementations: 1, 60 bytes total.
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
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        Mysekai.RoadEditModel.GetSelectedFixtureCenterPosition(/* … */);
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
        // Generated implementations: 1, 60 bytes total.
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
        if (x8 == 0) goto B16;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        Mysekai.RoadEditModel.GetSelectedFixtureCenterPosition(/* … */);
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

    public void OnTap(GestureEventData eventData, Ray ray)
    {
        // Generated implementations: 1, 60 bytes total.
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
        if (x21 == 0) goto B70;
        // cmp w8, #2
        if (ArmCondition.NE) goto B64;
        if (x0 == 0) goto B70;
        if (x8 == 0) goto B70;
        // cmp w8, #1
        if (ArmCondition.NE) goto B64;
        Mysekai.RoadEditState.GetSelectTile(/* … */);
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B64;
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        Mysekai.RoadEditModel.GetSelectedFixtureCenterPosition(/* … */);
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        CallConstructor<Mysekai.FieldPosition>(/* … */);
        Mysekai.FieldPosition.ToGridPosition(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        if (x8 == 0) goto B70;
        if (x8 == 0) goto B70;
        if (x21 == 0) goto B70;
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

    B26:
        if (x23 == 0) goto B65;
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
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x23 == 0) goto B67;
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
        if (x0 == 0) goto B68;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x0 == 0) goto B66;
        Mysekai.FixtureController.SetGridPosition(/* … */);
        Mysekai.LayoutPlanningData.UpdateMoveToPosition(/* … */);
        goto B26;

    B46:
        if (x21 == 0) goto B54;

    B47:
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);

    B54:
        if (x20 != 0) goto B71;
        // cmp w22, #7
        if (ArmCondition.EQ) goto B57;
        if (w22 != 0) goto B64;

    B57:
        if (x8 == 0) goto B70;
        if (x8 == 0) goto B70;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        Mysekai.RoadEditModel.GetSelectedFixtureCenterPosition(/* … */);
        CallConstructor<Mysekai.ActionSelectorVisibility>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B70;
        Mysekai.EventDispatcher.Publish(/* … */);
        Mysekai.RoadEditConfirmState.SetFocusMultiTarget(/* … */);
        if (x0 == 0) goto B70;
        Mysekai.RoadEditState.UpdateConnectPreview(/* … */);

    B64:
        return;

    B65:
        UnresolvedCall();
        goto B69;

    B66:
        UnresolvedCall();
        goto B69;

    B67:
        UnresolvedCall();
        goto B69;

    B68:
        UnresolvedCall();

    B69:

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B79;

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B47;
        goto B54;

    B83:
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
        Mysekai.RoadEditConfirmState.ReplaceRoad(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.RoadEditState.UpdatePlacedRoadList(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.RoadEditState.RemoveOverlapRoad(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.RoadEditState.UpdatePlacedRoadList(/* … */);
        if (x20 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        Mysekai.SiteLayoutUtility.UpdateConnectRoad(/* … */);
        if (x0 == 0) goto B11;
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        if (x9 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x1 == 0) goto B11;
        if (x0 == 0) goto B11;
        Mysekai.HUD.MysekaiGridController.SetFocus(/* … */);
        if (x19 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B11;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void ReplaceRoad()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B96;
        if (x8 == 0) goto B96;
        if (x20 == 0) goto B96;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B11;

    B10:

    B11:
        CallIndirect(x8);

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
        if (x22 == 0) goto B90;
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
        if (x23 == 0) goto B91;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B94;
        Mysekai.GridSize.op_Implicit(/* … */);
        _ = Mysekai.FixtureController.UId;
        _ = Mysekai.FixtureController.FixtureId;
        if (x22 == 0) goto B92;
        Mysekai.RoadEditState.RemovePutData(/* … */);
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
        if (x8 == 0) goto B96;
        if (x20 == 0) goto B96;
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);
        if (x0 == 0) goto B70;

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
        Mysekai.RoadEditState.RemoveOldRoad(/* … */);
        if (x0 == 0) goto B86;
        Mysekai.RoadEditState.UpdateTileData(/* … */);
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
        if (ArmCondition.EQ) goto B82;
        if (w22 != 0) goto B84;

    B82:
        if (x0 == 0) goto B96;
        Mysekai.RoadEditState.RemovePlannedData(/* … */);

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
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B127;
        goto B129;
        goto B127;
        goto B129;
        goto B127;
        goto B129;

    B127:
        // cmp w1, #1
        if (ArmCondition.NE) goto B128;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B72;
        goto B79;

    B128:
        UnresolvedCall();
        goto B126;

    B129:
        // cmp w1, #1
        if (ArmCondition.NE) goto B132;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B33;
        goto B40;

    B132:
        UnresolvedCall();

    B126:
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
        if (x8 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (x20 == 0) goto B56;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        goto B75;

    B10:

    B75:
        CallIndirect(x8);

    B12:
        if (x21 == 0) goto B51;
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
        if (x21 == 0) goto B53;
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
        if (x0 == 0) goto B54;
        if (x8 == 0) goto B52;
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
        if (x20 != 0) goto B57;
        if (x0 == 0) goto B56;
        Mysekai.RoadEditState.UpdatePlacedRoadList(/* … */);
        if (x20 == 0) goto B56;
        if ((w8 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();

    B83:
        if (x8 == 0) goto B56;
        if (x0 == 0) goto B56;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w9 != 0) goto B87;
        UnresolvedCall();

    B87:
        Mysekai.SiteLayoutUtility.UpdateConnectRoad(/* … */);
        if (x0 == 0) goto B56;
        Mysekai.RoadEditState.RemovePlannedData(/* … */);
        if (x0 == 0) goto B56;
        Mysekai.LayoutEditorStateBase.UnSelectFixture(/* … */);
        if (x9 == 0) goto B56;
        if (x8 == 0) goto B56;
        if (x1 == 0) goto B56;
        if (x0 == 0) goto B56;
        Mysekai.HUD.MysekaiGridController.SetFocus(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();

    B76:
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B56;
        Mysekai.EventDispatcher.Publish(/* … */);
        return;

    B51:
        UnresolvedCall();
        goto B55;

    B52:
        UnresolvedCall();
        goto B55;

    B53:
        UnresolvedCall();
        goto B55;

    B54:
        UnresolvedCall();

    B55:

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;

    B70:
        // cmp w1, #1
        if (ArmCondition.NE) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B31;
        goto B38;

    B72:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ResetToSelectMode()
    {
        Mysekai.RoadEditConfirmState.ResetCore(/* … */);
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
        // Generated implementations: 2, 96 bytes total.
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
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x1 != 0) goto B24;
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B21;
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        return;

    B18:
        if (x1 == 0) goto B21;
        if (x0 == 0) goto B21;
        TailCall(Sekai.Mysekai.HUD.MysekaiGridController.SetFocus);

    B21:
        UnresolvedCall();
    }

}
