// Sekai.ApiData.MasterMysekaiFixtureMainGenre
namespace Sekai.ApiData;

class MasterMysekaiFixtureMainGenre
{
    public MasterMysekaiFixtureMainGenre()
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

    public MysekaiFixtureMainGenreType get_MainGenreType()
    {
        return Result();
    }

    private void set_MainGenreType(MysekaiFixtureMainGenreType value)
    {
        return;
    }

}
