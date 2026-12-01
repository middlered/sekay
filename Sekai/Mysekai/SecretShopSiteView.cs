// Sekai.Mysekai.SecretShopSiteView
namespace Sekai.Mysekai;

class SecretShopSiteView
{
    public SecretShopSiteView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        Extensions.TransformExtensions.DestroyAllChildren(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (w8 == 0) goto B15;
        if (x1 != 0) goto B17;
        goto B9;

    B15:
        UnresolvedCall();
        if (x1 != 0) goto B17;

    B9:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B13:
        UnresolvedCall();
    }

    public void Setup()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B22;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnityEngine.Object.Instantiate<object>(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B22;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B22;
        UnityEngine.UI.Image.set_type(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B22;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x25 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B22;
        UnityEngine.UI.Image.set_sprite(/* … */);
        UnityEngine.UI.Image.set_type(/* … */);
        // cmp w26, w8
        if (ArmCondition.LT) goto B13;

    B17:
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B22;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x19 == 0) goto B22;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B22:
        UnresolvedCall();
    }

}
