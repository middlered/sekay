// Sekai.ApiData.MasterMysekaiFixtureTabView
namespace Sekai.ApiData;

class MasterMysekaiFixtureTabView
{
    public MasterMysekaiFixtureTabView()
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

    public MysekaiFixtureTabViewType get_FixtureTabViewType()
    {
        return Result();
    }

    public bool get_HasSubGenre()
    {
        // cmp w8, #0
        return Result();
    }

    private void set_FixtureTabViewType(MysekaiFixtureTabViewType value)
    {
        return;
    }

}
