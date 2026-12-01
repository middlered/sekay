// Sekai.Mysekai.Inventory.MaterialCostList.MaterialCostModel
namespace Sekai.Mysekai.Inventory;

class MaterialCostList.MaterialCostModel
{
    private MaterialCostModel(int mysekaiMaterialId, int quantity, bool isCanvasMaterial, int originalId)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public static MaterialCostList.MaterialCostModel FromMaterialCost(MasterMysekaiBlueprintMysekaiMaterialCost cost)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (w8 == 0) goto B5;
        goto B6;

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        // cmp w22, w25
        CallConstructor<System.Object>(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public static MaterialCostList.MaterialCostModel FromTermCost(MasterMysekaiBlueprintTermMysekaiMaterialCost cost)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public MasterMysekaiBlueprintMysekaiMaterialCost ToMaterialCost()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ApiData.MasterMysekaiBlueprintMysekaiMaterialCost>(/* … */);
        if (x20 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool get_IsCanvasMaterial()
    {
        return Result();
    }

    public int get_MysekaiMaterialId()
    {
        return Result();
    }

    public int get_Quantity()
    {
        return Result();
    }

}
