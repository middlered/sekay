// Sekai.Core.CharacterModel
namespace Sekai.Core;

class CharacterModel
{
    public CharacterModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnityEngine.Shader.PropertyToID(/* … */);
        UnresolvedCall();
        CallConstructor<Core.CharacterModel.MaterialValidator>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void CalmDownSpringBone()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B6;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B17;

    B6:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B8:
        if (x21 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B20;

    B11:
        // cmp w22, w8
        if (ArmCondition.GE) goto B17;

    B20:
        if (x20 == 0) goto B18;
        UTJ.SpringManager.FindSpringBones(/* … */);
        UTJ.SpringManager.UpdateForceProviders(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B21:
        UTJ.SpringManager.UpdateDynamics(/* … */);
        // cmp w24, w8
        if (ArmCondition.LT) goto B21;
        goto B11;

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    public void DisposeSpringManagers()
    {
        TailCall(Unresolved);
    }

    public void GachaModelSetup(int characterId, float height, CharacterLightData lightData, Color[] skinColors)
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
        if (x0 == 0) goto B50;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x23 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x23 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 != 0) goto B61;
        _ = UnityEngine.Component.transform;

    B61:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x22 == 0) goto B50;
        UnityEngine.Transform.set_localScale(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B50;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        UTJ.GameObjectExtensions.GameObjectUtil.FindChildByName(/* … */);
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;

    B63:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        UTJ.GameObjectExtensions.GameObjectUtil.FindChildByName(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;

    B18:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        UTJ.GameObjectExtensions.GameObjectUtil.FindChildByName(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;

    B20:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        UTJ.GameObjectExtensions.GameObjectUtil.FindChildByName(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;

    B22:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        UTJ.GameObjectExtensions.GameObjectUtil.FindChildByName(/* … */);
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;

    B24:
        UnresolvedCall();
        Core.CharacterModel.SetupRenderQueueAndStencil(/* … */);
        if (x21 == 0) goto B53;
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        if (x8 == 0) goto B50;
        UnresolvedCall();

    B53:
        if (w9 == 0) goto B55;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B56;
        goto B43;

    B55:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B43;

    B56:
        if (w9 == 0) goto B58;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B36;
        goto B43;

    B58:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B43;

    B36:
        if (x8 != 0) goto B43;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B41;
        // cmp x9, x1
        if (ArmCondition.NE) goto B40;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B42;

    B40:
        UnresolvedCall();

    B41:

    B42:
        UnresolvedCall();

    B43:
        Core.CharacterModel.SetupCharacterSettings(/* … */);
        Core.CharacterModel.UpdateReflection(/* … */);
        Core.CharacterModel.SetupDitherTexture(/* … */);
        Core.CharacterModel.SetupHeadTransform(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B49;
        if (x20 == 0) goto B50;
        if (w8 == 0) goto B51;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B51;
        // cmp w8, #2
        if (ArmCondition.LS) goto B51;
        Core.CharacterModel.UpdateSkinColor(/* … */);

    B49:
        UnityEngine.Object.set_name(/* … */);
        return;

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
    }

    private OriginalSpringParams[] GetInitSpringParams(GameObject ownerGameObject)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B29;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;

    B6:
        if (x19 == 0) goto B31;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B29;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;

    B11:
        if (x19 == 0) goto B31;
        if (x22 == 0) goto B29;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        if (x19 == 0) goto B24;
        goto B17;

    B16:
        // cmp x24, x8
        if (ArmCondition.GE) goto B30;

    B17:
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        goto B21;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B21:
        if (x20 == 0) goto B31;
        // cmp x24, x8
        if (ArmCondition.HS) goto B32;
        goto B16;

    B24:

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        // cmp x20, x8
        if (ArmCondition.LT) goto B25;

    B29:

    B30:
        return Result();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

    private static bool IsAmbientActive(CharacterModel.MaterialData[] materialDatas, bool[] flags, int materialIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B21;
        // cmp w8, w20
        if (ArmCondition.LS) goto B22;
        if (x8 == 0) goto B21;
        if (x19 == 0) goto B21;
        if ((w21 & (1UL << 31)) != 0) goto B9;
        // cmp w21, w8
        if (ArmCondition.GE) goto B9;
        return Result();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B11:
        if (w8 == 0) goto B19;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
    }

    public bool IsAnyRendererVisible()
    {
        if (x19 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B3:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Renderer.isVisible;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        // cmp w20, w8
        if (ArmCondition.LT) goto B3;

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.CharacterModel.RendererBufferCacheTable.Release);

    B5:
        UnresolvedCall();
    }

    public void OverrideRendererFormationId(int rendererFormationId, int stencilFormationId)
    {
        if (x8 == 0) goto B52;
        if (x9 == 0) goto B52;
        // cmp w8, #1
        if (ArmCondition.LT) goto B30;
        goto B5;

    B32:
        // cmp w10, w8
        if (ArmCondition.GE) goto B30;

    B5:
        if (x8 == 0) goto B52;
        if (x9 == 0) goto B52;
        // cmp w8, #1
        if (ArmCondition.LT) goto B32;
        goto B11;

    B34:
        if (w8 == 0) goto B20;

    B35:
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        // cmp w21, w8
        if (ArmCondition.GE) goto B32;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x28 == 0) goto B52;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x19 == 0) goto B52;
        UnityEngine.Material.SetInt(/* … */);
        // cmp w9, #0
        // cmp w9, #8
        if (ArmCondition.HI) goto B46;
        // tst w10, w11
        if (ArmCondition.EQ) goto B41;
        if (x28 != 0) goto B24;
        goto B52;

    B20:
        UnresolvedCall();
        goto B35;

    B41:
        // tst w10, #0xc
        if (ArmCondition.EQ) goto B43;
        goto B49;

    B43:
        // cmp w9, #5
        if (ArmCondition.NE) goto B46;
        if (x28 != 0) goto B24;
        goto B52;

    B46:
        if (w9 == 0) goto B50;
        // cmp w9, #1
        if (ArmCondition.NE) goto B51;

    B49:

    B50:
        if (x28 == 0) goto B52;

    B24:
        UnityEngine.Material.set_renderQueue(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        goto B34;

    B51:
        if (x28 != 0) goto B24;

    B52:
        UnresolvedCall();

    B30:
        return;
    }

    public void PauseSpringBone(bool isPaused)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x9 != 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x9 == 0) goto B10;

    B5:
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B7:
        if (x10 == 0) goto B10;
        if (ArmCondition.NE) goto B7;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void RebuildMaterialCache()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.CharacterModel.RendererBufferCacheTable.Rebuild);

    B5:
        UnresolvedCall();
    }

