// Sekai.Mysekai.NPCObjectiveDecider.AlreadyReadFixtureTalkEntry
namespace Sekai.Mysekai;

class NPCObjectiveDecider.AlreadyReadFixtureTalkEntry
{
    public AlreadyReadFixtureTalkEntry(NPCObjectiveDecider decider)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public bool TryCreatePlan(out NPCObjectivePlan plan)
    {
        if (x0 == 0) goto B2;
        Mysekai.NPCObjectiveDecider.CreateFixtureTalkSubTreePlan(/* … */);
        UnresolvedCall();
        // cmp x8, #0
        return Result();

    B2:
        UnresolvedCall();
    }

    public float get_Percent()
    {
        TailCall(Sekai.ClientConfig.Mysekai.get_NPCLotteryAlreadyReadFixtureTalkPercent);
    }

}
