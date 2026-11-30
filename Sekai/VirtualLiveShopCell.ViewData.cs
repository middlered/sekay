// Sekai.VirtualLiveShopCell.ViewData
namespace Sekai;

class VirtualLiveShopCell.ViewData
{
    protected ViewData(UserVirtualShopItem user, MasterVirtualShopItem master)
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

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B35;
        System.String.op_Equality(/* … */);
        if (x21 == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B16;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B16;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B29;
        if (x8 == 0) goto B35;
        if (x9 == 0) goto B31;
        if (w9 == 0) goto B36;
        if (x8 == 0) goto B35;
        goto B24;

    B16:
        if (x8 == 0) goto B35;
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (w8 == 0) goto B26;

    B21:
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B22:
        if (w8 == 0) goto B28;

    B23:
        CP.LogUtility.LogError(/* … */);

    B24:
        CallIndirect(x9);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        TailCall(Unresolved);

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B28:
        UnresolvedCall();
        goto B23;

    B29:
        if (x8 == 0) goto B35;
        System.Int32.ToString(/* … */);
        goto B33;

    B31:
        if (x8 == 0) goto B35;
        System.Int32.ToString(/* … */);

    B33:
        System.String.Concat(/* … */);
        if (x8 != 0) goto B19;
        goto B18;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
    }

    public bool get_IsCostPaidJewel()
    {
        return Result();
    }

    public bool get_IsNew()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    public bool get_IsSoldOut()
    {
        return Result();
    }

    public MasterVirtualShopItem get_MasterVirtualShopItem()
    {
        return Result();
    }

    public int get_ResourceId()
    {
        return Result();
    }

    public UserResource get_UserResource()
    {
        return Result();
    }

    public UserVirtualShopItem get_UserVirtualShopItem()
    {
        return Result();
    }

    public void set_IsCostPaidJewel(bool value)
    {
        return;
    }

    public void set_IsNew(bool value)
    {
        return;
    }

    public void set_IsSelected(bool value)
    {
        return;
    }

    public void set_IsSoldOut(bool value)
    {
        return;
    }

    private void set_MasterVirtualShopItem(MasterVirtualShopItem value)
    {
        TailCall(Unresolved);
    }

    private void set_ResourceId(int value)
    {
        return;
    }

    private void set_UserResource(UserResource value)
    {
        TailCall(Unresolved);
    }

    private void set_UserVirtualShopItem(UserVirtualShopItem value)
    {
        TailCall(Unresolved);
    }

}