    private void RefreshStencil()
    {
        Core.CharacterModel.RebuildMaterialCache(/* … */);
        TailCall(Sekai.Core.CharacterModel.SetupRenderQueueAndStencil);
    }

    private static void SetBaseStencil(Material material, CharacterStencilData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        TailCall(UnityEngine.Material.SetInt);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    private static void SetOverlayStencil(Material material, CharacterStencilData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x19 == 0) goto B6;

    B3:
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        TailCall(UnityEngine.Material.SetInt);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x19 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void SetPositionOffsetNoteY(float heelOffset)
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B12;
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Transform.set_localPosition(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void SetReflectionOff(bool useAnyClip)
    {
        // cmp w8, w1
        if (ArmCondition.EQ) goto B2;
        Core.CharacterModel.UpdateReflection(/* … */);

    B2:
        return;
    }

    public void SetShadowController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        Core.CharacterShadowController.ReSetup(/* … */);
        return;

    B5:
        UnresolvedCall();
    }

    private void SetStencil(CharacterModel.MaterialData materialData, int formationId)
    {
        if (x1 == 0) goto B8;
        // cmp w8, #0
        // cmp w9, #8
        if (ArmCondition.HI) goto B18;
        // tst w10, w11
        if (ArmCondition.EQ) goto B13;

    B11:
        if (x19 != 0) goto B22;
        goto B8;

    B13:
        // tst w10, #0xc
        if (ArmCondition.EQ) goto B15;
        goto B21;

    B15:
        // cmp w9, #5
        if (ArmCondition.NE) goto B18;
        if (x19 != 0) goto B22;
        goto B8;

    B18:
        if (w9 == 0) goto B11;
        // cmp w9, #1
        if (ArmCondition.NE) goto B23;

    B21:
        if (x19 == 0) goto B8;

    B22:
        UnityEngine.Material.set_renderQueue(/* … */);
        Core.CharacterModel.SetBaseStencil(/* … */);
        Core.CharacterModel.SetOverlayStencil(/* … */);
        return;

    B23:
        if (x19 != 0) goto B22;

    B8:
        UnresolvedCall();
    }

    public void Setup(int characterId, CharacterSetupSignals signals, float height, CharacterLightData lightData, Color[] skinColors, CharacterModel.AnotherCharacterSetup anotherCharacterSetup)
    {
        // Generated implementations: 2, 192 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Object.set_name(/* … */);
        if (x23 == 0) goto B9;
        CallIndirect(x8);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B102;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B102;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (x0 == 0) goto B102;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B101;

    B9:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B102;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B13;
        if (x24 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x24 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 != 0) goto B125;
        _ = UnityEngine.Component.transform;

    B125:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (x23 == 0) goto B102;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x22 == 0) goto B102;
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        Core.CharacterModel.SetupHeelOffset(/* … */);

    B25:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B102;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        UTJ.GameObjectExtensions.GameObjectUtil.FindChildByName(/* … */);
        if (x0 == 0) goto B127;
        _ = UnityEngine.Component.gameObject;

    B127:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        UTJ.GameObjectExtensions.GameObjectUtil.FindChildByName(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;

    B28:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        UTJ.GameObjectExtensions.GameObjectUtil.FindChildByName(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;

    B30:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        UTJ.GameObjectExtensions.GameObjectUtil.FindChildByName(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Component.gameObject;

    B32:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        UTJ.GameObjectExtensions.GameObjectUtil.FindChildByName(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.gameObject;

    B34:
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        UTJ.GameObjectExtensions.GameObjectUtil.FindChildByName(/* … */);
        if (x0 == 0) goto B107;
        _ = UnityEngine.Component.gameObject;

    B107:
        UnresolvedCall();
        if (w9 == 0) goto B109;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B44;

    B38:
        if (x0 == 0) goto B102;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B102;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B102;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B102;
        System.String.Contains(/* … */);
        goto B45;

    B109:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B38;

    B44:

    B45:
        Core.CharacterModel.ValidateAnimator(/* … */);
        Core.CharacterModel.RebuildMaterialCache(/* … */);
        Core.CharacterModel.SetupRenderQueueAndStencil(/* … */);
        if (x21 == 0) goto B110;
        if (x0 == 0) goto B102;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        if (x8 == 0) goto B102;
        UnresolvedCall();

    B110:
        if (w9 == 0) goto B112;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B113;
        goto B64;

    B112:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B64;

    B113:
        if (w9 == 0) goto B115;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B57;
        goto B64;

    B115:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B64;

    B57:
        if (x8 != 0) goto B64;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B62;
        // cmp x9, x1
        if (ArmCondition.NE) goto B61;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B63;

    B61:
        UnresolvedCall();

    B62:

    B63:
        UnresolvedCall();

    B64:
        Core.CharacterModel.SetupCharacterSettings(/* … */);
        Core.CharacterModel.UpdateReflection(/* … */);
        Core.CharacterModel.SetupDitherTexture(/* … */);
        Core.CharacterModel.SetupHeadTransform(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B102;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B68;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B69;
        goto B89;

    B68:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B89;

    B69:
        if (x21 == 0) goto B102;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B73;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B74;
        goto B88;

    B73:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B88;

    B74:
        if (x21 == 0) goto B102;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        if (w9 != 0) goto B119;
        UnresolvedCall();

    B119:
        if (x22 != 0) goto B123;
        if (w10 != 0) goto B122;
        UnresolvedCall();

    B122:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B123:
        System.Array.Find<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B84;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B85;
        goto B87;

    B84:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B87;

    B85:
        if (x22 == 0) goto B102;
        _ = UnityEngine.Component.gameObject;

    B87:
        UnresolvedCall();

    B88:
        UnresolvedCall();

    B89:
        Core.CharacterModel.SetupSpringBone(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B102;
        MasterDataManager.GetMasterConfigToInt(/* … */);
        Core.CharacterModel.SetupAccessoryMaterial(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B96;
        if (x20 == 0) goto B102;
        if (w8 == 0) goto B103;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B103;
        // cmp w8, #2
        if (ArmCondition.LS) goto B103;
        Core.CharacterModel.UpdateSkinColor(/* … */);

    B96:
        if ((w8 & (1UL << 0)) != 0) goto B98;
        UnresolvedCall();

    B98:
        if (w8 != 0) goto B100;
        UnresolvedCall();

    B100:
        Scripts.Live.Character.CharacterEyeMaterialController.Create(/* … */);

    B101:
        return;

    B102:
        UnresolvedCall();

    B103:
        UnresolvedCall();
    }

    private void SetupAccessoryMaterial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B19;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        if (x20 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B12;

    B10:
        UnityEngine.Material.SetFloat(/* … */);

    B11:
        // cmp w21, w8
        if (ArmCondition.GE) goto B19;

    B12:
        if (x8 == 0) goto B20;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x19 == 0) goto B20;
        UnityEngine.Material.HasFloat(/* … */);
        if (w0 == 0) goto B11;
        if (w8 != 0) goto B10;
        UnresolvedCall();
        goto B10;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    private void SetupCharacterSettings()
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

    B2:
        if (x0 == 0) goto B47;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B5:
        if (x0 != 0) goto B11;
        goto B47;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B5;

    B8:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Debug.LogError(/* … */);
        if (x0 == 0) goto B47;

    B11:
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;

    B13:
        if (x21 != 0) goto B48;
        goto B47;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B16:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Debug.LogError(/* … */);
        if (x21 == 0) goto B47;

    B48:
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (w9 == 0) goto B50;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B25;

    B21:
        if (w8 == 0) goto B28;

    B22:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;

    B23:
        return;

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Debug.LogError(/* … */);
        if (w8 != 0) goto B22;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B29:
        if (w8 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;
        goto B33;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B33:
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        UnresolvedCall();
        System.String.Format(/* … */);
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 == 0) goto B40;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B41;

    B35:
        UnresolvedCall();
        CallConstructor<Core.CharacterModel.BlendShapeIndexTable>(/* … */);
        _ = Live.Model.MusicVideoModel.IsExistInstance;
        if (w0 == 0) goto B44;
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();

    B52:
        if (x8 == 0) goto B47;
        goto B45;

    B40:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B35;

    B41:
        UnresolvedCall();
        System.String.Format(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnityEngine.Debug.LogError(/* … */);
        return;

    B44:

    B45:
        if (x20 == 0) goto B47;
        Rendering.SekaiCharacterEye.Setup(/* … */);
        return;

    B47:
        UnresolvedCall();
    }

    private void SetupDitherTexture(Renderer[] targetRenderers)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B22;
        if (x8 == 0) goto B22;
        UnityEngine.Resources.Load<object>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B20;

    B6:
        // cmp w23, w8
        if (ArmCondition.GE) goto B22;

    B20:
        if (x0 == 0) goto B17;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x22 == 0) goto B17;
        UnityEngine.Material.SetTexture(/* … */);
        // cmp w26, w8
        if (ArmCondition.LT) goto B11;
        goto B6;

    B22:
        return;

    B17:
        UnresolvedCall();
    }

    private void SetupEyeMaterialController()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Scripts.Live.Character.CharacterEyeMaterialController.Create);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Scripts.Live.Character.CharacterEyeMaterialController.Create);
    }

    private void SetupFaceShadowAction()
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x0 == 0) goto B38;
        _ = UnityEngine.Transform.up;
        if ((w8 & (1UL << 0)) != 0) goto B102;
        UnresolvedCall();

    B102:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B104;
        goto B10;

    B104:
        if ((w8 & (1UL << 0)) != 0) goto B105;
        UnresolvedCall();

    B105:

    B10:
        if (x0 == 0) goto B38;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (x0 == 0) goto B38;
        _ = UnityEngine.Transform.forward;
        if ((w8 & (1UL << 0)) != 0) goto B108;
        UnresolvedCall();

    B108:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B110;
        goto B19;

    B110:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:

    B19:
        if (x0 == 0) goto B38;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (x8 == 0) goto B38;
        if (x8 == 0) goto B38;
        if (w8 == 0) goto B115;
        if (x1 == 0) goto B35;

    B112:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B38;

    B113:
        if (x9 == 0) goto B114;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B27;

    B114:
        UnresolvedCall();
        goto B116;

    B115:
        UnresolvedCall();
        if (x1 != 0) goto B112;

    B35:
        if (w9 != 0) goto B37;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B113;

    B38:
        UnresolvedCall();

    B39:

    B116:
        CallIndirect(x9);

    B41:
        if (x20 == 0) goto B76;
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        goto B48;

    B47:

    B48:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B66;
        if (x20 == 0) goto B77;
        if (x9 == 0) goto B54;

    B52:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B55;
        if (ArmCondition.NE) goto B52;

    B54:
        UnresolvedCall();
        goto B56;

    B55:

    B56:
        CallIndirect(x8);
        if (x8 == 0) goto B79;
        if ((w8 & (1UL << 0)) == 0) goto B60;
        if (x20 == 0) goto B80;
        UnityEngine.Material.EnableKeyword(/* … */);
        goto B62;

    B60:
        if (x20 == 0) goto B81;
        UnityEngine.Material.DisableKeyword(/* … */);

    B62:
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        if (x8 == 0) goto B78;
        UnityEngine.Material.SetFloat(/* … */);
        UnityEngine.Material.SetVector(/* … */);
        goto B41;

    B66:
        if (x20 == 0) goto B74;

    B67:
        if (x9 == 0) goto B71;

    B69:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B72;
        if (ArmCondition.NE) goto B69;

    B71:
        UnresolvedCall();
        goto B73;

    B72:

    B73:
        CallIndirect(x8);

    B74:
        if (x19 != 0) goto B83;
        return;

    B76:
        UnresolvedCall();
        goto B82;

    B77:
        UnresolvedCall();
        goto B82;

    B78:
        UnresolvedCall();
        goto B82;

    B79:
        UnresolvedCall();
        goto B82;

    B80:
        UnresolvedCall();
        goto B82;

    B81:
        UnresolvedCall();

    B82:

    B83:
        UnresolvedCall();
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;

    B118:
        // cmp w1, #1
        if (ArmCondition.NE) goto B120;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B67;
        goto B74;

    B120:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupFormation(int formationId)
    {
        TailCall(Sekai.Core.CharacterModel.UpdateFormation);
    }

    public void SetupHairShadow(bool useHairShadow)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B5:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnityEngine.Debug.LogWarning(/* … */);

    B9:
        return;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B11:
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B13:
        if (w20 == 0) goto B9;
        goto B28;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B16:
        if (x21 == 0) goto B24;
        Rendering.SekaiCharacterHair.Setup(/* … */);
        if (w20 == 0) goto B9;

    B28:
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B22;
        // cmp x9, x1
        if (ArmCondition.NE) goto B21;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B23;

    B21:
        UnresolvedCall();

    B22:

    B23:
        UnresolvedCall();
        return;

    B24:
        UnresolvedCall();
    }

