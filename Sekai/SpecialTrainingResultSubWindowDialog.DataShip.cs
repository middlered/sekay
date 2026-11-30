// Sekai.SpecialTrainingResultSubWindowDialog.DataShip
namespace Sekai;

class SpecialTrainingResultSubWindowDialog.DataShip
{
    public DataShip(SpecialTrainingCardInfo cardInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        CallConstructor<DataShipBase>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B8;
        System.String.op_Equality(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        CardUtility.GetCardLvMax(/* … */);
        if (x8 == 0) goto B8;
        System.String.op_Equality(/* … */);
        CardUtility.GetCardLvMax(/* … */);
        CardUtility.GetSpecialTrainingAllBonus(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public int get_BeforeLevel()
    {
        return Result();
    }

    public SpecialTrainingCardInfo get_CardInfo()
    {
        return Result();
    }

    public int get_MaxLevel()
    {
        return Result();
    }

}
