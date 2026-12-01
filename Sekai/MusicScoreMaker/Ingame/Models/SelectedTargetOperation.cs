// Sekai.MusicScoreMaker.Ingame.Models.SelectedTargetOperation
namespace Sekai.MusicScoreMaker.Ingame.Models;

class SelectedTargetOperation
{
    public SelectedTargetOperation()
    {
        TailCall(System.Object..ctor);
    }

    public void Expand(SelectedTargetOperation.NoteTapPosition position)
    {
        return;
    }

    public void ExpandDrag(SelectedTargetOperation.NoteTapPosition position, float dragDelta)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B7;

    B3:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B10;
        goto B9;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.LT) goto B3;

    B7:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B11;

    B9:
        // tst x8, #1
        goto B12;

    B10:
        goto B12;

    B11:

    B12:
        // fcmp d0, d1
        return;
    }

}
