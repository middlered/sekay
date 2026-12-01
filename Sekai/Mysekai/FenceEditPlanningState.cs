// Sekai.Mysekai.FenceEditPlanningState
namespace Sekai.Mysekai;

class FenceEditPlanningState
{
    public FenceEditPlanningState(FenceEditState editState)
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
        if (x8 == 0) goto B12;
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

    private bool CanPutFence(FixtureLayoutData layout, int fixtureId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B43:
        if (x23 == 0) goto B42;
        Mysekai.GridSize.op_Implicit(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B39;
        // cmp w19, #1
        if (ArmCondition.LT) goto B39;

    B6:
        goto B45;

    B44:
        // cmp w19, w26
        if (ArmCondition.EQ) goto B53;

    B45:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x27 == 0) goto B42;
        if (x8 == 0) goto B42;
        Mysekai.FenceEditState.GetTileData(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B40;
        if (w8 == 0) goto B18;
        _ = Mysekai.TileData.IsExists;
        if (w0 != 0) goto B19;
        goto B24;

    B18:
        UnresolvedCall();
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B24;

    B19:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        _ = Mysekai.TileData.FixtureId;
        if (w9 != 0) goto B50;
        UnresolvedCall();

    B50:
        Mysekai.MysekaiFixtureUtility.IsFence(/* … */);
        if (w0 == 0) goto B40;

    B24:
        if (w8 == 0) goto B27;
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B44;
        goto B28;

    B27:
        UnresolvedCall();
        _ = Mysekai.TileData.IsJointExists;
        if (w0 == 0) goto B44;

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        _ = Mysekai.TileData.JointFixtureUIDs;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B44;
        _ = Mysekai.FixtureController.FixtureId;
        // cmp w0, w8
        if (ArmCondition.NE) goto B40;
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        goto B40;

    B53:
        // cmp w22, w0
        if (ArmCondition.NE) goto B6;
        goto B41;

    B39:
        goto B41;

    B40:

    B41:
        return Result();

    B42:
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

    B2:
        Mysekai.FenceEditPlanningState.ClearPlanningData(/* … */);
        Mysekai.FenceEditPlanningState.HideStartEndMarker(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.FenceEditState.UpdatePlacedFenceList(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.FenceEditState.UpdateConnectFence(/* … */);
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;
        Mysekai.LayoutEditorStateBase.SetFocus(/* … */);
        if (x0 == 0) goto B18;
        CallIndirect(x9);
        if (x0 == 0) goto B18;
        _ = Mysekai.FenceEditState.TutorialGuideController;
        if (x0 == 0) goto B18;
        Mysekai.TutorialGuideController.IsTutorialNavigation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x8 == 0) goto B18;

    B13:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B17;
        TailCall(Sekai.Mysekai.SiteEditModeUtility.UpdateRemainCount);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void ClearPlanningData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B34;
        if (w8 == 0) goto B5;

    B2:
        if (x21 != 0) goto B6;
        goto B31;

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x21 == 0) goto B31;

    B6:
        UnresolvedCall();
        if (w0 == 0) goto B9;
        // cmp w2, #1
        if (ArmCondition.LT) goto B10;
        System.Array.Clear(/* … */);
        goto B10;

    B9:

    B10:
        if (x0 == 0) goto B31;
        Mysekai.FenceEditState.RemovePlannedData(/* … */);
        if (x8 == 0) goto B31;
        if (x21 == 0) goto B31;
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w8 == 0) goto B18;

    B15:
        if (x8 != 0) goto B19;
        goto B31;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B15;

    B18:
        UnresolvedCall();
        if (x8 == 0) goto B31;

    B19:
        if (x19 == 0) goto B31;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x19 == 0) goto B31;
        UnresolvedCall();
        if (w0 == 0) goto B26;
        // cmp w2, #1
        if (ArmCondition.LT) goto B35;
        System.Array.Clear(/* … */);
        goto B35;

