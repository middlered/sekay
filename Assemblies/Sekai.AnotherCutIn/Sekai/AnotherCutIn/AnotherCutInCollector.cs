// Sekai.AnotherCutIn.AnotherCutInCollector
namespace Sekai.AnotherCutIn;

class AnotherCutInCollector
{
    public AnotherCutInCollector(int unlockMasterRank)
    {
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    public MultiLiveAnotherCutInCollectResultCollection CollectMultiPlay(MultiLiveFormationData[] formations)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B43;
        if (w8 == 0) goto B44;
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.LT) goto B18;
        if (x21 == 0) goto B14;
        goto B10;

    B9:
        if (ArmCondition.EQ) goto B18;

    B10:
        if (x11 == 0) goto B43;
        if ((w11 & (1UL << 31)) != 0) goto B9;
        // cmp w11, w12
        if (ArmCondition.HS) goto B44;
        goto B9;

    B14:

    B15:
        if (x10 == 0) goto B43;
        if ((w10 & (1UL << 31)) == 0) goto B43;
        if (ArmCondition.NE) goto B15;

    B18:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B42;

    B20:
        if (x24 == 0) goto B43;
        if (x8 == 0) goto B43;
        UnresolvedCall();
        if (x10 == 0) goto B43;
        if (x0 == 0) goto B38;

    B25:
        // cmp w9, w11
        if (ArmCondition.GE) goto B30;
        // cmp w9, w11
        if (ArmCondition.HS) goto B44;
        if (x10 == 0) goto B43;
        // cmp w10, #0
        // ccmp w10, w12, #0, ne
        if (x10 != 0) goto B25;
        goto B43;

    B30:
        // cmp w11, #1
        if (ArmCondition.LT) goto B39;
        if (x21 == 0) goto B43;
        goto B34;

    B33:
        // cmp x10, x9
        if (ArmCondition.EQ) goto B39;

    B34:
        // cmp x11, x9
        if (ArmCondition.EQ) goto B44;
        if (w12 != 0) goto B33;
        // cmp x9, x12
        if (ArmCondition.HS) goto B44;
        goto B33;

    B38:
        // cmp w8, #1
        if (ArmCondition.GE) goto B43;

    B39:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B43;
        // cmp x26, x8
        if (ArmCondition.HS) goto B44;
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.LT) goto B20;

    B42:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
    }

    public AnotherCutInCollectResult CollectSinglePlay(SoloLiveFormationData formation)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B19;
        if (x8 == 0) goto B19;
        UnresolvedCall();
        if (x9 == 0) goto B19;
        // cmp w8, #1
        if (x0 == 0) goto B13;
        if (ArmCondition.LT) goto B18;
        goto B9;

    B8:
        if (ArmCondition.EQ) goto B18;

    B9:
        if (x10 == 0) goto B19;
        if ((w11 & (1UL << 31)) != 0) goto B8;
        // cmp w11, w12
        if (ArmCondition.HS) goto B20;
        // cmp w12, #0
        // ccmp w12, w10, #0, ne
        goto B8;

    B13:
        if (ArmCondition.LT) goto B18;

    B15:
        if (x10 == 0) goto B19;
        if ((w10 & (1UL << 31)) == 0) goto B19;
        if (ArmCondition.NE) goto B15;

    B18:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    private bool IsUnlockAnotherCutIn(MultiLiveAnotherCutInSlot slot)
    {
        if (x1 == 0) goto B2;
        // cmp w9, #0
        // ccmp w9, w8, #0, ne
        return Result();

    B2:
        UnresolvedCall();
    }

    private bool IsUnlockAnotherCutIn(int cardMasterRank, bool isAnotherCutIn)
    {
        // cmp w8, w1
        return Result();
    }

}
