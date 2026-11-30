// Sekai.ApiData.MasterMysekaiGateSkin
namespace Sekai.ApiData;

class MasterMysekaiGateSkin
{
    public MasterMysekaiGateSkin()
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

    public MysekaiGateSkinType get_GateSkinType()
    {
        return Result();
    }

    private void set_GateSkinType(MysekaiGateSkinType value)
    {
        return;
    }

}
