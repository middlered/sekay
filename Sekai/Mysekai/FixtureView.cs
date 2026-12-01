// Sekai.Mysekai.FixtureView
namespace Sekai.Mysekai;

class FixtureView
{
    public FixtureView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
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

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = Mysekai.MysekaiConstants.HALF_TILE_SIZE;
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddObjectCollisionTarget()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.ObjectCollisionManager.RegisterTarget);

    B4:
        UnresolvedCall();
    }

    public void AttachActionPoints()
    {
        // Generated implementations: 1, 56 bytes total.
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

    B2:
        if (x21 == 0) goto B25;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B25;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;
        goto B11;

    B27:
        UnresolvedCall();

    B10:
        // cmp w25, w8
        if (ArmCondition.GE) goto B24;

    B11:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B25;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B25;
        System.String.ToLower(/* … */);
        if (x0 == 0) goto B25;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B10;
        System.String.Replace(/* … */);
        if (x22 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B22;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B26;
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        CallConstructor<Mysekai.FixtureAttachPoint>(/* … */);
        if (x23 != 0) goto B27;
        goto B25;

    B22:
        if (w8 != 0) goto B19;
        goto B18;

    B24:
        return;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        _ = UnityEngine.Object.name;
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public void AttachComponents(Animator animator)
    {
        // Generated implementations: 1, 88 bytes total.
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

    B2:
        _ = UnityEngine.Component.gameObject;
        UnityEngine.LayerMask.NameToLayer(/* … */);
        Extensions.GameObjectExtensions.SetLayer(/* … */);
        Mysekai.FixtureView.AttachActionPoints(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B37;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x20 == 0) goto B37;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B37;
        UnityEngine.MeshCollider.set_convex(/* … */);
        // cmp w9, w11
        if (ArmCondition.LO) goto B18;
        // cmp x11, x10
        if (ArmCondition.EQ) goto B26;

    B18:
        // cmp w9, w11
        if (ArmCondition.LO) goto B20;
        // cmp x8, x10
        if (ArmCondition.EQ) goto B28;

    B20:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Object.name;

    B22:
        System.String.Concat(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        CP.LogUtility.LogError(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B36;
        goto B37;

    B26:
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x19 != 0) goto B35;
        goto B37;

    B28:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B33;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;
        _ = UnityEngine.Object.name;
        goto B22;

    B33:
        if (x22 == 0) goto B37;
        _ = UnityEngine.MeshFilter.sharedMesh;
        if (x19 == 0) goto B37;

    B35:
        UnityEngine.MeshCollider.set_sharedMesh(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B37;

    B36:
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        return;

    B37:
        UnresolvedCall();
    }

    public void CacheMaterials(bool duplicateMaterial, bool destroyMeshRenderer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x1 == 0) goto B6;
        // cmp w8, #0
        if (ArmCondition.LE) goto B9;
        return;

    B9:
        TailCall(Sekai.Mysekai.FixtureView.CollectRenderersAndMaterials);

    B6:
        UnresolvedCall();
    }

    public void ChangeAdjustTouchBoxSize(float adjustTouchBoxSize)
    {
        return;
    }

    public void ChangeFixtureCharacterEyePattern(string pattern)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x20 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.NPCAvatarEyeDataStore.FindBy(/* … */);
        UnresolvedCall();
        Mysekai.FixtureIdleAnimation.ChangeEyeOffset(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void ChangeFixtureCharacterMouthPattern(string pattern)
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x20 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.NPCAvatarLipSyncDataStore.FindBy(/* … */);
        UnresolvedCall();
        Mysekai.FixtureIdleAnimation.ChangeMouthOffset(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void ChangeFixtureCharacterTalkTimeline(string actionName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.FixtureIdleAnimation.ChangeTalkTimeline);

    B6:
        UnresolvedCall();
    }

    public void ChangeIdleIfNeeded()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.FixtureIdleAnimation.ChangeIdleIfNeeded);

    B6:
        UnresolvedCall();
    }

    public void ChangeInitializeFixtureIdleAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.FixtureIdleAnimation.ChangeInitializeAnimation);

    B6:
        UnresolvedCall();
    }

    public void ChangeNotTalkAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.FixtureIdleAnimation.ChangeNotTalkAnimation);

    B6:
        UnresolvedCall();
    }

    public void ChangeTalkWaitAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.FixtureIdleAnimation.ChangeTalkWaitAnimation);

    B6:
        UnresolvedCall();
    }

    private void CollectRenderersAndMaterials(List<Material> rendererMaterials, bool destroyMeshRenderer = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B131;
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

    B131:
        if (x28 == 0) goto B93;
        UnresolvedCall();
        if (w0 == 0) goto B135;
        // cmp w2, #1
        if (ArmCondition.LT) goto B136;
        System.Array.Clear(/* … */);
        goto B136;

    B135:

    B136:
        if (x20 == 0) goto B93;
        UnresolvedCall();
        if (w0 == 0) goto B140;
        // cmp w2, #1
        if (ArmCondition.LT) goto B138;
        System.Array.Clear(/* … */);

    B138:
        if (x8 == 0) goto B141;

    B139:
        if (x22 != 0) goto B11;
        goto B93;

    B140:
        if (x8 != 0) goto B139;

    B141:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMaterialBuilder>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B93;

    B11:
        UnresolvedCall();
        if (w0 == 0) goto B14;
        // cmp w2, #1
        if (ArmCondition.LT) goto B15;
        System.Array.Clear(/* … */);
        goto B15;

    B14:

    B15:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B93;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (w21 == 0) goto B147;
        if (x0 == 0) goto B93;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B20;

    B19:
        UnityEngine.Object.Destroy(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B145;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B145:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();
        goto B19;

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B146:
        if (x21 == 0) goto B93;
        UnresolvedCall();
        if (w0 == 0) goto B33;
        // cmp w2, #1
        if (ArmCondition.LT) goto B147;
        System.Array.Clear(/* … */);
        goto B147;

    B33:

    B147:
        if (x20 == 0) goto B93;
        UnresolvedCall();
        if (w0 == 0) goto B38;
        // cmp w2, #1
        if (ArmCondition.LT) goto B149;
        System.Array.Clear(/* … */);
        goto B149;

    B38:

    B149:
        if (x0 == 0) goto B93;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B41:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if ((w9 & (1UL << 0)) != 0) goto B151;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B46;
        goto B47;

    B151:
        if ((w9 & (1UL << 0)) != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B86;
        _ = UnityEngine.Renderer.enabled;
        if (x21 == 0) goto B87;
        UnresolvedCall();
        goto B41;

    B50:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B153:
        if (x0 == 0) goto B93;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B53:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B174;
        if ((w9 & (1UL << 0)) != 0) goto B154;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B58;
        goto B155;

    B154:
        if ((w9 & (1UL << 0)) != 0) goto B155;

    B58:
        UnresolvedCall();

    B155:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B156;
        if (x21 == 0) goto B90;
        UnityEngine.Renderer.set_shadowCastingMode(/* … */);

    B156:
        if ((w8 & (1UL << 0)) == 0) goto B65;
        if (x21 == 0) goto B91;
        _ = UnityEngine.Renderer.sharedMaterials;
        goto B67;

    B65:
        if (x21 == 0) goto B89;
        _ = UnityEngine.Renderer.materials;

    B67:
        if (x0 == 0) goto B88;
        // cmp w8, #1
        if (ArmCondition.LT) goto B53;
        goto B71;

    B157:
        // cmp x27, x8
        if (ArmCondition.GE) goto B53;

    B71:
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B157;
        if (x22 == 0) goto B179;
        _ = UnityEngine.Material.shader;
        if (w8 != 0) goto B77;
        UnresolvedCall();

    B77:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B157;
        if (x0 == 0) goto B181;
        Mysekai.MysekaiMaterialBuilder.SetRenderQueue(/* … */);
        if (w8 != 0) goto B161;
        UnresolvedCall();

    B161:
        UnityEngine.Material.SetColor(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B162;
        UnresolvedCall();

    B162:
        UnityEngine.Material.GetTexture(/* … */);
        if (w8 != 0) goto B164;
        UnresolvedCall();

    B164:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B171;
        if (x23 == 0) goto B84;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B85;
        System.String.LastIndexOf(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B172;
        // cmp w24, w8
        if (ArmCondition.GE) goto B172;
        System.String.Substring(/* … */);
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B172;
        System.String.Substring(/* … */);
        goto B172;

    B171:

    B172:
        if (x22 == 0) goto B180;
        UnresolvedCall();
        goto B157;

    B174:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B198;

    B175:
        // cmp w21, #0x14
        if (ArmCondition.EQ) goto B177;
        if (w21 != 0) goto B178;

    B177:
        Mysekai.FixtureView.SetupTreeFixtureView(/* … */);

    B178:
        return;

    B179:
        UnresolvedCall();
        goto B92;

    B180:
        UnresolvedCall();
        goto B92;

    B181:
        UnresolvedCall();
        goto B92;

    B84:
        UnresolvedCall();
        goto B92;

    B85:
        UnresolvedCall();
        goto B92;

    B86:
        UnresolvedCall();
        goto B92;

    B87:
        UnresolvedCall();
        goto B92;

    B88:
        UnresolvedCall();
        goto B92;

    B89:
        UnresolvedCall();
        goto B92;

    B90:
        UnresolvedCall();
        goto B92;

    B91:
        UnresolvedCall();

    B92:

    B93:
        UnresolvedCall();
        goto B197;
        goto B197;
        goto B197;
        goto B197;
        goto B197;
        goto B197;
        goto B105;
        goto B197;
        goto B185;
        goto B185;
        goto B197;
        goto B185;

    B105:
        // cmp w1, #1
        if (ArmCondition.NE) goto B109;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B146;
        goto B187;

    B109:
        UnresolvedCall();
        goto B129;
        goto B197;
        goto B197;
        goto B197;
        goto B197;
        goto B185;

    B185:
        // cmp w1, #1
        if (ArmCondition.NE) goto B188;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B153;

    B187:
        UnresolvedCall();

    B188:
        UnresolvedCall();
        goto B129;
        goto B197;
        goto B197;
        goto B197;
        goto B197;
        goto B197;
        goto B197;
        goto B197;
        goto B197;
        goto B197;
        goto B197;
        goto B197;
        goto B197;
        goto B197;
        goto B197;
        goto B197;
        goto B197;

    B197:
        // cmp w1, #1
        if (ArmCondition.NE) goto B127;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B175;

    B198:
        UnresolvedCall();

    B127:
        UnresolvedCall();

    B129:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void DeleteEmoticon()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.FixtureIdleAnimation.DeleteEmoticon);

    B2:
        return;
    }

    private void DestroyIdleAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.FixtureIdleAnimation.Destroy);

    B6:
        UnresolvedCall();
    }

    public void DisableGuideCollider()
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B8;
        UnityEngine.Collider.set_enabled(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B5;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void DisposeMaterials()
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
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B8;

    B6:
        if (w8 == 0) goto B18;

    B7:
        UnityEngine.Object.DestroyImmediate(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        goto B6;

    B18:
        UnresolvedCall();
        goto B7;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (x19 == 0) goto B26;
        UnresolvedCall();
        if (w0 == 0) goto B25;
        // cmp w2, #1
        if (ArmCondition.LT) goto B24;
        System.Array.Clear(/* … */);

    B24:
        return;

    B25:
        return;

    B26:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask<bool> FadeByDither(float from, float to, CancellationToken ct)
    {
        // Async MoveNext: 1088 bytes, 46 blocks, 13 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: DG.Tweening.DOVirtual.Float x1
        // Async call: DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToUniTask x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1180 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<bool> FadeInByDither(CancellationToken ct)
    {
        // Async MoveNext: 652 bytes, 25 blocks, 8 conditional branches.
        // Async call: Sekai.Mysekai.FixtureView.FadeByDither x1
        // Generated implementations: 2, 744 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<bool> FadeOutByDither(CancellationToken ct)
    {
        // Async MoveNext: 652 bytes, 25 blocks, 8 conditional branches.
        // Async call: Sekai.Mysekai.FixtureView.FadeByDither x1
        // Generated implementations: 2, 744 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool FindOrCacheEffect(string effectName, out ValueTuple<GameObject, ParticleSystem> effectTuple)
    {
        // Generated implementations: 1, 56 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B25;
        UnresolvedCall();
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B25;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B8:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B10:
        if (w8 == 0) goto B23;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B17:
        if (x22 == 0) goto B25;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.Component.gameObject;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B25:
        UnresolvedCall();
    }

    private bool FindOrCacheGimmickMesh(string objectName, out GameObject mesh)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B8:
        if (x23 == 0) goto B26;
        _ = UnityEngine.Object.name;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        // cmp w24, w8
        if (ArmCondition.LT) goto B8;

    B11:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B21;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B16:
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B18:
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B20:
        if (w8 == 0) goto B14;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B26:
        UnresolvedCall();
    }

    public void ForceSetRotation(Direction dir)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        UnityEngine.Transform.set_eulerAngles(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiCollisionBox2D.SetRotation);

    B3:
        UnresolvedCall();
    }

    public Vector2 GetAttachedObjLocalPos()
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B3:
        if (x8 == 0) goto B18;
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B5:
        if (w8 == 0) goto B20;

    B6:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        return Result();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B15:
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Transform.localPosition;
        return Result();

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
    }

    public FixtureIdleAnimationController GetFixtureIdleAnimationController()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B5:
        if (w8 == 0) goto B22;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B11:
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
        if (x8 == 0) goto B19;
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B22:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();
    }

    public FixtureIdleAnimationState GetFixtureIdleAnimationState()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B3:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B5:
        if (w8 == 0) goto B22;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B11:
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
        if (x8 == 0) goto B19;
        return Result();

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B22:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();
    }

    public void HideFixtureEffect(string effectName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.FixtureView.FindOrCacheEffect(/* … */);
        if (w0 == 0) goto B11;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B7:
        if (x0 == 0) goto B14;
        _ = UnityEngine.ParticleSystem.isStopped;
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B9:
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);

    B11:
        return;

    B12:
        if (x0 == 0) goto B14;
        UnityEngine.ParticleSystem.Stop(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public void HideFixtureMesh(string objectName)
    {
        Mysekai.FixtureView.FindOrCacheGimmickMesh(/* … */);
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private bool IsMatch(string input, string pointName, int i)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B12;
        if (w8 == 0) goto B11;
        UnresolvedCall();
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Text.RegularExpressions.Regex.Escape(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B11;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B11;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B11;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B11;
        UnresolvedCall();
        System.String.Concat(/* … */);
        System.Text.RegularExpressions.Regex.IsMatch(/* … */);
        return Result();

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    public void LookAtToDirection(Direction dir, float deltaTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DORotate(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnUpdate<object>(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.MysekaiCollisionBox2D.SetRotation);

    B4:
        UnresolvedCall();
    }

    public void LookAtToNpc(int npcCharacterUnitId, float deltaTime)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B7;
        _ = Mysekai.NPCAvatarPresenter.Position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Transform.position;
        UnityEngine.Quaternion.LookRotation(/* … */);
        _ = UnityEngine.Component.transform;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        DG.Tweening.ShortcutExtensions.DORotate(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void LookAtToPlayer(float deltaTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x0 == 0) goto B6;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Transform.position;
        UnityEngine.Quaternion.LookRotation(/* … */);
        _ = UnityEngine.Component.transform;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        TailCall(DG.Tweening.ShortcutExtensions.DORotate);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        Mysekai.FixtureView.DisposeMaterials(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B9;
        Mysekai.FixtureIdleAnimation.Destroy(/* … */);

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Mysekai.ObjectCollisionManager.AddRemoveTarget(/* … */);
        TailCall(Sekai.Mysekai.FixtureView.UnloadSe);

    B9:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        TailCall(Sekai.Mysekai.FixtureView.SetupParticleEffect);
    }

    public void OnFinishOneShotGimmick()
    {
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    public void OnPlayerCollisionEnter()
    {
        return;
    }

    public void OnPlayerCollisionExit()
    {
        return;
    }

    private void OnUpdateRotationAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiFenceDrawManager.UpdateFenceMatrix);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnUpdateScaleAnimation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiFenceDrawManager.UpdateFenceMatrix);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void PlayFixtureActivateEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B4:
        return;

    B5:
        if (x8 == 0) goto B14;
        goto B9;

    B8:
        UnityEngine.ParticleSystem.Play(/* … */);
        if (x8 == 0) goto B14;

    B9:
        // cmp w21, w9
        if (ArmCondition.GE) goto B4;
        if (x20 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B8;

    B14:
        UnresolvedCall();
    }

    public void PlayScaleAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.Sequence(/* … */);
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScaleY(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOScaleY(/* … */);
        DG.Tweening.TweenSettingsExtensions.Append(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnUpdate<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);
    }

    public void PlaySe(string assetBundleName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B3;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (w8 == 0) goto B22;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B4:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        System.IO.Path.GetFileName(/* … */);
        if (x20 == 0) goto B15;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B24;
        if (x0 == 0) goto B15;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        SoundManager.LoadSoundBundleRefCount(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);

    B24:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B15;
        if (x8 == 0) goto B15;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B15;
        TailCall(Sekai.SoundManager.Play3DSE);

    B15:
        UnresolvedCall();
    }

    public void RemoveObjectCollisionTarget()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.ObjectCollisionManager.AddRemoveTarget);

    B4:
        UnresolvedCall();
    }

    public void RotationToRight(Direction dir, Action onComplete)
    {
        // Generated implementations: 1, 28 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if (w22 != 0) goto B12;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B15;
        _ = System.Array.Length;

    B12:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B15;
        _ = UnityEngine.Transform.eulerAngles;
        // fcmp s1, s8
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DORotate(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnUpdate<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.MysekaiCollisionBox2D.SetRotation);

    B15:
        UnresolvedCall();
    }

    public void SetActionSensorType(MysekaiPlayerActionType type)
    {
        return;
    }

    public void SetAdditiveColor(Color color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B30:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x19 == 0) goto B19;
        UnityEngine.Material.SetColor(/* … */);
        goto B4;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetAnimationTrigger(string trigger)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Animator.SetTrigger);

    B5:
        UnresolvedCall();
    }

    public void SetColor(FixtureColorData colorData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B115;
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

    B115:
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (x19 == 0) goto B80;
        if (w8 == 0) goto B117;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B63;
        goto B118;

    B7:
        if (x8 == 0) goto B64;
        if ((w8 & (1UL << 0)) == 0) goto B65;

    B9:
        if (w8 == 0) goto B66;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(CP.LogUtility.LogError);

    B64:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B65:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B66:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B117:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B118;

    B63:
        return;

    B118:
        if (x0 == 0) goto B80;
        goto B120;

    B119:
        if (x0 == 0) goto B80;

    B120:
        // cmp w21, w8
        if (ArmCondition.GE) goto B63;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B119;
        goto B124;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B119;

    B124:
        if (x22 == 0) goto B80;
        UnityEngine.Material.IsKeywordEnabled(/* … */);
        if (w0 == 0) goto B136;
        if (x0 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x23 == 0) goto B136;
        if (x0 == 0) goto B80;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B80;
        System.String.LastIndexOf(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B135;
        // cmp w0, w8
        if (ArmCondition.GE) goto B135;
        System.String.Substring(/* … */);
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B134;
        System.String.Substring(/* … */);

    B134:

    B135:
        System.String.Equals(/* … */);
        if (w0 == 0) goto B119;

    B136:
        if (w8 != 0) goto B138;
        UnresolvedCall();

    B138:
        UnityEngine.Material.SetTexture(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B119;
        if (x0 == 0) goto B80;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B149;
        if (x0 == 0) goto B149;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B145;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B146;
        goto B149;

    B145:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B149;

    B146:
        if (w8 != 0) goto B147;
        UnresolvedCall();

    B147:
        if (x0 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnityEngine.Material.SetTexture(/* … */);

    B149:
        if (x0 == 0) goto B80;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B119;
        if (x8 == 0) goto B119;
        // cmp w8, #1
        if (ArmCondition.LT) goto B119;
        UnresolvedCall();
        if (w8 != 0) goto B152;
        UnresolvedCall();

    B152:
        if (x27 == 0) goto B80;
        if (w1 == 0) goto B167;
        // cmp w1, #1
        if (ArmCondition.EQ) goto B167;
        // cmp w1, #2
        if (ArmCondition.LS) goto B167;
        if (x8 == 0) goto B80;
        if (w9 != 0) goto B156;
        UnresolvedCall();

    B156:
        System.Math.Min(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B119;
        goto B159;

    B158:
        // cmp x28, x24
        if (ArmCondition.EQ) goto B119;

    B159:
        if (x0 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B163;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B158;
        goto B164;

    B163:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B158;

    B164:
        // cmp x24, x8
        if (ArmCondition.HS) goto B167;
        if (x0 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnityEngine.Material.SetTexture(/* … */);
        goto B158;

    B80:
        UnresolvedCall();

    B167:
        UnresolvedCall();
    }

    public void SetCullMode(CullMode cullMode)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B4:
        if (w8 == 0) goto B16;

    B5:
        Mysekai.MysekaiMaterialExtension.TrySetInt(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        goto B4;

    B16:
        UnresolvedCall();
        goto B5;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetCustomFixtureRotation(Quaternion rotation)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_localRotation);

    B5:
        UnresolvedCall();
    }

    public void SetDisableMysekaiEmission()
    {
        TailCall(Sekai.Mysekai.FixtureView.SetMysekaiEmissionOverride);
    }

    public void SetDither(float alpha)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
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
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B31;
        Mysekai.TreeFixtureView.SetDitherAlpha(/* … */);

    B8:
        if (x0 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B11;

    B10:
        UnityEngine.Material.SetFloat(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B46:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x19 == 0) goto B28;
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B29;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B27;
        System.String.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        Mysekai.MysekaiMaterialExtension.SetDitherAlpha(/* … */);
        goto B11;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        return;

    B27:
        UnresolvedCall();
        goto B30;

    B28:
        UnresolvedCall();
        goto B30;

    B29:
        UnresolvedCall();

    B30:

    B31:
        UnresolvedCall();
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;
        goto B42;

    B42:
        // cmp w1, #1
        if (ArmCondition.NE) goto B45;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B26;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetEffectAction(Action effectAction)
    {
        TailCall(Unresolved);
    }

    public void SetEnableMysekaiEmission()
    {
        TailCall(Sekai.Mysekai.FixtureView.SetMysekaiEmissionOverride);
    }

    public void SetFixtureActivateEffect(ParticleSystem[] effect)
    {
        TailCall(Unresolved);
    }

    public void SetIsUsingNPC(bool isUsing, int talkCharacterCharacterUnitId, NPCAvatarAITalkType type)
    {
        // Generated implementations: 1, 36 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B11;
        if (w23 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B11;
        System.Enum.ToString(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B11;
        UnresolvedCall();

    B7:
        return;

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B7;
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        return;

    B11:
        UnresolvedCall();
    }

    private void SetMysekaiEmissionOverride(MysekaiPhenomenaEmissionOverrideMode mode)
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
        if ((w0 & (1UL << 0)) != 0) goto B20;
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x20 == 0) goto B21;
        _ = UnityEngine.Material.shader;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        Mysekai.MysekaiMaterialExtension.SetMysekaiEmissionOverride(/* … */);
        goto B5;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B20;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetMysekaiEmissionOverride(string mode)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        Mysekai.FixtureView.SetMysekaiEmissionOverride(/* … */);
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        System.String.Concat(/* … */);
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

    public void SetNoOverrideMysekaiEmission()
    {
        TailCall(Sekai.Mysekai.FixtureView.SetMysekaiEmissionOverride);
    }

    public void SetPosition(Vector3 position)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_localPosition);

    B2:
        UnresolvedCall();
    }

    public void SetRendererActive(bool visible)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        goto B5;

    B4:
        if (x0 == 0) goto B15;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x22 == 0) goto B15;
        UnityEngine.Renderer.set_enabled(/* … */);
        goto B4;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void SetRotation(Direction dir, Action onComplete)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B5;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DORotate(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnUpdate<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiCollisionBox2D.SetRotation);

    B5:
        UnresolvedCall();
    }

    public void SetUniqueID(MysekaiUniqueID uid)
    {
        TailCall(Unresolved);
    }

    public void Setup(MysekaiUniqueID uid, Vector3Int gridSize, MysekaiSettableLayoutType layoutType, Action onFinishOneShotGimmick)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        Mysekai.ObjectCollisionManager.RegisterTarget(/* … */);
        Mysekai.FixtureView.SetupTouchCollider(/* … */);
        Mysekai.FixtureView.SetupCollisionBox2D(/* … */);
        Mysekai.FixtureView.StopFixtureActivateEffect(/* … */);
        Mysekai.FixtureView.SetupParticleEffect(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.Component.TryGetComponent<__Il2CppFullySharedGenericType>);

    B6:
        UnresolvedCall();
    }

    public void SetupCollisionBox2D(Vector2 center, Vector2 size)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiCollisionBox2D>(/* … */);
        goto B5;

    B4:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiCollisionBox2D>(/* … */);

    B5:
        TailCall(Unresolved);
    }

    public void SetupCollisionBox2D(Vector3Int gridSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B1:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B4;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiCollisionBox2D>(/* … */);
        goto B9;

    B4:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiCollisionBox2D>(/* … */);

    B9:
        TailCall(Unresolved);
    }

    public void SetupCustomFixture(GameObject attachObject, Transform rotateTransform)
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Mysekai.FixtureView.CollectRenderersAndMaterials);
    }

    public void SetupFixtureIdleAnimation(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x20 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void SetupForHomeFixture(MysekaiUniqueID uid, Vector3Int gridSize, Vector3 collisionCenter, Vector2 collisionSize, MysekaiSettableLayoutType layoutType, Action onFinishOneShotGimmick)
    {
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        Mysekai.ObjectCollisionManager.RegisterTarget(/* … */);
        Mysekai.FixtureView.SetupTouchCollider(/* … */);
        Mysekai.FixtureView.SetupCollisionBox2D(/* … */);
        Mysekai.FixtureView.StopFixtureActivateEffect(/* … */);
        Mysekai.FixtureView.SetupParticleEffect(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void SetupParticleEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.time;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        if (x19 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        UnityEngine.ParticleSystem.Stop(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B6;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void SetupRenderer(MysekaiLayoutType layoutType)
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
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        Mysekai.MysekaiMaterialExtension.SetPhenomenaLighting(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (x20 == 0) goto B18;
        UnityEngine.Material.SetShaderPassEnabled(/* … */);
        goto B4;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupRendererForPreview()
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
        Mysekai.FixtureView.CollectRenderersAndMaterials(/* … */);
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        Mysekai.MysekaiMaterialExtension.SetPhenomenaLighting(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B24;
        _ = UnityEngine.Material.shader;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B23;
        System.String.Equals(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.MysekaiMaterialExtension.TryGetInt(/* … */);
        // cmp w8, #2
        if (ArmCondition.NE) goto B4;
        Mysekai.MysekaiMaterialExtension.SetPhenomenaLighting(/* … */);
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnityEngine.Material.SetInt(/* … */);
        goto B5;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
        goto B26;

    B24:
        UnresolvedCall();
        goto B26;

    B25:
        UnresolvedCall();

    B26:

    B27:
        UnresolvedCall();
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupTouchCollider(Vector3Int gridSize, MysekaiSettableLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B9;

    B3:
        if (w8 == 0) goto B15;

    B4:
        if (w20 == 0) goto B16;

    B5:
        // cmp w20, #2
        if (x0 != 0) goto B19;
        goto B21;

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B9:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x24 == 0) goto B21;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x25 == 0) goto B21;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.GameObject.transform;
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();

    B24:
        if (x0 == 0) goto B21;
        UnityEngine.Transform.set_localPosition(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B15:
        UnresolvedCall();
        if (w20 != 0) goto B5;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B21;

    B19:
        UnityEngine.BoxCollider.set_size(/* … */);
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.BoxCollider.set_center);

    B21:
        UnresolvedCall();
    }

    public void SetupTreeFixtureView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B17;
        goto B9;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();

    B9:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;

    B11:
        return;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B13:
        if (x0 == 0) goto B15;
        Mysekai.TreeFixtureView.Setup(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public UniTask ShowEmoticonAsync(string emoticonName, bool isPlaySe, Camera camera)
    {
        // Async MoveNext: 1012 bytes, 62 blocks, 26 conditional branches.
        // Async call: CP.GameObjectUtility.IsNull<object> x1
        // Async call: Sekai.Mysekai.FixtureIdleAnimation.ShowEmoticonAsync x1
        // Generated implementations: 2, 1024 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ShowFixtureEffect(string effectName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        Mysekai.FixtureView.FindOrCacheEffect(/* … */);
        if (w0 == 0) goto B12;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B13;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B7:
        if (x0 == 0) goto B17;
        _ = UnityEngine.ParticleSystem.isStopped;
        if (w0 == 0) goto B13;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B17;
        UnityEngine.ParticleSystem.Play(/* … */);

    B12:
        return;

    B13:
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    public void ShowFixtureMesh(string objectName)
    {
        Mysekai.FixtureView.FindOrCacheGimmickMesh(/* … */);
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B6;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B6;
        UnityEngine.GameObject.SetActive(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void StartLipSync(CriAtomExOutputAnalyzer analyzer)
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if (w8 == 0) goto B12;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B23;

    B3:
        if (x8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B5:
        if (w8 == 0) goto B22;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        TailCall(CP.LogUtility.LogError);

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B23:
        if (x20 == 0) goto B19;
        UnresolvedCall();
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B22:
        UnresolvedCall();
        goto B20;

    B19:
        UnresolvedCall();
    }

    public void StopFixtureActivateEffect(ParticleSystemStopBehavior particleSystemStopBehavior = (ParticleSystemStopBehavior)1, bool isForceStop = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        if (w21 == 0) goto B13;

    B5:
        if (x21 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B9;

    B8:
        // cmp w22, w8
        if (ArmCondition.GE) goto B13;

    B9:
        if (x20 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B8;
        UnityEngine.ParticleSystem.Stop(/* … */);
        goto B8;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void StopLipSync()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B9:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);

    B8:
        UnresolvedCall();
    }

    private string StripColorIdSuffix(string textureName)
    {
        if (x1 == 0) goto B6;
        System.String.LastIndexOf(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B5;
        // cmp w0, w8
        if (ArmCondition.GE) goto B5;
        System.String.Substring(/* … */);
        System.Int32.TryParse(/* … */);
        if (w0 == 0) goto B5;
        System.String.Substring(/* … */);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public void SwitchGimmickFixtureAnimation(GimmickFixtureStateType nextState)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B6;
        UnityEngine.Animator.SetTrigger(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void UnloadSe()
    {
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B31;
        if (x0 == 0) goto B15;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        SoundManager.UnloadSoundBundleRefCount(/* … */);
        goto B4;

    B30:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        if (x0 == 0) goto B15;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B33;
        goto B33;
        goto B33;
        goto B33;

    B33:
        // cmp w1, #1
        if (ArmCondition.NE) goto B36;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Update()
    {
        if (x8 == 0) goto B4;
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B4;
        if (x8 == 0) goto B5;
        CallIndirect(x9);
        _ = UnityEngine.Time.time;

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void UpdateEffectAction()
    {
        if (x8 == 0) goto B4;
        _ = UnityEngine.Time.time;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B4;
        if (x8 == 0) goto B5;
        CallIndirect(x9);
        _ = UnityEngine.Time.time;

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void UpdateMouth()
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
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.FixtureIdleAnimation.UpdateMouth);

    B8:
        UnresolvedCall();
    }

    public void VisiblePreviewObject(bool visible)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x20 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        UnresolvedCall();
    }

    public IReadOnlyList<FixtureAttachPoint> get_ActionPoints()
    {
        return Result();
    }

    public Animator get_Animator()
    {
        return Result();
    }

    public MeshCollider get_Collider()
    {
        return Result();
    }

    public MysekaiCollisionBox2D get_CollisionBox2D()
    {
        return Result();
    }

    public MysekaiCollisionType get_CollisionType()
    {
        return Result();
    }

    public ParticleSystem[] get_FixtureActivateEffect()
    {
        return Result();
    }

    public List<FixtureUsingCharacterData> get_FixtureUsingCharacterDataList()
    {
        return Result();
    }

    public bool get_IsUsingNPC()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);
    }

    public MysekaiPlayerActionType get_PlayerActionType()
    {
        return Result();
    }

    public Vector3 get_Position()
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.get_position);

    B2:
        UnresolvedCall();
    }

    public float get_Radius()
    {
        return Result();
    }

    public MysekaiUniqueID get_UniqueId()
    {
        return Result();
    }

    public FixtureView get_ViewObject()
    {
        return Result();
    }

    private void set_CollisionBox2D(MysekaiCollisionBox2D value)
    {
        TailCall(Unresolved);
    }

    private void set_CollisionType(MysekaiCollisionType value)
    {
        return;
    }

    private void set_PlayerActionType(MysekaiPlayerActionType value)
    {
        return;
    }

    private void set_Radius(float value)
    {
        return;
    }

    private void set_UniqueId(MysekaiUniqueID value)
    {
        TailCall(Unresolved);
    }

}
