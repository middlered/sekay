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
        if (w8 == 0) goto B32;
        if (x1 == 0) goto B15;

    B31:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B18;
        goto B29;

    B32:
        UnresolvedCall();
        if (x1 != 0) goto B31;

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
        if (w8 == 0) goto B34;
        if (x1 == 0) goto B25;

    B38:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B40;
        goto B29;

    B34:
        UnresolvedCall();
        if (x1 != 0) goto B38;

    B25:
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B29;

    B40:
        UI.UITextureLoader.Unload(/* … */);
        if (x0 == 0) goto B29;
        TailCall(Sekai.UI.UITextureLoader.ClearTexture);

    B29:
        UnresolvedCall();
    }

    public UniTask RefreshAsync(SecretShopResultViewModel viewModel, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1148 bytes, 79 blocks, 32 conditional branches.
        // Async call: Sekai.UI.CustomTextMesh.SetText x1
        // Async call: Sekai.UI.UITextureLoader.ClearTexture x1
        // Async call: Sekai.UI.UITextureLoader.LoadAsync x1
        // Async call: Sekai.UI.UITextureLoader.SetLoadOption x1
        // Async call: Sekai.UI.UITextureLoader.Unload x2
        // Async call: Sekai.UI.UITextureLoader.get_RawImage x2
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: UnityEngine.Behaviour.set_enabled x4
        // Generated implementations: 2, 1160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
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
        if (x0 == 0) goto B46;
        Mysekai.SecretShopHeaderView.Setup(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B46;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B46;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B46;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B46;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x19 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B46;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B12;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B46;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B46;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B46;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B46;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x8 == 0) goto B46;

    B24:
        // cmp w27, w9
        if (ArmCondition.GE) goto B30;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B46;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x8 != 0) goto B24;

    B46:
        UnresolvedCall();

    B30:
        if (x19 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B37;

    B33:
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B46;
        UnityEngine.Renderer.set_material(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B33;

    B37:
        if (x20 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B44;

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x19 == 0) goto B46;
        UnityEngine.Renderer.set_material(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B40;

    B44:
        return;
    }

    private void SwitchThumbnailVisual(bool useThumbnail)
    {
        if (x0 == 0) goto B4;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B4;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B4:
        UnresolvedCall();
    }

}
