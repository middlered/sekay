// Sekai.Mysekai.HUD.Grid2DFaceUber.CopyColorJob
namespace Sekai.Mysekai.HUD;

class Grid2DFaceUber.CopyColorJob
{
    public void Execute(int y)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        goto B9;

    B8:
        Mysekai.HUD.Grid2DFaceUber.PackGridFillState(/* … */);
        // cmp w21, w9
        if (ArmCondition.GE) goto B7;

    B9:
        if (w8 != 0) goto B8;
        UnresolvedCall();
        goto B8;

    B7:
        return;
    }

}
