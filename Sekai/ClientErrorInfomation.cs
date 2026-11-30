// Sekai.ClientErrorInfomation
namespace Sekai;

class ClientErrorInfomation
{
    public ClientErrorInfomation()
    {
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public ClientErrorResponse get_Response()
    {
        return Result();
    }

    public void set_Response(ClientErrorResponse value)
    {
        TailCall(Unresolved);
    }

}
