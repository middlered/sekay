// Sekai.ScreenLayerLiveCostumeSelect
namespace Sekai;

class ScreenLayerLiveCostumeSelect
{
    public ScreenLayerLiveCostumeSelect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UI.CostumeSelectViewUseCase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<CostumeSelectSortOrder>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void ChangeAccessorySelected(CostumeSelectCell.ViewData viewData)
    {
        ScreenLayerLiveCostumeSelect.SelectingDownAll(/* … */);
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        UI.CostumeSelectViewUseCase.SetSelectedAccessoryCostume(/* … */);
        ScreenLayerLiveCostumeSelect.UpdateSelectedCostumeInfo(/* … */);
        if (x0 == 0) goto B6;
        UI.CostumeSelectViewUseCase.SetSelectedCostume(/* … */);
        if (x0 == 0) goto B6;
        UIParts3DCharacterViewer.ChangeCostumeParts(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.CostumeSelectView.RefreshScroller);

    B6:
        UnresolvedCall();
    }

    private void ChangeHairAndAccessorySelected(CostumeSelectCell.ViewData hairViewData, CostumeSelectCell.ViewData accessoryViewData)
    {
        ScreenLayerLiveCostumeSelect.SelectingDownAll(/* … */);
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        UI.CostumeSelectViewUseCase.SetSelectedHairCostume(/* … */);
        ScreenLayerLiveCostumeSelect.SelectingDownAll(/* … */);
        if (x21 == 0) goto B14;
        if (x0 == 0) goto B14;
        UI.CostumeSelectViewUseCase.SetSelectedAccessoryCostume(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        ScreenLayerLiveCostumeSelect.UpdateSelectedCostumeInfo(/* … */);
        if (x0 == 0) goto B14;
        goto B10;

    B8:
        ScreenLayerLiveCostumeSelect.UpdateSelectedCostumeInfo(/* … */);
        if (x0 == 0) goto B14;

    B10:
        UI.CostumeSelectViewUseCase.SetSelectedCostume(/* … */);

    B11:
        if (x0 == 0) goto B14;
        UIParts3DCharacterViewer.ChangeCostumeParts(/* … */);
        ScreenLayerLiveCostumeSelect.SetSelectingCostume(/* … */);
        ScreenLayerLiveCostumeSelect.RefreshItemCostumeList(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.CostumeSelectView.RefreshScroller);

    B14:
        UnresolvedCall();
    }

    private void ChangeHairSelected(CostumeSelectCell.ViewData viewData)
    {
        ScreenLayerLiveCostumeSelect.SelectingDownAll(/* … */);
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        UI.CostumeSelectViewUseCase.SetSelectedHairCostume(/* … */);
        ScreenLayerLiveCostumeSelect.UpdateSelectedCostumeInfo(/* … */);
        if (x0 == 0) goto B6;
        UI.CostumeSelectViewUseCase.SetSelectedCostume(/* … */);
        if (x0 == 0) goto B6;
        UIParts3DCharacterViewer.ChangeCostumeParts(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.CostumeSelectView.RefreshScroller);

    B6:
        UnresolvedCall();
    }

    private void ChangeStep(ScreenLayerLiveCostumeSelect.StepType nextStep)
    {
        ScreenLayerLiveCostumeSelect.GetCostumeByStepType(/* … */);
        // cmp w20, #1
        if (ArmCondition.NE) goto B2;
        ScreenLayerLiveCostumeSelect.CreateColorList(/* … */);

    B2:
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.UpdateSelectedCostumeInfo);
    }

