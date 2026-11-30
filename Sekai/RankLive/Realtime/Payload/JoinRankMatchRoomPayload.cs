// Sekai.RankLive.Realtime.Payload.JoinRankMatchRoomPayload
namespace Sekai.RankLive.Realtime.Payload;

class JoinRankMatchRoomPayload
{
    public override string ToString()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B21;
        if (x0 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B5:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B8:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B11:
        // cmp w8, #2
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B14:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B17:
        // cmp w8, #4
        if (ArmCondition.LS) goto B19;
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnresolvedCall();
    }

}
