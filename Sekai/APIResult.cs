// Sekai.APIResult
namespace Sekai;

class APIResult
{
    public APIResult(APIState state, ClientErrorResponse errorResponse)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public ClientErrorInfomation get_ClientErrorInfo()
    {
        return Result();
    }

    public APIState get_State()
    {
        return Result();
    }

    private void set_ClientErrorInfo(ClientErrorInfomation value)
    {
        TailCall(Unresolved);
    }

    public void set_State(APIState value)
    {
        return;
    }

}
