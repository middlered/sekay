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
        if (x0 == 0) goto B2;
        System.String.Intern(/* … */);
        TailCall(Unresolved);

    B2:
        TailCall(Unresolved);
    }

    public void OnBeforeSerialize()
    {
        return;
    }

}
