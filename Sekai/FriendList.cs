// Sekai.FriendList
namespace Sekai;

class FriendList
{
    public FriendList()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Finalize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B29;
        UnresolvedCall();
        goto B6;

    B25:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        if (x0 == 0) goto B31;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        return;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize(int maxFriendCount, List<FriendViewData> viewData, bool resetContentPosition)
    {
        // Generated implementations: 1, 532 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B6;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.AddListener(/* … */);
        TailCall(Sekai.FriendList.Refresh);

    B6:
        UnresolvedCall();
    }

    private void OnChangeFavoriteStatus(int dataIndex, bool isFavorite)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnOpenProfile(int dataIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void Refresh(List<FriendViewData> viewData, bool resetScrollContentPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B19;
        UnresolvedCall();
        if (x23 == 0) goto B19;
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B6:
        if (w8 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B9:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B20;
        UnresolvedCall();
        if (x22 == 0) goto B19;
        UI.CustomTextMesh.SetWordingText(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        FixedSizeReuseScroller.Refresh(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B19;
        // cmp w20, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.GameObject.gameObject;
        if (x0 == 0) goto B19;
        // cmp w20, #1
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetEnableAllItems(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        goto B4;

    B18:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UnityEvent get_OnChangeSortType()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public UIPartsSortOrder get_SortOrder()
    {
        return Result();
    }

    public UIPartsSortFilterButton get_sortButton()
    {
        return Result();
    }

}
