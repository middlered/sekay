// Sekai.MusicScoreMaker.Ingame.MusicScoreMakerSaveConfirmationDialog
namespace Sekai.MusicScoreMaker.Ingame;

class MusicScoreMakerSaveConfirmationDialog
{
    public MusicScoreMakerSaveConfirmationDialog()
    {
        TailCall(Sekai.CommonMultiButtonDialog..ctor);
    }

    protected override void OnHardwareBackKeyProcess()
    {
        TailJumpIndirect(x2);
    }

}
