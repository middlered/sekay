// Sekai.Mysekai.Debugging.DebugAutoPlayManager
namespace Sekai.Mysekai.Debugging;

class DebugAutoPlayManager
{
    public DebugAutoPlayManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Mysekai.MysekaiSingletonMonoBehaviour<object>..ctor);
    }

}
