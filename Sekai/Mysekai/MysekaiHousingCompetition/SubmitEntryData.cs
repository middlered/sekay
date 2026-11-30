// Sekai.Mysekai.MysekaiHousingCompetition.SubmitEntryData
namespace Sekai.Mysekai.MysekaiHousingCompetition;

class SubmitEntryData
{
    public SubmitEntryData(EntryRequestData entryRequestData, UserMysekaiHousingCompetitionEntryResponse entryResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButtonData>(/* … */);
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public SubmitEntryData(MysekaiHousingCompetitionSubmitData submitData, UserMysekaiHousingCompetitionEntryResponse entryResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        _ = Mysekai.MysekaiHousingCompetitionSubmitData.MysekaiOwnerUserId;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        _ = Mysekai.MysekaiHousingCompetitionSubmitData.MysekaiHousingCompetitionId;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B6;
        UnresolvedCall();
        // cmp w8, #0
        _ = Mysekai.MysekaiHousingCompetitionSubmitData.MysekaiOwnerUserId;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = UserInformationModel.UserId;
        // cmp w8, #2
        // cmp x20, x0
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButtonData>(/* … */);
        UnresolvedCall();
        return Result();

    B6:
        UnresolvedCall();
    }

    public void ChangeReviewStatus()
    {
        // cmp w8, #2
        if (ArmCondition.EQ) goto B4;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButtonData.SetReviewStatus);

    B4:
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.HeaderMenu.ReviewButtonData.SetReviewStatus);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public bool get_ShouldReview()
    {
        // cmp w8, #2
        return Result();
    }

}
