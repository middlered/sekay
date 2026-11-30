// Sekai.StreamingLive.TicketShop.StreamingLiveTicketShopUtility
namespace Sekai.StreamingLive.TicketShop;

class StreamingLiveTicketShopUtility
{
    private static bool AlreadyGetFirstPurchaseBonus(MasterVirtualShopItem item)
    {
        // Generated implementations: 3, 204 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B21;
        if (w8 == 0) goto B10;
        if (x21 != 0) goto B14;
        goto B11;

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x21 != 0) goto B20;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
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
        // cmp w0, #7
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B2;
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.GetUserOwnResourceCount(/* … */);
        // cmp w0, w19
        return Result();

    B2:
        return Result();
    }

    public static ExchangeButtonView.ViewModel CreateExchangeButtonViewModel(LiveTicketExchangeService liveTicketExchangeService, MasterVirtualShopItem shopItem, MasterDataReference master)
    {
        // Generated implementations: 2, 124 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.GetRequiredCost(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        if (x8 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UserDataManager.GetVirtualLiveShop(/* … */);
        if (x0 == 0) goto B28;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x27 == 0) goto B28;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.IsSoldOut(/* … */);
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        if (w8 == 0) goto B26;
        if (x8 == 0) goto B28;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        TimeUtility.IsWithinCurrentTime(/* … */);
        goto B29;

    B26:

    B29:
        // cmp w26, #7
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<StreamingLive.ExchangeButtonView.ViewModel>(/* … */);
        return Result();

    B28:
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
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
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
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B32;
        goto B33;

    B31:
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
        if ((w9 & (1UL << 0)) != 0) goto B85;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B86;
        goto B87;

    B85:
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
        if ((w9 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B7;
        goto B8;

    B6:
        if ((w9 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        if (w8 == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        if (w8 == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        if (w8 == 0) goto B30;
        goto B35;

    B30:
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        if (w8 == 0) goto B34;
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
        // Generated implementations: 1, 36 bytes total.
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
        if (ArmCondition.EQ) goto B9;
        // cmp w19, #6
        if (ArmCondition.EQ) goto B11;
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
        return Result();

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        TailCall(Sekai.UserDataManager.get_CurrentTotalJewel);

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
        // Async MoveNext: 1268 bytes, 81 blocks, 35 conditional branches.
        // Async call: Sekai.StreamingLive.LobbyMultiplayController.get_Instance x1
        // Async call: Sekai.SuperVirtualLive.LobbyControllerBase.TitleExit x1
        // Async call: Sekai.SuperVirtualLive.MultiplayControllerBase.ExitRoom x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1280 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static bool IsHavingAndNotDuplication(ResourceType resourceType, int resourceId)
    {
        // Generated implementations: 5, 384 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B17;
        // cmp w8, #8
        if (ArmCondition.HI) goto B7;
        TailJumpIndirect(x10);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>);

    B7:
        return Result();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B16:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B17:
        UnresolvedCall();
    }

    private static bool IsPremiumSet(MasterVirtualShopItem shopItem)
    {
        if (x0 == 0) goto B2;
        // cmp w8, #7
        return Result();

    B2:
        UnresolvedCall();
    }

    private static bool IsSoldOut(MasterVirtualShopItem shopItem)
    {
        // Generated implementations: 1, 48 bytes total.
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

    B6:
        // cmp w22, w8
        if (ArmCondition.GE) goto B19;

    B7:
        if (x21 == 0) goto B21;
        if (x0 == 0) goto B21;
        _ = UserResource.ResourceType;
        if (x8 == 0) goto B21;
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.IsHavingAndNotDuplication(/* … */);
        if (w0 == 0) goto B6;
        UnresolvedCall();
        goto B6;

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
        // Generated implementations: 1, 60 bytes total.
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
        if (x22 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B8;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.StreamingLiveShopConfirmDuplicationDialog.Setup);

    B8:
        UnresolvedCall();
    }

    private static void ShowExchangeConfirmDialog(LiveTicketExchangeService service, MasterDataReference dataReference, MasterVirtualShopItem item, StreamingLiveTicketExchangeConfirmDialog.ViewData[] viewDatas)
    {
        // Generated implementations: 1, 588 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.GetRequiredCost(/* … */);
        // cmp w0, #7
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B5;
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.GetUserOwnResourceCount(/* … */);
        // cmp w0, w22
        // tst w8, #1

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B20;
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
        goto B14;

    B13:

    B14:
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.GetRequiredCost(/* … */);
        // cmp w0, #7
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B17;
        StreamingLive.TicketShop.StreamingLiveTicketShopUtility.GetUserOwnResourceCount(/* … */);
        // cmp w0, w26
        if (x8 != 0) goto B18;
        goto B20;

    B17:
        if (x8 == 0) goto B20;

    B18:
        if (x21 == 0) goto B20;
        StreamingLiveTicketExchangeConfirmDialog.Setup(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private static void ShowPurchaseErrorDialog()
    {
        // Generated implementations: 1, 148 bytes total.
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
        // Generated implementations: 1, 104 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B7;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private static bool TryGetOverflowTicket(MasterVirtualShopItem virtualShopItem, MasterDataReference dataReference, out MasterStreamingLiveTicket ticketMaster)
    {
        // Generated implementations: 3, 132 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        CallConstructor<System.Object>(/* … */);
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
        if ((w9 & (1UL << 0)) != 0) goto B70;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B71;
        goto B72;

    B70:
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
        goto B116;
        goto B116;
        goto B116;
        goto B116;
        goto B116;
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
        goto B116;
        goto B116;
        goto B116;
        goto B116;
        goto B116;
        goto B116;
        goto B116;
        goto B116;
        goto B116;

    B116:
        // cmp w1, #1
        if (ArmCondition.NE) goto B120;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B53;
        goto B60;

    B120:
        UnresolvedCall();

    B121:
        UnresolvedCall();
        UnresolvedCall();
    }

}
