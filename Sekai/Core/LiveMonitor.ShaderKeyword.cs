// Sekai.Core.LiveMonitor.ShaderKeyword
namespace Sekai.Core;

class LiveMonitor.ShaderKeyword
{
    static ShaderKeyword()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

}
