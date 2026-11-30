// Sekai.ScenarioAllSkipConfirmDialog
namespace Sekai;

class ScenarioAllSkipConfirmDialog
{
    public ScenarioAllSkipConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override bool get_EnableBlur()
    {
        return Result();
    }

}
