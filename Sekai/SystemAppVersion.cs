// Sekai.SystemAppVersion
namespace Sekai;

class SystemAppVersion
{
    public SystemAppVersion()
    {
        TailCall(System.Object..ctor);
    }

    public bool get_IsSnapshot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(System.String.op_Equality);
    }

}
