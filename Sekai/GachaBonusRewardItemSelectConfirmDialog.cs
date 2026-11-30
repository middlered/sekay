// Sekai.GachaBonusRewardItemSelectConfirmDialog
namespace Sekai;

class GachaBonusRewardItemSelectConfirmDialog
{
    public GachaBonusRewardItemSelectConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Setup(MasterResourceBox box)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B12;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B13;
        if (w9 == 0) goto B14;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x8 == 0) goto B13;
        if (w9 == 0) goto B14;
        if (x8 == 0) goto B13;
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x0 == 0) goto B13;
        TailJumpIndirect(x3);

    B12:
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

}
