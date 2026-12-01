// Sekai.Scripts.Live.Character.CharacterEyeMaterialController
namespace Sekai.Scripts.Live.Character;

class CharacterEyeMaterialController
{
    static CharacterEyeMaterialController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnityEngine.Shader.PropertyToID(/* … */);
        return Result();
    }

    public CharacterEyeMaterialController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void ApplyBaseEyePreset(IEyeMaterialPreset preset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B89;
        if ((w21 & (1UL << 31)) != 0) goto B13;
        Scripts.Live.Character.CharacterEyeMaterialController.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B89;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B15;
        goto B89;

    B13:
        return;

    B14:
        CallIndirect(x8);
        if (x22 == 0) goto B89;

    B15:
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetTexture(/* … */);
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B61;

    B59:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B59;

    B61:
        UnresolvedCall();
        goto B63;

    B62:

    B63:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B67;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B65;

    B67:
        UnresolvedCall();
        goto B69;

    B68:

    B69:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B73;

    B71:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B74;
        if (ArmCondition.NE) goto B71;

    B73:
        UnresolvedCall();
        goto B75;

    B74:

    B75:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B79;

    B77:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B77;

    B79:
        UnresolvedCall();
        goto B81;

    B80:

    B81:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B85;

    B83:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B86;
        if (ArmCondition.NE) goto B83;

    B85:
        UnresolvedCall();
        goto B87;

    B86:

    B87:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B89;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B89:
        UnresolvedCall();
    }

    public void ApplyEyeFlipbook(Texture2D eyeFlipbookTex, Vector3 sheetValue, int totalFrames, float fps, float clipLocalTime, float offsetX, float offsetY)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if ((w20 & (1UL << 31)) != 0) goto B6;
        // cmp w21, #1
        if (ArmCondition.LT) goto B7;
        // fcmp s0, s1
        goto B8;

    B6:
        return;

    B7:

    B8:
        Scripts.Live.Character.CharacterEyeMaterialController.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x21 == 0) goto B20;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (w8 == 0) goto B18;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B13:
        _ = UnityEngine.Texture2D.blackTexture;

    B14:
        UnityEngine.MaterialPropertyBlock.SetTexture(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.MaterialPropertyBlock.SetVector(/* … */);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B20:
        UnresolvedCall();
    }

    private void ApplyEyeTintColor(int materialIndex, Color color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Scripts.Live.Character.CharacterEyeMaterialController.GetPropertyBlock(/* … */);
        if (x0 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.MaterialPropertyBlock.SetColor(/* … */);
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ApplyHighlightEyePreset(IHighlightMaterialPreset preset)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x8 == 0) goto B89;
        if ((w21 & (1UL << 31)) != 0) goto B13;
        Scripts.Live.Character.CharacterEyeMaterialController.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B89;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B15;
        goto B89;

    B13:
        return;

    B14:
        CallIndirect(x8);
        if (x22 == 0) goto B89;

    B15:
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetTexture(/* … */);
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        goto B33;

    B32:

    B33:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B37;

    B35:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B35;

    B37:
        UnresolvedCall();
        goto B39;

    B38:

    B39:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B49;

    B47:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B47;

    B49:
        UnresolvedCall();
        goto B51;

    B50:

    B51:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B61;

    B59:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B62;
        if (ArmCondition.NE) goto B59;

    B61:
        UnresolvedCall();
        goto B63;

    B62:

    B63:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B67;

    B65:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B68;
        if (ArmCondition.NE) goto B65;

    B67:
        UnresolvedCall();
        goto B69;

    B68:

    B69:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B73;

    B71:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B74;
        if (ArmCondition.NE) goto B71;

    B73:
        UnresolvedCall();
        goto B75;

    B74:

    B75:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B79;

    B77:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B80;
        if (ArmCondition.NE) goto B77;

    B79:
        UnresolvedCall();
        goto B81;

    B80:

    B81:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x9 == 0) goto B85;

    B83:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B86;
        if (ArmCondition.NE) goto B83;

    B85:
        UnresolvedCall();
        goto B87;

    B86:

    B87:
        CallIndirect(x8);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B89;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B89:
        UnresolvedCall();
    }

    public static void Create(CharacterModel characterModel)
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
        if (x20 == 0) goto B24;
        _ = Core.CharacterModel.GameObjectHashCode;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B26:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B7:
        if (x21 == 0) goto B24;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 != 0) goto B10;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B24;

    B10:
        UnityEngine.Object.set_hideFlags(/* … */);
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        Scripts.Live.Character.CharacterEyeMaterialController.CreateMaterialIndexTable(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B20;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnityEngine.Object.op_Equality(/* … */);

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    private void CreateMaterialIndexTable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B23;
        goto B7;

    B17:

    B22:
        // cmp w24, w8
        if (ArmCondition.GE) goto B23;

    B7:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B16;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B12;
        if (x8 == 0) goto B16;

    B12:
        System.String.Contains(/* … */);
        if (w0 == 0) goto B22;
        if (x8 != 0) goto B17;

    B16:
        UnresolvedCall();

    B23:
        if (x9 == 0) goto B16;
        if ((w9 & (1UL << 31)) != 0) goto B15;
        // cmp w9, w8
        if (ArmCondition.GE) goto B15;
        TailCall(Unresolved);

    B15:
        return;
    }

    public void Disable()
    {
        TailCall(Sekai.Scripts.Live.Character.CharacterEyeMaterialController.DisableDistortion);
    }

    private void DisableDistortion()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B8;
        Scripts.Live.Character.CharacterEyeMaterialController.GetPropertyBlock(/* … */);
        if (x0 != 0) goto B9;

    B6:
        if (x8 != 0) goto B11;
        goto B17;

    B8:
        UnresolvedCall();
        Scripts.Live.Character.CharacterEyeMaterialController.GetPropertyBlock(/* … */);
        if (x0 == 0) goto B6;

    B9:
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B18;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        if (x8 == 0) goto B17;

    B11:
        if (x8 == 0) goto B18;
        if (w8 == 0) goto B16;
        Scripts.Live.Character.CharacterEyeMaterialController.GetPropertyBlock(/* … */);
        if (x0 == 0) goto B17;

    B14:
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B18;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B16:
        UnresolvedCall();
        Scripts.Live.Character.CharacterEyeMaterialController.GetPropertyBlock(/* … */);
        if (x0 != 0) goto B14;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public void DisableEyeFlipbook()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if ((w20 & (1UL << 31)) != 0) goto B9;
        Scripts.Live.Character.CharacterEyeMaterialController.GetPropertyBlock(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x21 == 0) goto B10;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        _ = UnityEngine.Texture2D.blackTexture;
        UnityEngine.MaterialPropertyBlock.SetTexture(/* … */);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void Enable()
    {
        TailCall(Sekai.Scripts.Live.Character.CharacterEyeMaterialController.EnableDistortion);
    }

    private void EnableDistortion()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B16;
        if (x8 == 0) goto B31;
        if (w8 != 0) goto B7;
        UnresolvedCall();
        if (x21 == 0) goto B31;

    B7:
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        goto B13;

    B12:

    B13:
        CallIndirect(x8);
        Scripts.Live.Character.CharacterEyeMaterialController.GetPropertyBlock(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);

    B16:
        if (x21 == 0) goto B30;
        if (x8 == 0) goto B31;
        if (w8 != 0) goto B21;
        UnresolvedCall();
        if (x21 == 0) goto B31;

    B21:
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        goto B27;

    B26:

    B27:
        CallIndirect(x8);
        Scripts.Live.Character.CharacterEyeMaterialController.GetPropertyBlock(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B31;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B30:
        return;

    B31:
        UnresolvedCall();
    }

    public static CharacterEyeMaterialController GetController(ITimelineCharacterModel model)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 != 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 == 0) goto B13;

    B6:
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B13;

    B11:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        // cmp w0, #0
        return Result();

    B12:
        CallIndirect(x8);
        if (x20 != 0) goto B11;

    B13:
        UnresolvedCall();
    }

    private Color GetCurrentBaseTint()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x20 == 0) goto B15;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B14;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x19 == 0) goto B15;
        TailCall(UnityEngine.Material.GetColor);

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    private MaterialPropertyBlock GetPropertyBlock(int materialIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w19 & (1UL << 31)) != 0) goto B24;
        if (x22 == 0) goto B25;
        // cmp w8, w19
        if (ArmCondition.GT) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B29;

    B7:
        if (x8 == 0) goto B25;
        // cmp x23, x9
        if (ArmCondition.HS) goto B26;
        UnresolvedCall();
        // cmp x23, x8
        if (ArmCondition.LT) goto B7;

    B29:
        if (x25 == 0) goto B25;
        // cmp w8, w19
        if (ArmCondition.LS) goto B26;
        if (x8 != 0) goto B15;
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        // cmp w8, w19
        if (ArmCondition.LS) goto B26;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B25;
        UnityEngine.Renderer.HasPropertyBlock(/* … */);
        if (w0 == 0) goto B21;
        if (x8 == 0) goto B25;
        // cmp w9, w19
        if (ArmCondition.LS) goto B26;
        if (x0 == 0) goto B25;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);

    B21:
        if (x8 == 0) goto B25;
        // cmp w9, w19
        if (ArmCondition.LS) goto B26;
        return Result();

    B24:
        return Result();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    public void ResetEyeTintColor()
    {
        if (x8 == 0) goto B2;
        Scripts.Live.Character.CharacterEyeMaterialController.GetCurrentBaseTint(/* … */);
        TailCall(Sekai.Scripts.Live.Character.CharacterEyeMaterialController.ApplyEyeTintColor);

    B2:
        UnresolvedCall();
    }

    public void SetEyeTintColorBlended(Color weightedClipColor, float totalWeight)
    {
        // fcmp s4, #0.0
        if (ArmCondition.LS) goto B3;
        // fcmp s4, s8
        if (ArmCondition.GE) goto B5;
        Scripts.Live.Character.CharacterEyeMaterialController.GetCurrentBaseTint(/* … */);
        goto B6;

    B3:
        if (x8 == 0) goto B9;
        Scripts.Live.Character.CharacterEyeMaterialController.GetCurrentBaseTint(/* … */);
        goto B8;

    B5:

    B6:
        if (x8 == 0) goto B9;

    B8:
        TailCall(Sekai.Scripts.Live.Character.CharacterEyeMaterialController.ApplyEyeTintColor);

    B9:
        UnresolvedCall();
    }

    private void SetMaterialProperty(int materialIndex, int propertyId, float value)
    {
        Scripts.Live.Character.CharacterEyeMaterialController.GetPropertyBlock(/* … */);
        if (x0 == 0) goto B3;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Renderer.SetPropertyBlock);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

}
