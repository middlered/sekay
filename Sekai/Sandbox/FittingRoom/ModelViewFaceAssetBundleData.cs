// Sekai.Sandbox.FittingRoom.ModelViewFaceAssetBundleData
namespace Sekai.Sandbox.FittingRoom;

class ModelViewFaceAssetBundleData
{
    public ModelViewFaceAssetBundleData(string assetBundleName, MasterGameCharacter gameCharacter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Text.RegularExpressions.Regex.Matches(/* … */);
        System.String.Concat<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Text.RegularExpressions.Regex.Replace(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public string get_AssetBundleId()
    {
        return Result();
    }

    public string get_AssetBundleName()
    {
        return Result();
    }

    public MasterGameCharacter get_GameCharacter()
    {
        return Result();
    }

    public string get_PartsVariation()
    {
        return Result();
    }

}
