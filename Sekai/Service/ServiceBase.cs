// Sekai.Service.ServiceBase
namespace Sekai.Service;

class ServiceBase
{
    protected ServiceBase()
    {
        TailCall(System.Object..ctor);
    }

    protected void Check()
    {
        // cmp w8, #3
        if (ArmCondition.EQ) goto B5;
        return;

    B5:
        System.Int32.ToString(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Service.ServiceException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    protected int get_httpStatusCode()
    {
        return Result();
    }

    protected void set_httpStatusCode(int value)
    {
        return;
    }

}
