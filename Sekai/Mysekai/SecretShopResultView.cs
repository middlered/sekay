// Sekai.Mysekai.SecretShopResultView
namespace Sekai.Mysekai;

class SecretShopResultView
{
    public SecretShopResultView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        // Generated implementations: 2, 64 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B29;
        if (x0 == 0) goto B29;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (w8 == 0) goto B14;
        if (x21 == 0) goto B15;

    B12:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B18;
        goto B29;

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B29;

    B18:
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B29;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (w8 == 0) goto B24;
        if (x20 != 0) goto B28;
        goto B25;

    B24:
        UnresolvedCall();
        if (x20 != 0) goto B28;

    B25:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B29:
        UnresolvedCall();
    }

    public void Refresh(SecretShopResultViewModel viewModel)
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B3:
        return;

    B4:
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B45;
        Mysekai.SecretShopHeaderView.Setup(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B45;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B45;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B45;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B45;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x19 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B45;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B12;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B45;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B45;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B45;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B45;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x8 == 0) goto B45;

    B24:
        // cmp w27, w9
        if (ArmCondition.GE) goto B30;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B45;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 != 0) goto B24;
        goto B45;

    B30:
        if (x19 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.LT) goto B37;

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B45;
        UnityEngine.Renderer.set_material(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B33;

    B37:
        if (x20 == 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.LT) goto B44;

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x19 == 0) goto B45;
        UnityEngine.Renderer.set_material(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B40;

    B44:
        return;

    B45:
        UnresolvedCall();
    }

}
