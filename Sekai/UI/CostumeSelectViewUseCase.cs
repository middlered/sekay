// Sekai.UI.CostumeSelectViewUseCase
namespace Sekai.UI;

class CostumeSelectViewUseCase
{
    public CostumeSelectViewUseCase()
    {
        TailCall(System.Object..ctor);
    }

    public IEnumerable<MasterCostume3D> GetFilteredMasterCostume3D(int characterId, UnitType availableUnit)
    {
        // Generated implementations: 3, 316 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterCostume3DMap(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TimeUtility.GetCurrentTimestamp(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B22;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B10;
        if (x20 != 0) goto B14;
        goto B11;

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B17;
        if (x20 != 0) goto B21;
        goto B18;

    B17:
        UnresolvedCall();
        if (x20 != 0) goto B21;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B21:
        TailCall(System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B22:
        UnresolvedCall();
    }

    public int GetSelectedCostumeAccessoryId()
    {
        if (x8 == 0) goto B3;
        if (x0 != 0) goto B6;
        goto B7;

    B3:
        if (x8 == 0) goto B7;
        if (x0 != 0) goto B6;
        if (x0 == 0) goto B7;

    B6:
        TailCall(Sekai.MasterCostume3DDataModel.get_Id);

    B7:
        UnresolvedCall();
    }

    public int GetSelectedCostumeBodyId()
    {
        if (x8 == 0) goto B3;
        if (x0 != 0) goto B6;
        goto B7;

    B3:
        if (x8 == 0) goto B7;
        if (x0 != 0) goto B6;
        if (x0 == 0) goto B7;

    B6:
        TailCall(Sekai.MasterCostume3DDataModel.get_Id);

    B7:
        UnresolvedCall();
    }

    public int GetSelectedCostumeHeadId()
    {
        if (x8 == 0) goto B4;
        if (x0 != 0) goto B3;
        if (x0 == 0) goto B4;

    B3:
        TailCall(Sekai.MasterCostume3DDataModel.get_Id);

    B4:
        UnresolvedCall();
    }

    public void ResetAll()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void ResetSelectedColor(ScreenLayerLiveCostumeSelect.CostumePage page)
    {
        // cmp w1, #1
        if (ArmCondition.EQ) goto B3;
        if (w1 != 0) goto B4;
        TailCall(Unresolved);

    B3:
        TailCall(Unresolved);

    B4:
        return;
    }

    public void SelectColors()
    {
        if (x19 == 0) goto B2;
        _ = CostumeSelectCell.ViewData.SelectedColorIndex;
        TailCall(Sekai.CostumeSelectCell.ViewData.SelectColors);

    B2:
        UnresolvedCall();
    }

    public void SetAvailable(ScreenLayerLiveCostumeSelect.CostumePage page)
    {
        // Generated implementations: 1, 88 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B34;
        _ = CostumeSelectCell.ViewData.SelectedColor;
        if (x0 == 0) goto B34;
        if (x0 == 0) goto B34;
        _ = MasterCostume3DDataModel.Id;
        if (x21 == 0) goto B34;
        UserDataManager.GetCostume3DStatus(/* … */);
        if (x0 == 0) goto B34;
        _ = UserCostume3DStatus.Status;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B29;
        if (x8 == 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B17;
        if (x0 == 0) goto B34;
        CostumeSelectCell.ViewData.SelectColors(/* … */);
        // cmp w20, #1
        if (ArmCondition.EQ) goto B25;
        if (w20 != 0) goto B29;
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B28;

    B17:
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B19:
        if (w8 == 0) goto B32;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        TailCall(CP.LogUtility.LogError);

    B25:
        if (x8 == 0) goto B34;
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B28:
        UnresolvedCall();

    B29:
        return;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B34:
        UnresolvedCall();
    }

    public void SetSelectedAccessoryColor()
    {
        if (x0 == 0) goto B2;
        _ = CostumeSelectCell.ViewData.SelectedColor;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void SetSelectedAccessoryColor(CostumeSelectColorCell.ViewData viewData)
    {
        TailCall(Unresolved);
    }

    public void SetSelectedAccessoryCostume(CostumeSelectCell.ViewData viewData)
    {
        TailCall(Unresolved);
    }

    public void SetSelectedBodyColor()
    {
        if (x0 == 0) goto B2;
        _ = CostumeSelectCell.ViewData.SelectedColor;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
    }

    public void SetSelectedBodyColor(CostumeSelectColorCell.ViewData viewData)
    {
        TailCall(Unresolved);
    }

    public void SetSelectedBodyCostume(CostumeSelectCell.ViewData viewData)
    {
        TailCall(Unresolved);
    }

    public void SetSelectedCostume(CostumeSelectCell.ViewData viewData)
    {
        TailCall(Unresolved);
    }

    public void SetSelectedCostume(ScreenLayerLiveCostumeSelect.CostumePage page)
    {
        // cmp w1, #2
        if (ArmCondition.EQ) goto B4;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B5;
        if (w1 != 0) goto B6;
        TailCall(Unresolved);

    B4:
        TailCall(Unresolved);

    B5:
        TailCall(Unresolved);

    B6:
        return;
    }

    public void SetSelectedHairCostume(CostumeSelectCell.ViewData viewData)
    {
        TailCall(Unresolved);
    }

    public CostumeSelectColorCell.ViewData get_SelectedAccessoryColor()
    {
        return Result();
    }

    public CostumeSelectCell.ViewData get_SelectedAccessoryCostume()
    {
        return Result();
    }

    public CostumeSelectColorCell.ViewData get_SelectedBodyColor()
    {
        return Result();
    }

    public CostumeSelectCell.ViewData get_SelectedBodyCostume()
    {
        return Result();
    }

    public CostumeSelectCell.ViewData get_SelectedCostumeData()
    {
        return Result();
    }

    public CostumeSelectCell.ViewData get_SelectedHairCostume()
    {
        return Result();
    }

    private void set_SelectedAccessoryColor(CostumeSelectColorCell.ViewData value)
    {
        TailCall(Unresolved);
    }

    private void set_SelectedAccessoryCostume(CostumeSelectCell.ViewData value)
    {
        TailCall(Unresolved);
    }

    private void set_SelectedBodyColor(CostumeSelectColorCell.ViewData value)
    {
        TailCall(Unresolved);
    }

    private void set_SelectedBodyCostume(CostumeSelectCell.ViewData value)
    {
        TailCall(Unresolved);
    }

    private void set_SelectedCostumeData(CostumeSelectCell.ViewData value)
    {
        TailCall(Unresolved);
    }

    private void set_SelectedHairCostume(CostumeSelectCell.ViewData value)
    {
        TailCall(Unresolved);
    }

}
