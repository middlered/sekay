// Sekai.UIPartsBlueprintIcon
namespace Sekai;

class UIPartsBlueprintIcon
{
    public UIPartsBlueprintIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        AssetBundleNames.GetMysekaiCategoryIconName(/* … */);
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.UI.UITextureLoader.Load);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        AssetBundleNames.GetMysekaiCategoryIconName(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
