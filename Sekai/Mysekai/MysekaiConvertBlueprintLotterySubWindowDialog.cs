// Sekai.Mysekai.MysekaiConvertBlueprintLotterySubWindowDialog
namespace Sekai.Mysekai;

class MysekaiConvertBlueprintLotterySubWindowDialog
{
    public MysekaiConvertBlueprintLotterySubWindowDialog()
    {
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    protected override void SetupImages(IEnumerable<CustomRawImage> rawImages)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B54;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B49;
        goto B14;

    B11:

    B12:
        // cmp w8, #0
        Mysekai.MysekaiConvertLotterySubWindowDialogBase.SetupRawImage(/* … */);

    B13:
        if (x22 == 0) goto B49;

    B14:
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if (x22 == 0) goto B52;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B51;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        // cmp w8, #0
        CallIndirect(x10);
        Mysekai.MysekaiConvertLotterySubWindowDialogBase.SetupRawImage(/* … */);
        goto B13;

    B32:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        goto B11;

    B35:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        // cmp w8, #0
        CallIndirect(x10);
        Mysekai.MysekaiConvertLotterySubWindowDialogBase.SetupRawImage(/* … */);
        goto B13;

    B37:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        // cmp w8, #0
        CallIndirect(x10);
        Mysekai.MysekaiConvertLotterySubWindowDialogBase.SetupRawImage(/* … */);
        goto B13;

    B39:
        if (x20 == 0) goto B47;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);

    B47:
        if (x19 != 0) goto B55;
        return;

    B49:
        UnresolvedCall();
        goto B53;

    B50:
        UnresolvedCall();
        goto B53;

    B51:
        UnresolvedCall();
        goto B53;

    B52:
        UnresolvedCall();

    B53:

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;
        goto B70;

    B70:
        // cmp w1, #1
        if (ArmCondition.NE) goto B74;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B40;
        goto B47;

    B74:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupRibbon(CustomRawImage image)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #0
        TailCall(Sekai.Mysekai.MysekaiConvertLotterySubWindowDialogBase.SetupRawImage);
    }

    protected override string get_BoxAllImageName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    protected override string get_BoxBottomAllImageName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    protected override string get_BoxBottomImageName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    protected override string get_BoxImageName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();
    }

    protected override string get_BoxTopAllImageName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    protected override string get_BoxTopImageName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    protected override string get_FxOpenPrefabName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

}
