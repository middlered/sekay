// Sekai.StreamingLive.TicketShop.MasterDataReference
namespace Sekai.StreamingLive.TicketShop;

class MasterDataReference
{
    public MasterDataReference()
    {
        TailCall(System.Object..ctor);
    }

    public bool Refresh()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = VirtualLiveUtility.CurrentVirtualLiveId;
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = VirtualLiveUtility.CurrentVirtualLiveId;
        if (w0 == 0) goto B3;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        UnresolvedCall();
        if (x1 == 0) goto B16;
        StreamingLive.TicketShop.MasterDataReference.TryGetMasterVirtualShop(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        StreamingLive.TicketShop.MasterDataReference.TryGetMasterVirtualShopItems(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        StreamingLive.TicketShop.MasterDataReference.TryGetMasterResourceBoxes(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        StreamingLive.TicketShop.MasterDataReference.TryGetMasterResourceBoxDetail(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        StreamingLive.TicketShop.MasterDataReference.TryGetMasterStreamingLiveTickets(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        return Result();

    B16:
        UnresolvedCall();
        goto B22;

    B17:
        UnresolvedCall();
        goto B22;

    B18:
        if (x8 == 0) goto B40;
        UnresolvedCall();
        goto B22;

    B20:
        if (x8 == 0) goto B40;
        UnresolvedCall();

    B22:
        System.String.Format(/* … */);
        if (x8 == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B24:
        if (w8 == 0) goto B32;

    B25:
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        if (w8 != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B31:
        UnresolvedCall();
        if (w8 != 0) goto B25;

    B32:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B34:
        if (x8 == 0) goto B40;
        UnresolvedCall();
        goto B38;

    B36:
        if (x8 == 0) goto B40;
        UnresolvedCall();

    B38:
        System.String.Format(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B29;
        goto B28;

    B40:
        UnresolvedCall();
    }

    private bool TryGetMasterResourceBoxDetail(List<MasterResourceBox> resourceBoxes, out List<ResourceBoxDetail> resourceBoxDetails)
    {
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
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
        if (x8 == 0) goto B16;
        if (x1 == 0) goto B14;
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B4;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();
        goto B18;

    B17:
        UnresolvedCall();

    B18:

    B19:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B26;
        goto B15;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool TryGetMasterResourceBoxes(List<MasterVirtualShopItem> shopItems, out List<MasterResourceBox> resourceBoxes)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B17;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x1 == 0) goto B15;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        goto B4;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();
        goto B20;

    B18:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();

    B20:

    B21:
        UnresolvedCall();
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B36;
        goto B16;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool TryGetMasterStreamingLiveTickets(List<ResourceBoxDetail> resourceBoxesDetails, out List<MasterStreamingLiveTicket> streamingLiveTickets)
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B18;
        // cmp w8, #0x1d
        if (ArmCondition.NE) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetStreamingLiveTicket(/* … */);
        if (x1 == 0) goto B16;
        if (x0 == 0) goto B20;
        UnresolvedCall();
        goto B4;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return Result();

    B18:
        UnresolvedCall();
        goto B21;

    B19:
        UnresolvedCall();
        goto B21;

    B20:
        UnresolvedCall();

    B21:

    B22:
        UnresolvedCall();
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B37;
        goto B17;

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool TryGetMasterVirtualLive(int virtualLiveId, out MasterVirtualLive virtualLive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterVirtualLive(/* … */);
        UnresolvedCall();
        // cmp x8, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    private bool TryGetMasterVirtualShop(MasterVirtualLive virtualLive, out MasterVirtualShop virtualShop)
    {
        // Generated implementations: 2, 188 bytes total.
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
        if (x21 == 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        _ = MasterDataManager.VirtualBoothShops;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B16;
        if (x22 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterVirtualShopList(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B12;
        goto B20;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterVirtualShop(/* … */);
        UnresolvedCall();
        // cmp x8, #0

    B20:
        return Result();

    B16:
        UnresolvedCall();
    }

    private bool TryGetMasterVirtualShopItems(MasterVirtualShop virtualShop, out List<MasterVirtualShopItem> virtualShopItems)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterVirtualShopItems(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp x8, #0
        return Result();

    B11:
        UnresolvedCall();
    }

    public IReadOnlyList<ResourceBoxDetail> get_MasterResourceBoxDetails()
    {
        return Result();
    }

    public IReadOnlyList<MasterResourceBox> get_MasterResourceBoxes()
    {
        return Result();
    }

    public IReadOnlyList<MasterStreamingLiveTicket> get_MasterStreamingLiveTickets()
    {
        return Result();
    }

    public MasterVirtualLive get_MasterVirtualLive()
    {
        return Result();
    }

    public MasterVirtualShop get_MasterVirtualShop()
    {
        return Result();
    }

    public IReadOnlyList<MasterVirtualShopItem> get_MasterVirtualShopItemsSortedBySeq()
    {
        return Result();
    }

}
