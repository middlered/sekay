// Sekai.GachaItemExchangeCell.ViewData
namespace Sekai;

class GachaItemExchangeCell.ViewData
{
    public ViewData(MasterGachaCeilExchangeSummary masterGachaCeilExchangeSummary, MasterGachaCeilExchange masterGachaCeilExchange, int remainingNum, ResourceBoxDetail itemData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B4;
        System.String.op_Equality(/* … */);
        System.String.op_Equality(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public ViewData(MasterGachaCeilExchangeSummary masterGachaCeilExchangeSummary, MasterGachaCeilExchange masterGachaCeilExchange, int remainingNum, ResourceBoxDetail itemData, MasterCard masterCard, bool hasAnotherCutIn, bool availableAnotherCutIn, bool hasAvatarAccessory, bool availableAvatarAccessory, bool hasStamp, bool availableStamp, bool hasCustomProfileResource, bool hasMysekaiFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B4;
        System.String.op_Equality(/* … */);
        System.String.op_Equality(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get_AvailableAnotherCutIn()
    {
        return Result();
    }

    public bool get_AvailableAvatarAccessory()
    {
        return Result();
    }

    public bool get_AvailableCostume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        _ = GachaItemExchangeCell.ViewData.Costume3DList;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B4:
        return Result();

    B5:
        _ = GachaItemExchangeCell.ViewData.HasCostume;
        return Result();
    }

    public bool get_AvailableStamp()
    {
        return Result();
    }

    private List<MasterCardCostume3D> get_Costume3DList()
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        MasterDataManager.GetMasterCardCostume3DList(/* … */);
        if (w8 == 0) goto B8;
        if (x21 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B12:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B13:
        return Result();

    B14:
        UnresolvedCall();
    }

    public bool get_HasAnotherCutIn()
    {
        return Result();
    }

    public bool get_HasAvatarAccessory()
    {
        return Result();
    }

    public bool get_HasBonus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        _ = GachaItemExchangeCell.ViewData.Costume3DList;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B13;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B13:
        return Result();

    B14:
        return Result();
    }

    public bool get_HasCard()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        UserDataManager.GetCard(/* … */);
        // cmp x0, #0
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public bool get_HasCostume()
    {
        // Generated implementations: 1, 128 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B16:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;

    B3:
        _ = GachaItemExchangeCell.ViewData.Costume3DList;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B17:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;

    B7:
        return Result();

    B8:
        _ = GachaItemExchangeCell.ViewData.Costume3DList;
        if (w8 == 0) goto B11;
        if (x20 != 0) goto B15;
        goto B12;

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public bool get_HasCostumeMasterCard()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        _ = GachaItemExchangeCell.ViewData.Costume3DList;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        return Result();
    }

    public bool get_HasCustomProfileResource()
    {
        return Result();
    }

    public bool get_HasMysekaiFixture()
    {
        return Result();
    }

    public bool get_HasStamp()
    {
        return Result();
    }

    public bool get_IsCard()
    {
        return Result();
    }

    public bool get_IsMaterial()
    {
        return Result();
    }

    public bool get_IsSoldOut()
    {
        // cmp w8, #0
        if (ArmCondition.LE) goto B2;
        return Result();

    B2:
        if (x8 == 0) goto B8;
        // cmp w8, #0
        return Result();

    B8:
        UnresolvedCall();
    }

    public MasterGachaCeilExchange get_MasterGachaCeilExchange()
    {
        return Result();
    }

    public MasterGachaCeilExchangeSummary get_MasterGachaCeilExchangeSummary()
    {
        return Result();
    }

    public int get_RemainingNum()
    {
        return Result();
    }

    private void set_IsCard(bool value)
    {
        return;
    }

    private void set_IsMaterial(bool value)
    {
        return;
    }

}
