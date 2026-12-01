// Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>
namespace Sekai.Mysekai;

class MysekaiSingletonMonoBehaviour<object>
{
    protected MysekaiSingletonMonoBehaviour()
    {
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    protected override void OnInitialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B11;
        CP.SingletonMonoBehaviour<object>.OnInitialize(/* … */);
        if (w8 == 0) goto B13;
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B5:
        if (w8 == 0) goto B10;

    B6:
        if (x0 == 0) goto B11;

    B7:
        TailCall(Unresolved);

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B10:
        UnresolvedCall();
        if (x0 != 0) goto B7;

    B11:
        UnresolvedCall();
    }

}
