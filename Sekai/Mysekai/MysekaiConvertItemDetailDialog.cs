// Sekai.Mysekai.MysekaiConvertItemDetailDialog
namespace Sekai.Mysekai;

class MysekaiConvertItemDetailDialog
{
    public MysekaiConvertItemDetailDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    public void Setup(IMysekaiConvertItemModel convertItemModel)
    {
        Mysekai.MysekaiConvertItemDetailDialog.SetupItemThumbnail(/* … */);
        Mysekai.MysekaiConvertItemDetailDialog.SetupName(/* … */);
        TailCall(Sekai.Mysekai.MysekaiConvertItemDetailDialog.SetupDescription);
    }

    private void SetupDescription(IMysekaiConvertItemModel convertItemModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B10;

    B8:
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B9:
        CallIndirect(x8);
        if (x20 != 0) goto B8;

    B10:
        UnresolvedCall();
    }

    private void SetupItemThumbnail(IMysekaiConvertItemModel convertItemModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B8;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B11;
        // cmp x8, x9
        if (ArmCondition.NE) goto B15;
        if (x0 == 0) goto B19;
        UIPartsItemThumbnail.Setup(/* … */);
        goto B15;

    B8:
        _ = Mysekai.MysekaiConvertItemModelBase.HasMultipleObtainResources;
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if (x21 == 0) goto B17;
        UIPartsItemThumbnail.Setup(/* … */);
        goto B15;

    B11:
        if (x0 == 0) goto B16;
        UIPartsItemThumbnail.Setup(/* … */);
        goto B15;

    B13:
        _ = Mysekai.MysekaiConvertItemModelBase.SingleObtainResource;
        if (x21 == 0) goto B18;
        UIPartsItemThumbnail.Setup(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();
        goto B31;

    B17:
        UnresolvedCall();
        goto B31;

    B18:
        UnresolvedCall();
        goto B31;

    B19:
        UnresolvedCall();
        goto B31;
        goto B24;
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        CP.LogUtility.LogException(/* … */);
        if (x0 == 0) goto B32;
        TailCall(Sekai.UIPartsThumbnail.set_Enabled);

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupName(IMysekaiConvertItemModel convertItemModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B10;

    B8:
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B9:
        CallIndirect(x8);
        if (x20 != 0) goto B8;

    B10:
        UnresolvedCall();
    }

}