    private void CreateAccessoryCostumeColorData()
    {
        // Generated implementations: 1, 28 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B93;
        // cmp w8, #1
        if (ArmCondition.LT) goto B87;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B85;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B88;
        if (x19 == 0) goto B89;
        UnresolvedCall();
        if (w0 == 0) goto B19;
        // cmp w2, #1
        if (ArmCondition.LT) goto B16;
        System.Array.Clear(/* … */);

    B16:
        if (w8 == 0) goto B20;

    B17:
        if (x20 != 0) goto B24;
        goto B21;

    B19:
        if (w8 != 0) goto B17;

    B20:
        UnresolvedCall();
        if (x20 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B90;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        if (x0 == 0) goto B51;

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if (x19 == 0) goto B64;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<UI.CostumeSelectColorCell.ViewData>(/* … */);
        if (x19 == 0) goto B65;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B66;
        _ = MasterCostume3DDataModel.Id;
        if (x21 == 0) goto B67;
        UserDataManager.GetCostume3DStatus(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B68;
        UnresolvedCall();
        if (x19 != 0) goto B32;

    B51:
        UnresolvedCall();
        goto B92;

    B52:
        if (x20 == 0) goto B60;

    B53:
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        goto B59;

    B58:

    B59:
        CallIndirect(x8);

    B60:
        if (x19 != 0) goto B91;
        // cmp w21, #3
        if (ArmCondition.EQ) goto B5;
        if (w21 == 0) goto B5;
        goto B85;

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

    B68:
        UnresolvedCall();
        goto B92;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;

    B82:
        // cmp w19, #1
        if (ArmCondition.NE) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B53;
        goto B60;

    B85:

    B86:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B94;

    B87:
        return;

    B88:
        UnresolvedCall();
        goto B92;

    B89:
        UnresolvedCall();
        goto B92;

    B90:
        UnresolvedCall();
        goto B92;

    B91:
        UnresolvedCall();

    B92:

    B93:
        UnresolvedCall();

    B94:
        UnresolvedCall();

    B95:
        UnresolvedCall();
        goto B110;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;

    B109:

    B110:
        // cmp w19, #1
        if (ArmCondition.NE) goto B113;
        UnresolvedCall();
        UnresolvedCall();
        goto B86;

    B113:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CreateBodyCostumeColorData()
    {
        // Generated implementations: 1, 28 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B93;
        // cmp w8, #1
        if (ArmCondition.LT) goto B87;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B85;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B88;
        if (x19 == 0) goto B89;
        UnresolvedCall();
        if (w0 == 0) goto B19;
        // cmp w2, #1
        if (ArmCondition.LT) goto B16;
        System.Array.Clear(/* … */);

    B16:
        if (w8 == 0) goto B20;

    B17:
        if (x20 != 0) goto B24;
        goto B21;

    B19:
        if (w8 != 0) goto B17;

    B20:
        UnresolvedCall();
        if (x20 != 0) goto B24;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B24:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B90;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        if (x0 == 0) goto B51;

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        if (x19 == 0) goto B64;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);
        UnresolvedCall();
        CallConstructor<UI.CostumeSelectColorCell.ViewData>(/* … */);
        if (x19 == 0) goto B65;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B66;
        _ = MasterCostume3DDataModel.Id;
        if (x21 == 0) goto B67;
        UserDataManager.GetCostume3DStatus(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B68;
        UnresolvedCall();
        if (x19 != 0) goto B32;

    B51:
        UnresolvedCall();
        goto B92;

    B52:
        if (x20 == 0) goto B60;

    B53:
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        goto B59;

    B58:

    B59:
        CallIndirect(x8);

    B60:
        if (x19 != 0) goto B91;
        // cmp w21, #3
        if (ArmCondition.EQ) goto B5;
        if (w21 == 0) goto B5;
        goto B85;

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

    B68:
        UnresolvedCall();
        goto B92;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;
        goto B82;

    B82:
        // cmp w19, #1
        if (ArmCondition.NE) goto B95;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B53;
        goto B60;

    B85:

    B86:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B94;

    B87:
        return;

    B88:
        UnresolvedCall();
        goto B92;

    B89:
        UnresolvedCall();
        goto B92;

    B90:
        UnresolvedCall();
        goto B92;

    B91:
        UnresolvedCall();

    B92:

    B93:
        UnresolvedCall();

    B94:
        UnresolvedCall();

    B95:
        UnresolvedCall();
        goto B110;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;
        goto B109;

    B109:

    B110:
        // cmp w19, #1
        if (ArmCondition.NE) goto B113;
        UnresolvedCall();
        UnresolvedCall();
        goto B86;

    B113:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CreateColorList()
    {
        if (x0 == 0) goto B11;
        UI.CostumeSelectViewUseCase.SelectColors(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B7;
        if (w8 != 0) goto B5;
        if (x0 == 0) goto B11;
        UI.CostumeSelectViewUseCase.SetSelectedBodyColor(/* … */);

    B5:
        if (w8 == 0) goto B9;

    B6:
        return;

    B7:
        if (x0 == 0) goto B11;
        UI.CostumeSelectViewUseCase.SetSelectedAccessoryColor(/* … */);
        if (w8 != 0) goto B6;

    B9:
        if (x0 == 0) goto B11;
        TailCall(Sekai.UI.CostumeSelectViewUseCase.SetAvailable);

    B11:
        UnresolvedCall();
    }

    private IEnumerator CreateCostumeAllMap(UnitType availableUnit, Action onFinished)
    {
        // Generated implementations: 7, 2620 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void CreateItemCostumeList()
    {
        if (x9 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        CostumeSelectSortOrder.SortCostumes(/* … */);
        UnresolvedCall();
        ScreenLayerLiveCostumeSelect.CreateBodyCostumeColorData(/* … */);
        if (x9 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        CostumeSelectSortOrder.SortCostumes(/* … */);
        UnresolvedCall();
        ScreenLayerLiveCostumeSelect.CreateAccessoryCostumeColorData(/* … */);
        if (x9 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        CostumeSelectSortOrder.SortCostumes(/* … */);
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    private void CreateListView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #2
        if (ArmCondition.HI) goto B7;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B8;

    B4:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B9;
        if (w8 != 0) goto B13;
        goto B10;

    B7:
        // cmp w8, #2
        if (ArmCondition.NE) goto B4;

    B8:
        goto B10;

    B9:

    B10:
        System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B12;
        TailCall(Sekai.UI.CostumeSelectView.CreateListView);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ExecuteChangeCostumeAPI()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B15;
        UI.CostumeSelectViewUseCase.GetSelectedCostumeBodyId(/* … */);
        if (x0 == 0) goto B15;
        UI.CostumeSelectViewUseCase.GetSelectedCostumeAccessoryId(/* … */);
        if (x0 == 0) goto B15;
        UI.CostumeSelectViewUseCase.GetSelectedCostumeHeadId(/* … */);
        // cmp w8, w20
        if (ArmCondition.NE) goto B10;
        // cmp w8, w22
        if (ArmCondition.NE) goto B10;
        // cmp w8, w23
        if (ArmCondition.EQ) goto B14;

    B10:
        UnresolvedCall();
        CallConstructor<UserCharacterCostume3DRequest>(/* … */);
        if (x21 == 0) goto B15;
        if (x8 == 0) goto B15;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        CallConstructor<PutUserCharacterCostume3DAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B15;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private MasterCostume3DDataModel GetCostumeByStepType(ScreenLayerLiveCostumeSelect.StepType nextStep)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (x0 == 0) goto B37;
        UI.CostumeSelectViewUseCase.SetSelectedCostume(/* … */);
        if (w20 == 0) goto B12;
        if (x8 == 0) goto B37;
        // cmp w9, #0
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        if (w8 == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B12:
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = CostumeSelectCell.ViewData.SelectedColorIndex;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        // cmp w9, #1
        if (ArmCondition.EQ) goto B29;
        if (w9 == 0) goto B30;
        goto B25;

    B17:
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = CostumeSelectCell.ViewData.SelectedColorIndex;
        goto B23;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();

    B23:
        if (x20 == 0) goto B37;
        CostumeSelectCell.ViewData.SelectColors(/* … */);

    B25:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B31;

    B26:
        if (w8 != 0) goto B33;
        if (x0 == 0) goto B37;
        UI.CostumeSelectViewUseCase.SetSelectedBodyColor(/* … */);
        goto B33;

    B29:

    B30:
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;

    B31:
        if (x0 == 0) goto B37;
        UI.CostumeSelectViewUseCase.SetSelectedAccessoryColor(/* … */);

    B33:
        if (x8 == 0) goto B37;
        if (x0 == 0) goto B37;
        _ = CostumeSelectCell.ViewData.SelectedColor;
        if (x0 == 0) goto B37;
        return Result();

    B37:
        UnresolvedCall();
    }

    private CostumeSelectCell.ViewData GetCostumeSelectCell(ScreenLayerLiveCostumeSelect.CostumePage page, int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B6;
        if (w21 != 0) goto B53;
        goto B8;

    B6:
        goto B8;

    B7:

    B8:
        if (x20 == 0) goto B51;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);

    B16:
        if (x20 == 0) goto B46;
        if (x9 == 0) goto B21;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B21:
        UnresolvedCall();
        goto B23;

    B22:

    B23:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if (x20 == 0) goto B48;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        if (x0 == 0) goto B49;
        if (x0 == 0) goto B47;
        _ = MasterCostume3DDataModel.Id;
        // cmp w0, w19
        if (ArmCondition.NE) goto B16;
        if (x21 != 0) goto B37;
        goto B44;

    B36:
        if (x21 == 0) goto B44;

    B37:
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

    B44:
        if (x19 != 0) goto B52;
        return Result();

    B46:
        UnresolvedCall();
        goto B50;

    B47:
        UnresolvedCall();
        goto B50;

    B48:
        UnresolvedCall();
        goto B50;

    B49:
        UnresolvedCall();

    B50:

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B37;
        goto B44;

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool GetIgnoreFixCostumeAPI()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    private UserCharacterCostume3D GetMVOnlyCharacterCostume3D()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UserCharacterCostume3D>(/* … */);
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B21;
        if (x9 == 0) goto B21;
        if (x8 == 0) goto B21;
        // cmp w9, w10
        if (ArmCondition.HS) goto B22;
        if (x0 == 0) goto B21;
        _ = MVOnlyDeckFixCostumeLocalData.IsValid;
        if (w0 == 0) goto B17;
        if (x22 == 0) goto B21;
        if (x8 == 0) goto B21;
        // cmp w9, w10
        if (ArmCondition.EQ) goto B18;
        if (x9 == 0) goto B21;
        // cmp w8, w9
        if (ArmCondition.NE) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B21;
        if (x9 == 0) goto B21;
        if (x0 == 0) goto B21;
        TailCall(Sekai.UserDataManager.GetCharacterCostume3D);

    B17:
        if (x22 == 0) goto B21;

    B18:
        if (x20 == 0) goto B21;
        if (x8 == 0) goto B21;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        return Result();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private IEnumerable<CostumeSelectCell.ViewData> GetViewDataList(ScreenLayerLiveCostumeSelect.CostumePage page)
    {
        // cmp w1, #2
        if (ArmCondition.EQ) goto B4;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B5;
        if (w1 != 0) goto B6;
        return Result();

    B4:
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private void InitSelectView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UI.CostumeSelectView.SelectViewData>(/* … */);
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        TailCall(Sekai.UI.CostumeSelectView.OnInit);

    B6:
        UnresolvedCall();
    }

    private void InitializeModelCostume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B28;
        if (w8 == 0) goto B13;
        ScreenLayerLiveCostumeSelect.GetMVOnlyCharacterCostume3D(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B9;
        if (w9 == 0) goto B9;
        if (w8 == 0) goto B9;
        if (x8 == 0) goto B16;

    B8:
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.SetSelectingCostume);

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UserDataManager.GetCharacterCostume3D(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B8;
        goto B16;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UserDataManager.GetCharacterCostume3D(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B8;

    B16:
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B18:
        if (w8 == 0) goto B26;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        TailCall(CP.LogUtility.LogError);

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B28:
        UnresolvedCall();
    }

    private void InitialzeSelectedColors()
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
        if (x0 == 0) goto B78;
        // cmp w8, #1
        if (ArmCondition.LT) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B5:
        CostumeSelectCell.ViewData.SelectColors(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B73;
        if (x20 == 0) goto B74;
        CostumeSelectCell.ViewData.FindAndSelect(/* … */);
        if (x21 == 0) goto B22;
        if (x0 == 0) goto B63;

    B17:
        // cmp w22, w8
        if (ArmCondition.GE) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B65;
        // cmp x8, x21
        if (ArmCondition.EQ) goto B5;
        if (x0 != 0) goto B17;
        goto B63;

    B22:
        if (x0 == 0) goto B67;

    B24:
        // cmp w21, w8
        if (ArmCondition.GE) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B69;
        _ = UserCostume3DStatus.Status;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B30;
        if (x0 != 0) goto B24;
        goto B67;

    B30:
        CostumeSelectCell.ViewData.SelectColors(/* … */);
        goto B6;

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B32:
        if (x0 == 0) goto B78;
        // cmp w8, #0
        if (ArmCondition.LE) goto B62;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B36;

    B35:
        CostumeSelectCell.ViewData.SelectColors(/* … */);

    B36:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B61;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B75;
        if (x20 == 0) goto B76;
        CostumeSelectCell.ViewData.FindAndSelect(/* … */);
        if (x21 == 0) goto B52;
        if (x0 == 0) goto B64;

    B47:
        // cmp w22, w8
        if (ArmCondition.GE) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B66;
        // cmp x8, x21
        if (ArmCondition.EQ) goto B35;
        if (x0 != 0) goto B47;
        goto B64;

    B52:
        if (x0 == 0) goto B68;

    B54:
        // cmp w21, w8
        if (ArmCondition.GE) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B72;
        if (x0 == 0) goto B71;
        _ = UserCostume3DStatus.Status;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B60;
        if (x0 != 0) goto B54;
        goto B68;

    B60:
        CostumeSelectCell.ViewData.SelectColors(/* … */);
        goto B36;

    B61:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B62:
        return;

    B63:
        UnresolvedCall();
        goto B77;

    B64:
        UnresolvedCall();
        goto B77;

    B65:
        UnresolvedCall();
        goto B77;

    B66:
        UnresolvedCall();
        goto B77;

    B67:
        UnresolvedCall();
        goto B77;

    B68:
        UnresolvedCall();
        goto B77;

    B69:
        UnresolvedCall();
        goto B77;

    B70:
        UnresolvedCall();
        goto B77;

    B71:
        UnresolvedCall();
        goto B77;

    B72:
        UnresolvedCall();
        goto B77;

    B73:
        UnresolvedCall();
        goto B77;

    B74:
        UnresolvedCall();
        goto B77;

    B75:
        UnresolvedCall();
        goto B77;

    B76:
        UnresolvedCall();

    B77:

    B78:
        UnresolvedCall();
        goto B106;
        goto B110;
        goto B106;
        goto B110;
        goto B106;
        goto B106;
        goto B106;
        goto B110;
        goto B110;
        goto B110;
        goto B106;
        goto B110;
        goto B106;
        goto B110;
        goto B106;
        goto B106;
        goto B110;
        goto B110;
        goto B106;
        goto B106;
        goto B110;
        goto B110;
        goto B106;
        goto B110;
        goto B106;
        goto B110;
        goto B106;
        goto B110;

    B106:
        // cmp w1, #1
        if (ArmCondition.NE) goto B109;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B62;
        UnresolvedCall();

    B109:
        UnresolvedCall();
        goto B114;

    B110:
        // cmp w1, #1
        if (ArmCondition.NE) goto B113;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B32;
        UnresolvedCall();

    B113:
        UnresolvedCall();

    B114:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B44;
        UIParts3DViewerBase.Initialize(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B44;
        if (x8 == 0) goto B13;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B44;
        if (x9 == 0) goto B13;
        // cmp w11, w10
        if (ArmCondition.LO) goto B13;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B20;

    B13:
        if (w8 == 0) goto B36;

    B14:
        CostumeUtility.IsChangeableUnit(/* … */);
        if (w8 == 0) goto B37;

    B15:
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        CostumeSelectMVSettings.Setup(/* … */);
        goto B41;

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B44;
        if (x8 == 0) goto B27;
        // cmp w12, w10
        if (ArmCondition.HS) goto B28;
        // cmp w12, w10
        if (ArmCondition.LO) goto B29;

    B26:
        // cmp x10, x9
        goto B30;

    B27:
        goto B30;

    B28:
        // cmp x11, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B26;

    B29:

    B30:
        UnresolvedCall();
        if (x8 == 0) goto B44;
        // cmp w8, #2
        // cmp w8, #0
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B44;
        if (x0 == 0) goto B44;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x8 == 0) goto B44;
        ScreenLayerLiveCostumeSelect.Setup(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B44;
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B36:
        UnresolvedCall();
        CostumeUtility.IsChangeableUnit(/* … */);
        if (w8 != 0) goto B15;

    B37:
        if (x0 == 0) goto B44;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B44;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B44;

    B41:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B44:
        UnresolvedCall();
    }

    private void OnClickAccessoryCell(CostumeSelectCell.ViewData viewData, RectTransform cellTransform)
    {
        // Generated implementations: 2, 280 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B51;
        _ = CostumeSelectCell.ViewData.IsSelectable;
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x1 == 0) goto B51;
        if (w8 == 0) goto B9;
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.ShowColorSelectBalloon);

    B8:
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.ShowReleaseConditions);

    B9:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B12;
        if (w9 == 0) goto B13;
        goto B14;

    B12:

    B13:

    B14:
        ScreenLayerLiveCostumeSelect.SetColorSelectDefault(/* … */);
        if (x8 == 0) goto B51;
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        _ = MasterCostume3DDataModel.Id;
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        _ = MasterCostume3DDataModel.Id;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B51;
        MasterDataManager.AnyMasterCostume3dModelAvailablePatterns(/* … */);
        if (w0 == 0) goto B22;
        ScreenLayerLiveCostumeSelect.ChangeAccessorySelected(/* … */);
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.ShowColorSelectBalloon);

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B51;
        MasterDataManager.GetMasterCostume3dModelDefaultHair(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        UserDataManager.GetCostume3DStatus(/* … */);
        if (x0 == 0) goto B28;
        _ = UserCostume3DStatus.Status;
        // cmp w0, #2
        if (ArmCondition.NE) goto B41;

    B28:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B32;
        if (w8 == 0) goto B33;

    B30:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B34;
        goto B51;

    B32:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B33:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B51;

    B34:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B48;
        if (x8 == 0) goto B51;
        if (x0 == 0) goto B51;
        _ = MasterCostume3DDataModel.Id;
        if (x21 == 0) goto B51;
        TailCall(Sekai.CostumeHairConfirmDialog.Setup);

    B41:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B49;
        if (w8 != 0) goto B48;
        UnresolvedCall();
        CallConstructor<UI.CostumeSelectReleaseConditionsContent.ViewData>(/* … */);
        if (x21 == 0) goto B51;
        if (x8 == 0) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UI.CostumeSelectInfoView.ViewData>(/* … */);
        if (x20 == 0) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B51;
        TailCall(Sekai.UI.CostumeSelectInfoView.Setup);

    B48:
        return;

    B49:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        ScreenLayerLiveCostumeSelect.ShowConfirmDialog(/* … */);
        if (w8 != 0) goto B36;
        goto B35;

    B51:
        UnresolvedCall();
    }

    private void OnClickBackButtonForColorSelect(bool isWaitExitAnimation)
    {
        if (w8 == 0) goto B2;
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.RefreshList);

    B2:
        if (x0 == 0) goto B4;
        UI.CostumeSelectViewUseCase.ResetSelectedColor(/* … */);
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.RefreshList);

    B4:
        UnresolvedCall();
    }

    private void OnClickBodyCell(CostumeSelectCell.ViewData viewData, RectTransform cellTransform)
    {
        if (x1 == 0) goto B15;
        _ = CostumeSelectCell.ViewData.IsSelectable;
        if ((w0 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.ShowColorSelectBalloon);

    B4:
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.ShowReleaseConditions);

    B5:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B8;
        if (w9 == 0) goto B9;
        goto B10;

    B8:

    B9:

    B10:
        ScreenLayerLiveCostumeSelect.SetColorSelectDefault(/* … */);
        ScreenLayerLiveCostumeSelect.SelectingDownAll(/* … */);
        if (x0 == 0) goto B15;
        UI.CostumeSelectViewUseCase.SetSelectedBodyCostume(/* … */);
        ScreenLayerLiveCostumeSelect.UpdateSelectedCostumeInfo(/* … */);
        if (x0 == 0) goto B15;
        UI.CostumeSelectViewUseCase.SetSelectedCostume(/* … */);
        if (x0 == 0) goto B15;
        UIParts3DCharacterViewer.ChangeCostumeParts(/* … */);
        if (x0 == 0) goto B15;
        UI.CostumeSelectView.RefreshScroller(/* … */);
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.ShowColorSelectBalloon);

    B15:
        UnresolvedCall();
    }

    private void OnClickColorItem(CostumeSelectColorCell.ViewData viewData)
    {
        if (x1 == 0) goto B14;
        if (w8 == 0) goto B3;

    B2:
        return;

    B3:
        if (x8 == 0) goto B14;
        CallIndirect(x9);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B11;

    B6:
        if (x0 == 0) goto B14;
        UI.CostumeSelectViewUseCase.SetSelectedAccessoryColor(/* … */);
        ScreenLayerLiveCostumeSelect.UpdateSelectedCostumeInfo(/* … */);
        if (w21 != 0) goto B13;
        goto B2;

    B9:
        if (x8 == 0) goto B14;
        CallIndirect(x9);
        if (w8 != 0) goto B6;

    B11:
        if (x0 == 0) goto B14;
        UI.CostumeSelectViewUseCase.SetSelectedBodyColor(/* … */);
        ScreenLayerLiveCostumeSelect.UpdateSelectedCostumeInfo(/* … */);
        if (w21 == 0) goto B2;

    B13:
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.RefreshModel);

    B14:
        UnresolvedCall();
    }

    private void OnClickDecideButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B25;
        // cmp w10, #1
        // cmp w10, #2
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B23;
        if (w8 == 0) goto B23;
        MVOnlyDeckCacheData.LoadFromStorage(/* … */);
        if (x0 == 0) goto B25;
        if (x9 == 0) goto B25;
        if (x8 == 0) goto B25;
        // cmp w9, w10
        if (ArmCondition.HS) goto B26;
        if (x0 == 0) goto B25;
        UI.CostumeSelectViewUseCase.GetSelectedCostumeBodyId(/* … */);
        if (x20 == 0) goto B25;
        if (x0 == 0) goto B25;
        UI.CostumeSelectViewUseCase.GetSelectedCostumeAccessoryId(/* … */);
        if (x0 == 0) goto B25;
        UI.CostumeSelectViewUseCase.GetSelectedCostumeHeadId(/* … */);
        MVOnlyDeckCostumeLocalData.SetUnitType(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B25;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        ScreenLayerLiveCostumeSelect.GetMVOnlyCharacterCostume3D(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CP.SystemUtility.DelayCall(/* … */);
        if (x8 == 0) goto B25;
        ScreenLayerLiveCostumeSelect.SetSelectedBodyCostume(/* … */);
        if (x8 == 0) goto B25;
        ScreenLayerLiveCostumeSelect.SetSelectedAccessoryCostume(/* … */);
        if (x8 == 0) goto B25;
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.SetSelectedHairCostume);

    B23:
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.ExecuteChangeCostumeAPI);

    B24:
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    private void OnClickHairCell(CostumeSelectCell.ViewData viewData)
    {
        // Generated implementations: 2, 656 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        _ = CostumeSelectCell.ViewData.IsSelectable;
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x1 == 0) goto B27;
        if (w8 == 0) goto B9;

    B7:
        return;

    B8:
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.ShowReleaseConditions);

    B9:
        if (x0 == 0) goto B27;
        _ = MasterCostume3DDataModel.Id;
        if (x0 == 0) goto B27;
        UI.CostumeSelectViewUseCase.GetSelectedCostumeAccessoryId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.AnyMasterCostume3dModelAvailablePatterns(/* … */);
        if (w0 == 0) goto B14;
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.ChangeHairSelected);

    B14:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B16:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B20;
        goto B27;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B19:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B27;

    B20:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        _ = MasterCostume3DDataModel.Id;
        if (x21 == 0) goto B27;
        TailCall(Sekai.CostumeHairConfirmDialog.Setup);

    B27:
        UnresolvedCall();
    }

    private void OnClickSortOrder(SortOrderBy sortOrderType)
    {
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.RefreshList);
    }

    private void OnCloseColorSelectBalloon()
    {
        ScreenLayerLiveCostumeSelect.GetCostumeByStepType(/* … */);
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.UpdateSelectedCostumeInfo);
    }

