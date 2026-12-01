// Sekai.MusicScoreMaker.Ingame.Events.SetQuantizeTypeEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class SetQuantizeTypeEvent
{
    public SetQuantizeTypeEvent()
    {
        TailCall(System.Object..ctor);
    }

    public QuantizeSettings.QuantizeType get_QuantizeType()
    {
        return Result();
    }

    public void set_QuantizeType(QuantizeSettings.QuantizeType value)
    {
        return;
    }

}
