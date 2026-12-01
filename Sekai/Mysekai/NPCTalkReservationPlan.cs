// Sekai.Mysekai.NPCTalkReservationPlan
namespace Sekai.Mysekai;

class NPCTalkReservationPlan
{
    public NPCTalkReservationPlan(long planId, IReadOnlyList<NPCAvatarPresenter> reservedMembers)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B4;
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        goto B5;

    B4:
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B5:
        TailCall(Unresolved);
    }

    public long get_PlanId()
    {
        return Result();
    }

    public IReadOnlyList<NPCAvatarPresenter> get_ReservedMembers()
    {
        return Result();
    }

}
