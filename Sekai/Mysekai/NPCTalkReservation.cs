// Sekai.Mysekai.NPCTalkReservation
namespace Sekai.Mysekai;

class NPCTalkReservation
{
    public NPCTalkReservation(NPCTalkReservationKind kind, long planId, NPCAvatarAITalkData mainPlanTalkData, NPCAvatarAITalkData memberTalkData)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Time.time;
        return Result();
    }

    public float get_IssuedTime()
    {
        return Result();
    }

    public NPCTalkReservationKind get_Kind()
    {
        return Result();
    }

    public int get_MainCharacterUnitId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B5:
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public NPCAvatarAITalkData get_MainPlanTalkData()
    {
        return Result();
    }

    public NPCAvatarAITalkData get_MemberTalkData()
    {
        return Result();
    }

    public long get_PlanId()
    {
        return Result();
    }

    public FixtureController get_TargetFixture()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.NPCAvatarAITalkData.get_TargetFixture);

    B2:
        return Result();
    }

}
