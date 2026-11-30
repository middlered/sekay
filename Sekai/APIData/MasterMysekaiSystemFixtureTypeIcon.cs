// Sekai.ApiData.MasterMysekaiSystemFixtureTypeIcon
namespace Sekai.ApiData;

class MasterMysekaiSystemFixtureTypeIcon
{
    public MasterMysekaiSystemFixtureTypeIcon()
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

    public MysekaiSystemFixtureType get_MysekaiSystemFixtureType()
    {
        return Result();
    }

    private void set_MysekaiSystemFixtureType(MysekaiSystemFixtureType value)
    {
        return;
    }

}
