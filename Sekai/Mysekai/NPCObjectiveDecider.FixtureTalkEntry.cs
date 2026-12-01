// Sekai.Mysekai.NPCObjectiveDecider.FixtureTalkEntry
namespace Sekai.Mysekai;

class NPCObjectiveDecider.FixtureTalkEntry
{
    public FixtureTalkEntry(NPCObjectiveDecider decider)
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public bool TryCreatePlan(out NPCObjectivePlan plan)
    {
        if (x8 == 0) goto B7;
        Mysekai.NPCObjectiveDecider.HasUnreadTalk(/* … */);
        if (w8 == 0) goto B4;
        if (x0 == 0) goto B7;
        Mysekai.NPCObjectiveDecider.CreateYetReadFixtureTalkPlan(/* … */);
        goto B6;

    B4:
        if (x0 == 0) goto B7;
        Mysekai.NPCObjectiveDecider.CreateFixtureTalkSubTreePlan(/* … */);

    B6:
        UnresolvedCall();
        // cmp x8, #0
        return Result();

    B7:
        UnresolvedCall();
    }

    public float get_Percent()
    {
        TailCall(Sekai.ClientConfig.Mysekai.get_NPCLotteryFixtureTalkPercent);
    }

}
