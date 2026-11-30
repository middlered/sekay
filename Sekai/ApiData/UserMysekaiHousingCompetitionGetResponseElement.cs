// Sekai.ApiData.UserMysekaiHousingCompetitionGetResponseElement
namespace Sekai.ApiData;

class UserMysekaiHousingCompetitionGetResponseElement
{
    public UserMysekaiHousingCompetitionGetResponseElement()
    {
        TailCall(System.Object..ctor);
    }

    public void ConvertToEnum()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public SubmitId CreateSubmitId()
    {
        CallConstructor<Mysekai.MysekaiHousingCompetition.SubmitId>(/* … */);
        return Result();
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

    public MysekaiHousingCompetitionTabType get_TabType()
    {
        return Result();
    }

    private void set_TabType(MysekaiHousingCompetitionTabType value)
    {
        return;
    }

}
