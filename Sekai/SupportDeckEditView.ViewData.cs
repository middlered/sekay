// Sekai.SupportDeckEditView.ViewData
namespace Sekai;

class SupportDeckEditView.ViewData
{
    public ViewData(MasterEvent masterEvent, SupportDeckData[] supportDeckDataArray, Action<CardDeckCutOutViewDataBase> onClickCard, Action<CardDeckCutOutViewDataBase> onLongPressCard, int deckIndex, Action<int> onChangedDeck)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void OnChangedDeck(int deckIndex)
    {
        if (x8 == 0) goto B5;
        CallIndirect(x9);

    B5:
        return;
    }

    public void SetSupportDeckData(SupportDeckData[] supportDeckDataArray)
    {
        TailCall(Unresolved);
    }

    public SupportDeckData get_CurrentSupportDeckData()
    {
        if (x8 == 0) goto B7;
        // cmp w9, w10
        if (ArmCondition.GE) goto B7;
        // cmp w9, w10
        if (ArmCondition.HS) goto B8;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public int get_DeckIndex()
    {
        return Result();
    }

    public MasterEvent get_MasterEvent()
    {
        return Result();
    }

    public Action<CardDeckCutOutViewDataBase> get_OnClickCard()
    {
        return Result();
    }

    public Action<CardDeckCutOutViewDataBase> get_OnLongPressCard()
    {
        return Result();
    }

    public SupportDeckData[] get_SupportDeckDataArray()
    {
        return Result();
    }

    private Action<int> get__onChangedDeck()
    {
        return Result();
    }

    private void set_DeckIndex(int value)
    {
        return;
    }

    private void set_SupportDeckDataArray(SupportDeckData[] value)
    {
        TailCall(Unresolved);
    }

}
