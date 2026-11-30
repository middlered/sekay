// Sekai.RankLive.Realtime.Payload.JoinRoomPayloadV2
namespace Sekai.RankLive.Realtime.Payload;

class JoinRoomPayloadV2
{
    public override string ToString()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B24;
        if (x21 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B5:
        if (w8 == 0) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B11:
        // cmp w8, #2
        if (ArmCondition.LS) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B14:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B17:
        // cmp w8, #4
        if (ArmCondition.LS) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B23;

    B20:
        // cmp w8, #5
        if (ArmCondition.LS) goto B22;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

}
