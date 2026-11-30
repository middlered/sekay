// Sekai.ScreenLayerDeckEdit.BootData
namespace Sekai;

class ScreenLayerDeckEdit.BootData
{
    public BootData()
    {
        TailCall(Sekai.ScreenLayer.BootArgBase..ctor);
    }

    public DeckType get_DeckType()
    {
        return Result();
    }

    public Nullable<int> get_StartChapterNo()
    {
        return Result();
    }

    public void set_DeckType(DeckType value)
    {
        return;
    }

    public void set_StartChapterNo(Nullable<int> value)
    {
        return;
    }

}
