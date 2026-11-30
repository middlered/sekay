// Sekai.PostStoreAccountInheritAPIResult
namespace Sekai;

class PostStoreAccountInheritAPIResult
{
    public PostStoreAccountInheritAPIResult(bool isSucceeded, PostStoreAccountInheritAPIResponse apiResponse)
    {
        TailCall(Unresolved);
    }

    public PostStoreAccountInheritAPIResponse get_APIResponse()
    {
        return Result();
    }

    public bool get_IsSucceeded()
    {
        return Result();
    }

}
