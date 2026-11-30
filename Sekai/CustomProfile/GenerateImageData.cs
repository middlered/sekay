// Sekai.CustomProfile.GenerateImageData
namespace Sekai.CustomProfile;

class GenerateImageData
{
    public GenerateImageData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public GenerateImageData(int id, string assetBundleName, string fileName, string viewName)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

}
