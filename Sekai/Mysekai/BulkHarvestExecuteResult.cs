// Sekai.Mysekai.BulkHarvestExecuteResult
namespace Sekai.Mysekai;

class BulkHarvestExecuteResult
{
    public BulkHarvestExecuteResult(UserMysekaiSiteBulkHarvestResponse response, string errorCode)
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public string get_ErrorCode()
    {
        return Result();
    }

    public bool get_IsPassInvalid()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(System.String.op_Equality);
    }

    public bool get_IsSuccess()
    {
        // cmp x8, #0
        return Result();
    }

    public UserMysekaiSiteBulkHarvestResponse get_Response()
    {
        return Result();
    }

}
