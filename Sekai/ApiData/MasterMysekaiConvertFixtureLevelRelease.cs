// Sekai.ApiData.MasterMysekaiConvertFixtureLevelRelease
namespace Sekai.ApiData;

class MasterMysekaiConvertFixtureLevelRelease
{
    public MasterMysekaiConvertFixtureLevelRelease()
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

    public MysekaiConvertFixtureLevelReleaseType get_ReleaseType()
    {
        return Result();
    }

    private void set_ReleaseType(MysekaiConvertFixtureLevelReleaseType value)
    {
        return;
    }

}
