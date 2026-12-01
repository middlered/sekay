// Sekai.ScreenLayerOtherProfileBase.BootArgs
namespace Sekai;

class ScreenLayerOtherProfileBase.BootArgs
{
    public BootArgs(long userId, string location, IMysekaiReportCategoryData mysekaiReportCategoryData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B4:
        if (w8 == 0) goto B8;

    B5:
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        goto B5;
    }

    public BootArgs(long userId, string location, string communityReportLocation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayer.BootArgBase>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public bool get_HasMysekaiReportCategoryData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B10;

    B8:
        return Result();

    B9:

    B10:
        CallIndirect(x8);
        // cmp w0, #0
        return Result();
    }

}
