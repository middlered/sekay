// Sekai.StampSettingSortDropdown
namespace Sekai;

class StampSettingSortDropdown
{
    public StampSettingSortDropdown()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(StampUtility.StampSortMode defaultSortKey, Action<StampUtility.StampSortMode> onCallback)
    {
        // Generated implementations: 3, 588 bytes total.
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
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B18;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        _ = StampSettingSortDropdown.SortWordDictionary;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x1 != 0) goto B23;
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B18;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        _ = StampSettingSortDropdown.SortWordDictionary;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x21 == 0) goto B18;
        TMPro.TMP_Dropdown.set_value(/* … */);
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B18;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B18:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    private static Dictionary<StampUtility.StampSortMode, string> get_SortWordDictionary()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        return Result();

    B6:
        UnresolvedCall();
    }

}
