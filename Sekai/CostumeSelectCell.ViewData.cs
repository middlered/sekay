// Sekai.CostumeSelectCell.ViewData
namespace Sekai;

class CostumeSelectCell.ViewData
{
    public ViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void AddLiveCostume(MasterCostume3DDataModel costume)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        UnresolvedCall();
        if (x8 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        _ = MasterCostume3DDataModel.Id;
        if (x21 == 0) goto B18;
        UserDataManager.GetCostume3DStatus(/* … */);
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B18;
        _ = MasterCostume3DDataModel.Id;
        if (x21 == 0) goto B18;
        UserDataManager.GetCostume3DStatus(/* … */);
        if (x0 == 0) goto B18;
        _ = UserCostume3DStatus.Status;
        // cmp w0, #2
        if (ArmCondition.NE) goto B13;

    B13:
        if (x8 != 0) goto B15;
        _ = UserCostume3DStatus.Status;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B16;

    B15:
        _ = MasterCostume3DDataModel.CostumePartType;
        // cmp w0, #3
        if (ArmCondition.NE) goto B17;

    B16:
        TailCall(Unresolved);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public void AddLiveCostumeTryOn(MasterCostume3DDataModel costume)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x8 == 0) goto B5;
        return;

    B5:
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public MasterCostume3DDataModel FindAndSelect(int costume3DId)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public CostumeSelectCellIcon.IconType[] GetBodyIcons()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #0xa
        if (ArmCondition.HI) goto B13;
        // tst w9, w10
        if (ArmCondition.NE) goto B9;
        // tst w9, w10
        if (ArmCondition.NE) goto B14;
        // tst w8, w9
        if (ArmCondition.EQ) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        if (w8 == 0) goto B17;
        return Result();

