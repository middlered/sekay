// Sekai.Mysekai.SecretShopStartUpView
namespace Sekai.Mysekai;

class SecretShopStartUpView
{
    public SecretShopStartUpView()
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
        if (x0 == 0) goto B14;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B14;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (w8 == 0) goto B16;
        if (x1 != 0) goto B18;
        goto B10;

    B16:
        UnresolvedCall();
        if (x1 != 0) goto B18;

    B10:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B14:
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B19;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B19;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.UI.Image.set_type(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B19;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B19;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x20 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x19 == 0) goto B19;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B14;

    B18:
        return;

    B19:
        UnresolvedCall();
    }

}
