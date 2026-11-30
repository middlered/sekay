// Sekai.ApiData.MasterMysekaiFixtureSubGenre
namespace Sekai.ApiData;

class MasterMysekaiFixtureSubGenre
{
    public MasterMysekaiFixtureSubGenre()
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

    public MysekaiFixtureSubGenreType get_SubGenreType()
    {
        return Result();
    }

    private void set_SubGenreType(MysekaiFixtureSubGenreType value)
    {
        return;
    }

}
