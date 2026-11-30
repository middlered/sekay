// Sekai.Menu.Data.InventoryItemDataBase
namespace Sekai.Menu.Data;

class InventoryItemDataBase
{
    protected InventoryItemDataBase()
    {
        TailCall(System.Object..ctor);
    }

    protected void AddData(UserResource userResource, ResourceType resourceType, int amount, string itemName, string description, InventoryItemDataBase.Setting.ExtensionSetting extensionSetting, long checkTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x26 == 0) goto B9;
        System.String.Replace(/* … */);
        if (x25 != 0) goto B7;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);

    B7:
        UnresolvedCall();
        CallConstructor<Menu.Data.InventoryItemDataBase.Setting>(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    protected InventoryItemDataBase.Setting.ExtensionSetting CreateExtensionSetting(string description, bool isEffect = false, bool showsZoomIcon = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        return Result();
    }

}
