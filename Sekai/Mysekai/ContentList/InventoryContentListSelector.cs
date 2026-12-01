// Sekai.Mysekai.ContentList.InventoryContentListSelector
namespace Sekai.Mysekai.ContentList;

class InventoryContentListSelector
{
    static InventoryContentListSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public InventoryContentListSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x21 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x20 == 0) goto B8;
        CallIndirect(x9);
        CallIndirect(x9);
        // cmp x22, x8
        if (ArmCondition.LT) goto B3;

    B5:
        if (x0 == 0) goto B7;
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);

    B7:
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public object GetCellDataList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();

    B20:
        if (x10 == 0) goto B16;
        if (x8 == 0) goto B22;
        // cmp w11, w9
        if (ArmCondition.LO) goto B7;
        goto B19;

    B22:
        // cmp w11, w9
        if (ArmCondition.HS) goto B19;

    B7:
        if (x11 == 0) goto B23;
        // cmp w15, w14
        if (ArmCondition.LO) goto B23;
        // cmp x13, x12
        if (ArmCondition.EQ) goto B17;

    B23:
        if (x8 == 0) goto B24;

    B24:
        // cmp w8, w9
        if (ArmCondition.HS) goto B19;
        if (x8 == 0) goto B16;
        // cmp w12, w11
        if (ArmCondition.LO) goto B16;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B18;

    B16:
        return Result();

    B17:
        return Result();

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public int GetContentDataCount()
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
        if (x8 == 0) goto B13;
        if (x9 == 0) goto B5;

    B5:
        // cmp w9, w10
        if (ArmCondition.HS) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B54:
        if (x9 == 0) goto B55;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B9;

    B55:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B59;
        goto B52;

    B13:
        UnresolvedCall();
        if (x0 != 0) goto B54;

    B14:
        if (x8 == 0) goto B31;
        if (x9 == 0) goto B17;

    B17:
        // cmp w9, w10
        if (ArmCondition.HS) goto B51;
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B56:
        if (x9 == 0) goto B57;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B21;

    B57:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B62;
        goto B52;

    B58:
        CallIndirect(x9);
        if (x0 == 0) goto B52;

    B59:
        if (x9 == 0) goto B45;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B28;
        goto B45;

    B31:
        UnresolvedCall();
        if (x0 != 0) goto B56;

    B32:
        if (x8 == 0) goto B47;
        if ((w8 & (1UL << 0)) == 0) goto B48;

    B34:
        if (w8 == 0) goto B49;

    B35:
        if ((w8 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B61:
        CallIndirect(x9);
        if (x0 == 0) goto B52;

    B62:
        if (x9 == 0) goto B45;

    B43:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B63;
        if (ArmCondition.NE) goto B43;

    B45:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B63:
        TailJumpIndirect(x2);

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B48:
        UnresolvedCall();
        if (w8 != 0) goto B35;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Mysekai.ContentList.InventoryContentListSelector.Dispose);
    }

    private void OnFixtureFilterChanged(bool isOn)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if (x0 == 0) goto B8;

    B3:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        Mysekai.ContentList.InventoryContentListSelector.UpdateView(/* … */);
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if (x0 != 0) goto B3;

    B8:
        UnresolvedCall();
    }

    protected override void PreInitializeContentList(ContentListBase contentList)
    {
        // Generated implementations: 3, 252 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();
        if (x19 == 0) goto B8;
        // cmp w11, w9
        if (ArmCondition.HS) goto B11;
        // cmp w11, w9
        if (ArmCondition.LO) goto B12;

    B6:
        // cmp x9, x8
        UnresolvedCall();
        if (x22 != 0) goto B13;
        goto B9;

    B8:
        UnresolvedCall();
        if (x22 != 0) goto B13;

    B9:
        if (x19 != 0) goto B15;
        goto B17;

    B11:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B6;

    B12:
        UnresolvedCall();
        if (x22 == 0) goto B9;

    B13:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B19;
        UnresolvedCall();
        if (x19 == 0) goto B17;

    B15:
        // cmp w11, w10
        if (ArmCondition.LO) goto B17;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B18;

    B17:
        return;

    B18:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B19:
        UnresolvedCall();
    }

    public void SelectFixtureFirstItem()
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B22:
        Mysekai.ContentList.ContentListSelector.GetContentList<object>(/* … */);
        if (x0 == 0) goto B19;
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B16;

    B9:
        Mysekai.FixtureInventoryContentList.SelectFixtureFirstItem(/* … */);
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B18;

    B15:
        CallIndirect(x8);
        if (w0 != 0) goto B9;

    B16:
        return;

    B17:

    B18:
        CallIndirect(x8);
        TailJumpIndirect(x4);

    B19:
        UnresolvedCall();
    }

    public void SelectUserResourceFirstItem(ContentListType contentListType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        Mysekai.ContentList.ContentListSelector.GetContentList<object>(/* … */);
        if (x0 == 0) goto B19;
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B16;

    B20:
        if (x0 == 0) goto B19;
        UI.ListView.SetContentFirstIndex(/* … */);
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B18;

    B15:
        CallIndirect(x8);
        if (w0 != 0) goto B20;

    B16:
        return;

    B17:

    B18:
        CallIndirect(x8);
        TailJumpIndirect(x4);

    B19:
        UnresolvedCall();
    }

    public void SetFixtureFilterToggleActive(bool active)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public void SetSortDropDownAction(Action action)
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetSortOrderAction(Action action)
    {
        if (x20 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B3:
        if (x0 == 0) goto B6;
        CallIndirect(x9);
        // cmp w21, w8
        if (ArmCondition.LT) goto B3;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetTabAction(Action<UIPartsLeftTabListCellBase.ViewData, UIPartsLeftTabListCellBase.ViewData> onSelectTab)
    {
        TailCall(Unresolved);
    }

    public override void Setup(ContentListType[] tabGroupTypes, Action<ContentListBase, object, int> selectContent, bool isCalcColumnCount = true, Action onSelectNull, Action onSelectGenreTab)
    {
        Mysekai.ContentList.InventoryContentListSelector.SetupFixtureFilterToggle(/* … */);
        Mysekai.ContentList.ContentListSelector.Setup(/* … */);
        TailCall(Sekai.Mysekai.ContentList.ContentListSelector.SetTabCellHorizontalFitUnconstrained);
    }

    private void SetupFixtureFilterToggle()
    {
        // Generated implementations: 3, 240 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B13;
        // cmp w8, #0
        CallIndirect(x9);
        return;

    B13:
        UnresolvedCall();
    }

    public void UpdateView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();

    B20:
        if (x10 == 0) goto B16;
        if (x8 == 0) goto B22;
        // cmp w11, w9
        if (ArmCondition.LO) goto B7;
        goto B19;

    B22:
        // cmp w11, w9
        if (ArmCondition.HS) goto B19;

    B7:
        if (x0 == 0) goto B23;
        // cmp w14, w13
        if (ArmCondition.LO) goto B23;
        // cmp x13, x12
        if (ArmCondition.EQ) goto B17;

    B23:
        if (x8 == 0) goto B24;

    B24:
        // cmp w8, w9
        if (ArmCondition.HS) goto B19;
        if (x0 == 0) goto B16;
        // cmp w10, w9
        if (ArmCondition.LO) goto B16;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B18;

    B16:
        return;

    B17:

    B18:
        TailJumpIndirect(x2);

    B19:
        UnresolvedCall();
    }

    public Action<bool, bool> get_CanRecycleAction()
    {
        return Result();
    }

    public Action<bool> get_OnFixtureFilterChange()
    {
        return Result();
    }

    public void set_CanRecycleAction(Action<bool, bool> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnFixtureFilterChange(Action<bool> value)
    {
        TailCall(Unresolved);
    }

}
