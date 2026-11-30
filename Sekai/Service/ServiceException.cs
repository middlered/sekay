// Sekai.Service.ServiceException
namespace Sekai.Service;

class ServiceException
{
    public ServiceException(int httpStatusCode, string message)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        CallConstructor<System.Exception>(/* … */);
        return Result();
    }

    public ServiceException(string message)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(System.Exception..ctor);
    }

}
