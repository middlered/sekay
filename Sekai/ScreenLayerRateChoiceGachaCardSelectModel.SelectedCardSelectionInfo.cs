// Sekai.ScreenLayerRateChoiceGachaCardSelectModel.SelectedCardSelectionInfo
namespace Sekai;

class ScreenLayerRateChoiceGachaCardSelectModel.SelectedCardSelectionInfo
{
    public SelectedCardSelectionInfo(MasterRateChoiceGachaWishModel gachaWish, int cellIndex, MasterGachaDetail gachaDetail)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool IsSameSelection(MasterRateChoiceGachaWishModel gachaWish, int cellIndex)
    {
        if (x0 == 0) goto B5;
        _ = MasterRateChoiceGachaWishModel.Id;
        if (x21 == 0) goto B5;
        _ = MasterRateChoiceGachaWishModel.Id;
        // cmp w22, w0
        if (ArmCondition.NE) goto B4;
        // cmp w8, w19
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_CellIndex()
    {
        return Result();
    }

    public MasterGachaDetail get_GachaDetail()
    {
        return Result();
    }

    public MasterRateChoiceGachaWishModel get_GachaWish()
    {
        return Result();
    }

}
