// Sekai.VirtualShop.VirtualShopItemCell.ViewData
namespace Sekai.VirtualShop;

class VirtualShopItemCell.ViewData
{
    public ViewData(UserVirtualShopItem user, MasterVirtualShopItem master)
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

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B13;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B13;
        if (x22 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B10:
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();
        // cmp x24, x8
        if (ArmCondition.LT) goto B10;

    B12:
        return Result();

    B13:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B25;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B23;

    B16:
        if (w8 == 0) goto B24;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TailCall(CP.LogUtility.LogError);

    B22:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B23:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B24:
        UnresolvedCall();
        goto B17;

    B25:
        UnresolvedCall();
    }

    public bool get_IsCostPaidJewel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool get_IsNew()
    {
        return Result();
    }

    public bool get_IsSoldOut()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B4;
        TailCall(System.String.op_Equality);

    B4:
        UnresolvedCall();
    }

    public MasterVirtualShopItem get_MasterVirtualShopItem()
    {
        return Result();
    }

    public List<UserResource> get_Resources()
    {
        return Result();
    }

    public UserVirtualShopItem get_UserVirtualShopItem()
    {
        return Result();
    }

    public void set_IsNew(bool value)
    {
        return;
    }

    private void set_MasterVirtualShopItem(MasterVirtualShopItem value)
    {
        TailCall(Unresolved);
    }

    private void set_Resources(List<UserResource> value)
    {
        TailCall(Unresolved);
    }

    private void set_UserVirtualShopItem(UserVirtualShopItem value)
    {
        TailCall(Unresolved);
    }

}
