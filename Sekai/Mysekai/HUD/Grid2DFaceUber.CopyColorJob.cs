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
        goto B5;

    B4:
        Mysekai.HUD.Grid2DFaceUber.PackGridFillState(/* … */);
        // cmp w21, w8
        if (ArmCondition.GE) goto B7;

    B5:
        if (w8 != 0) goto B4;
        UnresolvedCall();
        goto B4;

    B7:
        return;
    }

}
