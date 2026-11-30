// Sekai.ScreenLayerCardDetail.LvGauge
namespace Sekai;

class ScreenLayerCardDetail.LvGauge
{
    public LvGauge()
    {
        TailCall(System.Object..ctor);
    }

    public void Setup(int lvNow, int lvMax, int expNow, int expNeedNowLv, int expNeedNextLv)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x24 == 0) goto B17;
        CallIndirect(x9);
        // cmp w23, w22
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        UI.CustomTextMesh.SetWordingText(/* … */);
        goto B16;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B17;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B19;

    B13:
        if (w8 == 0) goto B18;
        UnresolvedCall();
        if (x19 == 0) goto B17;
        UI.CustomTextMesh.SetWordingText(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
    }

}
