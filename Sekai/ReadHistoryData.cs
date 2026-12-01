// Sekai.ReadHistoryData
namespace Sekai;

class ReadHistoryData
{
    public ReadHistoryData()
    {
        TailCall(System.Object..ctor);
    }

    public static void DeleteCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    private void Initialize()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (x8 == 0) goto B16;

    B2:
        if (x8 == 0) goto B17;

    B3:
        if (x8 == 0) goto B18;

    B4:
        if (x8 == 0) goto B19;

    B5:
        if (x8 == 0) goto B20;

    B6:
        if (x8 == 0) goto B21;

    B7:
        if (x8 == 0) goto B22;

    B8:
        if (x8 == 0) goto B23;

    B9:
        if (x8 == 0) goto B24;

    B10:
        if (x8 == 0) goto B25;

    B11:
        if (x8 == 0) goto B26;

    B12:
        if (x8 == 0) goto B27;

    B13:
        if (x8 == 0) goto B29;

    B14:
        return;

    B15:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B2;

    B16:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B3;

    B17:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B4;

    B18:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B5;

    B19:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B6;

    B20:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B7;

    B21:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B8;

    B22:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B9;

    B23:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B10;

    B24:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B11;

    B25:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B12;

    B26:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B13;

    B27:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B30;
        UnresolvedCall();
        if (x8 != 0) goto B14;

    B29:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B30:
        UnresolvedCall();
    }

    public static ReadHistoryData LoadFromStorage()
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
        if (x19 != 0) goto B10;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);

    B10:
        UnresolvedCall();
        if (x0 == 0) goto B9;

    B8:
        ReadHistoryData.Initialize(/* … */);
        return Result();

    B9:
        UnresolvedCall();
    }

    public static void SaveToStorage(ReadHistoryData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        PersistentDataUtility.Save<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public HashSet<int> get_AvatarAccessoryIds()
    {
        return Result();
    }

    public HashSet<int> get_AvatarCoordinateIds()
    {
        return Result();
    }

    public HashSet<int> get_AvatarCostumeIds()
    {
        return Result();
    }

    public HashSet<int> get_AvatarMotionIds()
    {
        return Result();
    }

    public HashSet<int> get_BillingShopItemIds()
    {
        return Result();
    }

    public CharacterRankBadgeSetting get_CharacterRankBadge()
    {
        return Result();
    }

    public HashSet<int> get_Costume3dShopItemGroupIds()
    {
        return Result();
    }

    public HashSet<int> get_LiveMissionPeriodId()
    {
        return Result();
    }

    public int get_MemberExchangeItemCount()
    {
        return Result();
    }

    public HashSet<int> get_NewsIds()
    {
        return Result();
    }

    public HashSet<int> get_PaidVirtualLiveShopItemIds()
    {
        return Result();
    }

    public HashSet<int> get_PenlightIds()
    {
        return Result();
    }

    public HashSet<int> get_ShopItemIds()
    {
        return Result();
    }

    public int get_TicketExchangeItemCount()
    {
        return Result();
    }

    public HashSet<int> get_VirtualShopItemIds()
    {
        return Result();
    }

    public void set_AvatarAccessoryIds(HashSet<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_AvatarCoordinateIds(HashSet<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_AvatarCostumeIds(HashSet<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_AvatarMotionIds(HashSet<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_BillingShopItemIds(HashSet<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_CharacterRankBadge(CharacterRankBadgeSetting value)
    {
        TailCall(Unresolved);
    }

    public void set_Costume3dShopItemGroupIds(HashSet<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_LiveMissionPeriodId(HashSet<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_MemberExchangeItemCount(int value)
    {
        return;
    }

    public void set_NewsIds(HashSet<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_PaidVirtualLiveShopItemIds(HashSet<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_PenlightIds(HashSet<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_ShopItemIds(HashSet<int> value)
    {
        TailCall(Unresolved);
    }

    public void set_TicketExchangeItemCount(int value)
    {
        return;
    }

    public void set_VirtualShopItemIds(HashSet<int> value)
    {
        TailCall(Unresolved);
    }

}
