// Sekai.UIPartsDeckEventBonus.ViewData
namespace Sekai;

class UIPartsDeckEventBonus.ViewData
{
    public ViewData()
    {
        TailCall(System.Object..ctor);
    }

    public DeckView.DeckData get_DeckData()
    {
        return Result();
    }

    public DeckType get_DeckType()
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

    public void set_DeckData(DeckView.DeckData value)
    {
        TailCall(Unresolved);
    }

    public void set_DeckType(DeckType value)
    {
        return;
    }

    public void set_MasterEvent(MasterEvent value)
    {
        TailCall(Unresolved);
    }

    public void set_SupportDeckData(SupportDeckData value)
    {
        TailCall(Unresolved);
    }

}
