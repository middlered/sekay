// Sekai.CommonRewardCellData
namespace Sekai;

class CommonRewardCellData
{
    public CommonRewardCellData()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public void Setup(UserResource userResource, bool isDisplayQuantity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        UIPartsIcon.Setup(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if ((w21 & (1UL << 0)) == 0) goto B15;
        UnresolvedCall();
        if (x0 == 0) goto B18;
        if (x22 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B7:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        if (x20 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B11:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        WordingManager.GetFormat(/* … */);
        goto B16;

    B15:
        // cmp x22, #0

    B16:
        if (x19 == 0) goto B18;
        CallIndirect(x9);
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

}
