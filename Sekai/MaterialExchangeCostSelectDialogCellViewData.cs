// Sekai.MaterialExchangeCostSelectDialogCellViewData
namespace Sekai;

class MaterialExchangeCostSelectDialogCellViewData
{
    public MaterialExchangeCostSelectDialogCellViewData(MasterMaterialExchangeCost cost)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B6;
        _ = ApiData.MasterMaterialExchangeCost.ResourceType;
        Utility.UserDataUtility.GetHaveQuantity(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        _ = ApiData.MasterMaterialExchangeCost.ResourceType;
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B6;
        System.String.ToLower(/* … */);
        if (x22 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, w21
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool get_IsSelectable()
    {
        return Result();
    }

    public UserResource get_UserResource()
    {
        return Result();
    }

}
