// Sekai.CustomProfile.GenerateGeneralData
namespace Sekai.CustomProfile;

class GenerateGeneralData
{
    public GenerateGeneralData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public GenerateGeneralData(string resourceFolderPath, string fileName, string viewName, int resourceID)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
