// Sekai.Live.ModelUtility
namespace Sekai.Live;

class ModelUtility
{
    static ModelUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B7;
        if (w8 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private static void BlendShapeSetup(Mesh mesh)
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
        if (x19 == 0) goto B28;
        _ = UnityEngine.Mesh.normals;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = UnityEngine.Mesh.blendShapeCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B7;
        if (x21 == 0) goto B29;

    B6:
        _ = UnityEngine.Mesh.vertexCount;
        UnresolvedCall();
        UnityEngine.Mesh.GetBlendShapeName(/* … */);
        UnityEngine.Mesh.GetBlendShapeFrameVertices(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        _ = UnityEngine.Mesh.blendShapeCount;
        // cmp w22, w0
        if (ArmCondition.LT) goto B6;

    B7:
        UnityEngine.Mesh.ClearBlendShapes(/* … */);
        if (x21 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Mesh.AddBlendShapeFrame(/* … */);
        goto B9;

    B26:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        return;

    B28:
        UnresolvedCall();

    B29:
        _ = UnityEngine.Mesh.vertexCount;
        UnresolvedCall();
        UnityEngine.Mesh.GetBlendShapeName(/* … */);
        UnityEngine.Mesh.GetBlendShapeFrameVertices(/* … */);
        UnresolvedCall();
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B27;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static Vector2[] CalculateCombinedUV(SkinnedMeshRenderer[] renderers, ModelUtility.CombinedTextureInfo[] textureInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B41;
        if (w8 == 0) goto B29;
        if (x8 == 0) goto B41;
        if (x19 == 0) goto B41;
        if (x22 == 0) goto B21;
        // cmp w8, #1
        if (x24 == 0) goto B25;
        if (x20 == 0) goto B30;
        if (ArmCondition.LT) goto B39;
        goto B45;

    B11:
        // cmp w21, w8
        if (ArmCondition.GE) goto B39;

    B45:
        if (x0 == 0) goto B41;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Mesh.uv;
        // cmp w28, w8
        if (ArmCondition.HS) goto B29;
        // cmp w28, w8
        if (ArmCondition.HS) goto B29;
        if (x0 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B49:
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.LT) goto B49;
        goto B11;

    B21:
        // cmp w8, #1
        if (ArmCondition.LT) goto B39;
        if (x0 == 0) goto B41;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Mesh.uv;
        UnresolvedCall();

    B25:
        if (ArmCondition.LT) goto B39;
        if (x0 == 0) goto B41;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Mesh.uv;
        if (w8 != 0) goto B41;

    B29:
        UnresolvedCall();

    B30:
        if (ArmCondition.LT) goto B41;

    B32:
        if (x0 == 0) goto B41;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x0 == 0) goto B41;
        _ = UnityEngine.Mesh.uv;
        // cmp w21, w8
        if (ArmCondition.HS) goto B29;
        // cmp w21, w8
        if (ArmCondition.HS) goto B29;
        if (x0 == 0) goto B41;
        // cmp w8, #0
        if (ArmCondition.GT) goto B41;
        // cmp w21, w8
        if (ArmCondition.LT) goto B32;

    B39:
        if (x20 == 0) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B41:
        UnresolvedCall();
    }

    public static CharacterModel CombineCharacterModel(int characterId, CharacterModelPartsGroup partsGroup, MasterGameCharacterUnit gameCharacterUnit, CharacterSetupSignals signals, string accessoryPart, float height, Transform parent, bool combineMesh = true, CharacterLightData lightData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x27 == 0) goto B44;
        if (x8 == 0) goto B44;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x8 == 0) goto B44;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        Live.ModelUtility.CreateCharacterGameObject(/* … */);
        UnresolvedCall();
        if (x25 == 0) goto B17;
        _ = MasterGameCharacterUnit.SkinColor;
        if (x26 == 0) goto B18;
        if (w8 == 0) goto B19;
        _ = MasterGameCharacterUnit.SkinShadowColor1;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B20;
        _ = MasterGameCharacterUnit.SkinShadowColor2;
        // cmp w8, #2
        if (ArmCondition.LS) goto B21;
        if (x21 == 0) goto B22;
        Core.CharacterModel.Setup(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();
        goto B46;

    B17:
        UnresolvedCall();
        goto B46;

    B18:
        UnresolvedCall();
        goto B46;

    B19:
        UnresolvedCall();
        goto B46;

    B20:
        UnresolvedCall();
        goto B46;

    B21:
        UnresolvedCall();
        goto B46;

    B22:
        UnresolvedCall();
        goto B46;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B33;

    B33:
        goto B36;
        goto B35;

    B35:

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B47;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B45;
        UnresolvedCall();
        if (x22 == 0) goto B44;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnityEngine.Object.DestroyImmediate(/* … */);
        UnityEngine.Object.DestroyImmediate(/* … */);
        goto B15;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static SkinnedMeshRenderer CombineMesh(Transform parent, SkinnedMeshRenderer[] renderers)
    {
        if ((w8 & (1UL << 0)) != 0) goto B117;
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

    B117:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B162;
        if (x19 == 0) goto B31;
        if (x9 == 0) goto B36;
        if (x26 == 0) goto B42;
        if (x9 == 0) goto B137;
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;

    B122:
        if (x0 == 0) goto B162;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        // cmp w24, w8
        if (ArmCondition.HS) goto B112;
        if (x0 == 0) goto B162;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x21 == 0) goto B162;
        _ = UnityEngine.Mesh.vertices;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        _ = UnityEngine.Mesh.colors;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        _ = UnityEngine.Mesh.normals;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        UnityEngine.Mesh.GetTriangles(/* … */);
        if (x0 == 0) goto B162;
        if (x27 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;

    B127:
        UnresolvedCall();
        // cmp x23, x8
        if (ArmCondition.LT) goto B127;
        goto B20;

    B19:
        // cmp w8, #0
        if (ArmCondition.GT) goto B162;

    B20:
        _ = UnityEngine.Mesh.vertexCount;
        _ = UnityEngine.Mesh.boneWeights;
        if (x0 == 0) goto B162;
        // cmp w8, #1
        if (x20 == 0) goto B48;
        if (ArmCondition.LT) goto B133;

    B131:
        _ = UnityEngine.BoneWeight.boneIndex0;
        UnityEngine.BoneWeight.set_boneIndex0(/* … */);
        _ = UnityEngine.BoneWeight.boneIndex1;
        UnityEngine.BoneWeight.set_boneIndex1(/* … */);
        _ = UnityEngine.BoneWeight.boneIndex2;
        UnityEngine.BoneWeight.set_boneIndex2(/* … */);
        _ = UnityEngine.BoneWeight.boneIndex3;
        UnityEngine.BoneWeight.set_boneIndex3(/* … */);
        UnresolvedCall();
        // cmp x28, x8
        if (ArmCondition.LT) goto B131;
        goto B133;

    B48:
        if (ArmCondition.GE) goto B158;

    B133:
        // cmp w24, w8
        if (ArmCondition.HS) goto B112;
        if (x0 == 0) goto B162;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        if (x0 == 0) goto B162;
        _ = UnityEngine.Mesh.bindposes;
        if (x0 == 0) goto B162;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        // cmp w8, w9
        if (ArmCondition.LT) goto B122;
        goto B49;

    B31:
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;
        if (x0 == 0) goto B162;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (w8 == 0) goto B112;
        if (x0 == 0) goto B162;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        UnresolvedCall();

    B36:
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;
        if (x0 == 0) goto B162;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (w8 == 0) goto B112;
        if (x0 == 0) goto B162;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x20 == 0) goto B162;
        _ = UnityEngine.Mesh.vertices;
        UnresolvedCall();

    B42:
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;
        if (x0 == 0) goto B162;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (w8 == 0) goto B112;
        if (x0 == 0) goto B162;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x20 == 0) goto B162;
        _ = UnityEngine.Mesh.vertices;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        _ = UnityEngine.Mesh.colors;
        UnresolvedCall();

    B137:
        // cmp w8, #1
        if (ArmCondition.GE) goto B160;

    B49:
        UnresolvedCall();
        if (w8 == 0) goto B53;
        if (w8 == 0) goto B139;

    B138:
        Live.ModelUtility.CombineTexture(/* … */);
        if (x24 != 0) goto B55;
        goto B162;

    B53:
        UnresolvedCall();
        if (w8 != 0) goto B138;

    B139:
        UnresolvedCall();
        Live.ModelUtility.CombineTexture(/* … */);
        if (x24 == 0) goto B162;

    B55:
        if (x0 == 0) goto B57;
        UnresolvedCall();
        if (x0 == 0) goto B106;

    B57:
        if (w8 == 0) goto B112;
        UnresolvedCall();
        Live.ModelUtility.CombineTexture(/* … */);
        if (x0 == 0) goto B60;
        UnresolvedCall();
        if (x0 == 0) goto B106;

    B60:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B112;
        UnresolvedCall();
        Live.ModelUtility.CombineTexture(/* … */);
        if (x0 == 0) goto B63;
        UnresolvedCall();
        if (x0 == 0) goto B106;

    B63:
        // cmp w8, #2
        if (ArmCondition.LS) goto B112;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.Mesh>(/* … */);
        if (x0 == 0) goto B162;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x21 == 0) goto B162;
        UnityEngine.Mesh.set_vertices(/* … */);
        Live.ModelUtility.CalculateCombinedUV(/* … */);
        UnityEngine.Mesh.set_uv(/* … */);
        if (x26 == 0) goto B162;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_colors(/* … */);
        if (x0 == 0) goto B162;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_normals(/* … */);
        if (x20 == 0) goto B162;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_boneWeights(/* … */);
        UnityEngine.Mesh.set_subMeshCount(/* … */);
        if (x27 == 0) goto B162;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.set_triangles(/* … */);
        if (w8 == 0) goto B112;
        if (x0 == 0) goto B162;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B112;
        if (x0 == 0) goto B162;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B162;
        _ = UnityEngine.Mesh.normals;
        if (x26 == 0) goto B162;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x24 == 0) goto B162;
        _ = UnityEngine.Mesh.vertexCount;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = UnityEngine.Mesh.blendShapeCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B150;
        if (x27 == 0) goto B107;
        goto B82;

    B80:

    B149:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        _ = UnityEngine.Mesh.vertexCount;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        UnityEngine.Mesh.GetBlendShapeName(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.Mesh.AddBlendShapeFrame(/* … */);
        _ = UnityEngine.Mesh.blendShapeCount;
        // cmp w28, w0
        if (ArmCondition.GE) goto B150;

    B82:
        _ = UnityEngine.Mesh.vertexCount;
        UnresolvedCall();
        UnityEngine.Mesh.GetBlendShapeFrameVertices(/* … */);
        UnresolvedCall();
        if (w0 == 0) goto B80;
        // cmp w2, #1
        if (ArmCondition.LT) goto B149;
        System.Array.Clear(/* … */);
        goto B149;

    B150:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x20 == 0) goto B162;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B162;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B162;
        UnityEngine.SkinnedMeshRenderer.set_sharedMesh(/* … */);
        if (x0 == 0) goto B162;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnityEngine.SkinnedMeshRenderer.set_bones(/* … */);
        if (w8 == 0) goto B112;
        if (x0 == 0) goto B162;
        _ = UnityEngine.SkinnedMeshRenderer.rootBone;
        UnityEngine.SkinnedMeshRenderer.set_rootBone(/* … */);
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x0 == 0) goto B162;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x21 == 0) goto B162;
        UnityEngine.Mesh.set_bindposes(/* … */);
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x0 == 0) goto B162;
        UnityEngine.Mesh.RecalculateBounds(/* … */);
        UnityEngine.SkinnedMeshRenderer.set_updateWhenOffscreen(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B112;
        if (x0 == 0) goto B162;
        _ = UnityEngine.Renderer.sharedMaterial;
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B101;
        if (x21 == 0) goto B159;

    B155:
        if (x22 == 0) goto B162;
        UnityEngine.Material.SetTexture(/* … */);
        UnityEngine.Material.SetTextureScale(/* … */);
        // cmp w19, w8
        if (ArmCondition.LT) goto B155;

    B101:
        // cmp w8, #1
        if (ArmCondition.LT) goto B157;

    B103:
        if (x22 == 0) goto B162;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        UnityEngine.Resources.UnloadAsset(/* … */);
        _ = UnityEngine.Renderer.sharedMaterial;
        UnityEngine.Resources.UnloadAsset(/* … */);
        // cmp w19, w8
        if (ArmCondition.LT) goto B103;

    B157:
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        return Result();

    B106:
        UnresolvedCall();
        UnresolvedCall();

    B158:
        _ = UnityEngine.BoneWeight.boneIndex0;
        UnityEngine.BoneWeight.set_boneIndex0(/* … */);
        _ = UnityEngine.BoneWeight.boneIndex1;
        UnityEngine.BoneWeight.set_boneIndex1(/* … */);
        _ = UnityEngine.BoneWeight.boneIndex2;
        UnityEngine.BoneWeight.set_boneIndex2(/* … */);
        _ = UnityEngine.BoneWeight.boneIndex3;
        UnityEngine.BoneWeight.set_boneIndex3(/* … */);
        UnresolvedCall();

    B107:
        _ = UnityEngine.Mesh.vertexCount;
        UnresolvedCall();
        UnityEngine.Mesh.GetBlendShapeFrameVertices(/* … */);
        UnresolvedCall();

    B159:
        UnresolvedCall();

    B160:
        if (x0 == 0) goto B162;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (w8 != 0) goto B113;

    B112:
        UnresolvedCall();

    B113:
        if (x0 == 0) goto B162;
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x20 != 0) goto B115;

    B162:
        UnresolvedCall();

    B115:
        _ = UnityEngine.Mesh.vertices;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        _ = UnityEngine.Mesh.colors;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        _ = UnityEngine.Mesh.normals;
        UnresolvedCall();
    }

    private static ModelUtility.CombinedTextureInfo CombineTexture(SkinnedMeshRenderer[] renderers, int propertyId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        if (x20 == 0) goto B52;
        if (x21 == 0) goto B55;

    B7:
        if (x0 == 0) goto B57;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (x0 == 0) goto B57;
        UnityEngine.Material.GetTexture(/* … */);
        if (x0 == 0) goto B12;
        // cmp x9, x8
        // cmp w22, w8
        if (ArmCondition.LO) goto B13;
        goto B61;

    B12:
        // cmp w22, w8
        if (ArmCondition.HS) goto B61;

    B13:
        UnresolvedCall();
        UnityEngine.Material.GetTextureScale(/* … */);
        // cmp w22, w8
        if (ArmCondition.HS) goto B61;
        // cmp w22, w8
        if (ArmCondition.HS) goto B61;
        if (x0 == 0) goto B57;
        CallIndirect(x9);
        // cmp w26, w0
        if (ArmCondition.GT) goto B20;
        // cmp w22, w8
        if (ArmCondition.HS) goto B61;
        if (x0 == 0) goto B57;
        CallIndirect(x9);

    B20:
        // cmp w22, w8
        if (ArmCondition.HS) goto B61;
        if (x0 == 0) goto B57;
        CallIndirect(x9);
        // cmp w22, w8
        if (ArmCondition.LT) goto B7;
        goto B67;

    B24:

    B67:
        UnresolvedCall();
        CallConstructor<UnityEngine.Texture2D>(/* … */);
        if (x20 == 0) goto B57;
        // cmp w8, #1
        if (x23 == 0) goto B45;
        if (ArmCondition.LT) goto B63;

    B29:
        if (x0 == 0) goto B57;
        CallIndirect(x9);
        // cmp w28, w8
        if (ArmCondition.HS) goto B61;
        if (x0 == 0) goto B57;
        CallIndirect(x9);
        // cmp w28, w8
        if (ArmCondition.HS) goto B61;
        if (x0 == 0) goto B57;
        UnityEngine.Texture2D.GetPixels(/* … */);
        UnityEngine.Texture2D.SetPixels(/* … */);
        // cmp w28, w8
        if (ArmCondition.HS) goto B61;
        if (x0 == 0) goto B57;
        CallIndirect(x9);
        // cmp w28, w8
        if (ArmCondition.HS) goto B61;
        if (x0 == 0) goto B57;
        CallIndirect(x9);
        if (x21 == 0) goto B57;
        // cmp w28, w8
        if (ArmCondition.HS) goto B61;
        // cmp w28, w8
        if (ArmCondition.HS) goto B61;
        if (x0 == 0) goto B57;
        CallIndirect(x9);
        // cmp w28, w8
        if (ArmCondition.HS) goto B61;
        UnityEngine.Resources.UnloadAsset(/* … */);
        // cmp w28, w8
        if (ArmCondition.LT) goto B29;

    B63:
        UnityEngine.Texture2D.Apply(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B45:
        if (ArmCondition.LT) goto B57;
        if (x0 == 0) goto B57;
        CallIndirect(x9);
        if (w8 == 0) goto B61;
        if (x0 == 0) goto B57;
        CallIndirect(x9);
        if (w8 == 0) goto B61;
        if (x0 == 0) goto B57;
        UnityEngine.Texture2D.GetPixels(/* … */);
        UnresolvedCall();

    B52:
        if (x0 == 0) goto B57;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (x0 == 0) goto B57;
        UnityEngine.Material.GetTexture(/* … */);
        UnresolvedCall();

    B55:
        if (x0 == 0) goto B57;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (x0 != 0) goto B58;

    B57:
        UnresolvedCall();

    B58:
        UnityEngine.Material.GetTexture(/* … */);
        if (x0 == 0) goto B60;
        // cmp x9, x8

    B60:
        if (w8 != 0) goto B62;

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnityEngine.Material.GetTextureScale(/* … */);
        UnresolvedCall();
    }

    private static void ConstraintSetup(GameObject model, float height)
    {
        // Generated implementations: 3, 240 bytes total.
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

    B2:
        if (x21 == 0) goto B46;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;
        goto B7;

    B6:
        // cmp w20, w8
        if (ArmCondition.GE) goto B17;

    B7:
        if (x22 == 0) goto B46;
        _ = UnityEngine.Animations.RotationConstraint.sourceCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B6;
        goto B47;

    B10:
        _ = UnityEngine.Animations.RotationConstraint.sourceCount;
        // cmp w23, w0
        if (ArmCondition.GE) goto B6;

    B47:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnityEngine.Animations.RotationConstraint.GetSource(/* … */);
        _ = UnityEngine.Animations.ConstraintSource.sourceTransform;
        if (x24 == 0) goto B46;
        UnresolvedCall();
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;
        goto B16;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Animations.ConstraintSource.set_sourceTransform(/* … */);
        UnityEngine.Animations.RotationConstraint.SetSource(/* … */);
        goto B10;

    B17:
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        goto B21;

    B53:
        // cmp w20, w8
        if (ArmCondition.GE) goto B31;

    B21:
        if (x22 == 0) goto B46;
        _ = UnityEngine.Animations.ParentConstraint.sourceCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B53;
        goto B48;

    B24:
        _ = UnityEngine.Animations.ParentConstraint.sourceCount;
        // cmp w23, w0
        if (ArmCondition.GE) goto B53;

    B48:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnityEngine.Animations.ParentConstraint.GetSource(/* … */);
        _ = UnityEngine.Animations.ConstraintSource.sourceTransform;
        if (x24 == 0) goto B46;
        UnresolvedCall();
        if (w8 == 0) goto B29;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;
        goto B30;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Animations.ConstraintSource.set_sourceTransform(/* … */);
        UnityEngine.Animations.ParentConstraint.SetSource(/* … */);
        UnityEngine.Animations.ParentConstraint.GetTranslationOffset(/* … */);
        UnityEngine.Animations.ParentConstraint.SetTranslationOffset(/* … */);
        goto B24;

    B31:
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B45;
        goto B35;

    B34:
        // cmp w25, w8
        if (ArmCondition.GE) goto B45;

    B35:
        if (x21 == 0) goto B46;
        _ = UnityEngine.Animations.AimConstraint.sourceCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B34;
        goto B49;

    B38:
        _ = UnityEngine.Animations.AimConstraint.sourceCount;
        // cmp w22, w0
        if (ArmCondition.GE) goto B34;

    B49:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnityEngine.Animations.AimConstraint.GetSource(/* … */);
        _ = UnityEngine.Animations.ConstraintSource.sourceTransform;
        if (x23 == 0) goto B46;
        UnresolvedCall();
        if (w9 == 0) goto B58;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B38;
        goto B44;

    B58:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B38;

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Animations.ConstraintSource.set_sourceTransform(/* … */);
        UnityEngine.Animations.AimConstraint.SetSource(/* … */);
        goto B38;

    B45:
        return;

    B46:
        UnresolvedCall();
    }

    public static GameObject CreateCharacterGameObject(CharacterModel characterModel, GameObject body, GameObject face, CharacterModelPartsGroup partsGroup, string accessoryPart, float height, bool combineMesh = true)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B83;
        UnityEngine.Object.set_hideFlags(/* … */);
        if (x19 == 0) goto B83;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;
        if (x23 == 0) goto B9;

    B6:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 != 0) goto B12;
        goto B83;

    B8:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B83;

    B12:
        if (x8 == 0) goto B83;
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        if (x25 == 0) goto B83;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x8 == 0) goto B83;
        if (x27 == 0) goto B83;
        UnityEngine.Material.SetTexture(/* … */);
        if (x8 == 0) goto B83;
        UnityEngine.Material.SetTexture(/* … */);
        if (x8 == 0) goto B83;
        UnityEngine.Material.SetTexture(/* … */);
        UnityEngine.Renderer.set_sharedMaterial(/* … */);

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        Live.ModelUtility.ModelCombineSetup(/* … */);
        Live.ModelUtility.SpringBoneSetup(/* … */);
        Live.ModelUtility.ConstraintSetup(/* … */);
        if (x8 == 0) goto B91;
        if (x25 == 0) goto B83;
        _ = UnityEngine.SkinnedMeshRenderer.rootBone;
        Live.Extensions.FindDeep(/* … */);
        if (w8 == 0) goto B42;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B91;

    B31:
        if (x8 == 0) goto B83;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x25 == 0) goto B83;
        UnityEngine.Component.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B94;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B43;

    B35:
        if (x0 == 0) goto B83;

    B90:
        // cmp w26, w8
        if (ArmCondition.GE) goto B103;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B83;
        System.String.Contains(/* … */);
        if (w0 != 0) goto B102;
        if (x0 != 0) goto B90;
        goto B83;

    B42:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B31;

    B91:

    B92:
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        UnityEngine.Object.DestroyImmediate(/* … */);
        if (x20 == 0) goto B83;
        if (x21 == 0) goto B83;
        UnresolvedCall();
        if (w0 == 0) goto B78;
        // cmp w2, #1
        if (ArmCondition.LT) goto B79;
        System.Array.Clear(/* … */);
        goto B79;

    B78:

    B79:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B82;
        if (x0 == 0) goto B83;
        UnresolvedCall();

    B82:
        return Result();

    B94:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B35;

    B43:
        if (x20 == 0) goto B83;
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B97;
        UnresolvedCall();

    B97:
        if (x0 == 0) goto B83;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();

    B100:
        if (x0 == 0) goto B83;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        goto B61;

    B102:
        if (x0 == 0) goto B83;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B103:
        if (x27 == 0) goto B83;
        System.String.Split(/* … */);
        if (x0 == 0) goto B83;
        // cmp w9, #4
        if (ArmCondition.LS) goto B84;
        // cmp w9, #5
        if (ArmCondition.EQ) goto B84;
        if (w9 != 0) goto B108;
        UnresolvedCall();

    B108:
        Cysharp.Text.ZString.Concat<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B83;
        Core.CharacterAccessoryTransformController.ApplyCharacterAccessoryTransformData(/* … */);
        if (x20 == 0) goto B83;

    B61:
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B83;
        // cmp w8, #1
        if (ArmCondition.NE) goto B92;
        if (x24 == 0) goto B83;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 != 0) goto B113;
        UnresolvedCall();

    B113:
        if (x8 == 0) goto B83;
        if (x25 == 0) goto B83;
        UnityEngine.Material.SetTexture(/* … */);
        if (x8 == 0) goto B83;
        UnityEngine.Material.SetTexture(/* … */);
        if (x8 == 0) goto B83;
        UnityEngine.Material.SetTexture(/* … */);
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        goto B92;

    B83:
        UnresolvedCall();

    B84:
        UnresolvedCall();
    }

    public static CharacterModel CreateCharacterModel(SetupType.Setup3DType loadType, LiveCharacterModelData characterModelData, CharacterInfo characterInfo, Transform parent, Vector3 position, float heightRate = 1, bool immediateAssetBundle = true, bool combineMesh = false, CharacterLightData characterLightData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B65;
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

    B65:
        if (x21 == 0) goto B93;
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        Live.ModelUtility.CreateCharacterModelPartsGroup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B93;
        if (x0 == 0) goto B93;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x8, #0
        // cmp w27, #2
        if (ArmCondition.GT) goto B77;
        if (w27 == 0) goto B79;
        // cmp w27, #1
        if (ArmCondition.NE) goto B40;
        if (x8 == 0) goto B93;
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        Live.ModelUtility.CombineCharacterModel(/* … */);
        if (x0 == 0) goto B93;
        MasterCharacter3D.GetUnitType(/* … */);
        if (x22 == 0) goto B93;
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B74;
        UnresolvedCall();

    B74:
        if (x0 == 0) goto B93;
        UnityEngine.Transform.set_localPosition(/* … */);
        Core.VirtualLive.LockOnHitCollision.Setup(/* … */);
        if (w8 != 0) goto B27;
        goto B39;

    B77:
        // cmp w27, #5
        if (ArmCondition.EQ) goto B79;
        // cmp w27, #3
        if (ArmCondition.NE) goto B40;

    B79:
        if (x8 == 0) goto B93;
        if (w9 != 0) goto B82;
        UnresolvedCall();

    B82:
        Live.ModelUtility.CombineCharacterModel(/* … */);
        if (x8 != 0) goto B13;
        goto B93;

    B40:
        if (x8 == 0) goto B49;
        if ((w8 & (1UL << 0)) == 0) goto B50;

    B42:
        if (w8 == 0) goto B51;

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B45;

    B84:
        UnresolvedCall();

    B45:
        if (w8 != 0) goto B86;
        UnresolvedCall();

    B86:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B93;
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        Live.ModelUtility.CombineCharacterModel(/* … */);
        if (x8 == 0) goto B93;

    B13:
        if (x0 == 0) goto B93;
        if (x20 == 0) goto B93;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B93;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (w8 == 0) goto B39;

    B27:
        if (x20 == 0) goto B93;
        if (x0 == 0) goto B93;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B91;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B91:
        if ((w9 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B92;
        AssetManager.DisposeImmediate(/* … */);
        goto B30;

    B38:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B39:
        Core.CharacterModel.SetupRenderQueueAndStencil(/* … */);
        return Result();

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B42;

    B50:
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B84;
        goto B45;

    B92:
        UnresolvedCall();

    B93:
        UnresolvedCall();
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B39;
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static CharacterModel CreateCharacterModelForStreaming(StreamingLiveData.CharacterCostumeData costumeData, UnitType unitType, Vector3 position, Transform parent, int formationId, bool combineMesh)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B82;
        if (x0 == 0) goto B82;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x25 == 0) goto B82;
        if (x0 == 0) goto B82;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (w9 != 0) goto B96;
        UnresolvedCall();

    B96:
        AssetBundleNames.GetLiveCharacterFaceModelName(/* … */);
        AssetBundleNames.GetLiveCharacterBodyModelName(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B97;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetLiveCharacterColorTextureName(/* … */);

    B97:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if (w9 != 0) goto B105;
        goto B104;

    B14:
        if (w8 != 0) goto B100;
        UnresolvedCall();

    B100:
        AssetBundleNames.GetLiveHeadOptionalModelName(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if (w9 != 0) goto B105;
        goto B104;

    B17:
        if (w8 != 0) goto B103;
        UnresolvedCall();

    B103:
        AssetBundleNames.GetLiveHeadOptionalColorTextureName(/* … */);
        if (w9 != 0) goto B105;

    B104:
        UnresolvedCall();

    B105:
        Live.ModelUtility.GetModelPrefabTypeFromMusicItemId(/* … */);
        Live.ModelUtility.CreateCharacterModelPartsGroup(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        goto B106;

    B24:
        if (x0 == 0) goto B82;
        System.String.Substring(/* … */);

    B106:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        Live.ModelUtility.CombineCharacterModel(/* … */);
        if (x22 == 0) goto B82;
        if (x0 == 0) goto B82;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if ((w9 & (1UL << 0)) != 0) goto B109;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B109:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B83;
        AssetManager.DisposeImmediate(/* … */);
        goto B31;

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B40:
        if (x23 == 0) goto B82;
        Core.CharacterModel.SetupHeelOffset(/* … */);
        _ = UnityEngine.Component.transform;
        Live.Extensions.FindDeep(/* … */);
        _ = UnityEngine.Component.transform;
        Live.Extensions.FindDeep(/* … */);
        if (w8 == 0) goto B44;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B45;
        goto B117;

    B44:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B117;

    B45:
        if (w8 == 0) goto B48;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B110;
        goto B117;

    B48:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B117;

    B110:
        if ((w8 & (1UL << 0)) != 0) goto B111;
        UnresolvedCall();

    B111:
        // fcmp s0, s2
        // fcmp s1, s0
        if (ArmCondition.MI) goto B117;
        // fcmp s11, s0
        if (ArmCondition.PL) goto B117;
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        if (x24 == 0) goto B82;
        UnityEngine.Transform.set_localScale(/* … */);
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        Core.Streaming.CharacterLoaderSekai.GetAdjustParameter(/* … */);
        if (x0 == 0) goto B123;
        if ((w8 & (1UL << 0)) != 0) goto B61;

    B115:
        UnresolvedCall();

    B61:
        if (x20 == 0) goto B82;
        UnityEngine.Transform.set_localScale(/* … */);

    B117:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B82;
        // cmp w8, #1
        if (ArmCondition.LT) goto B76;
        goto B119;

    B66:
        // cmp w26, w8
        if (ArmCondition.GE) goto B76;

    B119:
        if (x0 == 0) goto B82;
        _ = UnityEngine.Renderer.materials;
        if (x0 == 0) goto B82;
        // cmp w8, #1
        if (ArmCondition.LT) goto B66;

    B71:
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        if (x24 == 0) goto B82;
        UnityEngine.Material.SetInt(/* … */);
        // cmp w28, w8
        if (ArmCondition.LT) goto B71;
        goto B66;

    B76:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B82;
        UnityEngine.Transform.set_localPosition(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B122;
        UnresolvedCall();

    B122:
        Core.VirtualLive.LockOnHitCollision.Setup(/* … */);
        return Result();

    B123:
        if ((w8 & (1UL << 0)) == 0) goto B115;
        goto B61;

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
        goto B124;
        goto B124;
        goto B124;
        goto B124;

    B124:
        // cmp w1, #1
        if (ArmCondition.NE) goto B127;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B40;
        UnresolvedCall();

    B127:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static CharacterModelPartsGroup CreateCharacterModelPartsGroup(LiveCharacterModelData characterModelData, CharacterInfo characterInfo, bool disposeAssetBundle = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B40;
        if (x8 == 0) goto B40;
        // cmp w1, #1
        if (ArmCondition.NE) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetLiveCharacterFaceModelName(/* … */);
        if (w8 != 0) goto B13;
        goto B16;

    B9:
        if (x8 == 0) goto B40;
        if (w9 == 0) goto B55;
        AssetBundleNames.GetLiveCharacterFaceModelName(/* … */);
        if (w8 == 0) goto B16;

    B13:
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B40;
        System.String.ToLower(/* … */);
        System.String.Concat(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        AssetBundleManager.ExistsBundleFile(/* … */);
        // cmp w0, #0

    B16:
        if (x8 == 0) goto B40;
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        AssetBundleNames.GetLiveCharacterBodyModelName(/* … */);
        if (x8 == 0) goto B40;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        if (x8 == 0) goto B40;
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        AssetBundleNames.GetLiveCharacterColorTextureName(/* … */);

    B25:
        if (x8 == 0) goto B40;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B28;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;

    B28:

    B29:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        Live.ModelUtility.CreateCharacterModelPartsGroup(/* … */);
        return Result();

    B32:
        if (x8 == 0) goto B40;
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        AssetBundleNames.GetLiveHeadOptionalModelName(/* … */);
        if (x8 == 0) goto B40;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        AssetBundleNames.GetLiveHeadOptionalColorTextureName(/* … */);
        goto B29;

    B55:
        UnresolvedCall();
        AssetBundleNames.GetLiveCharacterFaceModelName(/* … */);
        if (w8 != 0) goto B13;
        goto B16;

    B40:
        UnresolvedCall();
    }

    public static CharacterModelPartsGroup CreateCharacterModelPartsGroup(string faceAssetName, string bodyAssetName, ModelPrefabType bodyPrefabType, string bodyColorAssetName, string accessoryAssetName, string accessoryColorAssetName, bool disposeAssetBundle = false)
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (x28 == 0) goto B52;
        UnresolvedCall();
        if (x0 == 0) goto B52;
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (x28 == 0) goto B52;
        UnresolvedCall();
        if (x0 == 0) goto B52;
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (x8 == 0) goto B52;
        UnresolvedCall();
        if (x0 == 0) goto B52;
        if (w8 == 0) goto B53;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B53;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B53;
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B52;
        if (w8 == 0) goto B53;
        if (x0 == 0) goto B52;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B53;
        if (x0 == 0) goto B52;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B53;
        if (x0 == 0) goto B52;
        UnresolvedCall();
        if (x0 == 0) goto B52;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B52;
        System.String.ToLower(/* … */);
        System.String.Concat(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (x26 == 0) goto B52;
        UnresolvedCall();
        if (x0 == 0) goto B52;
        UnresolvedCall();
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;
        if (x8 == 0) goto B52;
        UnresolvedCall();
        if (x0 == 0) goto B52;
        if (w8 == 0) goto B53;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B53;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B53;
        UnresolvedCall();
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B52;
        if (w8 == 0) goto B53;
        if (x0 == 0) goto B52;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B53;
        if (x0 == 0) goto B52;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B53;
        if (x0 == 0) goto B52;
        UnresolvedCall();
        if (x0 == 0) goto B52;
        UnresolvedCall();

    B51:
        return Result();

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
    }

    public static MusicItemModel CreateMusicItemModel(int musicItemId, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        Core.MVDataLoader.LoadMusicItemModel(/* … */);
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.GameObject.AddComponent<object>);

    B6:
        UnresolvedCall();
    }

    public static GameObject CreateStageObject(string assetName, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleNames.GetStageObjectBundleName(/* … */);
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleUtility.LoadGameObject(/* … */);
        if (w9 == 0) goto B14;
        TailCall(UnityEngine.Object.Instantiate<object>);

    B14:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Instantiate<object>);
    }

    public static ModelPrefabType GetModelPrefabTypeFromMusicItemId(int musicItemId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B6;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w0, #0
        return Result();
    }

    private static void ModelCombineSetup(SkinnedMeshRenderer[] faceRenderers, SkinnedMeshRenderer bodyRenderer)
    {
        // Generated implementations: 1, 96 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B99;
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

    B99:
        if (x22 == 0) goto B78;
        _ = UnityEngine.SkinnedMeshRenderer.rootBone;
        Live.Extensions.FindDeep(/* … */);
        _ = UnityEngine.SkinnedMeshRenderer.rootBone;
        Live.Extensions.FindDeep(/* … */);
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
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B78;
        _ = UnityEngine.SkinnedMeshRenderer.rootBone;
        Live.Extensions.FindDeep(/* … */);
        _ = UnityEngine.SkinnedMeshRenderer.rootBone;
        Live.Extensions.FindDeep(/* … */);
        if (x27 == 0) goto B78;
        _ = UnityEngine.Component.transform;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        Live.ModelUtility.SetParentInChildrenRecursive(/* … */);
        if (x23 == 0) goto B78;
        _ = UnityEngine.Transform.childCount;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w27, #1
        if (ArmCondition.LT) goto B28;
        if (x26 == 0) goto B24;
        goto B19;

    B18:
        // cmp w27, w28
        if (ArmCondition.EQ) goto B28;

    B19:
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B78;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B78;
        System.String.EndsWith(/* … */);
        if (w0 == 0) goto B18;
        UnresolvedCall();
        goto B18;

    B24:
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B78;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B78;
        System.String.EndsWith(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B78;
        // cmp w27, w28
        if (ArmCondition.NE) goto B24;

    B28:
        if (x26 == 0) goto B78;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x21 == 0) goto B40;

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if ((w9 & (1UL << 0)) != 0) goto B106;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B36;
        goto B37;

    B106:
        if ((w9 & (1UL << 0)) != 0) goto B37;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Transform.parent;
        if (x25 == 0) goto B80;
        UnityEngine.Transform.SetParent(/* … */);
        goto B31;

    B39:
        goto B42;

    B40:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B82;

    B42:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x25 != 0) goto B81;
        if (x20 == 0) goto B78;
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;

    B46:
        if (x0 == 0) goto B78;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B78;
        _ = UnityEngine.Transform.parent;
        if (x25 == 0) goto B78;
        UnityEngine.Transform.SetParent(/* … */);
        // cmp w19, w8
        if (ArmCondition.LT) goto B46;

    B50:
        _ = UnityEngine.SkinnedMeshRenderer.rootBone;
        if (x21 == 0) goto B78;
        _ = UnityEngine.Transform.parent;
        if (x25 == 0) goto B78;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.Transform.localPosition;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.Transform.localEulerAngles;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        _ = UnityEngine.Transform.localPosition;
        if (x24 == 0) goto B78;
        UnityEngine.Transform.set_localPosition(/* … */);
        _ = UnityEngine.Transform.localEulerAngles;
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        _ = UnityEngine.SkinnedMeshRenderer.bones;
        if (x0 == 0) goto B78;
        // cmp w8, #1
        if (ArmCondition.LT) goto B116;
        goto B58;

    B56:
        UnresolvedCall();

    B111:
        // cmp w22, w8
        if (ArmCondition.GE) goto B116;

    B58:
        if (x0 == 0) goto B78;
        _ = UnityEngine.Object.name;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B114;
        UnresolvedCall();
        if (x0 == 0) goto B79;
        // cmp w22, w8
        if (ArmCondition.HS) goto B68;
        UnresolvedCall();

    B114:
        // cmp w22, w8
        if (ArmCondition.HS) goto B68;
        if (x0 == 0) goto B78;
        _ = UnityEngine.Object.name;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B111;
        UnresolvedCall();
        if (x0 == 0) goto B79;
        // cmp w22, w8
        if (ArmCondition.LO) goto B56;

    B68:
        UnresolvedCall();

    B116:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B78;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B119;
        UnresolvedCall();

    B119:
        UnityEngine.Object.Destroy(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B78;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.Component.gameObject;
        UnityEngine.Object.Destroy(/* … */);
        UnityEngine.SkinnedMeshRenderer.set_bones(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B77;

    B75:
        _ = UnityEngine.SkinnedMeshRenderer.rootBone;
        if (x21 == 0) goto B78;
        UnityEngine.SkinnedMeshRenderer.set_rootBone(/* … */);
        // cmp w19, w8
        if (ArmCondition.LT) goto B75;

    B77:
        return;

    B78:
        UnresolvedCall();

    B79:
        UnresolvedCall();
        UnresolvedCall();

    B80:
        UnresolvedCall();
        goto B87;

    B81:
        UnresolvedCall();

    B82:
        if ((w8 & (1UL << 0)) != 0) goto B84;
        UnresolvedCall();

    B84:
        if ((w8 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        UnresolvedCall();

    B87:
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;

    B93:
        // cmp w1, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        goto B42;

    B96:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void SetParentInChildrenRecursive(Transform sourceParent, Transform destParent)
    {
        if (x0 == 0) goto B9;

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Transform.childCount;
        if (w0 == 0) goto B8;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Transform.localPosition;
        _ = UnityEngine.Transform.localEulerAngles;
        UnityEngine.Transform.SetParent(/* … */);
        UnityEngine.Transform.set_localPosition(/* … */);
        UnityEngine.Transform.set_localEulerAngles(/* … */);
        if (w8 != 0) goto B2;
        UnresolvedCall();
        goto B2;

    B8:
        return;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private static void SetupLockOnCameraCollider(CharacterModel model)
    {
        TailCall(Sekai.Core.VirtualLive.LockOnHitCollision.Setup);
    }

    private static void SpringBoneSetup(GameObject model)
    {
        // Generated implementations: 12, 1200 bytes total.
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

    B2:
        if (x27 == 0) goto B104;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B12;
        if (x19 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x19 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B19;
        if (x19 != 0) goto B23;
        goto B20;

    B19:
        UnresolvedCall();
        if (x19 != 0) goto B23;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B23:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B26;
        if (x19 != 0) goto B30;
        goto B27;

    B26:
        UnresolvedCall();
        if (x19 != 0) goto B30;

    B27:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B33;
        if (x19 != 0) goto B37;
        goto B34;

    B33:
        UnresolvedCall();
        if (x19 != 0) goto B37;

    B34:
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B37:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B40;
        if (x19 != 0) goto B44;
        goto B41;

    B40:
        UnresolvedCall();
        if (x19 != 0) goto B44;

    B41:
        if (w9 != 0) goto B43;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B44:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        if (x20 != 0) goto B50;
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B50:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B53;
        if (x20 != 0) goto B57;
        goto B54;

    B53:
        UnresolvedCall();
        if (x20 != 0) goto B57;

    B54:
        if (w9 != 0) goto B56;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B57:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B60;
        if (x20 != 0) goto B64;
        goto B61;

    B60:
        UnresolvedCall();
        if (x20 != 0) goto B64;

    B61:
        if (w9 != 0) goto B63;
        UnresolvedCall();

    B63:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B64:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B67;
        if (x20 != 0) goto B71;
        goto B68;

    B67:
        UnresolvedCall();
        if (x20 != 0) goto B71;

    B68:
        if (w9 != 0) goto B70;
        UnresolvedCall();

    B70:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B71:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B74;
        if (x20 != 0) goto B78;
        goto B75;

    B74:
        UnresolvedCall();
        if (x20 != 0) goto B78;

    B75:
        if (w9 != 0) goto B77;
        UnresolvedCall();

    B77:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B78:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B81;
        if (x22 != 0) goto B85;
        goto B82;

    B81:
        UnresolvedCall();
        if (x22 != 0) goto B85;

    B82:
        if (w9 != 0) goto B84;
        UnresolvedCall();

    B84:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B85:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B104;
        // cmp w8, #1
        if (ArmCondition.LT) goto B103;
        goto B89;

    B88:
        // cmp w27, w8
        if (ArmCondition.GE) goto B103;

    B89:
        if (x24 == 0) goto B104;
        if ((w8 & (1UL << 0)) != 0) goto B97;
        if ((w8 & (1UL << 1)) != 0) goto B98;

    B92:
        if ((w8 & (1UL << 2)) != 0) goto B99;

    B93:
        if ((w8 & (1UL << 3)) != 0) goto B100;

    B94:
        if ((w8 & (1UL << 4)) != 0) goto B101;

    B95:
        if ((w8 & (1UL << 5)) == 0) goto B88;
        goto B102;

    B97:
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 1)) == 0) goto B92;

    B98:
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 2)) == 0) goto B93;

    B99:
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 3)) == 0) goto B94;

    B100:
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 4)) == 0) goto B95;

    B101:
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 5)) == 0) goto B88;

    B102:
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Concat<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        goto B88;

    B103:
        return;

    B104:
        UnresolvedCall();
    }

    public static void UnloadMusicItemModel(int musicItemId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        System.Int32.ToString(/* … */);
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetLiveMusicItemModelName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.Dispose(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public static void UnloadStageObject(string assetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetStageObjectBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.AssetManager.Dispose);

    B6:
        UnresolvedCall();
    }

    public static void UnloadStreamingLiveMusicItemModel(int musicItemId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.Int32.ToString(/* … */);
        if (w9 != 0) goto B4;
        UnresolvedCall();

    B4:
        AssetBundleNames.GetStreamingLiveMusicItemModelNameRaw(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        AssetManager.Dispose(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    private static CharacterModel UpdateCharacterModel(int characterId, CharacterModel characterModel, CharacterModelPartsGroup partsGroup, MasterGameCharacterUnit gameCharacterUnit, string accessoryPart, float height, Transform parent, bool combineMesh = true, CharacterLightData lightData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x26 == 0) goto B70;
        if (x8 == 0) goto B70;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x8 == 0) goto B70;
        CP.GameObjectUtility.Instantiate(/* … */);
        if (x19 == 0) goto B70;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B70;
        goto B9;

    B75:
        UnityEngine.Object.DestroyImmediate(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B70;

    B9:
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #0
        if (ArmCondition.LE) goto B14;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B70;
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.gameObject;
        if (w9 != 0) goto B75;
        UnresolvedCall();
        goto B75;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Live.ModelUtility.CreateCharacterGameObject(/* … */);
        if (x21 == 0) goto B34;

    B17:
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #0
        if (ArmCondition.LE) goto B22;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B32;
        UnityEngine.Transform.GetChild(/* … */);
        _ = UnityEngine.Component.transform;
        if (x25 == 0) goto B33;
        UnityEngine.Transform.SetParent(/* … */);
        goto B17;

    B22:
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        UnityEngine.Object.DestroyImmediate(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B35;
        _ = MasterGameCharacterUnit.SkinColor;
        if (x26 == 0) goto B36;
        if (w8 == 0) goto B37;
        _ = MasterGameCharacterUnit.SkinShadowColor1;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B38;
        _ = MasterGameCharacterUnit.SkinShadowColor2;
        // cmp w8, #2
        if (ArmCondition.LS) goto B39;
        Core.CharacterModel.Setup(/* … */);

    B30:
        return Result();

    B31:
        UnresolvedCall();
        goto B95;

    B32:
        UnresolvedCall();
        goto B95;

    B33:
        UnresolvedCall();
        goto B95;

    B34:
        UnresolvedCall();
        goto B95;

    B35:
        UnresolvedCall();
        goto B95;

    B36:
        UnresolvedCall();
        goto B95;

    B37:
        UnresolvedCall();
        goto B95;

    B38:
        UnresolvedCall();
        goto B95;

    B39:
        UnresolvedCall();
        goto B95;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B94;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B71;
        UnresolvedCall();
        if (x22 == 0) goto B70;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B69;
        UnresolvedCall();

    B69:
        UnityEngine.Object.DestroyImmediate(/* … */);
        UnityEngine.Object.DestroyImmediate(/* … */);
        goto B30;

    B70:
        UnresolvedCall();

    B94:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();

    B95:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static CharacterModel UpdateCharacterModel(CharacterModel characterModel, LiveCharacterModelData modelData, CharacterInfo characterInfo, Vector3 position, Transform parent, float heightRate = 1, bool immediateAssetBundle = true, bool combineMesh = true, CharacterLightData lightData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        Live.ModelUtility.CreateCharacterModelPartsGroup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B32;
        if (x8 == 0) goto B32;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x8 == 0) goto B32;
        // cmp x10, #0
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        Live.ModelUtility.UpdateCharacterModel(/* … */);
        if (w22 == 0) goto B43;
        if (x27 == 0) goto B32;
        if (x0 == 0) goto B32;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B31;
        AssetManager.DisposeImmediate(/* … */);
        goto B14;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B43:
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (x19 == 0) goto B32;
        Core.CharacterModel.SetupHeelOffset(/* … */);

    B26:
        if (x8 == 0) goto B32;
        if (x19 == 0) goto B32;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B32;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x27 == 0) goto B32;
        UnresolvedCall();
        return Result();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B43;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