    B9:
        UnresolvedCall();
        if (x0 == 0) goto B18;
        if (w8 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B17;

    B13:
        return Result();

    B14:
        UnresolvedCall();
        if (x0 == 0) goto B18;
        if (w8 == 0) goto B17;
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    public CostumeSelectCell.SortValue GetBodySortValue(int costume3DId, MasterCostume3DDataModel head, MasterCostume3DDataModel hair)
    {
        CostumeSelectCell.ViewData.IsSettingCostume(/* … */);
        if (w0 == 0) goto B5;
        if (x8 == 0) goto B35;
        if (x21 == 0) goto B35;
        // cmp w10, w9
        if (ArmCondition.NE) goto B9;
        // cmp w9, w11
        goto B10;

    B5:
        if (x8 == 0) goto B35;
        if (x21 == 0) goto B35;
        // cmp w10, w9
        if (ArmCondition.NE) goto B14;
        // cmp w9, w11
        goto B15;

    B9:

    B10:
        if (x20 == 0) goto B35;
        // cmp w10, w11
        if (ArmCondition.NE) goto B19;
        // cmp w8, w10
        if ((w11 & (1UL << 0)) != 0) goto B23;
        // cmp w8, #0
        goto B30;

    B14:

    B15:
        if (x20 == 0) goto B35;
        // cmp w10, w11
        if (ArmCondition.NE) goto B21;
        // cmp w8, w10
        if ((w11 & (1UL << 0)) != 0) goto B25;
        // cmp w8, #0
        goto B34;

    B19:
        if (w9 != 0) goto B24;
        goto B29;

    B21:
        if (w9 != 0) goto B26;
        goto B33;

    B23:
        if ((w9 & (1UL << 0)) == 0) goto B27;

    B24:
        // cmp w8, #0
        goto B30;

    B25:
        if ((w9 & (1UL << 0)) == 0) goto B31;

    B26:
        // cmp w8, #0
        goto B34;

    B27:
        // cmp w8, w10
        if (ArmCondition.NE) goto B29;
        // cmp w8, #0
        goto B30;

    B29:
        // cmp w8, #0

    B30:
        return Result();

    B31:
        // cmp w8, w10
        if (ArmCondition.NE) goto B33;
        // cmp w8, #0
        goto B34;

    B33:
        // cmp w8, #0

    B34:
        return Result();

    B35:
        UnresolvedCall();
    }

    public CostumeSelectColorCell.ViewData GetColors(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B4:
        return Result();
    }

    public CostumeSelectCellIcon.IconType[] GetHairIcons()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #0xb
        if (ArmCondition.HI) goto B9;
        // tst w9, w10
        if (ArmCondition.NE) goto B10;
        // tst w9, w10
        if (ArmCondition.NE) goto B11;
        // tst w8, w9
        if (ArmCondition.EQ) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        if (w8 == 0) goto B15;

    B9:
        return Result();

    B10:
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B15;
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public CostumeSelectCell.SortValue GetHairSortValue(int costume3DId, MasterCostume3DDataModel body, MasterCostume3DDataModel head)
    {
        CostumeSelectCell.ViewData.IsSettingCostume(/* … */);
        CostumeSelectCell.ViewData.GetSeriesSortValueHair(/* … */);
        // cmp w22, #0
        return Result();
    }

    public CostumeSelectCellIcon.IconType[] GetHeadIcons()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #0xb
        if (ArmCondition.HI) goto B9;
        // tst w9, w10
        if (ArmCondition.NE) goto B10;
        // tst w9, w10
        if (ArmCondition.NE) goto B11;
        // tst w8, w9
        if (ArmCondition.EQ) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B14;
        if (w8 == 0) goto B15;

    B9:
        return Result();

    B10:
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
        if (x0 == 0) goto B14;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B15;
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public CostumeSelectCell.SortValue GetHeadSortValue(int costume3DId, MasterCostume3DDataModel body, MasterCostume3DDataModel hair)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;
        if (w8 == 0) goto B6;
        CostumeUtility.CheckNoneCostume(/* … */);
        if (w0 == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        CostumeUtility.CheckNoneCostume(/* … */);
        if (w0 != 0) goto B5;

    B7:
        CostumeSelectCell.ViewData.IsSettingCostume(/* … */);
        CostumeSelectCell.ViewData.GetSeriesSortValueHead(/* … */);
        // cmp w22, #0
        return Result();

    B8:
        UnresolvedCall();
    }

    private CostumeSelectCell.SortValue GetSeriesSortValueBody(MasterCostume3DDataModel head, MasterCostume3DDataModel hair)
    {
        if (x8 == 0) goto B16;
        if (x1 == 0) goto B16;
        // cmp w10, w9
        if (ArmCondition.NE) goto B4;
        // cmp w9, w11
        goto B5;

    B4:

    B5:
        if (x2 == 0) goto B16;
        // cmp w10, w11
        if (ArmCondition.NE) goto B9;
        // cmp w8, w10
        if ((w11 & (1UL << 0)) != 0) goto B11;
        // cmp w8, #0
        return Result();

    B9:
        if (w9 != 0) goto B12;
        goto B15;

    B11:
        if ((w9 & (1UL << 0)) == 0) goto B13;

    B12:
        // cmp w8, #0
        return Result();

    B13:
        // cmp w8, w10
        if (ArmCondition.NE) goto B15;
        // cmp w8, #0
        return Result();

    B15:
        // cmp w8, #0
        return Result();

    B16:
        UnresolvedCall();
    }

    private CostumeSelectCell.SortValue GetSeriesSortValueHair(MasterCostume3DDataModel body, MasterCostume3DDataModel head)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (x21 == 0) goto B23;
        // cmp w9, w10
        if (ArmCondition.NE) goto B6;
        // cmp w10, w11
        goto B7;

    B6:

    B7:
        if (x20 == 0) goto B23;
        // cmp w9, w10
        if (ArmCondition.NE) goto B12;
        // cmp w8, w9
        if (x21 == 0) goto B13;

    B10:
        _ = MasterCostume3DDataModel.Id;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w10, #1
        if (ArmCondition.NE) goto B14;

    B11:
        // cmp w9, #0
        goto B18;

    B12:
        if (x21 != 0) goto B10;

    B13:
        // cmp w10, #1
        if (ArmCondition.EQ) goto B11;

    B14:
        if (w22 == 0) goto B16;
        // cmp w9, #0
        // cmp w8, #0
        return Result();

    B16:
        if (w23 == 0) goto B19;
        // cmp w9, #0

    B18:
        return Result();

    B19:
        // cmp w8, #0
        if (w9 == 0) goto B21;
        goto B22;

    B21:

    B22:
        return Result();

    B23:
        UnresolvedCall();
    }

    private CostumeSelectCell.SortValue GetSeriesSortValueHead(MasterCostume3DDataModel body, MasterCostume3DDataModel hair)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (x21 == 0) goto B23;
        // cmp w9, w10
        if (ArmCondition.NE) goto B6;
        // cmp w10, w11
        goto B7;

    B6:

    B7:
        if (x20 == 0) goto B23;
        // cmp w9, w10
        if (ArmCondition.NE) goto B12;
        // cmp w8, w9
        if (x21 == 0) goto B13;

