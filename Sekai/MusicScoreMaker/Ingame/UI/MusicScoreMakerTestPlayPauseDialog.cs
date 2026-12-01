// Sekai.MusicScoreMaker.Ingame.UI.MusicScoreMakerTestPlayPauseDialog
namespace Sekai.MusicScoreMaker.Ingame.UI;

class MusicScoreMakerTestPlayPauseDialog
{
    public MusicScoreMakerTestPlayPauseDialog()
    {
        TailCall(Sekai.CommonMultiButtonDialog..ctor);
    }

    public override bool get_EnableBlur()
    {
        return Result();
    }

}