    private void SetupHeadTransform()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.SkinnedMeshRenderer.rootBone;
        Extensions.TransformExtensions.FindDeep(/* … */);
        UnresolvedCall();
        return;

    B5:
        UnresolvedCall();
    }

    public void SetupHeelOffset()
    {
        // Generated implementations: 2, 192 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B30;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        if (x21 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B30;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B14;
        if (x22 != 0) goto B18;
        goto B15;

    B14:
        UnresolvedCall();
        if (x22 != 0) goto B18;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;
        goto B29;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B22:
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;
        goto B29;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B26:
        if (x21 == 0) goto B30;
        _ = UnityEngine.Transform.localPosition;
        if (x20 == 0) goto B30;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.Transform.localPosition;

    B29:
        return;

    B30:
        UnresolvedCall();
    }

    private void SetupMaterial(CharacterModel.RendererBufferCacheTable bufferCacheTable, int formationId)
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x20 == 0) goto B60;
        if (x25 == 0) goto B60;
        // cmp w8, #1
        if (ArmCondition.LT) goto B59;
        goto B7;

    B6:
        // cmp w26, w8
        if (ArmCondition.GE) goto B59;

    B7:
        if (x8 == 0) goto B60;
        if (w8 == 0) goto B11;
        if (x23 != 0) goto B15;
        goto B12;

    B11:
        UnresolvedCall();
        if (x23 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B60;
        if (x9 == 0) goto B66;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B66:
        UnresolvedCall();
        goto B67;

    B21:

    B67:
        CallIndirect(x9);
        if (x0 == 0) goto B38;

    B23:
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if (x22 == 0) goto B51;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);
        Core.CharacterModel.SetupRenderQueueAndStencil(/* … */);
        if (x22 != 0) goto B23;

    B38:
        UnresolvedCall();
        goto B70;

    B39:
        if (x23 == 0) goto B47;

    B40:
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        goto B46;

    B45:

    B46:
        CallIndirect(x8);

    B47:
        if (x22 != 0) goto B61;
        // cmp w24, #7
        if (ArmCondition.EQ) goto B6;
        if (w24 == 0) goto B6;
        goto B59;

    B51:
        UnresolvedCall();
        goto B70;
        goto B68;
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B40;
        goto B47;

    B59:
        return;

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();

    B70:

    B71:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupOriginalSpringParams(bool useSpringBoneController)
    {
        if (w1 == 0) goto B24;
        Core.CharacterModel.GetInitSpringParams(/* … */);
        UnresolvedCall();
        Core.CharacterModel.GetInitSpringParams(/* … */);
        TailCall(Unresolved);

    B24:
        return;
    }

    private void SetupRenderQueueAndStencil(CharacterModel.RendererBufferCacheTable bufferCacheTable, int formationId)
    {
        if (x1 == 0) goto B26;
        if (x9 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;
        goto B5;

    B28:
        // cmp w10, w8
        if (ArmCondition.GE) goto B25;

    B5:
        if (x8 == 0) goto B26;
        if (x13 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        goto B11;

    B9:
        if (w8 == 0) goto B15;

    B30:
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        // cmp w19, w8
        if (ArmCondition.GE) goto B28;

    B11:
        if (x8 == 0) goto B26;
        // cmp w9, #0
        // cmp w10, #8
        if (ArmCondition.HI) goto B40;
        // tst w11, w12
        if (ArmCondition.EQ) goto B35;
        if (x26 != 0) goto B19;
        goto B26;

    B15:
        UnresolvedCall();
        goto B30;

    B35:
        // tst w11, #0xc
        if (ArmCondition.EQ) goto B37;
        goto B43;

    B37:
        // cmp w10, #5
        if (ArmCondition.NE) goto B40;
        if (x26 != 0) goto B19;
        goto B26;

    B40:
        if (w10 == 0) goto B44;
        // cmp w10, #1
        if (ArmCondition.NE) goto B45;

    B43:

    B44:
        if (x26 == 0) goto B26;

    B19:
        UnityEngine.Material.set_renderQueue(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        goto B9;

    B45:
        if (x26 != 0) goto B19;

    B26:
        UnresolvedCall();

    B25:
        return;
    }

    public void SetupRenderQueueAndStencil()
    {
        Core.CharacterModel.RebuildMaterialCache(/* … */);
        TailCall(Sekai.Core.CharacterModel.SetupRenderQueueAndStencil);
    }

    public void SetupShadowController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.CharacterShadowController.Create(/* … */);
        TailCall(Unresolved);
    }

    private void SetupSkin(Color defaultSkinColor, Color shadow1SkinColor, Color shadow2SkinColor)
    {
        TailCall(Sekai.Core.CharacterModel.UpdateSkinColor);
    }

    public void SetupSpringBone()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 != 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B16;

    B5:
        // cmp w8, #1
        if (ArmCondition.LT) goto B22;
        goto B20;

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UTJ.SpringManager.UpdateBoneIsAnimatedStates(/* … */);
        // cmp w22, w8
        if (ArmCondition.GE) goto B22;

    B20:
        if (x19 == 0) goto B16;
        UTJ.SpringManager.FindSpringBones(/* … */);
        if (x20 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B12:
        if (x0 == 0) goto B16;
        UTJ.SpringBone.Initialize(/* … */);
        // cmp w26, w8
        if (ArmCondition.LT) goto B12;
        goto B7;

    B22:
        return;

    B16:
        UnresolvedCall();
    }

    public void UnloadAssetBundles()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        AssetManager.DisposeImmediate(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B20;
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Update()
    {
        Core.CharacterModel.UpdateEyelashData(/* … */);
        Core.CharacterModel.UpdateCharacterMaterialParameters(/* … */);
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private void UpdateAmbientColor(CharacterModel.MaterialData[] materialDatas, bool[] flags, Color color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x20 == 0) goto B29;
        // cmp w8, #1
        if (x19 == 0) goto B17;
        if (ArmCondition.LT) goto B30;
        goto B8;

    B25:
        if (w8 == 0) goto B28;
        if (x21 == 0) goto B29;

    B26:
        UnityEngine.Material.SetColor(/* … */);
        // cmp w23, w8
        if (ArmCondition.GE) goto B30;

    B8:
        if (x8 == 0) goto B29;
        // cmp w9, w10
        if (ArmCondition.HS) goto B19;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B25;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x21 == 0) goto B29;
        goto B26;

    B28:
        UnresolvedCall();
        if (x21 != 0) goto B26;

    B29:
        UnresolvedCall();

    B17:
        if (ArmCondition.GE) goto B31;

    B30:
        return;

    B19:
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

    private void UpdateAmbientColor(CharacterPartsAmbientLightClip.BlendMode mode, CharacterModel.MaterialData[] materialDatas, bool[] flags, Color color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B5:
        Core.CharacterModel.IsAmbientActive(/* … */);
        // cmp w21, w8
        if (ArmCondition.HS) goto B13;
        if (x8 == 0) goto B12;
        // cmp w0, #0
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x22 == 0) goto B12;
        UnityEngine.Material.SetColor(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B5;

    B11:
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public void UpdateAmbientColor(CharacterPartsAmbientLightClip.BlendMode mode, bool[] flags, Color color)
    {
        if (x8 == 0) goto B10;
        if (x9 == 0) goto B3;
        Core.CharacterModel.UpdateAmbientColor(/* … */);
        if (x8 == 0) goto B10;

    B3:
        if (x9 == 0) goto B5;
        Core.CharacterModel.UpdateAmbientColor(/* … */);
        if (x8 == 0) goto B10;

    B5:
        if (x9 == 0) goto B7;
        Core.CharacterModel.UpdateAmbientColor(/* … */);
        if (x8 == 0) goto B10;

    B7:
        if (x8 == 0) goto B9;
        TailCall(Sekai.Core.CharacterModel.UpdateAmbientColor);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void UpdateCharacterMaterialParameters()
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x8 == 0) goto B65;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B65;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B65;

    B7:
        if (x8 == 0) goto B66;
        if (x23 == 0) goto B66;
        // cmp w8, #1
        if (ArmCondition.LT) goto B65;
        goto B70;

    B11:
        // cmp w24, w8
        if (ArmCondition.GE) goto B65;

    B70:
        if (x8 == 0) goto B66;
        if (w8 == 0) goto B16;
        if (x21 != 0) goto B20;
        goto B17;

    B16:
        UnresolvedCall();
        if (x21 != 0) goto B20;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B66;
        if (x9 == 0) goto B72;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B72:
        UnresolvedCall();
        goto B73;

    B26:

    B73:
        CallIndirect(x9);
        if (x0 == 0) goto B43;

    B28:
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if (x20 == 0) goto B56;
        if (x9 == 0) goto B40;

    B38:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B38;

    B40:
        UnresolvedCall();
        goto B42;

    B41:

    B42:
        CallIndirect(x8);
        Core.CharacterModel.UpdateShadowParameters(/* … */);
        Core.CharacterModel.UpdateHsvcParameters(/* … */);
        if (x20 != 0) goto B28;

    B43:
        UnresolvedCall();
        goto B76;

    B44:
        if (x21 == 0) goto B52;

    B45:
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

    B52:
        if (x20 != 0) goto B67;
        // cmp w22, #9
        if (ArmCondition.EQ) goto B11;
        if (w22 == 0) goto B11;
        goto B65;

    B56:
        UnresolvedCall();
        goto B76;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w1, #1
        if (ArmCondition.NE) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B45;
        goto B52;

    B65:
        return;

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();

    B76:

    B77:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateDitherAlpha(float ditherAlpha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        goto B5;

    B4:
        if (x8 == 0) goto B23;

    B5:
        // cmp w22, w9
        if (ArmCondition.GE) goto B28;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B4;
        goto B11;

    B26:
        UnityEngine.Material.SetFloat(/* … */);
        // cmp x27, x8
        if (ArmCondition.GE) goto B4;

    B11:
        // fcmp s0, s1
        if (ArmCondition.GE) goto B15;
        if (x21 == 0) goto B23;
        UnityEngine.Material.EnableKeyword(/* … */);
        if (w8 != 0) goto B26;
        UnresolvedCall();
        goto B26;

    B15:
        if (x21 == 0) goto B23;
        UnityEngine.Material.DisableKeyword(/* … */);
        // cmp x27, x8
        if (ArmCondition.LT) goto B11;
        goto B4;

    B28:
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B18;
        goto B22;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B18:
        if (x8 == 0) goto B23;
        if (x9 != 0) goto B21;
        if (x9 == 0) goto B22;

    B21:

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    private void UpdateEyelashData()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B54;

    B4:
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B54;

    B6:
        if (x8 == 0) goto B76;
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B76;
        _ = UnityEngine.Transform.forward;
        if (x8 == 0) goto B76;
        if (x8 == 0) goto B76;
        if (w8 == 0) goto B74;
        if (x1 == 0) goto B15;

    B71:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B76;

    B72:
        if (x9 == 0) goto B73;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B73:
        UnresolvedCall();
        goto B77;

    B74:
        UnresolvedCall();
        if (x1 != 0) goto B71;

    B15:
        if (w9 != 0) goto B75;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B72;

    B76:
        UnresolvedCall();

    B24:

    B77:
        CallIndirect(x9);

    B26:
        if (x19 == 0) goto B55;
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
        if ((w0 & (1UL << 0)) == 0) goto B45;
        if (x19 == 0) goto B56;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x19 == 0) goto B57;
        UnityEngine.Material.SetVector(/* … */);
        goto B26;

    B45:
        if (x20 == 0) goto B53;

    B46:
        if (x9 == 0) goto B50;

    B48:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B51;
        if (ArmCondition.NE) goto B48;

    B50:
        UnresolvedCall();
        goto B52;

    B51:

    B52:
        CallIndirect(x8);

    B53:
        if (x19 != 0) goto B60;

    B54:
        return;

    B55:
        UnresolvedCall();
        goto B58;

    B56:
        UnresolvedCall();
        goto B58;

    B57:
        UnresolvedCall();

    B58:

    B60:
        UnresolvedCall();
        goto B65;
        goto B65;
        goto B65;
        goto B65;
        goto B65;

    B65:
        // cmp w1, #1
        if (ArmCondition.NE) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B46;
        goto B53;

    B69:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateFormation()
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

    B2:
        if (x8 == 0) goto B66;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B65;
        if (x8 == 0) goto B66;
        if (x23 == 0) goto B66;
        // cmp w8, #1
        if (ArmCondition.LT) goto B64;

    B8:
        if (x8 == 0) goto B66;
        if (w8 == 0) goto B73;
        if (x1 == 0) goto B14;

    B72:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B75;
        goto B66;

    B73:
        UnresolvedCall();
        if (x1 != 0) goto B72;

    B14:
        if (w9 != 0) goto B74;
        UnresolvedCall();

    B74:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B66;

    B75:
        if (x9 == 0) goto B76;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B76:
        UnresolvedCall();
        goto B77;

    B22:

    B77:
        CallIndirect(x9);
        if (x0 == 0) goto B42;

    B24:
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x20 == 0) goto B55;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x20 == 0) goto B54;
        UnityEngine.Material.SetInt(/* … */);
        if (x20 != 0) goto B24;

    B42:
        UnresolvedCall();
        goto B80;

    B43:
        if (x21 == 0) goto B51;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);

    B51:
        if (x20 != 0) goto B67;
        // cmp w24, w8
        if (ArmCondition.LT) goto B8;
        goto B64;

    B54:
        UnresolvedCall();
        goto B80;

    B55:
        UnresolvedCall();
        goto B80;
        goto B78;
        goto B78;
        goto B78;
        goto B78;
        goto B78;

    B78:
        // cmp w1, #1
        if (ArmCondition.NE) goto B81;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B44;
        goto B51;

    B64:
        Core.CharacterModel.SetupRenderQueueAndStencil(/* … */);

    B65:
        return;

    B66:
        UnresolvedCall();

    B67:
        UnresolvedCall();

    B80:

    B81:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateFormation(Renderer renderer, CharacterModel.MaterialData materialData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 == 0) goto B7;
        UnityEngine.Material.SetInt(/* … */);
        TailCall(Sekai.Core.CharacterModel.SetStencil);

    B7:
        UnresolvedCall();
    }

    private void UpdateHsvcParameters(Material material)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        // cmp w9, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B16;
        UnityEngine.Material.SetFloat(/* … */);
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 == 0) goto B16;
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 == 0) goto B16;
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 == 0) goto B16;
        goto B15;

    B21:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x19 == 0) goto B16;
        UnityEngine.Material.SetFloat(/* … */);
        UnityEngine.Material.SetFloat(/* … */);
        UnityEngine.Material.SetFloat(/* … */);
        UnityEngine.Material.SetFloat(/* … */);

    B15:
        TailCall(UnityEngine.Material.SetFloat);

    B16:
        UnresolvedCall();
    }

    public void UpdateInSubCameraAssetHiddenLayer(DisplayCameraLayerKinds displayCameraLayerKind)
    {
        _ = UnityEngine.Component.gameObject;
        TailCall(Sekai.Core.Live.ObjectDisplayCameraLayerUtility.SetLayer);
    }

    public void UpdateMeshView(CharacterMeshOffClip.MeshOffState meshOffState)
    {
        if ((w8 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();

    B43:
        if (x8 == 0) goto B31;
        if (x21 == 0) goto B30;
        // cmp w9, w19
        if (ArmCondition.EQ) goto B30;
        // cmp w19, #1
        if (ArmCondition.LE) goto B36;
        // cmp w19, #2
        if (ArmCondition.EQ) goto B16;
        // cmp w19, #3
        if (ArmCondition.EQ) goto B11;
        // cmp w19, #4
        if (ArmCondition.NE) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B47;

    B7:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        UnityEngine.Renderer.set_enabled(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B7;
        goto B47;

    B36:
        if (w19 == 0) goto B21;
        // cmp w19, #1
        if (ArmCondition.NE) goto B29;
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        UnityEngine.Renderer.set_enabled(/* … */);
        if (w9 != 0) goto B54;
        goto B52;

    B16:
        if (x8 != 0) goto B12;
        goto B31;

    B11:
        if (x8 == 0) goto B31;

    B12:
        if (x0 == 0) goto B31;
        UnityEngine.Renderer.set_enabled(/* … */);

    B47:
        if (w8 == 0) goto B50;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B29;

    B50:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B14:
        if (x0 == 0) goto B31;
        goto B28;

    B21:
        // cmp w8, #1
        if (ArmCondition.LT) goto B51;

    B23:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        UnityEngine.Renderer.set_enabled(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B23;

    B51:
        if (w8 != 0) goto B53;

    B52:
        UnresolvedCall();

    B53:

    B54:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;
        if (x0 == 0) goto B31;

    B28:
        Core.CharacterShadowController.SetDrawEnable(/* … */);

    B29:

    B30:
        return;

    B31:
        UnresolvedCall();
    }

    public void UpdateMeshView(bool isVisible)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B4:
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        UnityEngine.Renderer.set_enabled(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B4;

    B15:
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B7:
        if (x0 == 0) goto B10;
        TailCall(Sekai.Core.CharacterShadowController.SetDrawEnable);

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void UpdateMeshViewCutIn(CharacterMeshOffClip.MeshOffState meshOffState)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B8;
        // cmp w8, w1
        if (ArmCondition.NE) goto B9;

    B8:
        return;

    B9:
        TailCall(Sekai.Core.CharacterModel.UpdateMeshView);

    B10:
        UnresolvedCall();
    }

    public void UpdateMeshViewTimeline(CharacterMeshOffClip.MeshOffState meshOffState)
    {
        if (w8 == 0) goto B2;

    B8:
        return;

    B2:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B8;
        // cmp w8, w1
        if (ArmCondition.EQ) goto B8;
        TailCall(Sekai.Core.CharacterModel.UpdateMeshView);

    B10:
        UnresolvedCall();
    }

    public void UpdateModelState(CharacterModel.ModelState modelState)
    {
        return;
    }

    public void UpdatePosition(Vector3 position)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_position);

    B2:
        UnresolvedCall();
    }

    public void UpdateReflection()
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x8 == 0) goto B71;
        if (x8 == 0) goto B72;
        if (x24 == 0) goto B72;
        // cmp w8, #1
        if (ArmCondition.LT) goto B85;
        goto B78;

    B77:
        // cmp w25, w8
        if (ArmCondition.GE) goto B85;

    B78:
        if (x8 == 0) goto B72;
        if (w8 == 0) goto B12;
        if (x22 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x22 != 0) goto B16;

    B13:
        if (w9 != 0) goto B79;
        UnresolvedCall();

    B79:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B72;
        if (x9 == 0) goto B81;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B81:
        UnresolvedCall();
        goto B82;

    B22:

    B82:
        CallIndirect(x9);
        if (x0 == 0) goto B40;

    B24:
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B41;
        if (x21 == 0) goto B54;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        if (x0 == 0) goto B53;
        UnityEngine.Material.SetInt(/* … */);
        if (x21 != 0) goto B24;

    B40:
        UnresolvedCall();
        goto B86;

    B41:
        if (x22 == 0) goto B49;

    B42:
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        goto B48;

    B47:

    B48:
        CallIndirect(x8);

    B49:
        if (x21 != 0) goto B73;
        // cmp w23, #0xa
        if (ArmCondition.EQ) goto B77;
        if (w23 == 0) goto B77;
        goto B71;

    B53:
        UnresolvedCall();
        goto B86;

    B54:
        UnresolvedCall();
        goto B86;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;

    B83:
        // cmp w1, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B42;
        goto B49;

    B85:
        // cmp w9, #1
        if (ArmCondition.NE) goto B67;
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        SekaiCharacterReflectionOffSettings.RegisterCharacterReflectionOff(/* … */);
        goto B70;

    B67:
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        SekaiCharacterReflectionOffSettings.UnregisterCharacterReflectionOff(/* … */);

    B70:

    B71:
        return;

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();

    B86:

    B87:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateReflectionColorBlend(ReflectionBlendMode mode, Color color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B49;
        if (x9 == 0) goto B49;
        // cmp w8, #1
        if (ArmCondition.LT) goto B48;
        goto B7;

    B6:
        // cmp w26, w8
        if (ArmCondition.GE) goto B48;

    B7:
        if (x8 == 0) goto B49;
        if (x28 == 0) goto B49;
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        goto B13;

    B11:
        UnityEngine.Material.SetColor(/* … */);

    B12:
        // cmp w25, w8
        if (ArmCondition.GE) goto B6;

    B13:
        if (x8 == 0) goto B49;
        if (x21 == 0) goto B49;
        UnityEngine.Material.GetShaderPassEnabled(/* … */);
        if (w0 == 0) goto B12;
        if (w8 == 0) goto B22;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B23;

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Material.HasProperty(/* … */);
        if (w8 != 0) goto B25;
        goto B24;

    B22:
        UnresolvedCall();
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 != 0) goto B18;

    B23:
        if (w8 != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnityEngine.Material.HasProperty(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (w8 == 0) goto B29;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B12;
        goto B30;

    B29:
        UnresolvedCall();
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B12;

    B30:
        if (w8 == 0) goto B33;
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B12;
        goto B34;

    B33:
        UnresolvedCall();
        UnityEngine.Material.HasProperty(/* … */);
        if (w0 == 0) goto B12;

    B34:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        UnityEngine.Material.SetInt(/* … */);
        // cmp w23, #1
        if (ArmCondition.GT) goto B56;
        if (w23 == 0) goto B60;
        // cmp w23, #1
        if (ArmCondition.NE) goto B60;
        if (w8 != 0) goto B40;
        goto B39;

    B56:
        // cmp w23, #2
        if (ArmCondition.EQ) goto B61;
        // cmp w23, #3
        if (ArmCondition.NE) goto B60;
        if (w8 != 0) goto B40;
        goto B39;

    B60:
        if (w8 != 0) goto B40;

    B39:
        UnresolvedCall();

    B40:
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        UnityEngine.Material.SetInt(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();
        goto B11;

    B61:
        if (w8 != 0) goto B40;
        goto B39;

    B48:
        return;

    B49:
        UnresolvedCall();
    }

    private void UpdateRenderQueueAndStencil(Renderer renderer, CharacterModel.MaterialData materialData, int formationId)
    {
        TailCall(Sekai.Core.CharacterModel.SetStencil);
    }

    private void UpdateShadowParameters(Material material)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x8 != 0) goto B6;
        goto B16;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x8 == 0) goto B16;

    B6:
        if (x19 == 0) goto B16;
        UnityEngine.Material.SetFloat(/* … */);
        if (x8 == 0) goto B16;
        // cmp w10, #1
        if (ArmCondition.NE) goto B13;
        if (w9 != 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B16;

    B11:
        UnityEngine.Material.SetInt(/* … */);
        if (x8 == 0) goto B16;
        TailCall(UnityEngine.Material.SetFloat);

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        TailCall(UnityEngine.Material.SetFloat);

    B16:
        UnresolvedCall();
    }

    private void UpdateSkinColor()
    {
        // Generated implementations: 1, 24 bytes total.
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
        if (x8 == 0) goto B68;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B67;
        if (x8 == 0) goto B68;
        if (x23 == 0) goto B68;
        // cmp w8, #1
        if (ArmCondition.LT) goto B67;

    B8:
        if (x8 == 0) goto B68;
        if (w8 == 0) goto B75;
        if (x1 == 0) goto B14;

    B74:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B77;
        goto B68;

    B75:
        UnresolvedCall();
        if (x1 != 0) goto B74;

    B14:
        if (w9 != 0) goto B76;
        UnresolvedCall();

    B76:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B68;

    B77:
        if (x9 == 0) goto B78;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B19;

    B78:
        UnresolvedCall();
        goto B79;

    B22:

    B79:
        CallIndirect(x9);
        if (x0 == 0) goto B42;

    B24:
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B29;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        goto B30;

    B29:

    B30:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x20 == 0) goto B55;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        if (x20 == 0) goto B54;
        UnityEngine.Material.SetColor(/* … */);
        UnityEngine.Material.SetColor(/* … */);
        UnityEngine.Material.SetColor(/* … */);
        if (x20 != 0) goto B24;

    B42:
        UnresolvedCall();
        goto B82;

    B43:
        if (x21 == 0) goto B51;

    B44:
        if (x9 == 0) goto B48;

    B46:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B46;

    B48:
        UnresolvedCall();
        goto B50;

    B49:

    B50:
        CallIndirect(x8);

    B51:
        if (x20 != 0) goto B69;
        // cmp w24, w8
        if (ArmCondition.LT) goto B8;
        goto B67;

    B54:
        UnresolvedCall();
        goto B82;

    B55:
        UnresolvedCall();
        goto B82;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;
        goto B80;

    B80:
        // cmp w1, #1
        if (ArmCondition.NE) goto B83;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B44;
        goto B51;

    B67:
        return;

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();

    B82:

    B83:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ValidateAnimator()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B5:
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B6:
        if (w8 == 0) goto B13;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B5;

    B10:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B14:
        if (x19 == 0) goto B17;
        _ = UnityEngine.Animator.cullingMode;
        if (w0 == 0) goto B8;
        UnityEngine.Animator.set_cullingMode(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private void ValidateAnimator(Animator animator)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B6:
        if (x19 == 0) goto B10;
        _ = UnityEngine.Animator.cullingMode;
        if (w0 == 0) goto B9;
        TailCall(UnityEngine.Animator.set_cullingMode);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void ValidateMaterial(Renderer renderer, Material material)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.CharacterModel.MaterialValidator.Validate);

    B5:
        UnresolvedCall();
    }

    public GameObject get_Acc()
    {
        return Result();
    }

    public List<string> get_AssetBundleNames()
    {
        return Result();
    }

    public GameObject get_Body()
    {
        return Result();
    }

    public SkinnedMeshRenderer get_BodyRenderer()
    {
        return Result();
    }

    public int get_CharacterDataId()
    {
        return Result();
    }

    public float get_DefaultHeelOffset()
    {
        return Result();
    }

    public float get_DitherAlpha()
    {
        return Result();
    }

    public GameObject get_Face()
    {
        return Result();
    }

    public SkinnedMeshRenderer get_FaceRenderer()
    {
        return Result();
    }

    public int get_FormationId()
    {
        return Result();
    }

    public int get_GameObjectHashCode()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        UnresolvedCall();
    }

    public GameObject get_Hair()
    {
        return Result();
    }

    public bool get_HasCommonAccessory()
    {
        return Result();
    }

    public GameObject get_HeadJoint()
    {
        return Result();
    }

    public Transform get_HeadTransform()
    {
        return Result();
    }

    public float get_HeelOffset()
    {
        return Result();
    }

    public float get_Height()
    {
        return Result();
    }

    public GameObject get_Hip()
    {
        return Result();
    }

    public bool get_IsReflectionHiding()
    {
        return Result();
    }

    public GameObject get_Neck()
    {
        return Result();
    }

    public List<MeshRenderer> get_OptionalRenderers()
    {
        return Result();
    }

    public Transform get_PositionNote()
    {
        return Result();
    }

    public int get_RendererFormationId()
    {
        return Result();
    }

    public CharacterShadowController get_ShadowController()
    {
        return Result();
    }

    public UnitType get_UnitType()
    {
        return Result();
    }

    public OriginalSpringParams[] get_originalHipSpringParams()
    {
        return Result();
    }

    public OriginalSpringParams[] get_originalNeckSpringParams()
    {
        return Result();
    }

    private void set_Acc(GameObject value)
    {
        TailCall(Unresolved);
    }

    public void set_AssetBundleNames(List<string> value)
    {
        TailCall(Unresolved);
    }

    private void set_Body(GameObject value)
    {
        TailCall(Unresolved);
    }

    private void set_BodyRenderer(SkinnedMeshRenderer value)
    {
        TailCall(Unresolved);
    }

    private void set_CharacterDataId(int value)
    {
        return;
    }

    private void set_DefaultHeelOffset(float value)
    {
        return;
    }

    private void set_DitherAlpha(float value)
    {
        return;
    }

    private void set_Face(GameObject value)
    {
        TailCall(Unresolved);
    }

    public void set_FaceRenderer(SkinnedMeshRenderer value)
    {
        TailCall(Unresolved);
    }

    private void set_Hair(GameObject value)
    {
        TailCall(Unresolved);
    }

    private void set_HasCommonAccessory(bool value)
    {
        return;
    }

    private void set_HeadJoint(GameObject value)
    {
        TailCall(Unresolved);
    }

    public void set_HeadTransform(Transform value)
    {
        TailCall(Unresolved);
    }

    private void set_HeelOffset(float value)
    {
        return;
    }

    private void set_Height(float value)
    {
        return;
    }

    private void set_Hip(GameObject value)
    {
        TailCall(Unresolved);
    }

    private void set_IsReflectionHiding(bool value)
    {
        return;
    }

    public static void set_MusicTime(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(UnityEngine.Shader.SetGlobalFloat);
    }

    private void set_Neck(GameObject value)
    {
        TailCall(Unresolved);
    }

    private void set_PositionNote(Transform value)
    {
        TailCall(Unresolved);
    }

    private void set_ShadowController(CharacterShadowController value)
    {
        TailCall(Unresolved);
    }

    public void set_UnitType(UnitType value)
    {
        return;
    }

    private void set_originalHipSpringParams(OriginalSpringParams[] value)
    {
        TailCall(Unresolved);
    }

    private void set_originalNeckSpringParams(OriginalSpringParams[] value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 1.
}
