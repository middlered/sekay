// Sekai.Core.SekaiFlareLight.Property
namespace Sekai.Core;

class SekaiFlareLight.Property
{
    static Property()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        TailCall(Unresolved);
    }

}
