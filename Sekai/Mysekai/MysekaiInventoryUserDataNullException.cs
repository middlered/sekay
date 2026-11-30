// Sekai.Mysekai.MysekaiInventoryUserDataNullException
namespace Sekai.Mysekai;

class MysekaiInventoryUserDataNullException
{
    public MysekaiInventoryUserDataNullException(string message = "")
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
