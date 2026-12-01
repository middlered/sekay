// Sekai.StreamingLive.TicketShop.StreamingLiveTicketShopUtility
namespace Sekai.StreamingLive.TicketShop;

class StreamingLiveTicketShopUtility
{
    private static bool AlreadyGetFirstPurchaseBonus(MasterVirtualShopItem item)
    {
        // Generated implementations: 3, 200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B32;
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

    B32:
        UnresolvedCall();
        CallConstructor<StreamingLive.TicketShop.StreamingLiveTicketShopUtility.<>c__DisplayClass3_0>(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B23;
        if (x1 != 0) goto B25;
        goto B11;

    B23:
        UnresolvedCall();
        if (x1 != 0) goto B25;

    B11:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        if (x20 != 0) goto B20;
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B21:
        UnresolvedCall();
    }

    private static bool CanExchange(MasterVirtualShopItem item)
    {
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.GetRequiredCost(/* … */);
        // cmp w0, #1
        // ccmp w0, #6, #4, ne
        // ccmp x0, #7, #4, ne
        if (ArmCondition.NE) goto B2;
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.GetUserOwnResourceCount(/* … */);
        // cmp w0, w19
        return Result();

    B2:
        return Result();
    }

    public static ExchangeButtonView.ViewModel CreateExchangeButtonViewModel(LiveTicketExchangeService liveTicketExchangeService, MasterVirtualShopItem shopItem, MasterDataReference master)
    {
        // Generated implementations: 2, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B42;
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

    B42:
        UnresolvedCall();
        CallConstructor<StreamingLive.TicketShop.StreamingLiveTicketShopUtility.<>c__DisplayClass0_0>(/* … */);
        if (x19 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.GetRequiredCost(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        UserDataManager.GetVirtualLiveShop(/* … */);
        if (x0 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x27 == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B33;

    B32:
        if ((w9 & (1UL << 0)) != 0) goto B33;

    B14:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B24;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.IsSoldOut(/* … */);
        if (x26 == 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if (x8 == 0) goto B24;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        TimeUtility.IsWithinCurrentTime(/* … */);
        goto B39;

    B26:

    B39:
        // cmp w25, #7
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B24:
        UnresolvedCall();
    }

    private static StreamingLiveTicketExchangeConfirmDialog.ViewData[] CreateUserResources(MasterVirtualShopItem item, IReadOnlyList<ResourceBoxDetail> resourceBoxDetails)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B97;
        if (x0 == 0) goto B97;
        MasterDataManager.GetVirtualShopItemFirstPurchaseBonus(/* … */);
        if (w8 == 0) goto B37;
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.AlreadyGetFirstPurchaseBonus(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        if (x22 == 0) goto B37;
        if (w8 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B97;
        MasterDataManager.GetMasterResourceBox(/* … */);
        Utility.ResourceBoxUtility.GetResources(/* … */);
        if (x0 == 0) goto B97;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B19;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B159;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B159:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<StreamingLiveTicketExchangeConfirmDialog.ViewData>(/* … */);
        UnresolvedCall();
        goto B12;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B105;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:

    B22:
        if (w8 == 0) goto B37;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B97;
        MasterDataManager.GetMasterResourceBox(/* … */);
        Utility.ResourceBoxUtility.GetResources(/* … */);
        if (x0 == 0) goto B97;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B34;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B160;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B160:
        if ((w9 & (1UL << 0)) != 0) goto B33;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<StreamingLiveTicketExchangeConfirmDialog.ViewData>(/* … */);
        UnresolvedCall();
        goto B27;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B107;

    B35:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B36:

    B37:
        if (x21 == 0) goto B97;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);
        if (x0 == 0) goto B93;
        goto B47;

    B46:
        if (x21 == 0) goto B93;

    B47:
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B65;
        if (x21 == 0) goto B95;
        if (x9 == 0) goto B59;

    B57:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B60;
        if (ArmCondition.NE) goto B57;

    B59:
        UnresolvedCall();
        goto B61;

    B60:

    B61:
        CallIndirect(x8);
        if (x0 == 0) goto B94;
        // cmp w8, w9
        if (ArmCondition.NE) goto B46;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        CallConstructor<StreamingLiveTicketExchangeConfirmDialog.ViewData>(/* … */);
        if (x19 == 0) goto B96;
        UnresolvedCall();
        goto B46;

    B65:
        if (x22 == 0) goto B73;

    B66:
        if (x9 == 0) goto B70;

    B68:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B71;
        if (ArmCondition.NE) goto B68;

    B70:
        UnresolvedCall();
        goto B72;

    B71:

    B72:
        CallIndirect(x8);

    B73:
        if (x21 != 0) goto B98;
        // cmp w23, #0xa
        if (ArmCondition.EQ) goto B76;
        if (w23 != 0) goto B92;

    B76:
        if (w8 == 0) goto B90;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B97;
        MasterDataManager.GetMasterResourceBox(/* … */);
        Utility.ResourceBoxUtility.GetResources(/* … */);
        if (x0 == 0) goto B97;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B88;

    B81:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B89;
        if ((w9 & (1UL << 0)) != 0) goto B161;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B86;
        goto B87;

    B161:
        if ((w9 & (1UL << 0)) != 0) goto B87;

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<StreamingLiveTicketExchangeConfirmDialog.ViewData>(/* … */);
        UnresolvedCall();
        goto B81;

    B88:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B99;

    B89:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B90:
        if (x19 == 0) goto B97;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);

    B92:
        return Result();

    B93:
        UnresolvedCall();
        goto B117;

    B94:
        UnresolvedCall();
        goto B117;

    B95:
        UnresolvedCall();
        goto B117;

    B96:
        UnresolvedCall();
        goto B117;

    B97:
        UnresolvedCall();

    B98:
        UnresolvedCall();

    B99:
        if ((w9 & (1UL << 0)) != 0) goto B101;
        UnresolvedCall();
        goto B102;

    B101:

    B102:
        if ((w9 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();

    B104:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<StreamingLiveTicketExchangeConfirmDialog.ViewData>(/* … */);
        UnresolvedCall();
        goto B117;

    B105:
        if ((w9 & (1UL << 0)) != 0) goto B109;
        UnresolvedCall();
        goto B110;

    B107:
        if ((w9 & (1UL << 0)) != 0) goto B113;
        UnresolvedCall();
        goto B114;

    B109:

    B110:
        if ((w9 & (1UL << 0)) != 0) goto B112;
        UnresolvedCall();

    B112:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<StreamingLiveTicketExchangeConfirmDialog.ViewData>(/* … */);
        UnresolvedCall();
        goto B117;

    B113:

    B114:
        if ((w9 & (1UL << 0)) != 0) goto B116;
        UnresolvedCall();

    B116:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<StreamingLiveTicketExchangeConfirmDialog.ViewData>(/* … */);
        UnresolvedCall();

    B117:
        goto B134;
        goto B138;
        goto B144;
        goto B134;
        goto B138;
        goto B144;
        goto B134;
        goto B138;
        goto B134;
        goto B138;
        goto B144;
        goto B144;
        goto B134;
        goto B138;
        goto B134;
        goto B138;
        goto B144;

    B134:
        // cmp w1, #1
        if (ArmCondition.NE) goto B137;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B36;
        UnresolvedCall();

    B137:
        UnresolvedCall();
        goto B158;

    B138:
        // cmp w1, #1
        if (ArmCondition.NE) goto B141;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B21;
        UnresolvedCall();

    B141:
        UnresolvedCall();
        goto B158;
        goto B154;
        goto B144;

    B144:
        // cmp w1, #1
        if (ArmCondition.NE) goto B147;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B90;
        UnresolvedCall();

    B147:
        UnresolvedCall();
        goto B158;
        goto B154;
        goto B154;
        goto B154;
        goto B154;
        goto B154;
        goto B154;

    B154:
        // cmp w1, #1
        if (ArmCondition.NE) goto B157;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B66;
        goto B73;

    B157:
        UnresolvedCall();

    B158:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void ExecuteExchangeItem(LiveTicketExchangeService service, MasterVirtualShopItem item)
    {
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.GetRequiredCost(/* … */);
        if (x20 == 0) goto B3;
        if (x19 == 0) goto B3;
        TailCall(Sekai.StreamingLive.TicketShop.LiveTicketExchangeService.ExecuteTicketExchangeAPI);

    B3:
        UnresolvedCall();
    }

    private static StreamingLiveTicketExchangeConfirmDialog.ViewData[] GetDuplicationVirtualShopItems(MasterVirtualShopItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B6;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B6;
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.CreateUserResources(/* … */);
        TailCall(Sekai.StreamingLive.TicketShop.StreamingLiveTicketShopUtility.NarrowDownDuplicationResources);

    B6:
        UnresolvedCall();
    }

    private static ValueTuple<int, ResourceType> GetRequiredCost(MasterVirtualShopItem shopItem)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B36;
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B30;
        goto B35;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B34;
        goto B35;

    B34:

    B35:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B36:
        UnresolvedCall();
    }

    private static int GetTotalScheduleCount(int virtualLiveId)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterVirtualLiveSchedules(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
    }

    private static int GetTotalTicketQuantity(int ticketId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        UserDataManager.GetUserStreamingLiveTicket(/* … */);
        if (x0 == 0) goto B5;

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private static int GetUserOwnResourceCount(ResourceType resourceType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #7
        if (ArmCondition.EQ) goto B26;
        // cmp w19, #6
        if (ArmCondition.EQ) goto B9;
        // cmp w19, #1
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B25;
        return Result();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        TailCall(Sekai.UserDataManager.get_CurrentTotalJewel);

    B26:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        return Result();

    B13:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B15:
        if (w8 == 0) goto B23;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B25:
        UnresolvedCall();
    }

    private static Nullable<int> GetUserPaidOwnResourceCount(ResourceType resourceType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #6
        if (ArmCondition.NE) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private static UniTask GoToTitleScene()
    {
        // Async MoveNext: 1216 bytes, 77 blocks, 31 conditional branches.
        // Async call: Sekai.StreamingLive.LobbyMultiplayController.get_Instance x1
        // Async call: Sekai.SuperVirtualLive.LobbyControllerBase.TitleExit x1
        // Async call: Sekai.SuperVirtualLive.MultiplayControllerBase.ExitRoom x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1228 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static bool IsHavingAndNotDuplication(ResourceType resourceType, int resourceId)
    {
        // Generated implementations: 5, 364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B27;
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

    B27:
        UnresolvedCall();
        CallConstructor<StreamingLive.TicketShop.StreamingLiveTicketShopUtility.<>c__DisplayClass9_0>(/* … */);
        if (x19 == 0) goto B17;
        // cmp w20, #0x12
        if (ArmCondition.LE) goto B22;
        // cmp w20, #0x13
        if (ArmCondition.EQ) goto B12;
        // cmp w20, #0x17
        if (ArmCondition.EQ) goto B14;
        // cmp w20, #0x18
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B16;

    B22:
        // cmp w20, #0x10
        if (ArmCondition.EQ) goto B24;
        // cmp w20, #0x12
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B16;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B16;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B16:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B24:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B7:
        return Result();

    B17:
        UnresolvedCall();
    }

    private static bool IsPremiumSet(MasterVirtualShopItem shopItem)
    {
        if (x0 == 0) goto B5;
        // cmp w8, #7
        return Result();

    B5:
        UnresolvedCall();
    }

    private static bool IsSoldOut(MasterVirtualShopItem shopItem)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<StreamingLive.TicketShop.StreamingLiveTicketShopUtility.<>c__DisplayClass1_0>(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x20 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B12;
        goto B13;

    B11:
        return Result();

    B12:

    B13:
        System.String.op_Equality(/* … */);
        return Result();

    B14:
        UnresolvedCall();
    }

    private static StreamingLiveTicketExchangeConfirmDialog.ViewData[] NarrowDownDuplicationResources(StreamingLiveTicketExchangeConfirmDialog.ViewData[] viewDataList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B21;
        // cmp w8, #1
        if (x20 == 0) goto B12;
        if (ArmCondition.LT) goto B20;
        goto B7;

    B24:
        // cmp w23, w8
        if (ArmCondition.GE) goto B19;

    B7:
        if (x21 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = UserResource.ResourceType;
        if (x8 == 0) goto B21;
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.IsHavingAndNotDuplication(/* … */);
        if (w0 == 0) goto B24;
        UnresolvedCall();
        goto B24;

    B12:
        if (ArmCondition.LT) goto B21;

    B14:
        if (x23 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = UserResource.ResourceType;
        if (x8 == 0) goto B21;
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.IsHavingAndNotDuplication(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        // cmp w21, w8
        if (ArmCondition.LT) goto B14;

    B19:
        if (x20 == 0) goto B21;

    B20:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B21:
        UnresolvedCall();
    }

    private static void ShowConfirmDuplicationDialog(LiveTicketExchangeService service, MasterVirtualShopItem item, StreamingLiveTicketExchangeConfirmDialog.ViewData[] duplicationResources)
    {
        // Generated implementations: 1, 16 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<StreamingLive.TicketShop.StreamingLiveTicketShopUtility.<>c__DisplayClass10_0>(/* … */);
        if (x22 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.StreamingLiveShopConfirmDuplicationDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private static void ShowExchangeConfirmDialog(LiveTicketExchangeService service, MasterDataReference dataReference, MasterVirtualShopItem item, StreamingLiveTicketExchangeConfirmDialog.ViewData[] viewDatas)
    {
        // Generated implementations: 1, 544 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B32;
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

    B32:
        UnresolvedCall();
        CallConstructor<StreamingLive.TicketShop.StreamingLiveTicketShopUtility.<>c__DisplayClass4_0>(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.GetRequiredCost(/* … */);
        // cmp w0, #1
        // ccmp w0, #6, #4, ne
        if (ArmCondition.NE) goto B26;

    B22:
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.GetUserOwnResourceCount(/* … */);
        // cmp w0, w22

    B5:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x24 == 0) goto B20;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.GetRequiredCost(/* … */);
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.GetUserOwnResourceCount(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        // cmp w8, #6
        if (ArmCondition.NE) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B24;

    B13:

    B24:
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.GetRequiredCost(/* … */);
        // cmp w0, #1
        // ccmp w0, #6, #4, ne
        if (ArmCondition.NE) goto B28;

    B25:
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.GetUserOwnResourceCount(/* … */);
        // cmp w0, w26
        if (x8 == 0) goto B20;

    B18:
        if (x21 == 0) goto B20;
        StreamingLiveTicketExchangeConfirmDialog.Setup(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B26:
        // cmp x0, #7
        if (ArmCondition.EQ) goto B22;
        goto B5;

    B28:
        // cmp x0, #7
        if (ArmCondition.EQ) goto B25;
        if (x8 != 0) goto B18;

    B20:
        UnresolvedCall();
    }

    private static void ShowPurchaseErrorDialog()
    {
        // Generated implementations: 1, 28 bytes total.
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
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        return;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    private static void ShowWillTicketOverflowConfirmDialog(LiveTicketExchangeService service, MasterVirtualShopItem item)
    {
        // Generated implementations: 1, 84 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<StreamingLive.TicketShop.StreamingLiveTicketShopUtility.<>c__DisplayClass5_0>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private static bool TryGetOverflowTicket(MasterVirtualShopItem virtualShopItem, MasterDataReference dataReference, out MasterStreamingLiveTicket ticketMaster)
    {
        // Generated implementations: 3, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B130;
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

    B130:
        UnresolvedCall();
        CallConstructor<StreamingLive.TicketShop.StreamingLiveTicketShopUtility.<>c__DisplayClass18_0>(/* … */);
        if (x22 == 0) goto B90;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B90;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x22 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B90;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if (x0 == 0) goto B81;
        goto B22;

    B19:
        if (w8 == 0) goto B51;

    B20:
        CP.LogUtility.LogError(/* … */);

    B21:
        if (x22 == 0) goto B81;

    B22:
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B52;
        UnresolvedCall();
        CallConstructor<StreamingLive.TicketShop.StreamingLiveTicketShopUtility.<>c__DisplayClass18_1>(/* … */);
        if (x23 == 0) goto B83;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);
        if (x22 == 0) goto B82;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B41;
        if (x8 == 0) goto B85;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B84;
        UnresolvedCall();
        goto B21;

    B41:
        if (x8 == 0) goto B86;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B46;
        goto B47;

    B45:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        goto B19;

    B51:
        UnresolvedCall();
        goto B20;

    B52:
        if (x22 == 0) goto B60;

    B53:
        if (x9 == 0) goto B57;

    B55:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B58;
        if (ArmCondition.NE) goto B55;

    B57:
        UnresolvedCall();
        goto B59;

    B58:

    B59:
        CallIndirect(x8);

    B60:
        if (x21 != 0) goto B91;
        // cmp w19, #6
        if (ArmCondition.EQ) goto B63;
        if (w19 != 0) goto B80;

    B63:
        if (x20 == 0) goto B90;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B66;

    B65:
        // cmp w23, w8
        if (ArmCondition.LT) goto B78;

    B66:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B79;
        if ((w9 & (1UL << 0)) != 0) goto B122;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B71;
        goto B72;

    B122:
        if ((w9 & (1UL << 0)) != 0) goto B72;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B87;
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.GetTotalScheduleCount(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B75;
        UnresolvedCall();

    B75:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B88;
        UserDataManager.GetUserStreamingLiveTicket(/* … */);
        if (x0 != 0) goto B65;
        // cmp w23, w8
        if (ArmCondition.GE) goto B66;

    B78:
        UnresolvedCall();

    B79:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B80:
        return Result();

    B81:
        UnresolvedCall();
        goto B89;

    B82:
        UnresolvedCall();
        goto B89;

    B83:
        UnresolvedCall();
        goto B89;

    B84:
        UnresolvedCall();
        goto B89;

    B85:
        UnresolvedCall();
        goto B89;

    B86:
        UnresolvedCall();
        goto B89;

    B87:
        UnresolvedCall();
        goto B89;

    B88:
        UnresolvedCall();

    B89:

    B90:
        UnresolvedCall();

    B91:
        UnresolvedCall();
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B102;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B102;

    B102:
        // cmp w1, #1
        if (ArmCondition.NE) goto B106;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B105;
        goto B80;

    B105:
        UnresolvedCall();

    B106:
        UnresolvedCall();
        goto B121;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;

    B123:
        // cmp w1, #1
        if (ArmCondition.NE) goto B125;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B53;
        goto B60;

    B125:
        UnresolvedCall();

    B121:
        UnresolvedCall();
        UnresolvedCall();
    }

}
