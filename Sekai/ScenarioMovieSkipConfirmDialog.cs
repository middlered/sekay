// Sekai.ScenarioMovieSkipConfirmDialog
namespace Sekai;

class ScenarioMovieSkipConfirmDialog
{
    public ScenarioMovieSkipConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override bool get_EnableBlur()
    {
        return Result();
    }

}
