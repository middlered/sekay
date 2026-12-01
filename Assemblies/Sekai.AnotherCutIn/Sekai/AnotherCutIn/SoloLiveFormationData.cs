// Sekai.AnotherCutIn.SoloLiveFormationData
namespace Sekai.AnotherCutIn;

class SoloLiveFormationData
{
    public SoloLiveFormationData(SoloLiveAnotherCutInCardData[] cards)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B26;
        goto B7;

    B6:
        // cmp w23, w8
        if (ArmCondition.GE) goto B26;

    B7:
        if (x9 == 0) goto B22;
        if ((w26 & (1UL << 31)) != 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x27 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        // cmp w26, w8
        if (ArmCondition.HS) goto B31;
        UnresolvedCall();
        goto B6;

    B26:
        if (x21 == 0) goto B22;
        goto B28;

    B27:
        if (x21 == 0) goto B22;

    B28:
        // cmp x23, x8
        if (ArmCondition.GE) goto B21;
        if (x8 != 0) goto B27;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B23;
        // cmp x23, x8
        if (ArmCondition.HS) goto B31;
        UnresolvedCall();
        goto B27;

    B21:
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

}
