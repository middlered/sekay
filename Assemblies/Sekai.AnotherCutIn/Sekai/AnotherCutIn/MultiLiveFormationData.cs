// Sekai.AnotherCutIn.MultiLiveFormationData
namespace Sekai.AnotherCutIn;

class MultiLiveFormationData
{
    public MultiLiveFormationData(int leaderSlotIndex, MultiLiveAnotherCutInSlot slot1, MultiLiveAnotherCutInSlot slot2, MultiLiveAnotherCutInSlot slot3, MultiLiveAnotherCutInSlot slot4)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B18;
        if (x24 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B5:
        if (w8 == 0) goto B16;
        UnresolvedCall();
        if (x23 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B16;
        UnresolvedCall();
        if (x21 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B11:
        // cmp w8, #2
        if (ArmCondition.LS) goto B16;
        UnresolvedCall();
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B14:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B16;
        UnresolvedCall();
        TailCall(Unresolved);

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();

    B18:
        UnresolvedCall();
    }

    public MultiLiveFormationData(int leaderSlotIndex, MultiLiveAnotherCutInSlot[] slots)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

}
