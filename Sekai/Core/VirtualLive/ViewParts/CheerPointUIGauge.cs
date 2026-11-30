// Sekai.Core.VirtualLive.ViewParts.CheerPointUIGauge
namespace Sekai.Core.VirtualLive.ViewParts;

class CheerPointUIGauge
{
    public CheerPointUIGauge()
    {
        TailCall(Sekai.UIPartsGauge..ctor);
    }

    public override void Setup(float progress)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UIPartsGauge.Setup(/* … */);
        if (w8 == 0) goto B5;
        // fcmp s8, s0
        if (ArmCondition.GE) goto B6;

    B4:
        goto B9;

    B5:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.LT) goto B4;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:

    B9:
        if (x0 == 0) goto B11;
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

}
