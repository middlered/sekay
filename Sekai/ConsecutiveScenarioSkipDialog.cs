// Sekai.ConsecutiveScenarioSkipDialog
namespace Sekai;

class ConsecutiveScenarioSkipDialog
{
    public ConsecutiveScenarioSkipDialog()
    {
        TailCall(Sekai.DialogBase..ctor);
    }

    public override bool get_EnableBlur()
    {
        return Result();
    }

}
