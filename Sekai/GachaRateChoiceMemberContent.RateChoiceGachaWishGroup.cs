// Sekai.GachaRateChoiceMemberContent.RateChoiceGachaWishGroup
namespace Sekai;

class GachaRateChoiceMemberContent.RateChoiceGachaWishGroup
{
    public RateChoiceGachaWishGroup(MasterRateChoiceGachaWish masterWish, UserRateChoiceGachaWish[] userWishes)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B9;
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B5:
        if (w8 == 0) goto B12;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B7:
        UnresolvedCall();

    B8:

    B9:
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B12:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B7;
        goto B8;
    }

    public bool get_IsSelected()
    {
        if (x8 == 0) goto B2;
        // cmp w8, #0
        return Result();

    B2:
        return Result();
    }

    public MasterRateChoiceGachaWish get_MasterWish()
    {
        return Result();
    }

    public UserRateChoiceGachaWish[] get_UserWishes()
    {
        return Result();
    }

}
