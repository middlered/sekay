// Sekai.ScenarioDebugData
namespace Sekai;

class ScenarioDebugData
{
    public ScenarioDebugData()
    {
        TailCall(System.Object..ctor);
    }

    public bool ValidateData()
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        return Result();
    }

}
