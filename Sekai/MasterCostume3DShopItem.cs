// Sekai.MasterCostume3DShopItem
namespace Sekai;

class MasterCostume3DShopItem
{
    public MasterCostume3DShopItem()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if (x8 == 0) goto B5;
        System.String.Intern(/* … */);
        TailCall(Unresolved);

    B5:
        TailCall(Unresolved);
    }

    public void OnBeforeSerialize()
    {
        return;
    }

}
