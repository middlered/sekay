// Sekai.DeckCardOrderLocalSettings
namespace Sekai;

class DeckCardOrderLocalSettings
{
    public DeckCardOrderLocalSettings()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void ClearAllDeckCardOrders()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);

    B4:
        return;
    }

    public static void DeleteCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Unresolved);
    }

    public List<int> GetDeckCardOrder(int deckId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public List<DeckCardOrderEntry> GetEnhancedDeckCardOrder(int deckId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public int GetSetOrderByCardIndex(int deckId, int cardIndex)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B4;
        DeckCardOrderLocalSettings.GetEnhancedDeckCardOrder(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w9, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public Dictionary<int, int> GetSetOrderMapByCardIndices(int deckId, IEnumerable<int> cardIndices)
    {
        // Generated implementations: 1, 16 bytes total.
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
        DeckCardOrderLocalSettings.GetEnhancedDeckCardOrder(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B45;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B40;
        goto B12;

    B11:
        if (x21 == 0) goto B40;

    B12:
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B42;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x21 == 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #0
        if (ArmCondition.LE) goto B11;
        if (x19 == 0) goto B43;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B11;

    B30:
        if (x21 == 0) goto B38;

    B31:
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);

    B38:
        if (x20 != 0) goto B46;
        return Result();

    B40:
        UnresolvedCall();
        goto B44;

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B31;
        goto B38;

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Initialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x8 == 0) goto B5;

    B2:
        if (x8 == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);
    }

    public static DeckCardOrderLocalSettings LoadFromStorage()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 != 0) goto B8;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        PersistentDataUtility.Load<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 != 0) goto B7;
        UnresolvedCall();
        CallConstructor<DeckCardOrderLocalSettings>(/* … */);

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B9;

    B8:
        DeckCardOrderLocalSettings.Initialize(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public void RemoveDeckCardOrder(int deckId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);

    B4:
        return;
    }

    private void RotateSetOrderValues(int deckId, List<DeckCardOrderEntry> existingEntries)
    {
        // Generated implementations: 1, 8 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x22 != 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B8:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B11:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B11;

    B12:
        DeckCardOrderLocalSettings.SetEnhancedDeckCardOrder(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public static void SaveToStorage(DeckCardOrderLocalSettings data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.PersistentDataUtility.Save<__Il2CppFullySharedGenericType>);

    B3:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.PersistentDataUtility.Save<__Il2CppFullySharedGenericType>);
    }

    public void SetDeckCardOrder(int deckId, List<int> cardIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void SetDeckCardOrderFromMemberData(int deckId, CardDeckCutOutViewDataBase[] memberData, int eventId)
    {
        // Generated implementations: 4, 32 bytes total.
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
        // cmp w21, #1
        if (ArmCondition.LT) goto B72;
        if (x19 == 0) goto B72;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        DeckCardOrderLocalSettings.GetEnhancedDeckCardOrder(/* … */);
        if (x0 == 0) goto B70;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        if (w8 == 0) goto B9;
        if (x25 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x25 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, w8
        if (ArmCondition.LT) goto B15;
        DeckCardOrderLocalSettings.RotateSetOrderValues(/* … */);
        DeckCardOrderLocalSettings.GetEnhancedDeckCardOrder(/* … */);

    B15:
        if (w8 == 0) goto B20;
        if (x25 == 0) goto B21;

    B17:
        if (w8 == 0) goto B24;

    B18:
        if (x26 != 0) goto B28;
        goto B25;

    B20:
        UnresolvedCall();
        if (x25 != 0) goto B17;

    B21:
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B24:
        UnresolvedCall();
        if (x26 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B70;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;
        if (w8 == 0) goto B35;
        if (x26 != 0) goto B39;
        goto B36;

    B33:
        // cmp w8, #1
        if (ArmCondition.GE) goto B40;
        goto B71;

    B35:
        UnresolvedCall();
        if (x26 != 0) goto B39;

    B36:
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B39:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B71;

    B40:
        if (x25 == 0) goto B53;
        if (x23 == 0) goto B61;
        goto B45;

    B43:
        UnresolvedCall();

    B44:
        // cmp x26, w8, sxtw
        if (ArmCondition.GE) goto B71;

    B45:
        if (x9 == 0) goto B44;
        // cmp w9, #1
        if (ArmCondition.LT) goto B44;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp x26, x8
        if (ArmCondition.HS) goto B73;
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        MasterDataManager.GetEventBonusRate(/* … */);
        // fcmp s0, #0.0
        // cmp x26, x9
        if (ArmCondition.HS) goto B73;
        if (x9 != 0) goto B43;
        goto B70;

    B53:
        if (x9 == 0) goto B55;
        // cmp w9, #0
        if (ArmCondition.GT) goto B70;

    B55:
        // cmp x9, x8, lsl #32
        if (ArmCondition.GT) goto B71;
        goto B58;

    B57:
        // cmp x10, x8
        if (ArmCondition.GE) goto B71;

    B58:
        if (x10 == 0) goto B57;
        // cmp w10, #0
        if (ArmCondition.LE) goto B57;
        goto B70;

    B61:
        goto B63;

    B62:
        // cmp x20, x8
        if (ArmCondition.GE) goto B71;

    B63:
        if (x10 == 0) goto B62;
        // cmp w10, #1
        if (ArmCondition.LT) goto B62;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w20, w8
        if (ArmCondition.HS) goto B73;
        if (x8 == 0) goto B70;
        if (x0 == 0) goto B70;
        MasterDataManager.GetEventBonusRate(/* … */);
        // cmp w20, w8
        if (ArmCondition.HS) goto B73;

    B70:
        UnresolvedCall();

    B71:
        DeckCardOrderLocalSettings.SetEnhancedDeckCardOrder(/* … */);

    B72:
        return;

    B73:
        UnresolvedCall();
    }

    public void SetEnhancedDeckCardOrder(int deckId, List<DeckCardOrderEntry> cardEntries)
    {
        // Generated implementations: 1, 8 bytes total.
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
        if (x22 != 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x22 == 0) goto B13;
        if (w8 == 0) goto B14;

    B7:
        if (x21 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B13:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B14:
        UnresolvedCall();
        goto B7;

    B15:
        UnresolvedCall();
    }

    public Dictionary<int, List<int>> get_DeckCardOrders()
    {
        return Result();
    }

    public Dictionary<int, List<DeckCardOrderEntry>> get_EnhancedDeckCardOrders()
    {
        return Result();
    }

    public int get_LastEditedDeckId()
    {
        return Result();
    }

    public void set_DeckCardOrders(Dictionary<int, List<int>> value)
    {
        TailCall(Unresolved);
    }

    public void set_EnhancedDeckCardOrders(Dictionary<int, List<DeckCardOrderEntry>> value)
    {
        TailCall(Unresolved);
    }

    public void set_LastEditedDeckId(int value)
    {
        return;
    }

}
