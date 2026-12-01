// Sekai.Mysekai.RoadEditPlanningState
namespace Sekai.Mysekai;

class RoadEditPlanningState
{
    public RoadEditPlanningState(RoadEditState editState)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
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
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x9 == 0) goto B13;
        if (w8 == 0) goto B8;
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B13:
        return Result();

    B8:
        UnresolvedCall();
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        return Result();

    B12:
        UnresolvedCall();
    }

    private bool CanDragEnd()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x9 == 0) goto B7;
        if (w8 == 0) goto B8;
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = Mysekai.RoadEditModel.SelectedTileList;
        TailCall(System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>);

    B12:
        UnresolvedCall();
    }

    private bool CanDragStart(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B26;
        if (w9 == 0) goto B32;
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        goto B26;

    B32:
        UnresolvedCall();
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B9:
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B26;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x8, x19
        if (ArmCondition.NE) goto B15;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B27;

    B23:
        UnresolvedCall();
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B28;

    B26:

    B27:
        return Result();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool CanTap(GestureEventData eventData)
    {
        if (x1 == 0) goto B7;
        // cmp w8, #2
        if (ArmCondition.NE) goto B6;
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B6;
        Mysekai.SiteEditModeUtility.GetMaxPlaceableFixtureCountInCurrentSite(/* … */);
        // cmp w0, #0
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private void Cancel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.RoadEditPlanningState.ClearPlanningData(/* … */);
        Mysekai.RoadEditPlanningState.HideStartEndMarker(/* … */);
        if (x0 == 0) goto B25;
        Mysekai.RoadEditState.UpdatePlacedRoadList(/* … */);
        if (x0 == 0) goto B25;
        Mysekai.RoadEditState.UpdateConnectPreview(/* … */);
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B25;
        Mysekai.LayoutEditorStateBase.SetFocus(/* … */);
        if (w9 == 0) goto B37;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B29;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B12:
        if (x0 == 0) goto B25;
        CallIndirect(x9);

    B29:
        if (x8 == 0) goto B25;
        if (x9 == 0) goto B25;
        if (x9 == 0) goto B25;
        if (x9 != 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;

    B21:
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B39;
        TailCall(Sekai.Mysekai.SiteEditModeUtility.UpdateRemainCount);

    B39:
        return;

    B25:
        UnresolvedCall();
    }

    private void ClearPlanningData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B44;
        if (w8 == 0) goto B33;

    B32:
        if (x20 != 0) goto B6;
        goto B31;

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B33:
        UnresolvedCall();
        if (x20 == 0) goto B31;

    B6:
        UnresolvedCall();
        if (w0 == 0) goto B9;
        // cmp w2, #1
        if (ArmCondition.LT) goto B34;
        System.Array.Clear(/* … */);
        goto B34;

    B9:

    B34:
        if (x20 == 0) goto B31;
        if (x0 == 0) goto B31;
        Mysekai.RoadEditModel.ClearPlanningData(/* … */);
        if (x0 == 0) goto B31;
        Mysekai.RoadEditModel.ClearSelectedTile(/* … */);
        if (x0 == 0) goto B31;
        Mysekai.RoadEditView.RemovePlannedData(/* … */);
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        Mysekai.RoadEditModel.ClearDragStart(/* … */);
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        Mysekai.RoadEditModel.ClearSelectedTile(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B31:
        UnresolvedCall();
    }

    private UniTask CreateRoad()
    {
        // Async MoveNext: 2644 bytes, 186 blocks, 68 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x2
        // Async call: Sekai.Mysekai.FixtureController.get_GridSizeOrigin x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x3
        // Async call: Sekai.Mysekai.FixtureSiteLayoutedManager.AddSiteLayoutedData x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.ShowFieldPlacementEffect x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.GetGridData x1
        // Async call: Sekai.Mysekai.RoadEditModel.ClearPlanningData x1
        // Async call: Sekai.Mysekai.RoadEditModel.ClearSelectedTile x1
        // Async call: Sekai.Mysekai.RoadEditModel.get_PlanningDataList x2
        // Async call: Sekai.Mysekai.RoadEditState.CanPutRoad x1
        // Async call: Sekai.Mysekai.RoadEditView.PutFixture x1
        // Async call: Sekai.Mysekai.RoadEditView.RemovePlannedData x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.IsOverlapJointObject x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 2656 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask DelayUpdateHUD()
    {
        // Async MoveNext: 1640 bytes, 105 blocks, 37 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.HideStartEndMarker x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.ShowActionSelector x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.UpdatePlacedCountHeadUpDisplay x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.UpdateStartEndMarker x1
        // Async call: Sekai.Mysekai.UpdateEditActionSelectorEventData..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1652 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void FinishPlanning()
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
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

    B11:
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        Mysekai.RoadEditModel.ClearPlanningData(/* … */);
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x21 != 0) goto B19;
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B56;
        if ((w9 & (1UL << 0)) != 0) goto B58;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B54;

    B58:
        if ((w9 & (1UL << 0)) != 0) goto B54;

    B26:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B37;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutPlanningData>(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B36;
        Mysekai.RoadEditModel.AddPlanningData(/* … */);
        goto B21;

    B56:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        return;

    B36:
        UnresolvedCall();
        goto B39;

    B37:
        UnresolvedCall();
        goto B39;

    B38:
        UnresolvedCall();

    B39:

    B40:
        UnresolvedCall();
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B35;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private GridPosition GetLastPlanningCenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = Mysekai.RoadEditModel.SelectedTileList;
        System.Linq.Enumerable.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        return Result();

    B6:
        if (w8 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
        return Result();

    B9:
        UnresolvedCall();
    }

    private void HideStartEndMarker()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateSequentialFixtureMarkerEventData>(/* … */);
        if (x20 == 0) goto B5;
        Mysekai.EventDispatcher.Publish(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateSequentialFixtureMarkerEventData>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B5:
        UnresolvedCall();
    }

    private bool IsEnableDecideButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B71:
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B51;
        if (x20 == 0) goto B51;
        if (x8 == 0) goto B76;
        Mysekai.RoadEditPlanningState.GetLastPlanningCenter(/* … */);
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B51;
        TailCall(Sekai.Mysekai.TutorialGuideController.CanFinishSwipeNavigation);

    B76:
        if ((w8 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();

    B78:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B79;
        return Result();

    B79:
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        _ = Mysekai.RoadEditModel.PlanningDataList;
        if (x0 == 0) goto B51;
        if (x9 == 0) goto B87;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B87:
        UnresolvedCall();
        goto B88;

    B20:

    B88:
        CallIndirect(x9);

    B22:
        if (x20 == 0) goto B85;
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
        if ((w0 & (1UL << 0)) == 0) goto B89;
        if (x21 == 0) goto B53;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B82;

    B36:

    B82:
        CallIndirect(x8);
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B52;
        if (x0 == 0) goto B56;
        if (x8 == 0) goto B55;
        Mysekai.TutorialGuideController.CanFinishTutorialGuide(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B89:
        if (x20 == 0) goto B49;

    B42:
        if (x9 == 0) goto B90;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B91;
        if (ArmCondition.NE) goto B44;

    B90:
        UnresolvedCall();
        goto B92;

    B91:

    B92:
        CallIndirect(x8);

    B49:
        if (x19 != 0) goto B58;
        return Result();

    B51:
        UnresolvedCall();

    B85:
        UnresolvedCall();
        goto B57;

    B52:
        UnresolvedCall();
        goto B57;

    B53:
        UnresolvedCall();
        goto B57;

    B54:
        UnresolvedCall();
        goto B57;

    B55:
        UnresolvedCall();
        goto B57;

    B56:
        UnresolvedCall();

    B57:

    B58:
        UnresolvedCall();
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B42;
        goto B49;

    B70:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnClickCameraRotationButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B2:
        return;

    B3:
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B2;

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    public void OnClickCancelButton()
    {
        TailCall(Sekai.Mysekai.RoadEditPlanningState.Cancel);
    }

    public void OnClickDecideButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B35:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B24;

    B36:
        return;

    B37:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B35;

    B38:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B36;

    B24:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.TutorialGuideController.SaveNavigatedData(/* … */);
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        UnresolvedCall();
        return;

    B15:
        UnresolvedCall();
    }

    public void OnDrag(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.RoadEditPlanningState.CanDrag(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B6:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        TailCall(Sekai.Mysekai.RoadEditPlanningState.UpdatePlacedCountHeadUpDisplay);
    }

    public void OnDragEnd(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return;

    B10:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x20 == 0) goto B9;
        if ((w8 & (1UL << 0)) == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B22:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B19;
        goto B8;

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B24:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;

    B19:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B8:
        TailCall(Sekai.Mysekai.RoadEditPlanningState.OnDragEndCaseNormal);

    B7:
        TailCall(Sekai.Mysekai.RoadEditPlanningState.OnDragEndCaseTutorial);

    B9:
        UnresolvedCall();
    }

    private void OnDragEndCaseNormal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        Mysekai.RoadEditPlanningState.ShowActionSelector(/* … */);
        if (x0 == 0) goto B13;
        Mysekai.LayoutEditorStateBase.LockCamera(/* … */);
        if (x8 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LE) goto B11;
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.RoadEditPlanningState.UpdateStartEndMarker);

    B11:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.RoadEditPlanningState.UpdatePlacedCountHeadUpDisplay);

    B13:
        UnresolvedCall();
    }

    private void OnDragEndCaseTutorial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.RoadEditPlanningState.ShowActionSelector(/* … */);
        if (x0 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        if (x8 != 0) goto B11;
        Mysekai.LayoutEditorStateBase.LockCamera(/* … */);

    B11:
        if (x8 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LE) goto B15;
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        Mysekai.RoadEditPlanningState.UpdateStartEndMarker(/* … */);
        TailCall(Sekai.Mysekai.RoadEditPlanningState.ShowTapNavigationDecideButton);

    B15:
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.RoadEditPlanningState.UpdatePlacedCountHeadUpDisplay);

    B17:
        UnresolvedCall();
    }

    public void OnDragStart(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x0 == 0) goto B23;
        Mysekai.RoadEditState.GetSelectTile(/* … */);
        if (x21 == 0) goto B23;
        Mysekai.RoadEditModel.SetDragStart(/* … */);
        Mysekai.RoadEditPlanningState.CanDragStart(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B29;
        if (x0 == 0) goto B23;
        Mysekai.LayoutEditorStateBase.LockCamera(/* … */);
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.RoadEditPlanningState.UpdateStartEndMarker);

    B29:
        if (x0 == 0) goto B23;
        if (x0 == 0) goto B23;
        Mysekai.RoadEditModel.ClearDragStart(/* … */);
        TailCall(Sekai.Mysekai.RoadEditPlanningState.HideStartEndMarker);

    B23:
        UnresolvedCall();
    }

    public void OnEnter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B28;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        Mysekai.RoadEditModel.ClearSelectedTile(/* … */);
        if (x20 == 0) goto B28;
        if (x0 == 0) goto B28;
        Mysekai.RoadEditModel.ClearPlanningData(/* … */);
        if (x0 == 0) goto B28;
        Mysekai.RoadEditModel.ClearSelectedTile(/* … */);
        if (x0 == 0) goto B28;
        Mysekai.RoadEditView.RemovePlannedData(/* … */);
        if (x0 == 0) goto B28;
        Mysekai.RoadEditState.UpdatePlacedRoadList(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B28;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B26;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B27;

    B23:
        if (x20 == 0) goto B28;
        Mysekai.ScreenLayerSiteEditMode.SetupPlacedCountHeadUpDisplay(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B28;
        TailJumpIndirect(x2);

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;

    B27:
        return;

    B28:
        UnresolvedCall();
    }

    public void OnExit()
    {
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        Mysekai.RoadEditPlanningState.Cancel(/* … */);
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        return;

    B15:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.TutorialGuideController.RemoveGuideFixture);

    B7:
        UnresolvedCall();
    }

    public void OnLongTap(GestureEventData eventData, Ray ray)
    {
        return;
    }

    public void OnPushLayoutCheckButton()
    {
        TailCall(Sekai.Mysekai.RoadEditPlanningState.Cancel);
    }

    public void OnReceiveDuoDragEventData(GestureEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x20 == 0) goto B16;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B11;
        if (w8 != 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        Mysekai.EventDispatcher.Publish(/* … */);
        TailCall(Sekai.Mysekai.RoadEditPlanningState.HideStartEndMarker);

    B10:
        return;

    B11:
        Mysekai.RoadEditPlanningState.ShowActionSelector(/* … */);
        if (x8 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LE) goto B14;
        TailCall(Sekai.Mysekai.RoadEditPlanningState.UpdateStartEndMarker);

    B14:
        if (x0 == 0) goto B16;
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.RoadEditPlanningState.UpdatePlacedCountHeadUpDisplay);

    B16:
        UnresolvedCall();
    }

    public void OnReceiveDuoTapEventData(GestureEventData data)
    {
        return;
    }

    public void OnReceivePinchInOutEventData(GestureEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x20 == 0) goto B17;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B12;
        if (w8 != 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.RoadEditPlanningState.HideStartEndMarker);

    B11:
        return;

    B12:
        Mysekai.RoadEditPlanningState.ShowActionSelector(/* … */);
        if (x8 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LE) goto B15;
        TailCall(Sekai.Mysekai.RoadEditPlanningState.UpdateStartEndMarker);

    B15:
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.RoadEditPlanningState.UpdatePlacedCountHeadUpDisplay);

    B17:
        UnresolvedCall();
    }

    public void OnTap(GestureEventData eventData, Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B20;
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B12;
        Mysekai.SiteEditModeUtility.GetMaxPlaceableFixtureCountInCurrentSite(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B12;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B12:
        return;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B20;
        CallIndirect(x9);
        return;

    B20:
        UnresolvedCall();
    }

    private UniTask OnTapEndPoint(Ray ray)
    {
        // Async MoveNext: 1408 bytes, 87 blocks, 36 conditional branches.
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x3
        // Async call: Sekai.Mysekai.RoadEditPlanningState.FinishPlanning x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.ShowActionSelector x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.ShowTapNavigationDecideButton x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.UpdateStartEndMarker x1
        // Async call: Sekai.Mysekai.RoadEditState.UpdateConnectPreview x1
        // Generated implementations: 2, 1420 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask OnTapFirstPoint(Ray ray)
    {
        // Async MoveNext: 1364 bytes, 94 blocks, 36 conditional branches.
        // Async call: Sekai.Mysekai.RoadEditModel.get_SelectedTileList x2
        // Async call: Sekai.Mysekai.RoadEditPlanningState.SetupTouchStartInfo x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.UpdatePlacedCountHeadUpDisplay x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.UpdatePlanningUI x1
        // Async call: Sekai.Mysekai.RoadEditView.UpdatePlannedFixtureList x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Generated implementations: 2, 1376 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void OnUpdate()
    {
        return;
    }

    private UniTask PutRoad()
    {
        // Async MoveNext: 1780 bytes, 129 blocks, 49 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.LayoutEditorStateBase.SetFocus x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.ClearPlanningData x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.HideStartEndMarker x1
        // Async call: Sekai.Mysekai.RoadEditState.RemoveOverlapRoad x1
        // Async call: Sekai.Mysekai.RoadEditState.UpdatePlacedRoadList x1
        // Async call: Sekai.Mysekai.SiteEditModeUtility.UpdateRemainCount x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.UpdateConnectRoad x1
        // Async call: Sekai.Mysekai.TutorialGuideController.UpdateGuideStatus x1
        // Async call: Sekai.Mysekai.UpdateFixtureEventData..ctor x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Generated implementations: 2, 1792 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupSimulateEndPointInfo(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        if (x0 == 0) goto B18;
        Mysekai.RoadEditState.GetSelectTile(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x9 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureLayoutData>(/* … */);
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        Mysekai.RoadEditState.CanPutRoad(/* … */);
        if (w0 == 0) goto B17;
        if (x0 == 0) goto B18;
        UnresolvedCall();

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void SetupTouchStartInfo(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B39:
        if (x21 == 0) goto B38;
        if (x0 == 0) goto B38;
        Mysekai.RoadEditModel.ClearPlanningData(/* … */);
        if (x0 == 0) goto B38;
        Mysekai.RoadEditModel.ClearSelectedTile(/* … */);
        if (x0 == 0) goto B38;
        Mysekai.RoadEditView.RemovePlannedData(/* … */);
        if (x21 == 0) goto B38;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        System.Array.Clear(/* … */);
        goto B8;

    B7:

    B8:
        if (x0 == 0) goto B38;
        Mysekai.RoadEditState.GetSelectTile(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x9 == 0) goto B38;
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureLayoutData>(/* … */);
        if (x0 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        Mysekai.RoadEditState.CanPutRoad(/* … */);
        if (w0 == 0) goto B37;
        if (x8 == 0) goto B38;
        if (x9 == 0) goto B38;
        if (x0 == 0) goto B38;
        if (x9 == 0) goto B52;
        Mysekai.TutorialGuideController.CanFinishTapNavigation(/* … */);
        if (w0 == 0) goto B37;
        Mysekai.MysekaiTutorialUtility.HideAllEditNavigation(/* … */);
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        Mysekai.TutorialGuideController.ShowSwipeNavigation(/* … */);
        if (x8 == 0) goto B38;

    B52:
        if (x0 == 0) goto B38;
        Mysekai.RoadEditModel.SetDragStart(/* … */);
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        Mysekai.RoadEditModel.AddSelectedTile(/* … */);

    B37:
        return;

    B38:
        UnresolvedCall();
    }

    private void ShowActionSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        _ = Mysekai.RoadEditModel.PlanningDataList;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        Mysekai.RoadEditModel.GetSelectedFixtureCenterPosition(/* … */);
        Mysekai.RoadEditPlanningState.IsEnableDecideButton(/* … */);
        CallConstructor<Mysekai.ActionSelectorVisibility>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        Mysekai.EventDispatcher.Publish(/* … */);

    B18:
        return;

    B10:
        UnresolvedCall();
    }

    private void ShowTapNavigationDecideButton()
    {
        // Generated implementations: 1, 484 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B26;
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

    B26:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();
        Mysekai.RoadEditPlanningState.IsEnableDecideButton(/* … */);
        if (w0 == 0) goto B24;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B25;
        _ = Mysekai.ScreenLayerSiteEditMode.DecideButton;
        UnresolvedCall();
        _ = ScreenManager.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B25;
        ScreenManager.DisableTapScreen(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.MysekaiUtility.EnableGestureLayer(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        Mysekai.RoadEditModel.GetSelectedFixtureCenterPosition(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        Mysekai.RoadEditModel.CreateGridBound(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        Mysekai.EventDispatcher.Publish(/* … */);
        Mysekai.RoadEditPlanningState.HideStartEndMarker(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.FocusOnLayoutEditEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        Mysekai.EventDispatcher.Publish(/* … */);
        Mysekai.MysekaiTutorialUtility.HideAllEditNavigation(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    private UniTask SimulateDragPutAsync(Ray ray)
    {
        // Async MoveNext: 2636 bytes, 170 blocks, 65 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: ImprovedLinq.First<__Il2CppFullySharedGenericType> x1
        // Async call: ImprovedLinq.Last<__Il2CppFullySharedGenericType> x3
        // Async call: Sekai.Mysekai.GridPosition..ctor x2
        // Async call: Sekai.Mysekai.GridPosition.op_Addition x7
        // Async call: Sekai.Mysekai.GridPosition.op_Equality x1
        // Async call: Sekai.Mysekai.GridPosition.op_Subtraction x6
        // Async call: Sekai.Mysekai.MysekaiRoadDrawManager.RefreshRoadMatrix x1
        // Async call: Sekai.Mysekai.RoadEditModel.ClearSelectedTile x1
        // Async call: Sekai.Mysekai.RoadEditModel.get_SelectedTileList x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.SimulateHorizontal x2
        // Async call: Sekai.Mysekai.RoadEditPlanningState.SimulateVertical x2
        // Async call: Sekai.Mysekai.RoadEditPlanningState.UpdateDragTileList x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.UpdatePlacedCountHeadUpDisplay x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.UpdatePlanningData x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.UpdatePlanningUI x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.UpdateStartEndMarker x1
        // Async call: Sekai.Mysekai.RoadEditState.UpdateConnectPreview x1
        // Async call: Sekai.Mysekai.RoadEditView.UpdatePlannedFixtureList x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x5
        // Async call: System.Math.ThrowAbsOverflow x2
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Generated implementations: 2, 2648 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SimulateHorizontal(GridPosition first, GridPosition dir)
    {
        if ((w8 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B81:
        if (w8 == 0) goto B39;
        if (w8 == 0) goto B97;

    B82:
        if ((w8 & (1UL << 0)) == 0) goto B98;

    B83:
        if ((w22 & (1UL << 15)) != 0) goto B73;

    B54:
        if (x8 == 0) goto B48;

    B6:
        if (x8 == 0) goto B48;
        if ((w8 & (1UL << 31)) != 0) goto B37;
        if (x28 == 0) goto B99;
        goto B87;

    B86:
        // cmp w26, w8
        if (ArmCondition.GT) goto B37;

    B87:
        // cmp w8, #0
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureLayoutData>(/* … */);
        if (x0 == 0) goto B48;
        Mysekai.RoadEditState.CanPutRoad(/* … */);
        if (w0 == 0) goto B86;
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x27 == 0) goto B48;
        if (w9 != 0) goto B92;
        UnresolvedCall();

    B92:
        Mysekai.SiteLayoutUtility.IsOverlapJointObject(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B86;
        Mysekai.SiteEditModeUtility.GetMaxPlaceableFixtureCountInCurrentSite(/* … */);
        _ = Mysekai.RoadEditModel.SelectedTileList;
        if (x0 == 0) goto B48;
        if (x9 == 0) goto B95;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B96;
        if (ArmCondition.NE) goto B26;

    B95:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w28
        if (ArmCondition.LT) goto B69;
        goto B37;

    B96:
        CallIndirect(x8);
        // cmp w0, w28
        if (ArmCondition.GE) goto B37;

    B69:
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        Mysekai.RoadEditModel.AddSelectedTile(/* … */);
        goto B86;

    B37:
        return;

    B39:
        UnresolvedCall();
        if (w8 != 0) goto B82;

    B97:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B83;

    B98:
        UnresolvedCall();
        if ((w22 & (1UL << 15)) == 0) goto B54;

    B73:
        if ((w8 & (1UL << 7)) != 0) goto B75;
        if (x8 != 0) goto B6;
        goto B48;

    B75:
        if (w8 == 0) goto B78;
        System.Math.ThrowAbsOverflow(/* … */);
        if (x8 != 0) goto B6;
        goto B48;

    B78:
        UnresolvedCall();
        System.Math.ThrowAbsOverflow(/* … */);
        if (x8 != 0) goto B6;

    B48:
        UnresolvedCall();

    B99:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        Mysekai.GridPosition.op_Addition(/* … */);
        UnresolvedCall();
    }

    private UniTask SimulateTapPutAsync(Ray ray)
    {
        // Async MoveNext: 1680 bytes, 116 blocks, 46 conditional branches.
        // Async call: ImprovedLinq.First<__Il2CppFullySharedGenericType> x1
        // Async call: ImprovedLinq.Last<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.GridPosition.op_Subtraction x1
        // Async call: Sekai.Mysekai.RoadEditModel.ClearSelectedTile x1
        // Async call: Sekai.Mysekai.RoadEditModel.get_SelectedTileList x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.SetupSimulateEndPointInfo x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.SimulateHorizontal x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.SimulateVertical x1
        // Async call: Sekai.Mysekai.RoadEditPlanningState.UpdatePlanningUI x1
        // Async call: Sekai.Mysekai.RoadEditView.UpdatePlannedFixtureList x1
        // Async call: System.Math.ThrowAbsOverflow x2
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Generated implementations: 2, 1692 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SimulateVertical(GridPosition first, GridPosition dir)
    {
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B76:
        if (w8 == 0) goto B37;
        if (w8 == 0) goto B94;

    B77:
        if ((w8 & (1UL << 0)) == 0) goto B95;

    B78:
        if ((w21 & (1UL << 31)) != 0) goto B40;

    B51:
        if (x8 == 0) goto B44;

    B5:
        if (x8 == 0) goto B44;
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;
        if (x28 == 0) goto B96;
        goto B83;

    B81:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w28
        if (ArmCondition.LT) goto B92;
        goto B35;

    B83:
        // cmp w8, #0
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureLayoutData>(/* … */);
        if (x0 == 0) goto B44;
        Mysekai.RoadEditState.CanPutRoad(/* … */);
        if (w0 == 0) goto B93;
        if (x8 == 0) goto B44;
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x27 == 0) goto B44;
        if (w9 != 0) goto B88;
        UnresolvedCall();

    B88:
        Mysekai.SiteLayoutUtility.IsOverlapJointObject(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B93;
        Mysekai.SiteEditModeUtility.GetMaxPlaceableFixtureCountInCurrentSite(/* … */);
        _ = Mysekai.RoadEditModel.SelectedTileList;
        if (x0 == 0) goto B44;
        if (x9 == 0) goto B81;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B91;
        if (ArmCondition.NE) goto B26;
        goto B81;

    B91:
        CallIndirect(x8);
        // cmp w0, w28
        if (ArmCondition.GE) goto B35;

    B92:
        Mysekai.RoadEditModel.AddSelectedTile(/* … */);

    B93:
        // cmp w23, w8
        if (ArmCondition.LT) goto B83;

    B35:
        return;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B77;

    B94:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B78;

    B95:
        UnresolvedCall();
        if ((w21 & (1UL << 31)) == 0) goto B51;

    B40:
        if ((w8 & (1UL << 7)) != 0) goto B69;
        if (x8 != 0) goto B5;
        goto B44;

    B69:
        if (w8 == 0) goto B72;
        System.Math.ThrowAbsOverflow(/* … */);
        if (x8 != 0) goto B5;
        goto B44;

    B72:
        UnresolvedCall();
        System.Math.ThrowAbsOverflow(/* … */);
        if (x8 != 0) goto B5;

    B44:
        UnresolvedCall();

    B96:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        Mysekai.GridPosition.op_Addition(/* … */);
        UnresolvedCall();
    }

    private void UpdateDragTileList(Ray ray)
    {
        // Generated implementations: 1, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B35;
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

    B35:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B34;
        Mysekai.RoadEditState.GetSelectTile(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B34;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        CallConstructor<Mysekai.GridBound>(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.GridBound.IntersectsXZ(/* … */);
        if (w0 == 0) goto B16;
        if (x23 == 0) goto B34;
        UnresolvedCall();
        if (w0 == 0) goto B24;
        // cmp w2, #1
        if (ArmCondition.LT) goto B25;
        System.Array.Clear(/* … */);
        goto B25;

    B16:
        if (x23 == 0) goto B34;
        // cmp w8, #2
        if (ArmCondition.LT) goto B39;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        _ = Mysekai.GridPosition.Magnitude;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B39:
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B41;
        Mysekai.GridPosition.op_Inequality(/* … */);
        if (w0 == 0) goto B28;
        goto B30;

    B24:

    B25:
        if (x0 == 0) goto B34;

    B27:
        UnresolvedCall();

    B28:
        return;

    B41:
        UnresolvedCall();
        Mysekai.GridPosition.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B30:
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B28;
        if (x0 == 0) goto B34;
        goto B27;

    B34:
        UnresolvedCall();
    }

    private void UpdatePlacedCountHeadUpDisplay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        Mysekai.SiteEditModeUtility.GetMaxPlaceableFixtureCountInCurrentSite(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = Mysekai.RoadEditModel.SelectedTileList;
        if (x0 == 0) goto B21;
        if (x9 == 0) goto B27;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B10;

    B27:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B15;
        goto B21;

    B28:
        CallIndirect(x9);
        if (x0 == 0) goto B21;

    B15:
        Mysekai.PlacedCountHeadUpDisplay.UpdateView(/* … */);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = Mysekai.RoadEditModel.SelectedTileList;
        System.Linq.Enumerable.LastOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B20;
        Mysekai.FixtureLayoutData.GetFieldPosition(/* … */);
        if (x0 == 0) goto B21;
        CallIndirect(x9);

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    private void UpdatePlanningData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        Mysekai.RoadEditModel.ClearPlanningData(/* … */);
        if (x8 == 0) goto B34;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B57;
        if ((w9 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B55;

    B59:
        if ((w9 & (1UL << 0)) != 0) goto B55;

    B20:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B32;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B33;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B15;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.LayoutPlanningData>(/* … */);
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B36;
        Mysekai.RoadEditModel.AddPlanningData(/* … */);
        goto B15;

    B57:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();
        goto B37;

    B33:
        UnresolvedCall();
        goto B37;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        goto B37;

    B36:
        UnresolvedCall();

    B37:
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;
        goto B60;

    B60:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B31;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdatePlanningUI()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = Mysekai.RoadEditModel.SelectedTileList;
        if (x0 == 0) goto B12;
        if (x9 == 0) goto B16;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B7;

    B16:
        UnresolvedCall();
        CallIndirect(x9);
        if (x20 == 0) goto B12;

    B10:
        Mysekai.SiteEditModeUtility.UpdateLayoutCountWithPlanning(/* … */);
        TailCall(Sekai.Mysekai.SiteEditModeUtility.UpdateRemainCount);

    B17:
        CallIndirect(x9);
        if (x20 != 0) goto B10;

    B12:
        UnresolvedCall();
    }

    private void UpdateStartEndMarker(bool isDrag)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = Mysekai.RoadEditModel.SelectedTileList;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        if (x19 == 0) goto B23;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.LE) goto B16;

    B11:
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (w20 == 0) goto B17;
        if (x0 == 0) goto B23;
        Mysekai.FixtureLayoutData.GetFieldPosition(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateSequentialFixtureMarkerEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        Mysekai.EventDispatcher.Publish(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateSequentialFixtureMarkerEventData>(/* … */);
        goto B21;

    B15:
        CallIndirect(x8);
        // cmp w0, #1
        if (ArmCondition.GT) goto B11;

    B16:
        TailCall(Sekai.Mysekai.RoadEditPlanningState.HideStartEndMarker);

    B17:
        if (x0 == 0) goto B23;
        Mysekai.FixtureLayoutData.GetFieldPosition(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateSequentialFixtureMarkerEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        Mysekai.EventDispatcher.Publish(/* … */);
        System.Linq.Enumerable.Last<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B23;
        Mysekai.FixtureLayoutData.GetFieldPosition(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateSequentialFixtureMarkerEventData>(/* … */);

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        Mysekai.EventDispatcher.Publish(/* … */);
        return;

    B23:
        UnresolvedCall();
    }

    private List<GridPosition> get_DragTileList()
    {
        return Result();
    }

    private void set_DragTileList(List<GridPosition> value)
    {
        TailCall(Unresolved);
    }

}
