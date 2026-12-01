// Sekai.Mysekai.ContentList.ContentListSortDropDown
namespace Sekai.Mysekai.ContentList;

class ContentListSortDropDown
{
    public ContentListSortDropDown()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void Initialize(ContentListType contentListType, Action<SortType, SortOrderBy> onChangeSortData, SortType[] specifySortTypes)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B7;
        Mysekai.ContentList.ContentSortFilterConfig.Load(/* … */);
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        UIPartsSortOrder.Setup(/* … */);
        Mysekai.ContentList.ContentListSortDropDown.UpdateSortOrderByDisplay(/* … */);
        TailCall(Sekai.Mysekai.ContentList.ContentListSortDropDown.SetSortDropDown);

    B7:
        UnresolvedCall();
    }

    private void OnChangeSortData()
    {
        if (x8 == 0) goto B4;
        if (x9 == 0) goto B5;
        if (x9 == 0) goto B5;
        CallIndirect(x9);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void OnClickSortOrderBy()
    {
        if (x0 == 0) goto B23;
        Mysekai.ContentList.ContentSortFilterConfig.Load(/* … */);
        if (x20 == 0) goto B23;
        if (x8 == 0) goto B23;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B10;
        if (w9 != 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        goto B15;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;

    B15:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        ApplicationLocalSettings.SaveToStorage(/* … */);

    B16:
        Mysekai.ContentList.ContentListSortDropDown.UpdateSortOrderByDisplay(/* … */);
        if (x8 == 0) goto B20;
        if (x9 == 0) goto B23;
        if (x9 == 0) goto B23;
        CallIndirect(x9);

    B20:
        if (x8 == 0) goto B22;
        CallIndirect(x9);

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private void OnSortDropDownValueChanged(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        SoundManager.PlaySEOneShot(/* … */);
        if (x0 == 0) goto B19;
        Mysekai.ContentList.ContentSortFilterConfig.Load(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B19;
        if (x20 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        ApplicationLocalSettings.SaveToStorage(/* … */);
        if (x8 == 0) goto B16;
        if (x9 == 0) goto B19;
        if (x9 == 0) goto B19;
        CallIndirect(x9);

    B16:
        if (x8 == 0) goto B18;
        CallIndirect(x9);

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    public void SetDecideSe(string name)
    {
        TailCall(Unresolved);
    }

    public void SetDropDownAction(Action action)
    {
        TailCall(Unresolved);
    }

    private void SetSortDropDown(SortType[] specifySortTypes)
    {
        // Generated implementations: 3, 644 bytes total.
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = Mysekai.ContentList.ContentListSortDropDown.SortWordDictionary;
        if (x20 == 0) goto B82;

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B70;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryAdd(/* … */);

    B8:
        if (x20 == 0) goto B70;
        if (x23 == 0) goto B20;
        // cmp w8, #1
        if (x22 == 0) goto B22;
        if (ArmCondition.LT) goto B61;

    B13:
        if (x0 == 0) goto B70;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.LT) goto B13;
        goto B61;

    B82:
        // cmp w8, #0xb
        if (ArmCondition.LE) goto B86;
        // cmp w8, #0xc
        if (ArmCondition.EQ) goto B35;
        // cmp w8, #0xd
        if (ArmCondition.EQ) goto B38;
        // cmp w8, #0xf
        if (ArmCondition.NE) goto B88;

    B18:
        if (x22 == 0) goto B70;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B37;

    B20:
        // cmp w8, #1
        if (ArmCondition.GE) goto B70;
        goto B61;

    B86:
        // cmp w8, #0xa
        if (ArmCondition.EQ) goto B96;
        // cmp w8, #0xb
        if (ArmCondition.EQ) goto B18;

    B88:
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        if (x1 != 0) goto B93;
        if (w9 != 0) goto B92;
        UnresolvedCall();

    B92:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B93:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B43;
        goto B45;

    B22:
        if (ArmCondition.LT) goto B61;
        if (x0 == 0) goto B70;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();

    B35:
        if (x22 == 0) goto B70;

    B37:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B42;

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B70;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B42;

    B96:
        if (x22 == 0) goto B70;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B42:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if (w8 == 0) goto B45;

    B43:
        if (x23 != 0) goto B49;
        goto B46;

    B45:
        UnresolvedCall();
        if (x23 != 0) goto B49;

    B46:
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B49:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B70;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B70;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B52:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B100;
        if ((w9 & (1UL << 0)) != 0) goto B99;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B57;
        goto B58;

    B99:
        if ((w9 & (1UL << 0)) != 0) goto B58;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B71;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B52;

    B100:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B61:
        if (x0 == 0) goto B70;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        if (x0 == 0) goto B70;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B70;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x20 == 0) goto B70;
        TMPro.TMP_Dropdown.SetValueWithoutNotify(/* … */);
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B70;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B70;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        return;

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 != 0) goto B77;
        goto B3;

    B77:
        UnresolvedCall();

    B78:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetSortOrderAction(Action action)
    {
        TailCall(Unresolved);
    }

    private void UpdateSortOrderByDisplay()
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Sekai.UIPartsSortOrder.Setup);

    B6:
        UnresolvedCall();
    }

    public SortOrderBy get_SortOrderBy()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public SortType get_SortType()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    private static Dictionary<SortType, string> get_SortWordDictionary()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        WordingManager.Get(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    private Action get__sortDropDownAction()
    {
        return Result();
    }

    private Action get__sortOrderAction()
    {
        return Result();
    }

    private void set__sortDropDownAction(Action value)
    {
        TailCall(Unresolved);
    }

    private void set__sortOrderAction(Action value)
    {
        TailCall(Unresolved);
    }

}
