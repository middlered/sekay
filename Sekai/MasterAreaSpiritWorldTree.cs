// Sekai.MasterAreaSpiritWorldTree
namespace Sekai;

class MasterAreaSpiritWorldTree
{
    public MasterAreaSpiritWorldTree()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public WorldTreeType get_TreeType()
    {
        return Result();
    }

    private void set_TreeType(WorldTreeType value)
    {
        return;
    }

}
