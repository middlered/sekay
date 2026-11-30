// Sekai.Menu.Data.InventoryItemDataBase.Setting
namespace Sekai.Menu.Data;

class InventoryItemDataBase.Setting
{
    public Setting(UserResource userResource, ResourceType resourceType, string itemName, int amount, string description, InventoryItemDataBase.Setting.ExtensionSetting extensions, long checkTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<MasterMaterialModel>(/* … */);
        if (x21 == 0) goto B13;
        _ = MasterMaterialModel.IsExist;
        // cmp w0, #0
        UnresolvedCall();
        if (x0 == 0) goto B11;
        _ = MasterMaterialModel.CanUse;
        if (x0 == 0) goto B12;
        _ = MasterMaterialModel.ChangeFlavorTextAt;
        // cmp x20, #1
        if (ArmCondition.LT) goto B12;
        // cmp x21, #1
        if (ArmCondition.LT) goto B12;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TimeUtility.IsPassedTime(/* … */);
        goto B12;

    B11:

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

}
