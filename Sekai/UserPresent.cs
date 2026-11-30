// Sekai.UserPresent
namespace Sekai;

class UserPresent
{
    public UserPresent(List<UserPresentData> presents, List<UserPresentHistoryData> presentHistories)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public IReadOnlyList<UserPresentHistoryData> get_PresentHistories()
    {
        return Result();
    }

    public IReadOnlyList<UserPresentData> get_Presents()
    {
        return Result();
    }

}
