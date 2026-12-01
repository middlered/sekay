// Sekai.UI.SpineRenderStudio
namespace Sekai.UI;

class SpineRenderStudio
{
    public SpineRenderStudio()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UI.SpineRenderStudio.UnloadModel(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B12:
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B15;

    B13:
        TailCall(UnityEngine.Object.Destroy);

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B6:
        if (x0 == 0) goto B11;
        UnityEngine.RenderTexture.Release(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B13;

    B15:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B11:
        UnresolvedCall();
    }

    private SpineModelCharacter DuplicateBuildSpineModel(CharacterCacheData charaAsset, SpineModelCharacter model, bool isChangeTexture = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.Object.set_name(/* … */);
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B17;
        UnityEngine.Transform.set_parent(/* … */);
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B17;
        UnityEngine.Transform.set_position(/* … */);
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B17;
        UnityEngine.Transform.set_localPosition(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B17;
        SpineModelCharacter.BuildTextureFromCharacterCacheData(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B17;
        UnityEngine.Transform.set_localScale(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B17;
        SpineModel.set_SortingLayerName(/* … */);
        return Result();

    B17:
        UnresolvedCall();
    }

    public void Initialize()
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

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.RenderTexture>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnityEngine.Camera.set_targetTexture(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;
        goto B13;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B10:
        if (x21 == 0) goto B20;
        if (x8 == 0) goto B20;
        UnresolvedCall();

    B13:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B20;
        if (x19 == 0) goto B20;
        UnityEngine.Transform.set_localScale(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    private IEnumerator LoadBaseModel(Action onError, bool isV2SpineModel)
    {
        // Generated implementations: 6, 1224 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<UI.SpineRenderStudio.<LoadBaseModel>d__21>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    public void LoadModel(string assetBundleName, Action<bool> onFinished)
    {
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B4;
        if (x19 == 0) goto B3;
        CallIndirect(x8);

    B3:
        return;

    B4:
        UI.SpineRenderStudio.UnloadModel(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<UI.SpineRenderStudio.<LoadModelCore>d__18>(/* … */);
        if (x21 == 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);

    B9:
        UnresolvedCall();
    }

    private IEnumerator LoadModelCore(Action<bool> onFinished)
    {
        // Generated implementations: 9, 1980 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<UI.SpineRenderStudio.<LoadModelCore>d__18>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B5:
        UnresolvedCall();
    }

    private void UnloadModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B17;

    B11:
        return;

    B20:
        if (x0 == 0) goto B15;
        CharacterCacheData.UnloadTexture(/* … */);
        if (x0 == 0) goto B15;
        CharacterCacheData.UnloadBundle(/* … */);
        if (w9 == 0) goto B27;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;
        goto B28;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B13:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnityEngine.Object.Destroy(/* … */);

    B17:
        UnresolvedCall();
        TailCall(Unresolved);

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B28:
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B26;
        goto B25;

    B15:
        UnresolvedCall();
    }

    public SpineModelCharacter get_Model()
    {
        return Result();
    }

    public RenderTexture get_RenderTexture()
    {
        return Result();
    }

    private void set_RenderTexture(RenderTexture value)
    {
        TailCall(Unresolved);
    }

}
