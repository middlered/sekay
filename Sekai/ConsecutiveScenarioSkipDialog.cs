// Sekai.ConsecutiveScenarioSkipDialog
namespace Sekai;

class ConsecutiveScenarioSkipDialog
{
    public ConsecutiveScenarioSkipDialog()
    {
        TailCall(Sekai.CommonMultiButtonDialog..ctor);
    }

    public override bool get_EnableBlur()
    {
        return Result();
    }

}
