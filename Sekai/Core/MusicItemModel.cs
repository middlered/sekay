// Sekai.Core.MusicItemModel
namespace Sekai.Core;

class MusicItemModel
{
    public MusicItemModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w9 == 0) goto B6;
        goto B7;

    B6:
        UnresolvedCall();
        if (w9 == 0) goto B9;

    B7:

    B8:
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B9:
        UnresolvedCall();
        if (w9 != 0) goto B8;
        UnresolvedCall();
        goto B8;
    }

    private void LateUpdate()
    {
        Core.MusicItemModel.UpdateMaterial(/* … */);
        TailCall(Sekai.Core.MusicItemModel.UpdateReflection);
    }

    public void SetOpacity(float opacity)
    {
        return;
    }

    public void SetPositionAdjust(float offset)
    {
        // Generated implementations: 1, 96 bytes total.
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
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B23;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B23;
        // cmp x8, #0
        // ccmp w8, #1, #8, ne
        if (ArmCondition.GE) goto B12;

    B11:
        return;

    B12:
        goto B15;

    B13:
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Transform.set_localPosition(/* … */);

    B14:
        // cmp w22, w8
        if (ArmCondition.GE) goto B11;

    B15:
        if (x21 == 0) goto B23;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x20 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B20:
        if (x0 == 0) goto B23;
        Core.KeyboardAdjuster.AdjustHeelOffset(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B20;
        goto B14;

    B23:
        UnresolvedCall();
    }

    public void SetScaleAdjust(float height)
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B17;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x19 == 0) goto B18;
        UnityEngine.Transform.set_localScale(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public void SetUVScaleAndOffset(Vector2 scale, Vector2 offset)
    {
        return;
    }

    public void Setup(float height, float offset)
    {
        Core.MusicItemModel.SetScaleAdjust(/* … */);
        TailCall(Sekai.Core.MusicItemModel.SetPositionAdjust);
    }

    private void SetupMaterialData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 != 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B18;

    B5:
        if (x9 != 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B7:
        goto B10;

    B8:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B9:
        if (x8 == 0) goto B17;

    B10:
        // cmp x25, x9
        if (ArmCondition.GE) goto B18;
        if (x0 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        if (x23 == 0) goto B17;
        UnresolvedCall();
        UnityEngine.Rendering.CoreUtils.CreateEngineMaterial(/* … */);
        UnresolvedCall();
        if (x0 != 0) goto B8;

    B17:
        UnresolvedCall();

    B18:
        return;
    }

    private void Start()
    {
        Core.MusicItemModel.UpdateFormationId(/* … */);
        Core.MusicItemModel.UpdateMaterial(/* … */);
        TailCall(Sekai.Core.MusicItemModel.UpdateReflection);
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Rendering.SekaiMusicItemSettings.UnregisterTransparentMusicItem);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Rendering.SekaiMusicItemSettings.UnregisterTransparentMusicItem);
    }

    private void UpdateFormationId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        goto B6;

    B5:
        if (x8 == 0) goto B15;

    B6:
        // cmp w22, w9
        if (ArmCondition.GE) goto B14;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;

    B11:
        if (x0 == 0) goto B15;
        UnityEngine.Material.SetInt(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B11;
        goto B5;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void UpdateMaterial(bool forceUpdate = false)
    {
        // Generated implementations: 3, 96 bytes total.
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

    B2:
        Core.MusicItemModel.SetupMaterialData(/* … */);
        if (x21 == 0) goto B99;
        if (w8 == 0) goto B8;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B11;
        // fcmp s0, s1
        if (w8 == 0) goto B18;
        if (x22 != 0) goto B22;
        goto B19;

    B8:
        if (w8 == 0) goto B14;
        if (x19 != 0) goto B48;
        goto B15;

    B11:
        if (w8 == 0) goto B43;
        if (x19 != 0) goto B48;
        goto B44;

    B14:
        UnresolvedCall();
        if (x19 != 0) goto B48;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B47;

    B18:
        UnresolvedCall();
        if (x22 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B22:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w9, w8
        if (ArmCondition.NE) goto B25;
        // cmp w10, w9
        if (w9 != 0) goto B26;
        goto B41;

    B25:
        if (w9 == 0) goto B41;

    B26:
        if (x8 == 0) goto B94;

    B28:
        // cmp w24, w9
        if (ArmCondition.GE) goto B40;
        if (x21 == 0) goto B94;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 == 0) goto B35;
        if (x0 == 0) goto B94;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B94;
        if (x23 != 0) goto B38;
        goto B94;

    B35:
        if (x0 == 0) goto B94;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B94;
        if (x23 == 0) goto B94;

    B38:
        UnityEngine.Material.CopyPropertiesFromMaterial(/* … */);
        UnityEngine.Material.SetFloat(/* … */);
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        if (x8 != 0) goto B28;
        goto B94;

    B40:

    B41:
        if (w8 == 0) goto B49;
        goto B54;

    B43:
        UnresolvedCall();
        if (x19 != 0) goto B48;

    B44:
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);

    B47:
        UnresolvedCall();

    B48:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B49:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        Rendering.SekaiMusicItemSettings.RegisterTransparentMusicItem(/* … */);
        if (w9 == 0) goto B53;
        goto B54;

    B53:
        // fcmp s0, s1

    B54:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B57;
        if (w22 != 0) goto B58;
        goto B59;

    B57:
        // fcmp s1, s0
        if (w22 == 0) goto B59;

    B58:
        if ((w23 & (1UL << 0)) == 0) goto B96;

    B59:
        if (x8 == 0) goto B94;
        if ((w23 & (1UL << 0)) == 0) goto B73;
        if (w22 == 0) goto B89;
        goto B64;

    B63:
        if (x8 == 0) goto B94;

    B64:
        // cmp w21, w9
        if (ArmCondition.GE) goto B95;
        if (x0 == 0) goto B94;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B94;
        // cmp w8, #1
        if (ArmCondition.LT) goto B63;

    B69:
        // cmp w24, w8
        if (ArmCondition.HS) goto B100;
        if (x0 == 0) goto B94;
        UnityEngine.Material.SetFloat(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B69;
        goto B63;

    B73:
        goto B75;

    B74:
        if (x8 == 0) goto B94;

    B75:
        // cmp w24, w9
        if (ArmCondition.GE) goto B95;
        if (x0 == 0) goto B94;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B94;
        // cmp w8, #1
        if (ArmCondition.LT) goto B74;
        goto B82;

    B80:
        UnityEngine.Material.SetFloat(/* … */);

    B81:
        // cmp w26, w8
        if (ArmCondition.GE) goto B74;

    B82:
        if (x0 == 0) goto B94;
        UnityEngine.Material.SetTextureScale(/* … */);
        // cmp w26, w8
        if (ArmCondition.HS) goto B100;
        if (x0 == 0) goto B94;
        UnityEngine.Material.SetTextureOffset(/* … */);
        if (w22 == 0) goto B81;
        // cmp w26, w8
        if (ArmCondition.HS) goto B100;
        if (x0 != 0) goto B80;
        goto B94;

    B89:

    B90:
        // cmp w20, w9
        if (ArmCondition.GE) goto B95;
        if (x0 == 0) goto B94;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B94;
        if (x8 != 0) goto B90;

    B94:
        UnresolvedCall();

    B95:
        if (w22 == 0) goto B97;

    B96:

    B97:
        if ((w23 & (1UL << 0)) != 0) goto B99;

    B99:
        return;

    B100:
        UnresolvedCall();
    }

    public void UpdateMeshVisible(bool meshVisible)
    {
        return;
    }

    public void UpdateReflection()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B45;

    B4:
        // cmp w23, w9
        if (ArmCondition.GE) goto B45;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 == 0) goto B11;
        if (w8 == 0) goto B12;

    B8:
        if (w8 == 0) goto B13;

    B9:
        if (x0 != 0) goto B14;
        goto B46;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B13:
        UnresolvedCall();
        if (x0 == 0) goto B46;

    B14:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B35;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        // cmp w0, w8
        if (ArmCondition.NE) goto B15;
        if (x21 == 0) goto B36;
        UnityEngine.Material.SetInt(/* … */);
        goto B44;

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B32:
        if (x21 == 0) goto B46;
        UnityEngine.Material.SetInt(/* … */);
        if (x8 != 0) goto B4;
        goto B46;

    B35:
        UnresolvedCall();
        goto B47;

    B36:
        UnresolvedCall();
        goto B47;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B32;
        UnresolvedCall();

    B44:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B45:
        return;

    B46:
        UnresolvedCall();

    B47:

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateReflectionColorBlend(ReflectionBlendMode mode, Color color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B5:
        if (x9 == 0) goto B50;
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;
        goto B9;

    B8:
        // cmp w27, w8
        if (ArmCondition.GE) goto B49;

    B9:
        if (x0 == 0) goto B50;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B50;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;
        goto B15;

    B13:
        UnityEngine.Material.SetColor(/* … */);

    B14:
        // cmp w26, w8
        if (ArmCondition.GE) goto B8;

    B15:
        if (x22 == 0) goto B50;
        UnityEngine.Material.GetShaderPassEnabled(/* … */);
        if (w0 == 0) goto B14;
        if (w8 == 0) goto B23;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B24;

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Material.HasProperty(/* … */);
        if (w8 != 0) goto B26;
        goto B25;

    B23:
        UnresolvedCall();
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 != 0) goto B19;

    B24:
        if (w8 != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnityEngine.Material.HasProperty(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (w8 == 0) goto B30;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B14;
        goto B31;

    B30:
        UnresolvedCall();
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B14;

    B31:
        if (w8 == 0) goto B34;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B14;
        goto B35;

    B34:
        UnresolvedCall();
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B14;

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnityEngine.Material.SetInt(/* … */);
        // cmp w23, #3
        if (ArmCondition.HI) goto B39;
        TailJumpIndirect(x8);

    B39:
        if (w8 != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();
        goto B13;
        if (w8 != 0) goto B41;
        goto B40;
        if (w8 != 0) goto B41;
        goto B40;
        if (w8 != 0) goto B41;
        goto B40;

    B49:
        return;

    B50:
        UnresolvedCall();
    }

    public int get_FormationId()
    {
        return Result();
    }

    public bool get_IsHiding()
    {
        return Result();
    }

    public bool get_IsOpaque()
    {
        return Result();
    }

    public bool get_MeshVisible()
    {
        return Result();
    }

    public void set_FormationId(int value)
    {
        TailCall(Sekai.Core.MusicItemModel.UpdateFormationId);
    }

    private void set_IsHiding(bool value)
    {
        return;
    }

    private void set_IsOpaque(bool value)
    {
        return;
    }

    private void set_MeshVisible(bool value)
    {
        return;
    }

}
