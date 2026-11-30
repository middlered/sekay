// Sekai.Multiplay.MultiLivePartyInfo
namespace Sekai.Multiplay;

class MultiLivePartyInfo
{
    public MultiLivePartyInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (w9 == 0) goto B14;
        if (x8 == 0) goto B13;
        // tst w9, #0xfffffffe
        if (ArmCondition.EQ) goto B14;
        if (x8 == 0) goto B13;
        // cmp x9, #3
        if (ArmCondition.LO) goto B14;
        if (x8 == 0) goto B13;
        // tst w9, #0xfffffffc
        if (ArmCondition.EQ) goto B14;
        if (x8 == 0) goto B13;
        // cmp x9, #5
        if (ArmCondition.LO) goto B14;
        return Result();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
    }

    public MultiLivePartyInfo(List<PlayerInfo> inputMembers)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B5:
        if (x8 == 0) goto B21;
        // cmp x21, x9
        if (ArmCondition.HS) goto B22;
        if (x24 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp x21, x8
        if (ArmCondition.HS) goto B22;
        Multiplay.MultiLivePartyMember.Setup(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B5;
        // cmp w21, #4
        if (ArmCondition.LE) goto B13;

    B11:
        return Result();

    B12:

    B13:
        goto B15;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x23, #0x368
        if (ArmCondition.EQ) goto B11;

    B15:
        if (x8 == 0) goto B21;
        // cmp x22, x9
        if (ArmCondition.HS) goto B22;
        if (x26 == 0) goto B21;
        // cmp x22, x8
        if (ArmCondition.HS) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        goto B14;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public void Reset()
    {
        if (x21 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B9;
        // cmp x23, x8
        if (ArmCondition.HS) goto B10;
        // cmp x23, w8, sxtw
        if (ArmCondition.LT) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
    }

    public int get_MemberCount()
    {
        if (x8 == 0) goto B4;

    B2:
        // cmp x21, x10
        if (ArmCondition.GE) goto B5;
        System.String.IsNullOrEmpty(/* … */);
        if (x8 != 0) goto B2;

    B4:
        UnresolvedCall();

    B5:
        return Result();
    }

}