    B10:
        _ = MasterCostume3DDataModel.Id;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w10, #1
        if (ArmCondition.NE) goto B14;

    B11:
        // cmp w9, #0
        goto B18;

    B12:
        if (x21 != 0) goto B10;

    B13:
        // cmp w10, #1
        if (ArmCondition.EQ) goto B11;

    B14:
        if (w22 == 0) goto B16;
        // cmp w9, #0
        // cmp w8, #0
        return Result();

    B16:
        if (w23 == 0) goto B19;
        // cmp w9, #0

    B18:
        return Result();

    B19:
        // cmp w8, #0
        if (w9 == 0) goto B21;
        goto B22;

    B21:

    B22:
        return Result();

    B23:
        UnresolvedCall();
    }

    private bool IsSameGroup(MasterCostume3DDataModel costume)
    {
        if (x8 == 0) goto B5;
        if (x1 == 0) goto B5;
        // cmp w9, w10
        if (ArmCondition.NE) goto B4;
        // cmp w8, w9
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool IsSettingCostume(int costume3DId)
    {
        // Generated implementations: 1, 60 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    public void SelectColors(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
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
        if (x8 == 0) goto B16;
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B17;
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B13;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetAccessoryIncompatibleHairIds(int[] hairIds)
    {
        TailCall(Unresolved);
    }

    public void SetHairIncompatibleAccessoryIds(int[] accessoryIds)
    {
        TailCall(Unresolved);
    }

    public void UpdateData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        _ = MasterCostume3DDataModel.Id;
        if (x20 == 0) goto B5;
        UserDataManager.GetCostume3DStatus(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public List<CostumeSelectColorCell.ViewData> get_Colors()
    {
        return Result();
    }

    public List<MasterCostume3DDataModel> get_Costumes()
    {
        return Result();
    }

    public MasterCostume3DDataModel get_DefautCostume()
    {
        return Result();
    }

    public UserCostume3DStatus get_DefautCostumeStatus()
    {
        return Result();
    }

    public bool get_DisableAccessoryStyle()
    {
        // cmp w8, #0
        return Result();
    }

    public bool get_DisableHairStyle()
    {
        // cmp w8, #0
        return Result();
    }

    public CostumeSelectCellIcon.IconType[] get_Icons()
    {
        return Result();
    }

    public bool get_IsEnabledCallback()
    {
        if (x0 == 0) goto B2;
        _ = MasterCostume3DDataModel.IsUnset;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsLock()
    {
        return Result();
    }

    public bool get_IsNew()
    {
        return Result();
    }

    public bool get_IsSelectable()
    {
        if (w8 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    public bool get_IsSettingUp()
    {
        return Result();
    }

    public bool get_IsTryOn()
    {
        return Result();
    }

    public bool get_IsUnrelease()
    {
        if (w8 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        return Result();
    }

    public MasterCostume3DDataModel get_SelectCostume()
    {
        return Result();
    }

    public CostumeSelectColorCell.ViewData get_SelectedColor()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B15;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B6:

    B7:
        // cmp w21, w8
        if (ArmCondition.GE) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B13;
        if (x0 != 0) goto B7;
        goto B15;

    B12:

    B13:
        if (x19 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    public int get_SelectedColorIndex()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        if (w8 != 0) goto B10;
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:

    B10:
        return Result();
    }

    public UserResource get_UserResource()
    {
        return Result();
    }

    public void set_Colors(List<CostumeSelectColorCell.ViewData> value)
    {
        TailCall(Unresolved);
    }

    public void set_Costumes(List<MasterCostume3DDataModel> value)
    {
        TailCall(Unresolved);
    }

    public void set_DefautCostume(MasterCostume3DDataModel value)
    {
        TailCall(Unresolved);
    }

    public void set_DefautCostumeStatus(UserCostume3DStatus value)
    {
        TailCall(Unresolved);
    }

    public void set_Icons(CostumeSelectCellIcon.IconType[] value)
    {
        TailCall(Unresolved);
    }

    private void set_IsLock(bool value)
    {
        return;
    }

    public void set_IsNew(bool value)
    {
        return;
    }

    public void set_IsSelected(bool value)
    {
        return;
    }

    public void set_IsSettingUp(bool value)
    {
        return;
    }

    public void set_IsTryOn(bool value)
    {
        return;
    }

    public void set_SelectCostume(MasterCostume3DDataModel value)
    {
        TailCall(Unresolved);
    }

    public void set_UserResource(UserResource value)
    {
        TailCall(Unresolved);
    }

}
