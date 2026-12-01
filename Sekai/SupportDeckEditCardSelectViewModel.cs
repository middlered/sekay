// Sekai.SupportDeckEditCardSelectViewModel
namespace Sekai;

class SupportDeckEditCardSelectViewModel
{
    public SupportDeckEditCardSelectViewModel(MasterEvent masterEvent, CardDeckCutOutViewDataBase data, SupportDeckData supportDeckData, DeckView.DeckData mainDeckData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B4;
        UnresolvedCall();
        WorldBloomChapterUtility.GetSupportDeckEffectiveCharacterId(/* … */);
        UnresolvedCall();
        CallConstructor<SupportDeckEditCardSortFilterConfig>(/* … */);
        UnresolvedCall();
        CharacterUtility.GetFilterUnit(/* … */);
        UnresolvedCall();
        CallConstructor<CardListFilterDialog.ViewData>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public override CardListCell.ViewData.EditType GetEditType(int cardId)
    {
        if (x0 == 0) goto B5;
        if (x9 == 0) goto B5;
        if (x10 == 0) goto B16;
        if (x11 == 0) goto B5;
        // cmp w11, w1
        if (ArmCondition.NE) goto B11;
        return Result();

    B11:
        // tst x10, #0xfffffffe
        if (ArmCondition.EQ) goto B16;
        if (x9 == 0) goto B5;
        // cmp w9, w1
        if (ArmCondition.NE) goto B15;
        return Result();

    B15:
        DeckView.DeckData.ContainsCardExcept6thMember(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B3;
        return Result();

    B3:
        if (x0 == 0) goto B5;
        SupportDeckData.ContainsCard(/* … */);
        return Result();

    B5:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    private DeckView.DeckData get_MainDeckData()
    {
        return Result();
    }

    public MasterEvent get_MasterEvent()
    {
        return Result();
    }

    public SupportDeckData get_SupportDeckData()
    {
        return Result();
    }

}
