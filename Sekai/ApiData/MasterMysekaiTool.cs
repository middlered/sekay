// Sekai.ApiData.MasterMysekaiTool
namespace Sekai.ApiData;

class MasterMysekaiTool
{
    public MasterMysekaiTool()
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

    public MysekaiToolType get_MysekaiToolType()
    {
        return Result();
    }

    private void set_MysekaiToolType(MysekaiToolType value)
    {
        return;
    }

}
