// Sekai.ClientErrorResponse
namespace Sekai;

class ClientErrorResponse
{
    public ClientErrorResponse()
    {
        TailCall(System.Object..ctor);
    }

    public string get_ErrorCode()
    {
        return Result();
    }

    public string get_ErrorMessage()
    {
        return Result();
    }

    public uint get_HttpStatus()
    {
        return Result();
    }

    public void set_ErrorCode(string value)
    {
        TailCall(Unresolved);
    }

    public void set_ErrorMessage(string value)
    {
        TailCall(Unresolved);
    }

    public void set_HttpStatus(uint value)
    {
        return;
    }

}
