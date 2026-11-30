// Sekai.Sandbox.FittingRoom.ModelViewAccessoryAssetBundleData
namespace Sekai.Sandbox.FittingRoom;

class ModelViewAccessoryAssetBundleData
{
    public ModelViewAccessoryAssetBundleData(string assetBundleName, string dropdownText)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B6;
        _ = System.Text.RegularExpressions.Capture.Value;

    B6:
        // cmp x0, #0
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public string get_AssetBundleName()
    {
        return Result();
    }

    public string get_DropdownText()
    {
        return Result();
    }

    public string get_Locator()
    {
        return Result();
    }

}
