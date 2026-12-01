// Sekai.Mysekai.SecretShopListItemView
namespace Sekai.Mysekai;

class SecretShopListItemView
{
    public SecretShopListItemView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Dispose()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiBlueprint3DPreview.Dispose);

    B5:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiBlueprint3DPreview.Dispose);

    B5:
        UnresolvedCall();
    }

    public void Setup(SecretShopListItemViewModel secretShopListItemViewModel)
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

    B2:
        if (x19 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (x0 == 0) goto B40;
        UI.CustomTextMesh.SetText(/* … */);
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B40;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B40;
        UIPartsBlueprintIcon.Setup(/* … */);
        if (x0 == 0) goto B40;
        // cmp w8, #0
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B40;
        // cmp w8, #0
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B40;
        // cmp w8, #0
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        Mysekai.SecretShopListItemView.SetupSelectedButton(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x21 == 0) goto B40;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B40;
        UnityEngine.UI.Image.set_type(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x21 == 0) goto B40;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B40;
        UnityEngine.UI.Image.set_type(/* … */);
        if (w8 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (w8 != 0) goto B25;
        goto B24;

    B21:
        if (w8 != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        ColorUtility.ColorCodeToColor(/* … */);
        if (x21 == 0) goto B40;
        CallIndirect(x9);
        if (x0 == 0) goto B40;
        UI.CustomImage.set_Alpha(/* … */);
        if (x0 == 0) goto B40;
        CallIndirect(x9);
        if (x21 == 0) goto B40;
        CallIndirect(x9);
        if (x0 == 0) goto B40;
        UI.CustomImage.set_Alpha(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x21 == 0) goto B40;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x21 == 0) goto B40;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x21 == 0) goto B40;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (x0 == 0) goto B40;
        UnityEngine.UI.Image.set_type(/* … */);
        // cmp w8, #0
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B40;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        return;

    B23:
        if (w8 != 0) goto B25;
        goto B24;

    B40:
        UnresolvedCall();
    }

    private UniTask SetupPreviewAsync(MasterMysekaiBlueprint masterMysekaiBlueprint)
    {
        // Async MoveNext: 1000 bytes, 54 blocks, 19 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.CreateTextureAsync x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.Dispose x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Async call: UnityEngine.UI.RawImage.set_texture x1
        // Generated implementations: 2, 1012 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void SetupSelectedButton(SecretShopListItemViewModel secretShopListItemViewModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);

    B6:
        if (x0 == 0) goto B8;
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B8:
        UnresolvedCall();
    }

}
