// Sekai.Mysekai.MysekaiHousingCompetitionSubmitData
namespace Sekai.Mysekai;

class MysekaiHousingCompetitionSubmitData
{
    public MysekaiHousingCompetitionSubmitData(int mysekaiHousingCompetitionId, long mysekaiOwnerUserId, string mysekaiOwnerUserName, string submitTitle, long submittedAt, string submitThumbnailPath, string word)
    {
        CallConstructor<Mysekai.MysekaiHousingCompetition.SubmitId>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool get_IsValid()
    {
        _ = Mysekai.MysekaiHousingCompetition.SubmitId.IsValid;
        if (w0 == 0) goto B3;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return Result();

    B4:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        // cmp x8, #1
        if (ArmCondition.LT) goto B7;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B7:
        return Result();

    B8:
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

    public int get_MysekaiHousingCompetitionId()
    {
        return Result();
    }

    public long get_MysekaiOwnerUserId()
    {
        return Result();
    }

}
