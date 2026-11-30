// Sekai.ApiData.MasterMysekaiConvertItemObtainMysekaiBlueprint
namespace Sekai.ApiData;

class MasterMysekaiConvertItemObtainMysekaiBlueprint
{
    public MasterMysekaiConvertItemObtainMysekaiBlueprint()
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

    public MysekaiConvertItemObtainMysekaiBlueprintType get_ObtainMysekaiBlueprintType()
    {
        return Result();
    }

    private void set_ObtainMysekaiBlueprintType(MysekaiConvertItemObtainMysekaiBlueprintType value)
    {
        return;
    }

}
