// Sekai.MusicScoreMaker.OutGame.BookMark.ScreenLayerMusicScoreMakerBookMarkBootArg
namespace Sekai.MusicScoreMaker.OutGame.BookMark;

class ScreenLayerMusicScoreMakerBookMarkBootArg
{
    public ScreenLayerMusicScoreMakerBookMarkBootArg(string musicScoreId)
    {
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        TailCall(Unresolved);
    }

    public string get_MusicScoreId()
    {
        return Result();
    }

}
