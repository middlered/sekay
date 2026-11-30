// Sekai.ApiData.MasterMysekaiFixtureTag
namespace Sekai.ApiData;

class MasterMysekaiFixtureTag
{
    public MasterMysekaiFixtureTag()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #2
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public bool get_IsSeries()
    {
        return Result();
    }

    public MysekaiFixtureTagType get_MysekaiFixtureTagType()
    {
        return Result();
    }

    public void set_IsSeries(bool value)
    {
        return;
    }

    public void set_MysekaiFixtureTagType(MysekaiFixtureTagType value)
    {
        return;
    }

}
