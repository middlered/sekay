// Sekai.Mysekai.NPCObjectivePlan
namespace Sekai.Mysekai;

class NPCObjectivePlan
{
    public NPCObjectivePlan(Func<NPCUpperStateBase> createUpper, Func<NPCUpperStateResult, NPCLowerStateBase> createLowerOverride, FixtureController targetFixture, Nullable<Vector3> actionPointPosition, NPCAvatarAITalkData talkData)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public Nullable<Vector3> get_ActionPointPosition()
    {
        return Result();
    }

    public Func<NPCUpperStateResult, NPCLowerStateBase> get_CreateLowerOverride()
    {
        return Result();
    }

    public Func<NPCUpperStateBase> get_CreateUpper()
    {
        return Result();
    }

    public NPCAvatarAITalkData get_TalkData()
    {
        return Result();
    }

    public FixtureController get_TargetFixture()
    {
        return Result();
    }

}
