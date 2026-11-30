// Sekai.PracticeResultSubWindowDialog.DataShip
namespace Sekai;

class PracticeResultSubWindowDialog.DataShip
{
    public DataShip(int cardId, int expPracticeBefore, int expPracticeAfter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<DataShipBase>(/* … */);
        if (x8 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        // cmp w21, #0
        CardUtility.GetCardLvMax(/* … */);
        CardUtility.GetCardLvFromExp(/* … */);
        if (x8 == 0) goto B7;
        CardUtility.GetTotalPower(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public int get_ExpPracticeAfter()
    {
        return Result();
    }

    public int get_ExpPracticeBefore()
    {
        return Result();
    }

    public bool get_IsTraining()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
