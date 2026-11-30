// Sekai.EventLiveResult.EventResultBackground
namespace Sekai.EventLiveResult;

class EventResultBackground
{
    public EventResultBackground()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Blur(Texture2D texture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B10;

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;
        goto B16;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        if (x20 == 0) goto B23;
        CallIndirect(x9);
        CallIndirect(x9);
        UnresolvedCall();
        // cmp w22, #0
        // cmp w23, #0
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B11:
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x23 == 0) goto B23;
        UnityEngine.Material.SetFloat(/* … */);
        if (x0 == 0) goto B23;
        UnityEngine.Object.set_hideFlags(/* … */);

    B16:
        if (x20 == 0) goto B23;
        _ = UnityEngine.Object.name;
        if (x23 == 0) goto B23;
        UnityEngine.Object.set_name(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Graphics.Blit(/* … */);
        if (x0 == 0) goto B23;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B23;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B23:
        UnresolvedCall();
    }

    private void OnLoad(AssetManager.BundleElement element)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B28;
        // cmp w8, #8
        if (ArmCondition.NE) goto B23;
        if (x8 == 0) goto B15;
        // cmp x10, x9
        if (w8 == 0) goto B16;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B7:
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B9:
        if (w8 == 0) goto B26;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B15:
        if (w8 != 0) goto B6;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B17:
        EventLiveResult.EventResultBackground.Blur(/* … */);
        if (x0 == 0) goto B28;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        if (x0 == 0) goto B28;
        _ = UI.UITextureLoader.RawImage;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B28;
        UnityEngine.Transform.set_localScale(/* … */);

    B23:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B28:
        UnresolvedCall();
    }

    public void Release()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.RenderTexture.Release(/* … */);

    B4:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnityEngine.Object.Destroy(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B10:
        return;
    }

    public void Setup(MasterEvent master, Action<AssetManager.BundleElement> onLoaded)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x21 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetEventScreenBundleName(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Sekai.UI.UITextureLoader.Load);

    B7:
        UnresolvedCall();
    }

}
