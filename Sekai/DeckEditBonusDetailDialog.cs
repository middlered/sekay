// Sekai.DeckEditBonusDetailDialog
namespace Sekai;

class DeckEditBonusDetailDialog
{
    public DeckEditBonusDetailDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    protected override void Awake()
    {
        DialogBase.AwakeProcess(/* … */);
        if (x0 == 0) goto B3;
        UnityEngine.UI.Image.set_preserveAspect(/* … */);
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.UI.Image.set_preserveAspect);

    B3:
        UnresolvedCall();
    }

    public void Setup(DeckEditBonusDetailDialog.ViewData data)
    {
        DeckEditBonusDetailDialog.SetupIcon(/* … */);
        TailCall(Sekai.DeckEditBonusDetailDialog.SetupBonus);
    }

    private void SetupBonus(DeckEditBonusDetailDialog.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B40;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        DeckUtility.GetDeckEventBonus(/* … */);
        if (x0 == 0) goto B40;
        SupportDeckData.GetSupportDeckBonus(/* … */);
        UnresolvedCall();
        Extensions.FloatExtensions.TruncatedToDecimalPlaces(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B40;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B9:
        if (w8 == 0) goto B41;
        UnresolvedCall();
        if (x25 == 0) goto B40;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        Extensions.FloatExtensions.TruncatedToDecimalPlaces(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B40;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B14:
        if (w8 == 0) goto B41;
        UnresolvedCall();
        if (x25 == 0) goto B40;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        Extensions.DecimalExtensions.TruncatedToDecimalPlaces(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B40;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B19:
        if (w8 == 0) goto B41;
        UnresolvedCall();
        if (x25 == 0) goto B40;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        Extensions.DecimalExtensions.TruncatedToDecimalPlaces(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B40;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B24:
        if (w8 == 0) goto B41;
        UnresolvedCall();
        if (x25 == 0) goto B40;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        System.Decimal.op_Explicit(/* … */);
        System.Decimal.op_Addition(/* … */);
        Extensions.DecimalExtensions.TruncatedToDecimalPlaces(/* … */);
        UnresolvedCall();
        if (x26 == 0) goto B40;
        if (x0 == 0) goto B31;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B31:
        if (w8 == 0) goto B41;
        UnresolvedCall();
        if (x25 == 0) goto B40;
        UI.CustomTextMesh.SetWordingText(/* … */);
        UnresolvedCall();
        System.Decimal.op_Explicit(/* … */);
        System.Decimal.op_Addition(/* … */);
        Extensions.DecimalExtensions.TruncatedToDecimalPlaces(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B40;
        if (x0 == 0) goto B36;
        UnresolvedCall();
        if (x0 == 0) goto B42;

    B36:
        if (w8 == 0) goto B41;
        UnresolvedCall();
        if (x19 == 0) goto B40;
        UI.CustomTextMesh.SetWordingText(/* … */);
        // cmp x9, x8
        if (ArmCondition.NE) goto B43;
        return;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();

    B43:
        UnresolvedCall();
    }

    private void SetupIcon(DeckEditBonusDetailDialog.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        if (x8 == 0) goto B6;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        EventUtility.GetIconTextureLoader(/* … */);
        if (x8 == 0) goto B6;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        EventUtility.GetIconTextureLoader(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

}
