// Sekai.ApiData.MasterMysekaiMaterialTab
namespace Sekai.ApiData;

class MasterMysekaiMaterialTab
{
    public MasterMysekaiMaterialTab()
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

    public MysekaiMaterialType get_MysekaiMaterialType()
    {
        return Result();
    }

    private void set_MysekaiMaterialType(MysekaiMaterialType value)
    {
        return;
    }

}
