// Sekai.RecollectionGachaWishListViewData
namespace Sekai;

class RecollectionGachaWishListViewData
{
    public RecollectionGachaWishListViewData(MasterGachaDetail detail, bool isSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterCard(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterSkill(/* … */);
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B25;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (w0 == 0) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B25;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x22 == 0) goto B25;
        MasterDataManager.GetMasterSkill(/* … */);
        if (x0 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        if (w8 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B26;
        goto B19;

    B16:
        UnresolvedCall();
        if (x0 == 0) goto B25;
        if (w8 == 0) goto B26;

    B19:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        MasterDataManager.GetMasterCardSupply(/* … */);
        if (x0 == 0) goto B25;
        _ = ApiData.MasterCardSupply.CardSupplyType;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UserDataManager.GetCard(/* … */);
        // cmp x0, #0
        return Result();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    public bool get_IsObtained()
    {
        return Result();
    }

    public bool get_IsSelected()
    {
        return Result();
    }

    public bool get_IsSelecting()
    {
        return Result();
    }

    public void set_IsSelected(bool value)
    {
        return;
    }

    public void set_IsSelecting(bool value)
    {
        return;
    }

}
