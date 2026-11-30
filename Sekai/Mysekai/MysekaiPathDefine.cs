// Sekai.Mysekai.MysekaiPathDefine
namespace Sekai.Mysekai;

class MysekaiPathDefine
{
    static MysekaiPathDefine()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Application.temporaryCachePath;
        System.String.Concat(/* … */);
        TailCall(Unresolved);
    }

}
