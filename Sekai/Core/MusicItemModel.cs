// Sekai.Core.MusicItemModel
namespace Sekai.Core;

class MusicItemModel
{
    public MusicItemModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnityEngine.Shader.PropertyToID(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B23;
        if (w8 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if ((w10 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B22;

    B20:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    private void ApplyErrorShader(Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B7;

    B3:
        if (x19 == 0) goto B8;

    B4:
        TailCall(UnityEngine.Material.set_shader);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B7:
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B4;

    B8:
        UnresolvedCall();
    }

    public void ApplyScaleOverride(float scale)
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
        if ((w8 & (1UL << 0)) != 0) goto B9;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.localScale;

    B9:
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Transform.set_localScale);

    B11:
        UnresolvedCall();
    }

    private bool IsAllowedNonDefaultShader(string shaderName)
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp x21, x22
        if (ArmCondition.GE) goto B6;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        // cmp x21, x22
        return Result();
    }

    private bool IsDefaultShader(string shaderName)
    {
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        TailCall(System.String.op_Equality);
    }

    private void LateUpdate()
    {
        if ((w8 & (1UL << 0)) == 0) goto B0;
        TailCall(Sekai.Core.MusicItemModel.UpdateMaterialForNonDefaultShader);

    B0:
        Core.MusicItemModel.UpdateMaterial(/* … */);
        TailCall(Sekai.Core.MusicItemModel.UpdateReflection);
    }

    public void RestoreScaleOverride()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B7:
        if (x0 == 0) goto B11;
        UnityEngine.Transform.set_localScale(/* … */);

    B9:

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void SetOpacity(float opacity)
    {
        return;
    }

    public void SetPositionAdjust(float offset)
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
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
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B29;

    B13:
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Transform.set_localPosition(/* … */);

    B14:
        // cmp w22, w8
        if (ArmCondition.GE) goto B11;

    B29:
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

    B11:
        return;

    B23:
        UnresolvedCall();
    }

    public void SetScaleAdjust(float height)
    {
        // Generated implementations: 1, 56 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B25:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B18;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B27;
        goto B17;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B27:
        if ((w8 & (1UL << 0)) != 0) goto B15;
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

    public void SetUseNonDefaultShader(bool use)
    {
        if (w1 == 0) goto B2;
        Core.MusicItemModel.ValidateNonDefaultShaders(/* … */);

    B2:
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
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B6;
        TailCall(Sekai.Core.MusicItemModel.UpdateMaterialForNonDefaultShader);

    B6:
        Core.MusicItemModel.UpdateFormationId(/* … */);
        Core.MusicItemModel.UpdateMaterial(/* … */);
        TailCall(Sekai.Core.MusicItemModel.UpdateReflection);

    B7:
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B9;
        return;

    B9:
        if (w8 == 0) goto B11;
        TailCall(Sekai.Rendering.SekaiMusicItemSettings.UnregisterTransparentMusicItem);

    B11:
        UnresolvedCall();
        TailCall(Sekai.Rendering.SekaiMusicItemSettings.UnregisterTransparentMusicItem);
    }

    private void UpdateFormationId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if ((w8 & (1UL << 0)) == 0) goto B2;

    B14:
        return;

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
        if ((w8 & (1UL << 0)) == 0) goto B8;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B107;
        // fcmp s0, s1
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x22 != 0) goto B22;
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
        if (w9 != 0) goto B112;

    B104:
        if ((w8 & (1UL << 0)) == 0) goto B49;

    B105:
        goto B124;

    B8:
        if (w8 == 0) goto B43;
        if (x19 != 0) goto B48;
        goto B44;

    B107:
        if (w8 != 0) goto B109;
        UnresolvedCall();

    B109:
        if (x19 != 0) goto B48;
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        goto B47;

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

    B25:
        if (w9 == 0) goto B104;

    B112:
        if (x8 == 0) goto B130;

    B113:
        // cmp w24, w9
        if (ArmCondition.GE) goto B122;
        if (x21 == 0) goto B130;
        _ = UnityEngine.Renderer.sharedMaterial;
        if ((w8 & (1UL << 0)) == 0) goto B118;
        if (x0 == 0) goto B130;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B130;
        goto B37;

    B118:
        if (x0 == 0) goto B130;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B130;

    B37:
        if (x23 == 0) goto B130;
        UnityEngine.Material.CopyPropertiesFromMaterial(/* … */);
        UnityEngine.Material.SetFloat(/* … */);
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        if (x8 != 0) goto B113;
        goto B130;

    B122:
        if ((w8 & (1UL << 0)) != 0) goto B105;

    B49:
        if (w8 != 0) goto B123;
        UnresolvedCall();

