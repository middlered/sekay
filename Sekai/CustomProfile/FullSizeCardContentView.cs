// Sekai.CustomProfile.FullSizeCardContentView
namespace Sekai.CustomProfile;

class FullSizeCardContentView
{
    public FullSizeCardContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    protected override void OnRefresh(UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CardThumbnailViewDataBase>(/* … */);
        if (x23 == 0) goto B12;
        UIPartsCardSmallStill.Setup(/* … */);
        if (x0 == 0) goto B12;
        UIPartsCardSmallStill.SetActiveFrame(/* … */);
        if (x0 == 0) goto B12;
        UIPartsCardSmallStill.SetActiveAttribute(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CardUtility.GetMasterCard(/* … */);
        if (x0 == 0) goto B12;
        if (x21 == 0) goto B12;
        _ = UserCard.DoneSpecialTraining;
        if (x23 == 0) goto B12;
        UIPartsCardSmallStill.SetActiveRarity(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.UIPartsCardSmallStill.SetActiveMasterLv);

    B12:
        UnresolvedCall();
    }

}
