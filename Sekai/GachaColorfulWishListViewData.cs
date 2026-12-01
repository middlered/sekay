// Sekai.GachaColorfulWishListViewData
namespace Sekai;

class GachaColorfulWishListViewData
{
    public GachaColorfulWishListViewData(MasterGachaDetail master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B6;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterCard(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public GachaColorfulWishListViewData(MasterGachaDetail master, bool isSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterCard(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterCardSupply(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B12;
        UserDataManager.GetCard(/* … */);
        // cmp x0, #0
        // cmp w8, #3
        if (ArmCondition.HI) goto B10;
        goto B11;

    B10:

    B11:
        // cmp x0, #0
        return Result();

    B12:
        UnresolvedCall();
    }

    private int GetWishTypeSortKey(GachaDetailWishType wishType)
    {
        // cmp w8, #3
        if (ArmCondition.HI) goto B2;
        return Result();

    B2:
        return Result();
    }

    public MasterCardSupply get_CardSupply()
    {
        return Result();
    }

    public GachaDetailWishType get_FlameType()
    {
        return Result();
    }

    public bool get_IsLocked()
    {
        // cmp w8, #4
        return Result();
    }

    public bool get_IsObtained()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    public MasterCard get_MasterCard()
    {
        return Result();
    }

    public MasterGachaDetail get_MasterGachaDetail()
    {
        return Result();
    }

    public int get_Seq()
    {
        return Result();
    }

    public void set_FlameType(GachaDetailWishType value)
    {
        return;
    }

    public void set_IsObtained(bool value)
    {
        return;
    }

    public void set_IsSelected(bool value)
    {
        return;
    }

}
