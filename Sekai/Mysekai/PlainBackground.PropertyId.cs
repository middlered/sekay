// Sekai.Mysekai.PlainBackground.PropertyId
namespace Sekai.Mysekai;

class PlainBackground.PropertyId
{
    static PropertyId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

}
