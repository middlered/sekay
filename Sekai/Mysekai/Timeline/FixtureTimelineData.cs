// Sekai.Mysekai.Timeline.FixtureTimelineData
namespace Sekai.Mysekai.Timeline;

class FixtureTimelineData
{
    public FixtureTimelineData(NPCAvatarPresenter mainCharacter, ICollection<NPCAvatarPresenter> presenters, NPCFixtureTimelineController controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public IReadOnlyList<NPCAvatarPresenter> get_ActionPresenters()
    {
        return Result();
    }

    public NPCFixtureTimelineController get_Controller()
    {
        return Result();
    }

    public NPCAvatarPresenter get_MainCharacter()
    {
        return Result();
    }

}
