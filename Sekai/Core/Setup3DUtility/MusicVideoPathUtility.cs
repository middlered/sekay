// Sekai.Core.Setup3DUtility.MusicVideoPathUtility
namespace Sekai.Core.Setup3DUtility;

class MusicVideoPathUtility
{
    static MusicVideoPathUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        TailCall(Unresolved);
    }

    public static string GetLensFlareManagerDataPath()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static string GetMeshFlareParaControllerPath()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(System.String.Concat);
    }

}
