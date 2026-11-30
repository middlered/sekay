// Sekai.DeckEditCardSelectViewModelBase
namespace Sekai;

class DeckEditCardSelectViewModelBase
{
    protected DeckEditCardSelectViewModelBase()
    {
        TailCall(System.Object..ctor);
    }

    public void Reset()
    {
        if (x0 == 0) goto B5;
        CardViewDataBase.ExistsCard(/* … */);
        if (w0 == 0) goto B4;
        if (x8 == 0) goto B4;
        TailJumpIndirect(x3);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public int get_ChallengeLiveCharacterId()
    {
        return Result();
    }

    public CardDeckCutOutViewDataBase get_Data()
    {
        return Result();
    }

    public DeckView.DeckData get_Deck()
    {
        return Result();
    }

    public bool get_EnabledResetButton()
    {
        return Result();
    }

    public bool get_ExistsCard()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.CardViewDataBase.ExistsCard);

    B2:
        UnresolvedCall();
    }

    public CardListFilterDialog.ViewData get_FilterDialogViewData()
    {
        return Result();
    }

    public bool get_IsActiveMvDeck()
    {
        return Result();
    }

    public bool get_IsChallengeLive()
    {
        return Result();
    }

    public bool get_IsMusicVideo()
    {
        return Result();
    }

    public bool get_IsMusicVideoOnlyDeck()
    {
        return Result();
    }

    public CardDeckCutOutViewDataBase[] get_MemberDataArray()
    {
        return Result();
    }

    public Action<CardDeckCutOutViewDataBase> get_OnClickCell()
    {
        return Result();
    }

    public Action<CardDeckCutOutViewDataBase> get_OnClickDecide()
    {
        return Result();
    }

    public Action<CardDeckCutOutViewDataBase> get_OnResetCallback()
    {
        return Result();
    }

    public SortFilterSettingData get_SettingDataConfig()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public SortFilterConfigBase get_SortFilterConfig()
    {
        return Result();
    }

    protected void set_ChallengeLiveCharacterId(int value)
    {
        return;
    }

    protected void set_Data(CardDeckCutOutViewDataBase value)
    {
        TailCall(Unresolved);
    }

    protected void set_Deck(DeckView.DeckData value)
    {
        TailCall(Unresolved);
    }

    public void set_EnabledResetButton(bool value)
    {
        return;
    }

    protected void set_FilterDialogViewData(CardListFilterDialog.ViewData value)
    {
        TailCall(Unresolved);
    }

    public void set_IsActiveMvDeck(bool value)
    {
        return;
    }

    protected void set_IsChallengeLive(bool value)
    {
        return;
    }

    public void set_IsMusicVideo(bool value)
    {
        return;
    }

    public void set_IsMusicVideoOnlyDeck(bool value)
    {
        return;
    }

    protected void set_MemberDataArray(CardDeckCutOutViewDataBase[] value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClickCell(Action<CardDeckCutOutViewDataBase> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnClickDecide(Action<CardDeckCutOutViewDataBase> value)
    {
        TailCall(Unresolved);
    }

    public void set_OnResetCallback(Action<CardDeckCutOutViewDataBase> value)
    {
        TailCall(Unresolved);
    }

    protected void set_SortFilterConfig(SortFilterConfigBase value)
    {
        TailCall(Unresolved);
    }

}
