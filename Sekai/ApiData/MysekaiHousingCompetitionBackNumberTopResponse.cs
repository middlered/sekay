// Sekai.ApiData.MysekaiHousingCompetitionBackNumberTopResponse
namespace Sekai.ApiData;

class MysekaiHousingCompetitionBackNumberTopResponse
{
    public MysekaiHousingCompetitionBackNumberTopResponse()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public MysekaiHousingCompetitionBackNumberStatus get_Status()
    {
        return Result();
    }

    private void set_Status(MysekaiHousingCompetitionBackNumberStatus value)
    {
        return;
    }

}
