// Sekai.ApiData.MasterMysekaiRankRelease
namespace Sekai.ApiData;

class MasterMysekaiRankRelease
{
    public MasterMysekaiRankRelease()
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

    public MysekaiRankReleaseType get_MysekaiRankReleaseType()
    {
        return Result();
    }

    private void set_MysekaiRankReleaseType(MysekaiRankReleaseType value)
    {
        return;
    }

}
