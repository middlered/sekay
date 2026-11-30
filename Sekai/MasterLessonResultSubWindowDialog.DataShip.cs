// Sekai.MasterLessonResultSubWindowDialog.DataShip
namespace Sekai;

class MasterLessonResultSubWindowDialog.DataShip
{
    public DataShip(int cardId, int masterRankBefore, int masterRankAfter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<DataShipBase>(/* … */);
        if (x8 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CardUtility.GetMasterRankBonus(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public int get_MasterRankAfter()
    {
        return Result();
    }

    public int get_MasterRankBefore()
    {
        return Result();
    }

}
