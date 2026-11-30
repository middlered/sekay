// Sekai.Mysekai.UIPartsBlueprintThumbnail
namespace Sekai.Mysekai;

class UIPartsBlueprintThumbnail
{
    public UIPartsBlueprintThumbnail()
    {
        TailCall(Sekai.UIPartsItemThumbnail..ctor);
    }

    public void Setup(UserResource userResource, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
    {
        if (x1 == 0) goto B3;
        UIPartsItemThumbnail.SetupMysekaiBlueprintThumbnail(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.UIPartsBlueprintIcon.Setup);

    B3:
        UnresolvedCall();
    }

    public void Setup(int blueprintId, Action<AssetManager.BundleElement> onSuccess, Action<AssetManager.BundleElement> onError)
    {
        UIPartsItemThumbnail.SetupMysekaiBlueprintThumbnail(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsBlueprintIcon.Setup);

    B2:
        UnresolvedCall();
    }

}
