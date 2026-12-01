// Sekai.VirtualLiveShopCell.BoostItemViewData
namespace Sekai;

class VirtualLiveShopCell.BoostItemViewData
{
    public BoostItemViewData(UserVirtualShopItem user, MasterVirtualShopItem master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B33:
        CallConstructor<VirtualLiveShopCell.ViewData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        MasterDataManager.GetMasterBoostItem(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B27;
        if (w8 == 0) goto B26;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B26;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B26;
        UnresolvedCall();
        if (x19 == 0) goto B27;
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B26;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B26;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // cmp w8, #5
        if (ArmCondition.LS) goto B26;
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.LS) goto B26;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    public BoostItemViewData(VirtualShopItemCell.ViewData data)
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
        if (x19 == 0) goto B28;
        CallConstructor<VirtualLiveShopCell.ViewData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterBoostItem(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B6;
        return Result();

    B6:
        UnresolvedCall();
        if (x0 == 0) goto B28;
        if (w8 == 0) goto B29;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B29;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B29;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B29;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B29;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        System.Int32.ToString(/* … */);
        // cmp w8, #5
        if (ArmCondition.LS) goto B29;
        UnresolvedCall();
        // cmp w8, #6
        if (ArmCondition.LS) goto B29;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B18:
        if (w8 == 0) goto B26;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
    }

    public override string GetName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public override string GetResourceType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public MasterBoostItem get_MasterData()
    {
        return Result();
    }

    public void set_MasterData(MasterBoostItem value)
    {
        TailCall(Unresolved);
    }

}
