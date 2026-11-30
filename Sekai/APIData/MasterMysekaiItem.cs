// Sekai.ApiData.MasterMysekaiItem
namespace Sekai.ApiData;

class MasterMysekaiItem
{
    public MasterMysekaiItem()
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

    public MysekaiItemType get_MysekaiItemType()
    {
        return Result();
    }

    private void set_MysekaiItemType(MysekaiItemType value)
    {
        return;
    }

}
