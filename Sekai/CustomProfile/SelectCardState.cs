// Sekai.CustomProfile.SelectCardState
namespace Sekai.CustomProfile;

class SelectCardState
{
    public SelectCardState(CustomProfileSelectMemberSubWindow owner, FixedSizeReuseScroller scrollView)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    private SelectContentInfo BuildData(UserCard card, CardMemberType type, bool specialTraining, bool showDetail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CP.BinarySerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        CallConstructor<CustomProfile.SelectContentInfo>(/* … */);
        return Result();
    }

    public void OnEnter()
    {
        // Generated implementations: 2, 352 bytes total.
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

    B2:
        if (x0 == 0) goto B42;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B42;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B42;
        _ = CustomProfile.CustomProfileSelectMemberSubWindow.RarityFilter;
        if (x0 == 0) goto B42;
        _ = CustomProfile.CustomProfileSelectMemberSubWindow.CharacterIdFilter;
        if (x0 == 0) goto B42;
        _ = CustomProfile.CustomProfileSelectMemberSubWindow.SortType;
        if (x0 == 0) goto B42;
        _ = CustomProfile.CustomProfileSelectMemberSubWindow.SortOrderBy;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        CustomProfile.CustomProfileUtility.GetSelectableUserCards(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B42;
        if (w8 == 0) goto B16;
        if (x21 == 0) goto B17;

    B14:
        if (x20 != 0) goto B20;
        goto B42;

    B16:
        UnresolvedCall();
        if (x21 != 0) goto B14;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B42;

    B20:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x0 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;
        goto B24;

    B23:
        // cmp w22, w8
        if (ArmCondition.GE) goto B33;

    B24:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B26;
        // cmp w12, w11
        if (ArmCondition.HS) goto B31;

    B26:
        if (w8 != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;
        if (x0 == 0) goto B42;
        UnresolvedCall();
        goto B23;

    B31:
        // cmp x10, x9
        if (w8 != 0) goto B28;
        goto B27;

    B33:
        if (x8 == 0) goto B42;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B42;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (x8 == 0) goto B42;
        if (x0 == 0) goto B42;
        // cmp w8, #1
        CustomProfile.CustomProfileSelectMemberSubWindow.set_ActiveEmpty(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B42;
        UnresolvedCall();
        if (x0 == 0) goto B42;
        CustomProfile.CustomProfileSelectMemberSubWindow.SetActiveSortOptions(/* … */);
        return;

    B42:
        UnresolvedCall();
    }

    public void OnExit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B31;
        CustomProfile.CustomProfileSelectMemberSubWindow.SetActiveSortOptions(/* … */);
        if (x8 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B30;
        UnresolvedCall();
        goto B6;

    B19:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x22 == 0) goto B31;
        UnresolvedCall();
        if (w0 == 0) goto B26;
        // cmp w2, #1
        if (ArmCondition.LT) goto B27;
        System.Array.Clear(/* … */);
        goto B27;

    B26:

    B27:
        UnresolvedCall();
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnSelectedCard(UserCard selectedCard, bool afterSpecialTraining)
    {
        // Generated implementations: 1, 108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(Sekai.CustomProfile.CustomProfileUtility.OpenSelectMemberCardTypeDialog);

    B7:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        return;
    }

    private void OnUpdateItem(int dataIndex, int itemIndex, GameObject instance)
    {
        // Generated implementations: 1, 228 bytes total.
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
        if (x21 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x22 == 0) goto B16;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B16;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);

    B11:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B16;
        CustomProfile.MemberCardButton.Refresh(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

}
