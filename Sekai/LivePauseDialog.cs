// Sekai.LivePauseDialog
namespace Sekai;

class LivePauseDialog
{
    public LivePauseDialog()
    {
        TailCall(Sekai.CommonMultiButtonDialog..ctor);
    }

    public override bool get_EnableBlur()
    {
        return Result();
    }

}
