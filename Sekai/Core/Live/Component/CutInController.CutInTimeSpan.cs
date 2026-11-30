// Sekai.Core.Live.Component.CutInController.CutInTimeSpan
namespace Sekai.Core.Live.Component;

class CutInController.CutInTimeSpan
{
    public CutInTimeSpan(double start, double end)
    {
        return Result();
    }

    public bool Contains(double x)
    {
        // fcmp d1, d0
        if (ArmCondition.LS) goto B2;
        return Result();

    B2:
        // fcmp d1, d0
        return Result();
    }

}
