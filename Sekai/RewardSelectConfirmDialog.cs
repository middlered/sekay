// Sekai.RewardSelectConfirmDialog
namespace Sekai;

class RewardSelectConfirmDialog
{
    public RewardSelectConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Setup(MasterResourceBox box)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B15;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B15;
        if (x8 == 0) goto B16;
        if (w9 == 0) goto B17;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x8 == 0) goto B16;
        if (w9 == 0) goto B17;
        if (x8 == 0) goto B16;
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B16;
        CallIndirect(x9);

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
    }

}
