// Sekai.CardListSortDropdown
namespace Sekai;

class CardListSortDropdown
{
    public CardListSortDropdown()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UI.CardListFilterSortSettingData>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetInteractable(bool interactable)
    {
        if (x0 == 0) goto B3;
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomDropdown.SetDisabledLook);

    B3:
        UnresolvedCall();
    }

    public void Setup(CardList.FilterUnit filterUnit, CardList.FilterAttribute filterAttribute, CardList.FilterEpisode filterEpisode, CardRarityFilterType[] filterRarity, SkillFilterType[] filterSkill, CardList.SortKey sortKey, int[] unCheckedCharacterIds, Action<CardList.SortKey> onCallback, bool shouldShowEventSupportBonus = false, CardList.FilterCostumeType[] costumes, CardList.FilterAnotherCutIn anotherCutIn = (CardList.FilterAnotherCutIn)0, CardList.FilterMemorial memorial = (CardList.FilterMemorial)0, CardList.SortKey[] allowedSortKeys)
    {
        // Generated implementations: 6, 1836 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B40;
        if (x0 == 0) goto B40;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if (x21 != 0) goto B12;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        EnumUtility.GetValues<__Il2CppFullySharedGenericStructType>(/* … */);

    B12:
        if (x22 == 0) goto B40;
        UnresolvedCall();
        _ = EventUtility.ExistsDisplayableEvent;
        _ = CardListSortDropdown.SortWordDictionary;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B18;
        if (x22 == 0) goto B19;

    B15:
        if (w8 == 0) goto B43;

    B42:
        if (x2 != 0) goto B45;
        goto B23;

    B18:
        UnresolvedCall();
        if (x22 != 0) goto B15;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B42;

    B43:
        UnresolvedCall();
        if (x2 != 0) goto B45;

    B23:
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B40;
        TMPro.TMP_Dropdown.ClearOptions(/* … */);
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        if (x1 != 0) goto B48;
        if (w9 != 0) goto B47;
        UnresolvedCall();

    B47:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B48:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B40;
        TMPro.TMP_Dropdown.AddOptions(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindIndex(/* … */);
        if (x22 == 0) goto B40;
        TMPro.TMP_Dropdown.set_value(/* … */);
        if (x21 == 0) goto B40;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B40;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B40:
        UnresolvedCall();
    }

    public CardListFilterSortSettingData get_SettingResult()
    {
        return Result();
    }

    private static Dictionary<CardList.SortKey, string> get_SortWordDictionary()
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

}
