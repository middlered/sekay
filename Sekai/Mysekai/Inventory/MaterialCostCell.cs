// Sekai.Mysekai.Inventory.MaterialCostCell
namespace Sekai.Mysekai.Inventory;

class MaterialCostCell
{
    public MaterialCostCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(UserResource resource, int needQuantity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B17;
        CallIndirect(x9);
        if (x20 == 0) goto B17;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B17;
        CallIndirect(x9);
        // cmp w9, w10
        if (ArmCondition.GE) goto B9;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        goto B12;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:

    B12:
        if (x21 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        UIPartsItemThumbnail.Setup(/* … */);
        if (x0 == 0) goto B17;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B17;
        UIPartsItemThumbnail.set_Interactable(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public void SetupCommonCharacterMaterial()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x0 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B17;

    B6:
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (w8 == 0) goto B11;
        if (w8 == 0) goto B12;

    B9:
        AssetBundleNames.GetMysekaiMaterialThumbnail(/* … */);
        if (x20 != 0) goto B13;
        goto B17;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B12:
        UnresolvedCall();
        AssetBundleNames.GetMysekaiMaterialThumbnail(/* … */);
        if (x20 == 0) goto B17;

    B13:
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        UIPartsThumbnail.set_VisibleInnerText(/* … */);
        if (x0 == 0) goto B17;
        UIPartsItemThumbnail.set_VisibleMask(/* … */);
        if (x0 == 0) goto B17;
        TailCall(Sekai.UIPartsItemThumbnail.set_Interactable);

    B17:
        UnresolvedCall();
    }

}
