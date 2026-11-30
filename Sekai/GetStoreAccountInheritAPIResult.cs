// Sekai.GetStoreAccountInheritAPIResult
namespace Sekai;

class GetStoreAccountInheritAPIResult
{
    public GetStoreAccountInheritAPIResult(bool isSucceeded, UserGamedata foundUserGameData)
    {
        TailCall(Unresolved);
    }

    public bool get_ExistsLinkedGameData()
    {
        // cmp x8, #0
        return Result();
    }

    public UserGamedata get_FoundUserGameData()
    {
        return Result();
    }

    public bool get_IsSucceeded()
    {
        return Result();
    }

}