    B26:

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
        if (x0 == 0) goto B31;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B31:
        UnresolvedCall();
    }

    private UniTask CreateFence()
    {
        // Async MoveNext: 2544 bytes, 178 blocks, 63 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.FenceEditState.CanPutFence x1
        // Async call: Sekai.Mysekai.FenceEditState.GetGridData x1
        // Async call: Sekai.Mysekai.FenceEditState.RemovePlannedData x1
        // Async call: Sekai.Mysekai.FenceEditView.PutFixture x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x2
        // Async call: Sekai.Mysekai.FixtureController.get_GridSizeOrigin x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x3
        // Async call: Sekai.Mysekai.FixtureSiteLayoutedManager.AddSiteLayoutedData x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.ShowFieldPlacementEffect x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.IsOverlapJointObject x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 2556 bytes total.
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
        // Async MoveNext: 1660 bytes, 105 blocks, 37 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.HideStartEndMarker x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.ShowActionSelector x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.UpdatePlacedCountHeadUpDisplay x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.UpdateStartEndMarker x1
        // Async call: Sekai.Mysekai.UpdateEditActionSelectorEventData..ctor x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1672 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private GridPosition GetLastPlanningCenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B51;
        _ = Mysekai.FenceEditState.TutorialGuideController;
        if (x0 == 0) goto B51;
        Mysekai.TutorialGuideController.IsTutorialNavigation(/* … */);
        if (w0 == 0) goto B8;
        Mysekai.FenceEditPlanningState.GetLastPlanningCenter(/* … */);
        if (x0 == 0) goto B51;
        _ = Mysekai.FenceEditState.TutorialGuideController;
        if (x0 == 0) goto B51;
        TailCall(Sekai.Mysekai.TutorialGuideController.CanFinishSwipeNavigation);

    B8:
        if (x0 == 0) goto B51;
        _ = Mysekai.FenceEditState.TutorialGuideController;
        if (x0 == 0) goto B51;
        Mysekai.TutorialGuideController.IsTutorialGuide(/* … */);
        if (w0 == 0) goto B50;
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B51;
        if (x20 == 0) goto B51;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B21;

    B50:
        return Result();

    B20:

    B21:
        CallIndirect(x8);

    B22:
        if (x20 == 0) goto B52;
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
        if ((w0 & (1UL << 0)) == 0) goto B71;
        if (x21 == 0) goto B54;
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
        if (x0 == 0) goto B55;
        _ = Mysekai.FenceEditState.TutorialGuideController;
        if (x21 == 0) goto B53;
        if (x0 == 0) goto B56;
        Mysekai.TutorialGuideController.CanFinishTutorialGuide(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B71:
        if (x20 == 0) goto B49;

    B42:
        if (x9 == 0) goto B72;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B73;
        if (ArmCondition.NE) goto B44;

    B72:
        UnresolvedCall();
        goto B74;

    B73:

    B74:
        CallIndirect(x8);

    B49:
        if (x19 != 0) goto B58;
        return Result();

    B51:
        UnresolvedCall();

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
        TailCall(Sekai.Mysekai.FenceEditPlanningState.Cancel);
    }

    public void OnClickDecideButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        _ = Mysekai.FenceEditState.TutorialGuideController;
        if (x0 == 0) goto B15;
        Mysekai.TutorialGuideController.IsTutorialGuid(/* … */);
        if (w0 == 0) goto B18;
        if (x0 == 0) goto B15;
        _ = Mysekai.FenceEditState.TutorialGuideController;
        if (x0 == 0) goto B15;
        Mysekai.TutorialGuideController.SaveNavigatedData(/* … */);
        if (x0 == 0) goto B15;
        _ = Mysekai.FenceEditState.TutorialGuideController;
        if (x0 == 0) goto B15;
        Mysekai.TutorialGuideController.RemoveNavigationData(/* … */);

    B18:
        return;

    B15:
        UnresolvedCall();
    }

    public void OnDrag(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.FenceEditPlanningState.CanDrag(/* … */);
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
        TailCall(Sekai.Mysekai.FenceEditPlanningState.UpdatePlacedCountHeadUpDisplay);
    }

    public void OnDragEnd(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B9;
        _ = Mysekai.FenceEditState.TutorialGuideController;
        if (x0 == 0) goto B9;
        Mysekai.TutorialGuideController.IsTutorialGuid(/* … */);
        if (w0 == 0) goto B8;
        TailCall(Sekai.Mysekai.FenceEditPlanningState.OnDragEndCaseTutorial);

    B8:
        TailCall(Sekai.Mysekai.FenceEditPlanningState.OnDragEndCaseNormal);

    B9:
        UnresolvedCall();
    }

    private void OnDragEndCaseNormal()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.FenceEditPlanningState.ShowActionSelector(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.LayoutEditorStateBase.LockCamera(/* … */);
        if (x8 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LE) goto B7;
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.FenceEditPlanningState.UpdateStartEndMarker);

    B7:
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.FenceEditPlanningState.UpdatePlacedCountHeadUpDisplay);

    B9:
        UnresolvedCall();
    }

    private void OnDragEndCaseTutorial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Mysekai.FenceEditPlanningState.ShowActionSelector(/* … */);
        if (x0 == 0) goto B13;
        _ = Mysekai.FenceEditState.TutorialGuideController;
        if (x0 == 0) goto B13;
        Mysekai.TutorialGuideController.IsTutorialNavigation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B13;
        Mysekai.LayoutEditorStateBase.LockCamera(/* … */);

    B7:
        if (x8 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LE) goto B11;
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        Mysekai.FenceEditPlanningState.UpdateStartEndMarker(/* … */);
        TailCall(Sekai.Mysekai.FenceEditPlanningState.ShowTapNavigationDecideButton);

    B11:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.FenceEditPlanningState.UpdatePlacedCountHeadUpDisplay);

    B13:
        UnresolvedCall();
    }

    public void OnDragStart(Ray ray)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        Mysekai.EventDispatcher.Publish(/* … */);
        if (x0 == 0) goto B19;
        Mysekai.FenceEditState.GetSelectTile(/* … */);
        if (x21 == 0) goto B19;
        Mysekai.FenceEditPlanningState.CanDragStart(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (x0 == 0) goto B19;
        Mysekai.LayoutEditorStateBase.LockCamera(/* … */);
        if (x0 == 0) goto B19;
        CallIndirect(x9);
        Mysekai.FenceEditPlanningState.UpdateStartEndMarker(/* … */);
        goto B18;

    B11:
        if (x0 == 0) goto B19;
        if (x19 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.FenceEditPlanningState.HideStartEndMarker(/* … */);

    B18:
        return;

    B19:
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
        if (x20 == 0) goto B29;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        if (x8 == 0) goto B29;
        if (x20 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x20 == 0) goto B29;
        UnresolvedCall();
        if (w0 == 0) goto B15;
        // cmp w2, #1
        if (ArmCondition.LT) goto B16;
        System.Array.Clear(/* … */);
        goto B16;

    B15:

    B16:
        if (x0 == 0) goto B29;
        Mysekai.FenceEditState.RemovePlannedData(/* … */);
        if (x0 == 0) goto B29;
        Mysekai.FenceEditState.UpdatePlacedFenceList(/* … */);
        if (x0 == 0) goto B29;
        Mysekai.FenceEditState.UpdateConnectFence(/* … */);
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B29;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B24:
        if (x20 == 0) goto B29;
        Mysekai.ScreenLayerSiteEditMode.SetupPlacedCountHeadUpDisplay(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B29;
        TailJumpIndirect(x2);

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B24;

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public void OnExit()
    {
        Mysekai.FenceEditPlanningState.Cancel(/* … */);
        if (x0 == 0) goto B7;
        _ = Mysekai.FenceEditState.TutorialGuideController;
        if (x0 == 0) goto B7;
        Mysekai.TutorialGuideController.IsTutorialGuide(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        _ = Mysekai.FenceEditState.TutorialGuideController;
        if (x0 == 0) goto B7;
        Mysekai.TutorialGuideController.RemoveGuideFixture(/* … */);

    B6:
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);

    B7:
        UnresolvedCall();
    }

    public void OnLongTap(GestureEventData eventData, Ray ray)
    {
        return;
    }

    public void OnPushLayoutCheckButton()
    {
        TailCall(Sekai.Mysekai.FenceEditPlanningState.Cancel);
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
        TailCall(Sekai.Mysekai.FenceEditPlanningState.HideStartEndMarker);

    B11:
        return;

    B12:
        Mysekai.FenceEditPlanningState.ShowActionSelector(/* … */);
        if (x8 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LE) goto B15;
        TailCall(Sekai.Mysekai.FenceEditPlanningState.UpdateStartEndMarker);

    B15:
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.FenceEditPlanningState.UpdatePlacedCountHeadUpDisplay);

    B17:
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
        TailCall(Sekai.Mysekai.FenceEditPlanningState.HideStartEndMarker);

    B11:
        return;

    B12:
        Mysekai.FenceEditPlanningState.ShowActionSelector(/* … */);
        if (x8 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LE) goto B15;
        TailCall(Sekai.Mysekai.FenceEditPlanningState.UpdateStartEndMarker);

    B15:
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.FenceEditPlanningState.UpdatePlacedCountHeadUpDisplay);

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
        // Async MoveNext: 1160 bytes, 79 blocks, 31 conditional branches.
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.ShowActionSelector x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.ShowTapNavigationDecideButton x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.SimulateTapPutAsync x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.UpdatePlanningData x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.UpdateStartEndMarker x1
        // Async call: Sekai.Mysekai.FenceEditState.UpdateConnectPreview x1
        // Async call: Sekai.Mysekai.TutorialGuideController.IsTutorialGuid x1
        // Generated implementations: 2, 1172 bytes total.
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
        // Async MoveNext: 1344 bytes, 96 blocks, 37 conditional branches.
        // Async call: Sekai.Mysekai.FenceEditModel.get_SelectedTileList x2
        // Async call: Sekai.Mysekai.FenceEditPlanningState.SetupTouchStartInfo x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.UpdatePlacedCountHeadUpDisplay x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.UpdatePlanningData x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.UpdatePlanningUI x1
        // Async call: Sekai.Mysekai.FenceEditState.UpdateConnectPreview x1
        // Async call: Sekai.Mysekai.FenceEditView.UpdatePlannedFixtureList x1
        // Generated implementations: 2, 1356 bytes total.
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

    private UniTask PutFence()
    {
        // Async MoveNext: 1708 bytes, 130 blocks, 50 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.ClearPlanningData x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.CreateFence x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.HideStartEndMarker x1
        // Async call: Sekai.Mysekai.FenceEditState.RemoveOverlapFence x1
        // Async call: Sekai.Mysekai.FenceEditState.UpdatePlacedFenceList x1
        // Async call: Sekai.Mysekai.HUD.MysekaiGridController.SetFocus x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.SiteEditModeUtility.UpdateRemainCount x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.UpdateConnectFence x1
        // Async call: Sekai.Mysekai.TutorialGuideController.UpdateGuideStatus x1
        // Async call: Sekai.Mysekai.UpdateFixtureEventData..ctor x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Generated implementations: 2, 1720 bytes total.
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
        Mysekai.FenceEditState.GetSelectTile(/* … */);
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
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        Mysekai.FenceEditPlanningState.CanPutFence(/* … */);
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B38;
        Mysekai.FenceEditState.RemovePlannedData(/* … */);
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
        Mysekai.FenceEditState.GetSelectTile(/* … */);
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
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        Mysekai.FenceEditPlanningState.CanPutFence(/* … */);
        if (w0 == 0) goto B37;
        if (x0 == 0) goto B38;
        _ = Mysekai.FenceEditState.TutorialGuideController;
        if (x0 == 0) goto B38;
        Mysekai.TutorialGuideController.IsTutorialNavigation(/* … */);
        if (w0 == 0) goto B28;
        if (x0 == 0) goto B38;
        _ = Mysekai.FenceEditState.TutorialGuideController;
        if (x0 == 0) goto B38;
        Mysekai.TutorialGuideController.CanFinishTapNavigation(/* … */);
        if (w0 == 0) goto B37;
        Mysekai.MysekaiTutorialUtility.HideAllEditNavigation(/* … */);
        if (x0 == 0) goto B38;
        _ = Mysekai.FenceEditState.TutorialGuideController;
        if (x0 == 0) goto B38;
        Mysekai.TutorialGuideController.ShowSwipeNavigation(/* … */);

    B28:
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        UnresolvedCall();
        if (x8 == 0) goto B38;
        if (x19 == 0) goto B38;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x0 == 0) goto B38;
        UnresolvedCall();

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
        if (x8 == 0) goto B10;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        Mysekai.FenceEditModel.GetSelectedFixtureCenterPosition(/* … */);
        Mysekai.FenceEditPlanningState.IsEnableDecideButton(/* … */);
        CallConstructor<Mysekai.ActionSelectorVisibility>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        Mysekai.EventDispatcher.Publish(/* … */);

    B15:
        return;

    B10:
        UnresolvedCall();
    }

    private void ShowTapNavigationDecideButton()
    {
        // Generated implementations: 1, 492 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();
        Mysekai.FenceEditPlanningState.IsEnableDecideButton(/* … */);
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
        Mysekai.FenceEditModel.GetSelectedFixtureCenterPosition(/* … */);
        if (x8 == 0) goto B25;
        if (x20 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        Mysekai.FieldUtility.CreateGridBound(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<Mysekai.UpdateEditActionSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        Mysekai.EventDispatcher.Publish(/* … */);
        Mysekai.FenceEditPlanningState.HideStartEndMarker(/* … */);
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
        // Async MoveNext: 2548 bytes, 165 blocks, 64 conditional branches.
        // Async call: ImprovedLinq.First<__Il2CppFullySharedGenericType> x1
        // Async call: ImprovedLinq.Last<__Il2CppFullySharedGenericType> x3
        // Async call: Sekai.Mysekai.FenceEditModel.ClearSelectedTile x1
        // Async call: Sekai.Mysekai.FenceEditModel.get_SelectedTileList x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.SimulateHorizontal x2
        // Async call: Sekai.Mysekai.FenceEditPlanningState.SimulateVertical x2
        // Async call: Sekai.Mysekai.FenceEditPlanningState.UpdateDragTileList x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.UpdatePlacedCountHeadUpDisplay x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.UpdatePlanningData x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.UpdatePlanningUI x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.UpdateStartEndMarker x1
        // Async call: Sekai.Mysekai.FenceEditState.UpdateConnectPreview x1
        // Async call: Sekai.Mysekai.FenceEditView.UpdatePlannedFixtureList x1
        // Async call: Sekai.Mysekai.GridPosition..ctor x2
        // Async call: Sekai.Mysekai.GridPosition.op_Addition x7
        // Async call: Sekai.Mysekai.GridPosition.op_Equality x1
        // Async call: Sekai.Mysekai.GridPosition.op_Subtraction x6
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x5
        // Async call: System.Math.ThrowAbsOverflow x2
        // Generated implementations: 2, 2560 bytes total.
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
        if ((w8 & (1UL << 0)) == 0) goto B38;
        if (w8 == 0) goto B40;

    B3:
        if (w8 == 0) goto B71;

    B53:
        if ((w8 & (1UL << 0)) == 0) goto B72;

    B54:
        if ((w21 & (1UL << 15)) != 0) goto B42;

    B5:
        if (x8 == 0) goto B49;

    B6:
        if (x8 == 0) goto B49;
        if ((w8 & (1UL << 31)) != 0) goto B37;
        if (x25 == 0) goto B50;
        goto B12;

    B57:
        // cmp w26, w8
        if (ArmCondition.GT) goto B37;

    B12:
        // cmp w8, #0
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B49;
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureLayoutData>(/* … */);
        Mysekai.FenceEditPlanningState.CanPutFence(/* … */);
        if (w0 == 0) goto B57;
        if (x0 == 0) goto B49;
        Mysekai.FenceEditState.GetGridData(/* … */);
        if (x27 == 0) goto B49;
        if (w9 != 0) goto B65;
        UnresolvedCall();

    B65:
        Mysekai.SiteLayoutUtility.IsOverlapJointObject(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B57;
        Mysekai.SiteEditModeUtility.GetMaxPlaceableFixtureCountInCurrentSite(/* … */);
        if (x21 == 0) goto B49;
        if (x9 == 0) goto B68;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B26;

    B68:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w28
        if (ArmCondition.LT) goto B31;
        goto B37;

    B69:
        CallIndirect(x8);
        // cmp w0, w28
        if (ArmCondition.GE) goto B37;

    B31:
        if (x8 == 0) goto B49;
        if (x20 == 0) goto B49;
        if ((w8 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();

    B35:
        if (x0 == 0) goto B49;
        UnresolvedCall();
        goto B57;

    B37:
        return;

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B53;

    B71:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B54;

    B72:
        UnresolvedCall();
        if ((w21 & (1UL << 15)) == 0) goto B5;

    B42:
        if ((w8 & (1UL << 7)) != 0) goto B45;
        if (x8 != 0) goto B6;
        goto B49;

    B45:
        if (w8 == 0) goto B48;
        System.Math.ThrowAbsOverflow(/* … */);
        if (x8 != 0) goto B6;
        goto B49;

    B48:
        UnresolvedCall();
        System.Math.ThrowAbsOverflow(/* … */);
        if (x8 != 0) goto B6;

    B49:
        UnresolvedCall();

    B50:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        Mysekai.GridPosition.op_Addition(/* … */);
        UnresolvedCall();
    }

    private UniTask SimulateTapPutAsync(Ray ray)
    {
        // Async MoveNext: 1624 bytes, 114 blocks, 46 conditional branches.
        // Async call: ImprovedLinq.First<__Il2CppFullySharedGenericType> x1
        // Async call: ImprovedLinq.Last<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.FenceEditModel.ClearSelectedTile x1
        // Async call: Sekai.Mysekai.FenceEditModel.get_SelectedTileList x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.SetupSimulateEndPointInfo x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.SimulateHorizontal x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.SimulateVertical x1
        // Async call: Sekai.Mysekai.FenceEditPlanningState.UpdatePlanningUI x1
        // Async call: Sekai.Mysekai.FenceEditView.UpdatePlannedFixtureList x1
        // Async call: Sekai.Mysekai.GridPosition.op_Subtraction x1
        // Async call: System.Math.ThrowAbsOverflow x2
        // Generated implementations: 2, 1636 bytes total.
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
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B52:
        if (w8 == 0) goto B37;
        if (w8 == 0) goto B71;

    B53:
        if ((w8 & (1UL << 0)) == 0) goto B72;

    B54:
        if ((w21 & (1UL << 31)) != 0) goto B40;

    B15:
        if (x8 == 0) goto B46;

    B5:
        if (x8 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;
        if (x28 == 0) goto B47;
        goto B59;

    B57:
        if (x0 == 0) goto B46;
        UnresolvedCall();

    B11:
        // cmp w23, w8
        if (ArmCondition.GE) goto B35;

    B59:
        // cmp w8, #0
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x8 == 0) goto B46;
        if (x8 == 0) goto B46;
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureLayoutData>(/* … */);
        if (x0 == 0) goto B46;
        Mysekai.FenceEditState.CanPutFence(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B46;
        Mysekai.FenceEditState.GetGridData(/* … */);
        if (x27 == 0) goto B46;
        if (w9 != 0) goto B66;
        UnresolvedCall();

    B66:
        Mysekai.SiteLayoutUtility.IsOverlapJointObject(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        Mysekai.SiteEditModeUtility.GetMaxPlaceableFixtureCountInCurrentSite(/* … */);
        if (x21 == 0) goto B46;
        if (x9 == 0) goto B68;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B69;
        if (ArmCondition.NE) goto B26;

    B68:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, w28
        if (ArmCondition.LT) goto B31;
        goto B35;

    B69:
        CallIndirect(x8);
        // cmp w0, w28
        if (ArmCondition.GE) goto B35;

    B31:
        if ((w8 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        goto B57;

    B35:
        return;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B53;

    B71:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B54;

    B72:
        UnresolvedCall();
        if ((w21 & (1UL << 31)) == 0) goto B15;

    B40:
        if ((w8 & (1UL << 7)) != 0) goto B74;
        if (x8 != 0) goto B5;
        goto B46;

    B74:
        if (w8 == 0) goto B77;
        System.Math.ThrowAbsOverflow(/* … */);
        if (x8 != 0) goto B5;
        goto B46;

    B77:
        UnresolvedCall();
        System.Math.ThrowAbsOverflow(/* … */);
        if (x8 != 0) goto B5;

    B46:
        UnresolvedCall();

    B47:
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
        if (x0 == 0) goto B23;
        Mysekai.FenceEditState.GetSelectTile(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B22;

    B9:
        UnresolvedCall();
        Mysekai.GridPosition.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B10:
        if (x0 == 0) goto B23;
        // cmp w8, #2
        if (ArmCondition.LT) goto B26;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B23;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        Mysekai.GridPosition.op_Subtraction(/* … */);
        _ = Mysekai.GridPosition.Magnitude;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B26:
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B28;
        Mysekai.GridPosition.op_Inequality(/* … */);
        if (w0 != 0) goto B20;
        goto B22;

    B28:
        UnresolvedCall();
        Mysekai.GridPosition.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B20:
        if (x0 == 0) goto B23;
        UnresolvedCall();

    B22:
        return;

    B23:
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
        if (x8 == 0) goto B21;
        if (x21 == 0) goto B21;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B15;
        goto B21;

    B14:
        CallIndirect(x8);
        if (x0 == 0) goto B21;

    B15:
        Mysekai.PlacedCountHeadUpDisplay.UpdateView(/* … */);
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B37;
        if (x20 == 0) goto B37;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B37;
        UnresolvedCall();
        if (w0 == 0) goto B10;
        // cmp w2, #1
        if (ArmCondition.LT) goto B11;
        System.Array.Clear(/* … */);
        goto B11;

    B10:

    B11:
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B33;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B34;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) == 0) goto B15;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B35;
        if (x21 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x0 == 0) goto B32;
        UnresolvedCall();
        goto B15;

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();
        goto B36;

    B33:
        UnresolvedCall();
        goto B36;

    B34:
        UnresolvedCall();
        goto B36;

    B35:
        UnresolvedCall();

    B36:

    B37:
        UnresolvedCall();
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;
        goto B52;

    B52:
        // cmp w1, #1
        if (ArmCondition.NE) goto B55;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B31;
        UnresolvedCall();

    B55:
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
        if (x8 == 0) goto B12;
        if (x19 == 0) goto B12;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B12;

    B10:
        Mysekai.SiteEditModeUtility.UpdateLayoutCountWithPlanning(/* … */);
        TailCall(Sekai.Mysekai.SiteEditModeUtility.UpdateRemainCount);

    B11:
        CallIndirect(x8);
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
        if (x8 == 0) goto B23;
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
        TailCall(Sekai.Mysekai.FenceEditPlanningState.HideStartEndMarker);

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
