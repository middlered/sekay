// Sekai.RateChoiceGachaSelectedCardListCell.ViewData
namespace Sekai;

class RateChoiceGachaSelectedCardListCell.ViewData
{
    public ViewData(MasterGachaDetail gachaDetail)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B5;
        if (x0 == 0) goto B5;
        UserDataManager.GetCard(/* … */);
        // cmp x0, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    public MasterGachaDetail get_GachaDetail()
    {
        return Result();
    }

    public bool get_IsObtained()
    {
        return Result();
    }

}
