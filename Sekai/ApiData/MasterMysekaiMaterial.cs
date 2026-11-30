// Sekai.ApiData.MasterMysekaiMaterial
namespace Sekai.ApiData;

class MasterMysekaiMaterial
{
    public MasterMysekaiMaterial()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public MysekaiMaterialRarityType get_MysekaiMaterialRarityType()
    {
        return Result();
    }

    public MysekaiMaterialType get_MysekaiMaterialType()
    {
        return Result();
    }

    private void set_MysekaiMaterialRarityType(MysekaiMaterialRarityType value)
    {
        return;
    }

    private void set_MysekaiMaterialType(MysekaiMaterialType value)
    {
        return;
    }

}
