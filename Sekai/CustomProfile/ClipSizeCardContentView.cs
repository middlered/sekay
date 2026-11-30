// Sekai.CustomProfile.ClipSizeCardContentView
namespace Sekai.CustomProfile;

class ClipSizeCardContentView
{
    public ClipSizeCardContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    protected override void OnRefresh(UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<CardDeckCutOutViewDataBase>(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B9;
        DeckCardView.SetActiveLv(/* … */);
        if (x0 == 0) goto B9;
        DeckCardView.SetActiveFrame(/* … */);
        if (x0 == 0) goto B9;
        DeckCardView.SetActiveAttribute(/* … */);
        if (x0 == 0) goto B9;
        DeckCardView.SetActiveRarity(/* … */);
        if (x0 == 0) goto B9;
        TailCall(Sekai.DeckCardView.SetActiveMasterLv);

    B9:
        UnresolvedCall();
    }

}
