// Sekai.MusicScoreMaker.Ingame.Events.ShowInvalidPlacementMessageEvent
namespace Sekai.MusicScoreMaker.Ingame.Events;

class ShowInvalidPlacementMessageEvent
{
    public ShowInvalidPlacementMessageEvent()
    {
        TailCall(System.Object..ctor);
    }

    public InvalidPlacementInfo get_Info()
    {
        return Result();
    }

    public void set_Info(InvalidPlacementInfo value)
    {
        TailCall(Unresolved);
    }

}
