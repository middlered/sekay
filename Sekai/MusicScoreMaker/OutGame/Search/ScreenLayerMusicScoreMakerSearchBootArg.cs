// Sekai.MusicScoreMaker.OutGame.Search.ScreenLayerMusicScoreMakerSearchBootArg
namespace Sekai.MusicScoreMaker.OutGame.Search;

class ScreenLayerMusicScoreMakerSearchBootArg
{
    public ScreenLayerMusicScoreMakerSearchBootArg(string musicScoreId)
    {
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        TailCall(Unresolved);
    }

    public string get_MusicScoreId()
    {
        return Result();
    }

}