    protected override void OnExitScene()
    {
        TailCall(Unresolved);
    }

    protected override void OnExitStart()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B8;
        TailCall(Sekai.CostumeSelectMVSettings.Submit);

    B8:
        UnresolvedCall();
    }

    protected override void OnExited()
    {
        // Async MoveNext: 876 bytes, 50 blocks, 22 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 888 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnFinishAPI(APICore<UserCharacterCostume3DRequest, SuiteUserCommonResponse> core)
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
        if (x20 == 0) goto B19;
        // cmp w8, #0x12
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B19;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B19;
        ScreenLayerInsertNoti.ExecuteFriendRequestNoritce(/* … */);
        ScreenLayerInsertNoti.ExecuteArchivedMissionNotice(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        CP.SystemUtility.DelayCall(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;
        ScreenLayerLiveCostumeSelect.SetSelectedBodyCostume(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;
        ScreenLayerLiveCostumeSelect.SetSelectedAccessoryCostume(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;
        ScreenLayerLiveCostumeSelect.SetSelectedHairCostume(/* … */);
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B19;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        if (x9 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        TailCall(Sekai.UIParts3DCharacterViewer.SetupCurrentEquipCostume);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        UI.CostumeSelectViewUseCase.ResetAll(/* … */);
        ScreenLayerLiveCostumeSelect.InitializeModelCostume(/* … */);
        ScreenLayerLiveCostumeSelect.CreateItemCostumeList(/* … */);
        ScreenLayerLiveCostumeSelect.SelectDefaultCostume(/* … */);
        ScreenLayerLiveCostumeSelect.InitialzeSelectedColors(/* … */);
        ScreenLayerLiveCostumeSelect.InitSelectView(/* … */);
        ScreenLayerLiveCostumeSelect.CreateListView(/* … */);
        ScreenLayerLiveCostumeSelect.SetCallback(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B9;
        if (x0 == 0) goto B18;
        goto B8;

    B6:
        if (x0 == 0) goto B18;

    B8:
        UI.CustomButton.SetActive(/* … */);

    B9:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B13;
        if (w8 != 0) goto B16;
        if (x0 == 0) goto B18;
        goto B15;

    B13:
        if (x0 == 0) goto B18;

    B15:
        CallIndirect(x9);

    B16:
        if (x0 == 0) goto B18;
        // cmp w8, #1
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.UpdateSelectedCostumeInfo);

    B18:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        ScreenLayer.CreateSlideAnimation(/* … */);
        if (x0 == 0) goto B33;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B13;
        goto B33;

    B12:
        CallIndirect(x8);
        if (x0 == 0) goto B33;

    B13:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        ScreenLayer.CreateSlideAnimation(/* … */);
        if (x0 == 0) goto B33;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B23;
        goto B33;

    B22:
        CallIndirect(x8);
        if (x0 == 0) goto B33;

    B23:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        ScreenLayer.CreateSlideAnimation(/* … */);
        if (x0 == 0) goto B33;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        TailJumpIndirect(x3);

    B33:
        UnresolvedCall();
    }

    private void OnSelectedAccessory(CostumeSelectCell.ViewData accessoryViewData, RectTransform cellTransform)
    {
        ScreenLayerLiveCostumeSelect.ChangeAccessorySelected(/* … */);
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.ShowColorSelectBalloon);
    }

    private void OnSelectedAccessory(CostumeSelectCell.ViewData hairViewData, CostumeSelectCell.ViewData accessoryViewData, RectTransform cellTransform)
    {
        ScreenLayerLiveCostumeSelect.ChangeHairAndAccessorySelected(/* … */);
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.ShowColorSelectBalloon);
    }

    private void OnSetupAccessoryCell(int dataIndex, int itemIndex, GameObject instance)
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x22 == 0) goto B12;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x21 == 0) goto B12;
        if (x8 == 0) goto B12;
        CostumeSelectCell.ViewData.FindAndSelect(/* … */);
        // cmp x0, #0
        CostumeSelectCell.ViewData.GetHeadIcons(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (x0 == 0) goto B12;
        CostumeSelectCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();
        return;

    B12:
        UnresolvedCall();
    }

    private void OnSetupBodyCell(int dataIndex, int itemIndex, GameObject instance)
    {
        // Generated implementations: 1, 108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x22 == 0) goto B12;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x21 == 0) goto B12;
        if (x8 == 0) goto B12;
        CostumeSelectCell.ViewData.FindAndSelect(/* … */);
        // cmp x0, #0
        CostumeSelectCell.ViewData.GetBodyIcons(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (x0 == 0) goto B12;
        CostumeSelectCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B12;
        UnresolvedCall();
        return;

    B12:
        UnresolvedCall();
    }

    private void OnSetupHairCell(int dataIndex, int itemIndex, GameObject instance)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (x21 == 0) goto B10;
        if (x8 == 0) goto B10;
        CostumeSelectCell.ViewData.FindAndSelect(/* … */);
        // cmp x0, #0
        CostumeSelectCell.ViewData.GetHairIcons(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (x20 == 0) goto B10;
        CostumeSelectCell.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return;

    B10:
        UnresolvedCall();
    }

    private void OnSortCallBack(CostumeSelectSortDropdown.CostumeSortKey sortKey)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.RefreshList);
    }

    private void OnTabSelectIndexChanged(int index)
    {
        ScreenLayerLiveCostumeSelect.SetSelectingCostume(/* … */);
        // cmp w20, #2
        if (ArmCondition.EQ) goto B10;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B17;
        if (w20 != 0) goto B26;
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        CostumeSelectSortOrder.SortCostumes(/* … */);
        UnresolvedCall();
        ScreenLayerLiveCostumeSelect.CreateBodyCostumeColorData(/* … */);
        if (x8 == 0) goto B29;
        goto B24;

    B10:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        CostumeSelectSortOrder.SortCostumes(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B29;
        goto B24;

    B17:
        if (x8 == 0) goto B29;
        if (x8 == 0) goto B28;
        if (x9 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        CostumeSelectSortOrder.SortCostumes(/* … */);
        UnresolvedCall();
        ScreenLayerLiveCostumeSelect.CreateAccessoryCostumeColorData(/* … */);
        if (x8 == 0) goto B29;

    B24:
        ScreenLayerLiveCostumeSelect.UpdateSelectedCostumeInfo(/* … */);
        if (x0 == 0) goto B29;
        UI.CostumeSelectViewUseCase.SetSelectedCostume(/* … */);

    B26:
        ScreenLayerLiveCostumeSelect.CreateListView(/* … */);
        if (x8 == 0) goto B29;
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.SetColorSelectDefault);

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void RefreshItemCostumeList(ScreenLayerLiveCostumeSelect.CostumePage currentPage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B9;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B13;
        if (w20 != 0) goto B17;
        if (x9 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        CostumeSelectSortOrder.SortCostumes(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.CreateBodyCostumeColorData);

    B9:
        if (x9 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        CostumeSelectSortOrder.SortCostumes(/* … */);
        TailCall(Unresolved);

    B13:
        if (x9 == 0) goto B29;
        if (x8 == 0) goto B29;
        if (x0 == 0) goto B29;
        CostumeSelectSortOrder.SortCostumes(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.CreateAccessoryCostumeColorData);

    B17:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B19:
        if (w8 == 0) goto B27;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);
        return;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B29:
        UnresolvedCall();
    }

    private void RefreshList()
    {
        ScreenLayerLiveCostumeSelect.RefreshItemCostumeList(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B11;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = MasterCostume3DDataModel.Id;
        ScreenLayerLiveCostumeSelect.SetSelectedBodyCostume(/* … */);
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = MasterCostume3DDataModel.Id;
        ScreenLayerLiveCostumeSelect.SetSelectedAccessoryCostume(/* … */);
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = MasterCostume3DDataModel.Id;
        ScreenLayerLiveCostumeSelect.SetSelectedHairCostume(/* … */);
        ScreenLayerLiveCostumeSelect.InitialzeSelectedColors(/* … */);

    B11:
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.CreateListView);

    B12:
        UnresolvedCall();
    }

    private void RefreshModel(ScreenLayerLiveCostumeSelect.RefreshType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        UI.CostumeSelectViewUseCase.GetSelectedCostumeBodyId(/* … */);
        if (x0 == 0) goto B11;
        UI.CostumeSelectViewUseCase.GetSelectedCostumeHeadId(/* … */);
        if (x0 == 0) goto B11;
        UI.CostumeSelectViewUseCase.GetSelectedCostumeAccessoryId(/* … */);
        if (w23 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        if (x21 == 0) goto B11;
        TailCall(Sekai.UIParts3DCharacterViewer.ChangeCostumeParts);

    B8:
        if (x8 == 0) goto B11;
        if (x21 == 0) goto B11;
        TailCall(Sekai.UIParts3DCharacterViewer.SetupCurrentEquipCostume);

    B11:
        UnresolvedCall();
    }

    private void RefreshScreen()
    {
        ScreenLayerLiveCostumeSelect.UpdateData(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B2;
        ScreenLayerLiveCostumeSelect.InitializeModelCostume(/* … */);

    B2:
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.RefreshList);
    }

    private void SelectDefaultCostume()
    {
        if (x8 == 0) goto B5;
        ScreenLayerLiveCostumeSelect.SetSelectedBodyCostume(/* … */);
        if (x8 == 0) goto B5;
        ScreenLayerLiveCostumeSelect.SetSelectedAccessoryCostume(/* … */);
        if (x8 == 0) goto B5;
        ScreenLayerLiveCostumeSelect.SetSelectedHairCostume(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CostumeSelectViewUseCase.SetSelectedCostume);

    B5:
        UnresolvedCall();
    }

    private void SelectingDownAll(ScreenLayerLiveCostumeSelect.CostumePage page, bool isRefresh = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B6;
        if (w21 != 0) goto B54;
        goto B8;

    B6:
        goto B8;

    B7:

    B8:
        if (x21 == 0) goto B52;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        if (x0 == 0) goto B48;
        goto B18;

    B17:
        if (x21 == 0) goto B48;

    B18:
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x21 == 0) goto B50;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if (x0 == 0) goto B49;
        if (w8 == 0) goto B17;
        goto B17;

    B35:
        if (x22 == 0) goto B43;

    B36:
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);

    B43:
        if (x21 != 0) goto B53;
        if ((w20 & (1UL << 0)) == 0) goto B47;
        if (x0 == 0) goto B52;
        UI.CostumeSelectView.RefreshScroller(/* … */);

    B47:
        return;

    B48:
        UnresolvedCall();
        goto B51;

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B36;
        goto B43;

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetCachedTryOnColorIndex(Nullable<int> nullableIndex)
    {
        // cmp w9, #1
        if (ArmCondition.EQ) goto B3;
        if (w9 == 0) goto B4;
        return;

    B3:

    B4:
        return;
    }

    private void SetCallback()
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

    B2:
        if (x20 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UIPartsSortOrder.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UI.CostumeSelectSortDropdown.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B11:
        UnresolvedCall();
    }

    private void SetColorSelectDefault(CostumeSelectCell.ViewData cellData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B125;
        if (w8 != 0) goto B98;
        if (x19 == 0) goto B162;
        if (x0 == 0) goto B162;
        _ = MasterCostume3DDataModel.Id;
        CostumeSelectCell.ViewData.FindAndSelect(/* … */);
        if (x0 == 0) goto B162;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B58;
        goto B8;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        if (x8 == 0) goto B162;
        if (w8 == 0) goto B21;
        ScreenLayerLiveCostumeSelect.GetMVOnlyCharacterCostume3D(/* … */);
        UnresolvedCall();
        if (x27 != 0) goto B24;
        goto B162;

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B162;
        if (x0 == 0) goto B162;
        UserDataManager.GetCharacterCostume3D(/* … */);
        UnresolvedCall();
        if (x27 == 0) goto B162;

    B24:
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        if (w8 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.NE) goto B82;

    B26:
        if (x21 == 0) goto B162;
        _ = MasterCostume3DDataModel.Costume3dGroupId;
        if (x0 == 0) goto B162;
        _ = MasterCostume3DDataModel.Costume3dGroupId;
        // cmp w21, w0
        if (ArmCondition.NE) goto B82;
        if (x0 == 0) goto B162;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B97;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B59;
        if (x0 == 0) goto B60;
        _ = MasterCostume3DDataModel.Id;
        // cmp w0, w8
        if (ArmCondition.NE) goto B31;
        if (x0 == 0) goto B63;
        _ = MasterCostume3DDataModel.Id;
        CostumeSelectCell.ViewData.FindAndSelect(/* … */);
        goto B97;

    B42:
        if (x22 == 0) goto B162;
        _ = MasterCostume3DDataModel.Costume3dGroupId;
        if (x0 == 0) goto B162;
        _ = MasterCostume3DDataModel.Costume3dGroupId;
        // cmp w22, w0
        if (ArmCondition.NE) goto B81;
        if (x0 == 0) goto B162;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B47:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B97;
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B52;
        goto B53;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B53;

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B61;
        if (x0 == 0) goto B62;
        _ = MasterCostume3DDataModel.Id;
        // cmp w0, w8
        if (ArmCondition.NE) goto B47;
        if (x0 == 0) goto B64;
        _ = MasterCostume3DDataModel.Id;
        CostumeSelectCell.ViewData.FindAndSelect(/* … */);
        goto B97;

    B58:
        UnresolvedCall();
        goto B164;

    B59:
        UnresolvedCall();
        goto B164;

    B60:
        UnresolvedCall();
        goto B164;

    B61:
        UnresolvedCall();
        goto B164;

    B62:
        UnresolvedCall();
        goto B164;

    B63:
        UnresolvedCall();
        goto B164;

    B64:
        UnresolvedCall();
        goto B164;
        goto B79;
        goto B79;
        goto B79;
        goto B109;
        goto B109;
        goto B109;
        goto B79;
        goto B79;
        goto B79;
        goto B79;
        goto B109;
        goto B109;
        goto B109;
        goto B109;

    B79:
        // cmp w1, #1
        if (ArmCondition.NE) goto B105;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B104;

    B81:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B26;

    B82:
        if (x0 == 0) goto B162;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B84:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B97;
        if ((w9 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B89;
        goto B90;

    B88:
        if ((w9 & (1UL << 0)) != 0) goto B90;

    B89:
        UnresolvedCall();

    B90:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B100;
        if (x0 == 0) goto B101;
        _ = MasterCostume3DDataModel.Id;
        if (x21 == 0) goto B102;
        UserDataManager.GetCostume3DStatus(/* … */);
        if (x0 == 0) goto B99;
        _ = UserCostume3DStatus.Status;
        // cmp w0, #2
        if (ArmCondition.NE) goto B84;
        if (x0 == 0) goto B103;
        _ = MasterCostume3DDataModel.Id;
        CostumeSelectCell.ViewData.FindAndSelect(/* … */);

    B97:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B98:
        return;

    B99:
        UnresolvedCall();
        goto B164;

    B100:
        UnresolvedCall();
        goto B164;

    B101:
        UnresolvedCall();
        goto B164;

    B102:
        UnresolvedCall();
        goto B164;

    B103:
        UnresolvedCall();
        goto B164;

    B104:
        UnresolvedCall();

    B105:
        UnresolvedCall();
        goto B193;
        goto B123;
        goto B123;
        goto B123;

    B109:
        // cmp w1, #1
        if (ArmCondition.NE) goto B113;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B82;
        goto B196;

    B113:
        UnresolvedCall();
        goto B193;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;

    B123:
        // cmp w1, #1
        if (ArmCondition.NE) goto B165;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B196;

    B125:
        if (x19 == 0) goto B162;
        if (x0 == 0) goto B162;
        _ = MasterCostume3DDataModel.Id;
        CostumeSelectCell.ViewData.FindAndSelect(/* … */);
        if (x0 == 0) goto B162;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B130;

    B129:

    B130:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B97;
        if ((w9 & (1UL << 0)) != 0) goto B134;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B135;
        goto B136;

    B134:
        if ((w9 & (1UL << 0)) != 0) goto B136;

    B135:
        UnresolvedCall();

    B136:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B153;
        if (x0 == 0) goto B154;
        _ = MasterCostume3DDataModel.Costume3dGroupId;
        if (x8 == 0) goto B152;
        if (x0 == 0) goto B155;
        _ = CostumeSelectCell.ViewData.SelectedColor;
        if (x0 == 0) goto B151;
        if (x0 == 0) goto B156;
        _ = MasterCostume3DDataModel.Costume3dGroupId;
        // cmp w21, w0
        if (ArmCondition.NE) goto B129;
        if (x0 == 0) goto B159;
        _ = MasterCostume3DDataModel.ColorId;
        if (x8 == 0) goto B160;
        if (x0 == 0) goto B157;
        _ = CostumeSelectCell.ViewData.SelectedColor;
        if (x0 == 0) goto B161;
        if (x0 == 0) goto B158;
        _ = MasterCostume3DDataModel.ColorId;
        // cmp w21, w0
        if (ArmCondition.NE) goto B130;
        if (x0 == 0) goto B163;
        _ = MasterCostume3DDataModel.Id;
        CostumeSelectCell.ViewData.FindAndSelect(/* … */);
        goto B130;

    B151:
        UnresolvedCall();
        goto B164;

    B152:
        UnresolvedCall();
        goto B164;

    B153:
        UnresolvedCall();
        goto B164;

    B154:
        UnresolvedCall();
        goto B164;

    B155:
        UnresolvedCall();
        goto B164;

    B156:
        UnresolvedCall();
        goto B164;

    B157:
        UnresolvedCall();
        goto B164;

    B158:
        UnresolvedCall();
        goto B164;

    B159:
        UnresolvedCall();
        goto B164;

    B160:
        UnresolvedCall();
        goto B164;

    B161:
        UnresolvedCall();
        goto B164;

    B162:
        UnresolvedCall();

    B163:
        UnresolvedCall();

    B164:

    B165:
        UnresolvedCall();
        goto B193;
        goto B189;
        goto B189;
        goto B189;
        goto B189;
        goto B189;
        goto B189;
        goto B189;
        goto B189;
        goto B189;
        goto B189;
        goto B189;
        goto B189;
        goto B189;
        goto B189;
        goto B189;
        goto B189;
        goto B189;
        goto B189;
        goto B189;
        goto B189;
        goto B194;
        goto B189;
        goto B194;

    B189:
        // cmp w1, #1
        if (ArmCondition.NE) goto B192;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B98;
        UnresolvedCall();

    B192:
        UnresolvedCall();

    B193:
        UnresolvedCall();

    B194:
        // cmp w1, #1
        if (ArmCondition.NE) goto B197;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B17;

    B196:
        UnresolvedCall();

    B197:
        UnresolvedCall();
        goto B193;
        UnresolvedCall();
    }

    private void SetCompatibleIds()
    {
        // Generated implementations: 4, 312 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterCostume3dModelNotAvailablePatterns(/* … */);
        if (x0 == 0) goto B44;
        if (x0 == 0) goto B50;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B50;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B17;
        if (x23 != 0) goto B21;
        goto B18;

    B17:
        UnresolvedCall();
        if (x23 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B46;
        UnresolvedCall();
        goto B7;

    B23:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        if (x0 == 0) goto B50;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B50;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B27:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B47;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B37;
        if (x23 != 0) goto B41;
        goto B38;

    B37:
        UnresolvedCall();
        if (x23 != 0) goto B41;

    B38:
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B41:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B48;
        UnresolvedCall();
        goto B27;

    B43:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B44:
        return;

    B45:
        UnresolvedCall();
        goto B49;

    B46:
        UnresolvedCall();
        goto B49;

    B47:
        UnresolvedCall();
        goto B49;

    B48:
        UnresolvedCall();

    B49:

    B50:
        UnresolvedCall();
        goto B76;
        goto B80;
        goto B76;
        goto B80;
        goto B76;
        goto B63;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B63;

    B63:
        goto B81;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B76;
        goto B80;
        goto B76;
        goto B80;
        goto B76;
        goto B80;
        goto B76;
        goto B80;

    B76:
        // cmp w1, #1
        if (ArmCondition.NE) goto B79;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B44;
        UnresolvedCall();

    B79:
        UnresolvedCall();
        goto B85;

    B80:

    B81:
        // cmp w1, #1
        if (ArmCondition.NE) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B24;
        UnresolvedCall();

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetSelectedAccessoryCostume(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B23;
        UI.CostumeSelectViewUseCase.SetSelectedAccessoryCostume(/* … */);
        if (w8 != 0) goto B8;
        if (x0 == 0) goto B23;
        UI.CostumeSelectViewUseCase.SetSelectedAccessoryColor(/* … */);

    B8:
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B22;
        CostumeSelectCell.ViewData.FindAndSelect(/* … */);
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B24;
        UI.CostumeSelectViewUseCase.SetSelectedAccessoryCostume(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
        goto B25;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetSelectedBodyCostume(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B23;
        UI.CostumeSelectViewUseCase.SetSelectedBodyCostume(/* … */);
        if (w8 != 0) goto B8;
        if (x0 == 0) goto B23;
        UI.CostumeSelectViewUseCase.SetSelectedBodyColor(/* … */);

    B8:
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B22;
        CostumeSelectCell.ViewData.FindAndSelect(/* … */);
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B24;
        UI.CostumeSelectViewUseCase.SetSelectedBodyCostume(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        return;

    B22:
        UnresolvedCall();
        goto B25;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetSelectedHairCostume(int id)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B20;
        UI.CostumeSelectViewUseCase.SetSelectedHairCostume(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B19;
        CostumeSelectCell.ViewData.FindAndSelect(/* … */);
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B21;
        UI.CostumeSelectViewUseCase.SetSelectedHairCostume(/* … */);

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        goto B22;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();

    B22:
        goto B26;
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetSelectingCostume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x8 != 0) goto B9;
        goto B13;

    B7:
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;

    B9:
        if (x8 == 0) goto B13;
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (x8 != 0) goto B15;
        goto B17;

    B13:
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B15:
        if (x8 == 0) goto B17;
        if (x20 != 0) goto B19;

    B17:
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<MasterCostume3DDataModel>(/* … */);

    B19:
        TailCall(Unresolved);

    B20:
        UnresolvedCall();
    }

    private void SettingDownAll(ScreenLayerLiveCostumeSelect.CostumePage page, bool isRefresh = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B6;
        if (w21 != 0) goto B54;
        goto B8;

    B6:
        goto B8;

    B7:

    B8:
        if (x21 == 0) goto B52;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        goto B15;

    B14:

    B15:
        CallIndirect(x8);
        if (x0 == 0) goto B48;
        goto B18;

    B17:
        if (x21 == 0) goto B48;

    B18:
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if (x21 == 0) goto B50;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if (x0 == 0) goto B49;
        if (w8 == 0) goto B17;
        goto B17;

    B35:
        if (x22 == 0) goto B43;

    B36:
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);

    B43:
        if (x21 != 0) goto B53;
        if ((w20 & (1UL << 0)) == 0) goto B47;
        if (x0 == 0) goto B52;
        UI.CostumeSelectView.RefreshScroller(/* … */);

    B47:
        return;

    B48:
        UnresolvedCall();
        goto B51;

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B36;
        goto B43;

    B62:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Setup(MasterGameCharacter master, UnitType unitType)
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    private void ShowColorSelectBalloon(CostumeSelectCell.ViewData viewData, RectTransform cellTransform)
    {
        // Generated implementations: 1, 156 bytes total.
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
        ScreenLayerLiveCostumeSelect.GetCostumeByStepType(/* … */);
        ScreenLayerLiveCostumeSelect.CreateColorList(/* … */);
        ScreenLayerLiveCostumeSelect.UpdateSelectedCostumeInfo(/* … */);
        if (x20 == 0) goto B12;
        _ = CostumeSelectCell.ViewData.IsEnabledCallback;
        if ((w0 & (1UL << 0)) == 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        UnresolvedCall();
        CallConstructor<UI.CostumeSelectColorContent.ViewData>(/* … */);
        if (x0 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x21 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UI.CostumeSelectInfoView.ViewData>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.CostumeSelectInfoView.Setup);

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.UI.CostumeSelectInfoView.Close);

    B12:
        UnresolvedCall();
    }

    private CostumeHairConfirmDialog ShowConfirmDialog(Action onClickOK, Action OnClickCancele)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.Show2ButtonDialog<object>);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void ShowReleaseConditions(CostumeSelectCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UI.CostumeSelectReleaseConditionsContent.ViewData>(/* … */);
        if (x20 == 0) goto B7;
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UI.CostumeSelectInfoView.ViewData>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.CostumeSelectInfoView.Setup);

    B7:
        UnresolvedCall();
    }

    private void SortBodyCostume(CostumeSelectSortDropdown.CostumeSortKey sortKey, SortOrderBy sortOrder)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        CostumeSelectSortOrder.SortCostumes(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.CreateBodyCostumeColorData);

    B3:
        UnresolvedCall();
    }

    private void SortHairCostume(CostumeSelectSortDropdown.CostumeSortKey sortKey, SortOrderBy sortOrder)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        CostumeSelectSortOrder.SortCostumes(/* … */);
        TailCall(Unresolved);

    B3:
        UnresolvedCall();
    }

    private void SortHeadCostume(CostumeSelectSortDropdown.CostumeSortKey sortKey, SortOrderBy sortOrder)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        CostumeSelectSortOrder.SortCostumes(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayerLiveCostumeSelect.CreateAccessoryCostumeColorData);

    B3:
        UnresolvedCall();
    }

    private void SwitchTryOn()
    {
        ScreenLayerLiveCostumeSelect.SetSelectingCostume(/* … */);
        ScreenLayerLiveCostumeSelect.RefreshItemCostumeList(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;
        if (w8 == 0) goto B4;
        goto B5;

    B3:

    B4:

    B5:
        if (x0 == 0) goto B22;
        UI.CostumeSelectView.RefreshScroller(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        if (w8 != 0) goto B13;
        if (x0 == 0) goto B22;
        goto B12;

    B10:
        if (x0 == 0) goto B22;

    B12:
        CallIndirect(x9);

    B13:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;
        if (w8 != 0) goto B20;
        if (x0 == 0) goto B22;
        goto B19;

    B17:
        if (x0 == 0) goto B22;

    B19:
        UI.CustomButton.SetActive(/* … */);

    B20:
        if (x0 == 0) goto B22;
        // cmp w8, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B22:
        UnresolvedCall();
    }

    private void SwitchWear()
    {
        ScreenLayerLiveCostumeSelect.SelectDefaultCostume(/* … */);
        if (x8 == 0) goto B18;
        ScreenLayerLiveCostumeSelect.SetColorSelectDefault(/* … */);
        ScreenLayerLiveCostumeSelect.SetSelectingCostume(/* … */);
        ScreenLayerLiveCostumeSelect.RefreshItemCostumeList(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        if (w8 != 0) goto B8;
        if (x0 == 0) goto B18;
        goto B7;

    B5:
        if (x0 == 0) goto B18;

    B7:
        UI.CustomButton.SetActive(/* … */);

    B8:
        ScreenLayerLiveCostumeSelect.RefreshModel(/* … */);
        if (x0 == 0) goto B18;
        UI.CostumeSelectView.RefreshScroller(/* … */);
        ScreenLayerLiveCostumeSelect.UpdateSelectedCostumeInfo(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B13;
        if (w8 != 0) goto B16;
        if (x0 == 0) goto B18;
        goto B15;

    B13:
        if (x0 == 0) goto B18;

    B15:
        CallIndirect(x9);

    B16:
        if (x0 == 0) goto B18;
        // cmp w8, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B18:
        UnresolvedCall();
    }

    private void UpdateCurrentCostumeInfo(CostumeSelectCell.ViewData data)
    {
        ScreenLayerLiveCostumeSelect.UpdateSelectedCostumeInfo(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.CostumeSelectViewUseCase.SetSelectedCostume);

    B2:
        UnresolvedCall();
    }

    private void UpdateData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B55;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B51;
        CostumeSelectCell.ViewData.UpdateData(/* … */);
        goto B4;

    B17:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x0 == 0) goto B55;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B52;
        CostumeSelectCell.ViewData.UpdateData(/* … */);
        goto B20;

    B33:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B34:
        if (x0 == 0) goto B55;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B36:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B46;
        goto B47;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B53;
        CostumeSelectCell.ViewData.UpdateData(/* … */);
        goto B36;

    B49:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B50:
        return;

    B51:
        UnresolvedCall();
        goto B54;

    B52:
        UnresolvedCall();
        goto B54;

    B53:
        UnresolvedCall();

    B54:

    B55:
        UnresolvedCall();
        goto B64;
        goto B68;
        goto B72;
        goto B64;
        goto B68;
        goto B72;
        goto B64;
        goto B68;
        goto B72;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B50;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        goto B76;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B34;
        goto B74;

    B71:
        UnresolvedCall();
        goto B76;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateDecideButtonView()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        if (w8 != 0) goto B6;
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B4:
        if (x0 == 0) goto B7;
        TailCall(Sekai.UI.CustomButton.SetActive);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void UpdateSelectedCostumeInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UI.SelectedCostumeView.ViewModel>(/* … */);
        if (x0 == 0) goto B8;
        UI.CostumeSelectViewUseCase.GetSelectedCostumeBodyId(/* … */);
        if (x20 == 0) goto B8;
        if (x0 == 0) goto B8;
        UI.CostumeSelectViewUseCase.GetSelectedCostumeAccessoryId(/* … */);
        if (x0 == 0) goto B8;
        UI.CostumeSelectViewUseCase.GetSelectedCostumeHeadId(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CostumeSelectView.UpdateSelectedCostumeInfo);

    B8:
        UnresolvedCall();
    }

    private void UpdateTryOnBackGround()
    {
        if (x0 == 0) goto B2;
        // cmp w8, #1
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private void UpdateTryOnButton()
    {
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;
        if (w8 != 0) goto B6;
        if (x0 == 0) goto B7;
        TailJumpIndirect(x3);

    B4:
        if (x0 == 0) goto B7;
        TailJumpIndirect(x3);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private bool get_IsTryOn()
    {
        // cmp w8, #1
        return Result();
    }

}
