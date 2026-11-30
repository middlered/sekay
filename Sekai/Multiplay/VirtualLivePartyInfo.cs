// Sekai.Multiplay.VirtualLivePartyInfo
namespace Sekai.Multiplay;

class VirtualLivePartyInfo
{
    public VirtualLivePartyInfo(int maxPlayer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.LT) goto B9;

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B10;
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B12;

    B7:
        // cmp x21, x8
        if (ArmCondition.HS) goto B11;
        UnresolvedCall();
        // cmp x24, x21
        if (ArmCondition.NE) goto B4;

    B9:
        return Result();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
    }

    public VirtualLivePartyMember GetPartyMember(string userId)
    {
        if (x8 == 0) goto B6;

    B2:
        // cmp w9, w10
        if (ArmCondition.GE) goto B7;
        if (x8 == 0) goto B6;
        System.String.op_Equality(/* … */);
        if (w0 != 0) goto B8;
        if (x8 != 0) goto B2;

    B6:
        UnresolvedCall();

    B7:
        return Result();

    B8:
        if (x8 == 0) goto B6;
        // cmp w9, w10
        if (ArmCondition.HS) goto B11;
        return Result();

    B11:
        UnresolvedCall();
    }

    public void Reset()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        Multiplay.VirtualLivePartyMember.Reset(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

}
