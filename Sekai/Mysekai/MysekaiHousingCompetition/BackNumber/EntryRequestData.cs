// Sekai.Mysekai.MysekaiHousingCompetition.BackNumber.EntryRequestData
namespace Sekai.Mysekai.MysekaiHousingCompetition.BackNumber;

class EntryRequestData
{
    public EntryRequestData(MysekaiHousingCompetitionSubmitData submitData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = Mysekai.MysekaiHousingCompetitionSubmitData.MysekaiHousingCompetitionId;
        _ = Mysekai.MysekaiHousingCompetitionSubmitData.MysekaiOwnerUserId;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();
    }

    public EntryRequestData(int mysekaiHousingCompetitionId, UserMysekaiHousingCompetitionBackNumber userBackNumber)
    {
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B2:
        UnresolvedCall();
    }

}
