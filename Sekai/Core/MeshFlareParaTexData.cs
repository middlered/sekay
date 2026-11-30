// Sekai.Core.MeshFlareParaTexData
namespace Sekai.Core;

class MeshFlareParaTexData
{
    public MeshFlareParaTexData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.ScriptableObject..ctor);
    }

    public Texture2D[] get_Texture2Ds()
    {
        return Result();
    }

}