    B123:
        Rendering.SekaiMusicItemSettings.RegisterTransparentMusicItem(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B125;

    B124:
        goto B126;

    B125:
        // fcmp s1, s0

    B126:
        // fcmp s1, s0
        if (ArmCondition.LE) goto B57;
        if (w22 != 0) goto B127;
        goto B59;

    B57:
        // fcmp s1, s0
        if (w22 == 0) goto B59;

    B127:
        if (w23 == 0) goto B96;

    B59:
        if (x8 == 0) goto B130;
        if ((w23 & (1UL << 0)) == 0) goto B73;
        if (w22 == 0) goto B89;
        goto B64;

    B63:
        if (x8 == 0) goto B130;

    B64:
        // cmp w21, w9
        if (ArmCondition.GE) goto B95;
        if (x0 == 0) goto B130;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B130;
        // cmp w8, #1
        if (ArmCondition.LT) goto B63;

    B69:
        // cmp w24, w8
        if (ArmCondition.HS) goto B100;
        if (x0 == 0) goto B130;
        UnityEngine.Material.SetFloat(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B69;
        goto B63;

    B73:
        goto B75;

    B74:
        if (x8 == 0) goto B130;

    B75:
        // cmp w24, w9
        if (ArmCondition.GE) goto B95;
        if (x0 == 0) goto B130;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B130;
        // cmp w8, #1
        if (ArmCondition.LT) goto B74;
        goto B129;

    B80:
        UnityEngine.Material.SetFloat(/* … */);

    B81:
        // cmp w26, w8
        if (ArmCondition.GE) goto B74;

    B129:
        if (x0 == 0) goto B130;
        UnityEngine.Material.SetTextureScale(/* … */);
        // cmp w26, w8
        if (ArmCondition.HS) goto B100;
        if (x0 == 0) goto B130;
        UnityEngine.Material.SetTextureOffset(/* … */);
        if (w22 == 0) goto B81;
        // cmp w26, w8
        if (ArmCondition.HS) goto B100;
        if (x0 != 0) goto B80;

    B130:
        UnresolvedCall();

    B89:

    B90:
        // cmp w20, w9
        if (ArmCondition.GE) goto B95;
        if (x0 == 0) goto B130;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B130;
        if (x8 != 0) goto B90;
        goto B130;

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

    private void UpdateMaterialForNonDefaultShader(bool forceUpdate = false)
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 != 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B41;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B35;

    B5:
        if ((w9 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B12;
        if (x1 != 0) goto B16;
        goto B13;

    B9:
        if (w8 == 0) goto B36;
        if (x1 != 0) goto B40;
        goto B37;

    B12:
        UnresolvedCall();
        if (x1 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        // fcmp s1, s0
        if (ArmCondition.GT) goto B18;
        // fcmp s1, s0
        // ccmp w21, #0, #0, le
        if (ArmCondition.EQ) goto B35;

    B18:
        if (x8 == 0) goto B41;
        goto B21;

    B20:
        if (x8 == 0) goto B41;

    B21:
        // cmp w23, w9
        if (ArmCondition.GE) goto B34;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        goto B27;

    B26:
        // cmp x26, x8
        if (ArmCondition.GE) goto B20;

    B27:
        if (w8 == 0) goto B30;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;
        goto B31;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B26;

    B31:
        if (x22 == 0) goto B41;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B26;
        UnityEngine.Material.SetTextureScale(/* … */);
        UnityEngine.Material.SetTextureOffset(/* … */);
        goto B26;

    B34:

    B35:
        return;

    B36:
        UnresolvedCall();
        if (x1 != 0) goto B40;

    B37:
        if (w9 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B40:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B41:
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
        if (w8 == 0) goto B51;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B8:
        if (w8 == 0) goto B13;

    B9:
        if (x0 != 0) goto B52;
        goto B46;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B13:
        UnresolvedCall();
        if (x0 == 0) goto B46;

    B52:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B54;
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B53:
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
        goto B56;

    B54:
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

    B56:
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

    B51:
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
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnityEngine.Material.SetInt(/* … */);
        // cmp w24, #1
        if (ArmCondition.GT) goto B57;
        if (w24 == 0) goto B61;
        // cmp w24, #1
        if (ArmCondition.NE) goto B61;
        if (w8 != 0) goto B41;
        goto B40;

    B57:
        // cmp w24, #2
        if (ArmCondition.EQ) goto B62;
        // cmp w24, #3
        if (ArmCondition.NE) goto B61;
        if (w8 != 0) goto B41;
        goto B40;

    B61:
        if (w8 != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        if (w8 != 0) goto B51;
        UnresolvedCall();
        goto B51;

    B62:
        if (w8 != 0) goto B41;
        goto B40;

    B49:
        return;

    B50:
        UnresolvedCall();
    }

    private void ValidateNonDefaultShaders()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 != 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B32;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B32;

    B5:
        if (x9 == 0) goto B33;
        goto B8;

    B7:
        if (x8 == 0) goto B32;

    B8:
        // cmp w24, w9
        if (ArmCondition.GE) goto B33;
        if (x0 == 0) goto B32;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B7;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        goto B15;

    B13:
        Core.MusicItemModel.ApplyErrorShader(/* … */);

    B14:
        // cmp x26, x8
        if (ArmCondition.GE) goto B7;

    B15:
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        goto B19;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B19:
        if (x22 == 0) goto B32;
        _ = UnityEngine.Material.shader;
        if (w9 == 0) goto B23;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        goto B24;

    B23:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B24:
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B32;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x8 == 0) goto B32;

    B29:
        // cmp x28, x9
        if (ArmCondition.GE) goto B13;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x8 != 0) goto B29;

    B32:
        UnresolvedCall();

    B33:
        return;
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
