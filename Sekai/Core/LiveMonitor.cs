// Sekai.Core.LiveMonitor
namespace Sekai.Core;

class LiveMonitor
{
    public LiveMonitor()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Execute()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        // cmp w22, w23
        if (ArmCondition.EQ) goto B13;
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        // cmp w21, w0
        if (ArmCondition.EQ) goto B13;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Renderer.sharedMaterial;
        UnresolvedCall();

    B13:
        // cmp w22, w23
        TailCall(Sekai.Core.LiveMonitor.UpdateMaterial);

    B14:
        UnresolvedCall();
    }

    private Vector4 GetTextureTilingOffset(MusicVideoCameraModel cameraModel, MusicVideoCharacterModel characterModel, Texture texture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #0
        // ccmp w8, #2, #4, ne
        if (ArmCondition.NE) goto B5;

    B4:
        return Result();

    B5:
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (x22 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = Live.Model.MusicVideoCameraModel.MusicVideoSubCameraModel.IsRenderManyCharacter;
        if (x21 == 0) goto B11;
        if (w0 == 0) goto B11;
        _ = Live.Model.MusicVideoCharacterModel.CharacterCount;
        // cmp w0, #2
        if (ArmCondition.GE) goto B16;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x19 == 0) goto B22;
        CallIndirect(x9);
        CallIndirect(x9);
        goto B4;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x8 == 0) goto B22;
        if (x0 == 0) goto B22;
        _ = Live.Model.MusicVideoCharacterModel.CharacterCount;
        goto B4;

    B21:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Application.isPlaying;
        if (w8 == 0) goto B8;
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        UnityEngine.Object.Destroy(/* … */);
        goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Object.DestroyImmediate(/* … */);

    B11:
        TailCall(Unresolved);
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x0 != 0) goto B10;
        goto B14;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B13;
        TailJumpIndirect(x2);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        if (x0 != 0) goto B10;
        goto B14;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B10:
        UnresolvedCall();
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B13;
        TailJumpIndirect(x2);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void OnLateUpdate()
    {
        TailCall(Sekai.Core.LiveMonitor.Execute);
    }

    private void SetTexture(Material material, Texture texture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B10;
        UnityEngine.Material.SetTexture(/* … */);
        TailCall(UnityEngine.Material.SetVector);

    B10:
        UnresolvedCall();
    }

    private void SetTextureSheet(Material material, Texture animationTexture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 == 0) goto B6;

    B3:
        TailCall(UnityEngine.Material.SetTexture);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private void SetTextureSheetValue(Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w22, #2
        if (ArmCondition.LT) goto B4;

    B4:
        // cmp w23, #1
        // cmp w23, #2
        if (ArmCondition.GE) goto B8;
        if (w8 == 0) goto B9;

    B6:
        if (x19 == 0) goto B10;

    B7:
        TailCall(UnityEngine.Material.SetVector);

    B8:
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B10:
        UnresolvedCall();
    }

    private void Setup()
    {
        Core.LiveMonitor.SetupRenderer(/* … */);
        Core.LiveMonitor.SetupMaterial(/* … */);
        return;
    }

    private void SetupMaterial(Renderer renderer, ref Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B5:
        if (w8 == 0) goto B20;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(CP.LogUtility.LogError);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B13:
        if (w8 == 0) goto B21;
        _ = UnityEngine.Application.isPlaying;
        if (w0 == 0) goto B22;

    B15:
        if (x21 == 0) goto B44;
        _ = UnityEngine.Renderer.material;
        UnresolvedCall();
        if (w8 != 0) goto B24;
        goto B26;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B20:
        UnresolvedCall();
        goto B6;

    B21:
        UnresolvedCall();
        _ = UnityEngine.Application.isPlaying;
        if (w0 != 0) goto B15;

    B22:
        if (x21 == 0) goto B44;
        _ = UnityEngine.Renderer.sharedMaterial;
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        if (w8 == 0) goto B26;

    B24:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        goto B43;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;

    B27:
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x21 == 0) goto B44;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B35;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x21 == 0) goto B44;
        UnityEngine.Material.GetTexture(/* … */);
        UnresolvedCall();

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        if (x21 == 0) goto B44;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B43;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        if (x20 == 0) goto B44;
        UnityEngine.Material.GetFloat(/* … */);

    B43:
        TailCall(Sekai.Core.LiveMonitor.UpdateMaterial);

    B44:
        UnresolvedCall();
    }

    private void SetupRenderer(ref Renderer renderer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B4:
        return;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        goto B9;
    }

    private void Start()
    {
        Core.LiveMonitor.SetupRenderer(/* … */);
        Core.LiveMonitor.SetupMaterial(/* … */);
        return;
    }

    private void UpdateBgTilingOffset(Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B10;
        TailCall(UnityEngine.Material.SetVector);

    B10:
        UnresolvedCall();
    }

    private void UpdateManyCharacterShaderKeyword()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Live.Model.MusicVideoModel.IsExistInstance;
        if (w0 == 0) goto B10;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B10:
        return;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B12:
        if (w8 == 0) goto B16;
        if (w8 == 0) goto B17;

    B14:
        if (x8 != 0) goto B18;
        goto B26;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B17:
        UnresolvedCall();
        if (x8 == 0) goto B26;

    B18:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (w8 == 0) goto B24;
        if (x19 == 0) goto B26;
        TailCall(UnityEngine.Material.EnableKeyword);

    B24:
        if (x19 == 0) goto B26;
        TailCall(UnityEngine.Material.DisableKeyword);

    B26:
        UnresolvedCall();
    }

    private void UpdateMaterial(Material material, bool forceRefresh)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        Core.LiveMonitor.UpdateTexture(/* … */);
        Core.LiveMonitor.UpdateTilingOffset(/* … */);
        if (w8 == 0) goto B8;
        Core.LiveMonitor.UpdateBgTilingOffset(/* … */);

    B8:
        Core.LiveMonitor.UpdateManyCharacterShaderKeyword(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B14;
        UnityEngine.Material.SetColor(/* … */);
        UnityEngine.Material.SetFloat(/* … */);
        UnityEngine.Material.SetFloat(/* … */);
        // cmp w8, #0
        UnityEngine.Material.SetFloat(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Material.SetFloat(/* … */);
        UnityEngine.Material.SetColor(/* … */);
        TailCall(UnityEngine.Material.SetInt);

    B14:
        UnresolvedCall();
    }

    private void UpdateShaderKeyword(Material material, string keyword, bool enable)
    {
        if (w3 == 0) goto B3;
        if (x1 == 0) goto B5;
        TailCall(UnityEngine.Material.EnableKeyword);

    B3:
        if (x1 == 0) goto B5;
        TailCall(UnityEngine.Material.DisableKeyword);

    B5:
        UnresolvedCall();
    }

    private void UpdateTexture(Material material, bool forceRefresh)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B23;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B36;
        if (w8 != 0) goto B3;
        if ((w21 & (1UL << 0)) != 0) goto B19;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        goto B50;

    B23:
        if ((w21 & (1UL << 0)) != 0) goto B30;
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B58;

    B30:
        if (w8 == 0) goto B51;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B52;

    B32:
        if ((w8 & (1UL << 0)) == 0) goto B53;

    B33:
        if (w8 == 0) goto B54;

    B34:
        if (x20 != 0) goto B55;
        goto B62;

    B36:
        if ((w21 & (1UL << 0)) != 0) goto B46;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B46;
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;

    B50:
        UnresolvedCall();
        TailCall(Sekai.Core.LiveMonitor.SetTexture);

    B51:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B52:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B54:
        UnresolvedCall();
        if (x20 == 0) goto B62;

    B55:
        UnityEngine.Material.SetTexture(/* … */);

    B56:
        Core.LiveMonitor.SetTextureSheetValue(/* … */);

    B57:
        return;

    B58:
        // cmp w8, w9
        if (ArmCondition.NE) goto B56;
        // cmp w8, w9
        if (ArmCondition.NE) goto B56;
        // cmp w8, w9
        if (ArmCondition.NE) goto B56;
        goto B57;

    B62:
        UnresolvedCall();
    }

    private void UpdateTilingOffset(Material material, Texture texture)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (w8 == 0) goto B13;
        if (x8 == 0) goto B14;

    B12:
        goto B15;

    B13:
        UnresolvedCall();
        if (x8 != 0) goto B12;

    B14:

    B15:
        Core.LiveMonitor.GetTextureTilingOffset(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x19 == 0) goto B19;
        TailCall(UnityEngine.Material.SetVector);

    B19:
        UnresolvedCall();
    }

    public LiveMonitor.ImageType get_Type()
    {
        return Result();
    }

    private Texture get_mainCameraRenderTexture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    private Texture get_subCameraRenderTexture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

}
