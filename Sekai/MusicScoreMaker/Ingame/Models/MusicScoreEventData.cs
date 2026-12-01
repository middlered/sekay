// Sekai.MusicScoreMaker.Ingame.Models.MusicScoreEventData
namespace Sekai.MusicScoreMaker.Ingame.Models;

class MusicScoreEventData
{
    public MusicScoreEventData()
    {
        TailCall(System.Object..ctor);
    }

    public MusicScoreEventData Clone()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public EventOperation GetData()
    {
        return Result();
    }

    public void SetData(EventOperation eventData)
    {
        return;
    }

}
