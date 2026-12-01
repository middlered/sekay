// Sekai.GachaWishList
namespace Sekai;

class GachaWishList
{
    public GachaWishList()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize(List<MasterGachaDetail> details, List<MasterGachaDetail> userDetails, Action<object> onClickCell, Action<object> onLongPressCell)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x25 == 0) goto B24;
        if (x0 == 0) goto B25;
        UserDataManager.GetCard(/* … */);
        if (x24 == 0) goto B22;
        // cmp x0, #0
        if (x22 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;
        UnresolvedCall();
        goto B4;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B27;
        UnresolvedCall();
        if (x22 == 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UIPartsFilterButton.Setup(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        GachaWishList.UpdateListView(/* … */);
        return;

    B21:
        UnresolvedCall();
        goto B26;

    B22:
        UnresolvedCall();
        goto B26;

    B23:
        UnresolvedCall();
        goto B26;

    B24:
        UnresolvedCall();
        goto B26;

    B25:
        UnresolvedCall();

    B26:

    B27:
        UnresolvedCall();
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;
        goto B44;

    B44:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B17;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnClickFilterButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B15;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B15:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B13;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B13;
        CharaTicketItemFilterDialog.SettingData.Copy(/* … */);
        if (x19 == 0) goto B13;
        TailCall(Sekai.CharaTicketItemFilterDialog.Setup);

    B13:
        UnresolvedCall();
    }

    private void OnClickFilterDialogOk()
    {
        if (x8 == 0) goto B4;
        UnresolvedCall();
        if (x0 == 0) goto B4;
        _ = CharaTicketItemFilterDialog.SettingData.IsFiltered;
        if (x20 == 0) goto B4;
        UIPartsFilterButton.set_Filter(/* … */);
        TailCall(Sekai.GachaWishList.UpdateListView);

    B4:
        UnresolvedCall();
    }

    private void OnInstantiateCell(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        GachaWishListCell.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    public void Reset()
    {
        // Generated implementations: 1, 184 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B22;
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (w8 == 0) goto B17;
        if (x20 == 0) goto B18;

    B15:
        if (x19 == 0) goto B21;

    B16:
        UI.ListView.OnExcuteAllCell(/* … */);
        return;

    B17:
        UnresolvedCall();
        if (x20 != 0) goto B15;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B16;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetCanSelectStatus(bool canSelect)
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x19 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B17;
        UI.ListView.OnExcuteAllCell(/* … */);
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B16;
        goto B6;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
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
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetSelectedSymbol(int detailId, bool isSelected)
    {
        // Generated implementations: 1, 180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x20 == 0) goto B21;
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (x9 == 0) goto B19;
        // cmp w9, w10
        if (ArmCondition.NE) goto B5;
        goto B5;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B21;
        UI.ListView.OnExcuteAllCell(/* … */);
        return;

    B18:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();

    B20:

    B21:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateListView()
    {
        // Generated implementations: 2, 156 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (x20 != 0) goto B6;
        goto B19;

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 == 0) goto B19;

    B6:
        UI.ListView.SetContentPosition(/* … */);
        if (x8 != 0) goto B8;
        UnresolvedCall();
        CallConstructor<CharaTicketItemFilterDialog.SettingData>(/* … */);
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x21 != 0) goto B14;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UI.ListView.CreateViewItem(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        // cmp w8, #0
        TailCall(UnityEngine.GameObject.SetActive);

    B19:
        UnresolvedCall();
    }

    public List<GachaWishListCell.ViewData> get_DataList()
    {
        return Result();
    }

}
