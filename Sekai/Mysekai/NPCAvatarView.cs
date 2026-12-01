// Sekai.Mysekai.NPCAvatarView
namespace Sekai.Mysekai;

class NPCAvatarView
{
    static NPCAvatarView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        Mysekai.Rendering.MysekaiShaderProperty.CreateProperty(/* … */);
        Mysekai.Rendering.MysekaiShaderProperty.CreateProperty(/* … */);
        return Result();
    }

    public NPCAvatarView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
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

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.Mysekai.NPCTalkRadius;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ApplyEyeTextureIfNeeded(int textureIndex)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        if (w20 != 0) goto B6;
        goto B23;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        if (w20 == 0) goto B23;

    B6:
        if ((w20 & (1UL << 31)) != 0) goto B13;
        if (x8 == 0) goto B13;
        // cmp w9, w20
        if (ArmCondition.LT) goto B13;
        // cmp w10, w9
        if (ArmCondition.HS) goto B55;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B23;

    B13:
        // cmp w8, w20
        if (ArmCondition.EQ) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B16:
        if (w8 == 0) goto B41;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);

    B22:

    B23:
        // cmp w20, w8
        if (ArmCondition.EQ) goto B53;
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        goto B53;

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B53;

    B28:
        if (w20 == 0) goto B43;
        if (x8 == 0) goto B54;
        // cmp w9, w10
        if (ArmCondition.HS) goto B55;
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        if (x23 == 0) goto B54;
        UnityEngine.Material.SetTexture(/* … */);
        if (w8 == 0) goto B48;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;

    B36:
        if (w8 == 0) goto B50;

    B37:
        if (x22 != 0) goto B51;
        goto B54;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        if (x21 == 0) goto B54;
        UnityEngine.Material.SetTexture(/* … */);
        if (x0 == 0) goto B54;
        goto B52;

    B48:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B36;

    B49:
        if (w8 != 0) goto B37;

    B50:
        UnresolvedCall();
        if (x22 == 0) goto B54;

    B51:

    B52:
        UnityEngine.Material.SetTexture(/* … */);

    B53:
        return;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
    }

    private UniTask Blink()
    {
        // Async MoveNext: 5148 bytes, 363 blocks, 148 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x6
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.NPCAvatarView.ChangeEyeTexture x6
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x7
        // Async call: UnityEngine.Random.Range x7
        // Generated implementations: 2, 5160 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void CacheFaceMaterials(SkinnedMeshRenderer skinnedMeshRenderer)
    {
        if ((w8 & (1UL << 0)) == 0) goto B121;
        if (w8 == 0) goto B122;

    B81:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B40;

    B3:
        if (x21 == 0) goto B72;
        _ = UnityEngine.Renderer.sharedMaterials;
        if (x0 == 0) goto B72;
        // cmp w8, #1
        if (ArmCondition.LT) goto B33;
        goto B87;

    B84:

    B85:
        CP.LogUtility.LogError(/* … */);

    B86:
        // cmp x28, x8
        if (ArmCondition.GE) goto B33;

    B87:
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B90;

    B13:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B72;
        _ = UnityEngine.Object.name;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B102;
        if ((w8 & (1UL << 0)) == 0) goto B103;

    B16:
        if (w8 == 0) goto B104;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B84;
        UnresolvedCall();
        goto B84;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B13;

    B90:
        if (x23 == 0) goto B72;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B72;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B26;
        UnresolvedCall();

    B26:
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B72;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B86;
        if (w9 == 0) goto B106;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B107;

    B93:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B72;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B29;
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B96:
        if (w8 == 0) goto B31;

    B97:
        if ((w8 & (1UL << 0)) != 0) goto B99;

    B98:
        UnresolvedCall();

    B99:
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        goto B85;

    B102:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B103:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B104:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B106:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B93;

    B107:
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B109;
        UnresolvedCall();
        if (x0 == 0) goto B127;

    B109:
        // cmp x28, x8
        if (ArmCondition.HS) goto B73;
        UnresolvedCall();
        goto B86;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B96;

    B30:
        UnresolvedCall();
        if (w8 != 0) goto B97;

    B31:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B98;
        goto B99;

    B33:
        if (w8 == 0) goto B41;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B42;

    B35:
        if (w8 == 0) goto B123;

    B110:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B124;

    B111:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B72;
        _ = UnityEngine.Object.name;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B72;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B68;
        if ((w8 & (1UL << 0)) == 0) goto B69;

    B115:
        if (w8 == 0) goto B70;

    B116:
        if ((w8 & (1UL << 0)) != 0) goto B118;

    B117:
        UnresolvedCall();

    B118:
        if (w8 != 0) goto B120;
        UnresolvedCall();

    B120:
        CP.LogUtility.LogError(/* … */);
        goto B63;

    B121:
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
        if (w8 != 0) goto B81;

    B122:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B40:
        _ = UnityEngine.Component.gameObject;
        UnresolvedCall();
        _ = UnityEngine.Object.name;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B35;

    B42:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B72;
        _ = UnityEngine.Object.name;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B72;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B64;
        if ((w8 & (1UL << 0)) == 0) goto B65;

    B46:
        if (w8 == 0) goto B66;

    B47:
        if ((w8 & (1UL << 0)) != 0) goto B49;

    B48:
        UnresolvedCall();

    B49:
        if (w8 != 0) goto B51;
        UnresolvedCall();

    B51:
        CP.LogUtility.LogError(/* … */);
        if (w8 != 0) goto B110;

    B123:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B111;

    B124:
        UnityEngine.Renderer.set_sharedMaterials(/* … */);
        if (w8 != 0) goto B74;
        UnresolvedCall();

    B74:
        if (x20 == 0) goto B72;
        UnityEngine.Material.GetTexture(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B72;
        UnityEngine.Material.GetTexture(/* … */);
        UnresolvedCall();
        Mysekai.NPCAvatarView.RequestEyeTexturesFullMipmap(/* … */);

    B63:
        return;

    B64:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B46;

    B65:
        UnresolvedCall();
        if (w8 != 0) goto B47;

    B66:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B48;
        goto B49;

    B68:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B115;

    B69:
        UnresolvedCall();
        if (w8 != 0) goto B116;

    B70:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B117;
        goto B118;

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();

    B127:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void CacheMaterialsIfNeeded()
    {
        // Generated implementations: 2, 132 bytes total.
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
        if (x8 == 0) goto B4;
        if (x8 != 0) goto B24;

    B4:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiMaterialBuilder>(/* … */);
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B27;
        if (x1 != 0) goto B30;
        goto B28;

    B27:
        UnresolvedCall();
        if (x1 != 0) goto B30;

    B28:
        if (w9 != 0) goto B29;
        UnresolvedCall();

    B29:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B30:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        if (x1 != 0) goto B35;
        if (w9 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B35:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B25;
        if (x19 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B21:
        Mysekai.MysekaiMaterialBuilder.SetRenderQueue(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B21;
        goto B24;

    B23:
        // cmp w8, #0
        if (ArmCondition.GT) goto B25;

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    private bool CanApplyEyeTexture(int textureIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B7;
        if ((w19 & (1UL << 31)) != 0) goto B6;
        if (x8 == 0) goto B6;
        // cmp w9, w19
        if (ArmCondition.GE) goto B8;

    B6:
        return Result();

    B7:
        return Result();

    B8:
        // cmp w10, w9
        if (ArmCondition.HS) goto B12;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(UnityEngine.Object.op_Inequality);

    B12:
        UnresolvedCall();
    }

    private bool CanPlayEyeTextureTransitionBlink(NPCAvatarEyeData from, NPCAvatarEyeData to)
    {
        // cmp w8, w9
        if (ArmCondition.NE) goto B2;
        return Result();

    B2:
        // cmp w8, #0
        if (ArmCondition.LE) goto B4;
        return Result();

    B4:
        // cmp w8, #0
        return Result();
    }

    public UniTask ChangeAnimationAsync(int unitId, string animationName, bool hasExitTime, Action onEndCallback, float animationSpeed = 1, bool playEndMotion = true, float animationBlendTime = 0.5)
    {
        // Async MoveNext: 3504 bytes, 217 blocks, 90 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiUtility.GetOriginAnimationName x1
        // Async call: Sekai.Mysekai.NPCAvatarView.PlayOneShotAnimationAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarView.PlaySuffixAnimationAsync x2
        // Async call: Sekai.Mysekai.NPCAvatarView.TryPlayPrevEndAnimationAsync x1
        // Async call: System.String.EndsWith x1
        // Async call: System.String.IsNullOrEmpty x2
        // Async call: System.String.op_Equality x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 3516 bytes total.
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

    public UniTask ChangeAnimationWithSuffixAsync(int unitId, string originalAnimationName, bool hasExitTime, NPCAvatarMotioSuffixType type, Action onEndCallback, float animationSpeed = 1, bool playEndMotion = true, float animationBlendTime = 0.5)
    {
        // Async MoveNext: 3916 bytes, 249 blocks, 105 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarView.PlaySuffixAnimationAsync x4
        // Async call: Sekai.Mysekai.NPCAvatarView.TryPlayPrevEndAnimationAsync x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.Threading.CancellationTokenSource..ctor x1
        // Async call: System.Threading.CancellationTokenSource.Cancel x1
        // Async call: System.Threading.CancellationTokenSource.Dispose x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x5
        // Generated implementations: 2, 3928 bytes total.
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

    public void ChangeEyePattern(string patternName, bool loadFromResources = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        Mysekai.NPCAvatarEyeDataStore.FindBy(/* … */);
        // cmp w8, #0
        // ccmp w21, #0, #0, le
        // cmp w23, w22
        UnresolvedCall();
        if ((w25 & (1UL << 0)) == 0) goto B20;
        Mysekai.NPCAvatarView.PlayEyeTextureTransitionBlink(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B22;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B22;
        Mysekai.NPCAvatarView.ChangeEyeTexture(/* … */);

    B22:
        // cmp x9, x8
        if (ArmCondition.NE) goto B24;
        return;

    B24:
        UnresolvedCall();
        goto B8;
        goto B8;
        goto B8;
        goto B8;
        goto B8;

    B8:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B13;
        _ = MasterGameCharacter.FullName;
        goto B22;

    B27:
        UnresolvedCall();
        UnresolvedCall();
        goto B29;

    B28:
        UnresolvedCall();
        goto B29;

    B13:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        goto B32;
        if (w1 == 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
    }

    private void ChangeEyeTexture(int index, Nullable<int> textureIndexOverride)
    {
        if ((w8 & (1UL << 0)) == 0) goto B17;
        // cmp w21, #1
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        goto B33;

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w21, #1
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B24:
        goto B28;

    B25:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();

    B28:
        Mysekai.NPCAvatarView.ApplyEyeTextureIfNeeded(/* … */);
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;
        goto B33;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B33;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B14;
        UnityEngine.Material.SetTextureOffset(/* … */);

    B33:
        return;

    B14:
        UnresolvedCall();
    }

    public void ChangeLipSyncPattern(string patternName, bool loadFromResources = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.NPCAvatarLipSyncDataStore.FindBy(/* … */);
        UnresolvedCall();
        Mysekai.NPCAvatarView.ChangeMouthTexture(/* … */);
        return;
        goto B8;
        goto B8;
        goto B8;

    B8:
        // cmp w1, #1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B13;
        _ = MasterGameCharacter.FullName;
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask ChangeMaterialBrightnessAsync(float startBrightness, float endBrightness, float duration, CancellationToken ct)
    {
        // Async MoveNext: 840 bytes, 48 blocks, 17 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.NPCAvatarView.UpdateMaterialBrightness x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Time.get_time x3
        // Generated implementations: 2, 852 bytes total.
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

    private void ChangeMouthTexture(int index)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        // cmp w20, #1
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B13;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w20, #1
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;

    B6:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x19 == 0) goto B14;
        TailCall(UnityEngine.Material.SetTextureOffset);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private UniTask ChangeMouthTextureRandomTime(int index, int rangeS, int rangeE)
    {
        // Async MoveNext: 1012 bytes, 64 blocks, 26 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Mysekai.NPCAvatarView.ChangeMouthTexture x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.Random.Range x1
        // Generated implementations: 2, 1024 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ClearEyeTexturesFullMipmapRequest()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.NPCAvatarView.ClearFullMipmapRequest(/* … */);
        Mysekai.NPCAvatarView.ClearFullMipmapRequest(/* … */);
        if (x22 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B10;

    B9:
        Mysekai.NPCAvatarView.ClearFullMipmapRequest(/* … */);
        Mysekai.NPCAvatarView.ClearFullMipmapRequest(/* … */);
        // cmp x23, x8
        if (ArmCondition.GE) goto B12;

    B10:
        if (w8 != 0) goto B9;
        UnresolvedCall();
        goto B9;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private static void ClearFullMipmapRequest(Texture texture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        // cmp x10, x9

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B11;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B8:
        if (x19 == 0) goto B12;
        _ = UnityEngine.Texture2D.streamingMipmaps;
        if (w0 == 0) goto B11;
        TailCall(UnityEngine.Texture2D.ClearRequestedMipmapLevel);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void ClearLastPlayedAnimationName()
    {
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public void ClearMovePositions()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        TailCall(System.Array.Clear);

    B6:

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void CrossFadeAnimation(string animationName, float crossFadeTime, float animationSpeed = 1)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B3;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B3;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Animator.set_speed(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
        Mysekai.NPCAvatarView.StartPoseContinuityBlend(/* … */);

    B10:
        if (x0 == 0) goto B16;
        _ = System.Threading.CancellationTokenSource.Token;
        Extensions.AnimatorExtensions.PlayAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        goto B22;

    B12:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        if (x0 == 0) goto B16;
        UnityEngine.Animator.CrossFadeInFixedTime(/* … */);

    B22:
        UnresolvedCall();

    B3:
        return;

    B16:
        UnresolvedCall();
    }

    public void DOLocalRotate(Vector3 endValue, float duration, RotateMode mode)
    {
        if (x0 == 0) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B6:
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOLocalRotate(/* … */);
        TailCall(Unresolved);
    }

    public UniTask DOLocalRotateAsync(Vector3 endValue, float duration, RotateMode mode, CancellationToken token)
    {
        // Async MoveNext: 680 bytes, 34 blocks, 13 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions.DOLocalRotate x1
        // Async call: DG.Tweening.TweenExtensions.Kill x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.Component.get_transform x1
        // Generated implementations: 2, 692 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask DeleteEmoticonAsync(CancellationToken ct)
    {
        // Async MoveNext: 1308 bytes, 78 blocks, 34 conditional branches.
        // Async call: System.Array.Clear x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Generated implementations: 2, 1320 bytes total.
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

    public void DestroyImmediateEmoticon()
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B19;
        goto B22;

    B21:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B19;

    B22:
        // cmp w20, w8
        if (ArmCondition.GE) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B19;
        if (x9 == 0) goto B21;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B9;
        goto B21;

    B24:
        CallIndirect(x8);
        if (x0 != 0) goto B22;

    B19:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        if (w0 == 0) goto B18;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        System.Array.Clear(/* … */);

    B17:
        return;

    B18:
        return;
    }

    public void Dispose()
    {
        // Generated implementations: 1, 260 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B27:
        Mysekai.NPCAvatarView.ClearEyeTexturesFullMipmapRequest(/* … */);
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;

    B29:
        if (x0 != 0) goto B3;

    B11:
        if (x0 == 0) goto B30;

    B12:
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B30:
        if (x0 == 0) goto B15;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B15:
        UnresolvedCall();
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B23:
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B25;
        TailCall(UnityEngine.Object.Destroy);

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B29;

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        UnityEngine.Object.Destroy(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B11;

    B3:
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B22;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B6:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);

    B37:
        if (x0 == 0) goto B22;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        if (x0 != 0) goto B12;
        goto B30;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;

    B20:
        return;

    B25:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B22:
        UnresolvedCall();
    }

    public void DoLookAt(Vector3 towards, float duration, Ease ease = (Ease)1, Nullable<Vector3> up)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B22:
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOLookAt(/* … */);
        DG.Tweening.TweenSettingsExtensions.SetEase<object>(/* … */);
        DG.Tweening.TweenExtensions.Play<object>(/* … */);
        UnresolvedCall();
        return;
    }

    public UniTask DoLookAtAsync(Vector3 towards, float duration, CancellationToken token, Ease ease = (Ease)1, Nullable<Vector3> up)
    {
        // Async MoveNext: 608 bytes, 31 blocks, 11 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarView.DoLookAt x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask DoLookAtAsync(Vector3 towards, float duration, Ease ease = (Ease)1, Nullable<Vector3> up)
    {
        // Async MoveNext: 608 bytes, 31 blocks, 11 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarView.DoLookAt x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private AnimationClip FindAnimationClip(string animationName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void FindMeshRenderersRecursively(Transform current, List<SkinnedMeshRenderer> meshRenderers)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B43;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B7:
        if (x19 == 0) goto B43;
        UnresolvedCall();

    B9:
        UnityEngine.Transform.GetEnumerator(/* … */);
        goto B11;

    B10:
        Mysekai.NPCAvatarView.FindMeshRenderersRecursively(/* … */);

    B11:
        if (x21 == 0) goto B40;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x21 == 0) goto B41;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B10;
        // cmp w11, w10
        if (ArmCondition.LO) goto B29;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B10;

    B29:
        UnresolvedCall();
        goto B42;

    B30:
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B54:
        if (x9 == 0) goto B55;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B55:
        UnresolvedCall();
        goto B56;

    B36:

    B56:
        CallIndirect(x9);

    B38:
        if (x19 != 0) goto B44;
        return;

    B40:
        UnresolvedCall();
        goto B42;

    B41:
        UnresolvedCall();

    B42:

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        goto B57;
        goto B57;
        goto B57;
        goto B57;
        goto B57;

    B57:
        // cmp w1, #1
        if (ArmCondition.NE) goto B59;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B54;
        goto B38;

    B59:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ForceSetPosition(Vector3 position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B10;
        _ = UnityEngine.AI.NavMeshAgent.updatePosition;
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B10;
        UnityEngine.AI.NavMeshAgent.Warp(/* … */);
        goto B9;

    B7:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        UnityEngine.Transform.set_position(/* … */);

    B9:
        TailCall(Sekai.Mysekai.NPCAvatarView.SendTransformForce);

    B10:
        UnresolvedCall();
    }

    private List<SkinnedMeshRenderer> GetAllMeshRenderers(Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.NPCAvatarView.FindMeshRenderersRecursively(/* … */);
        return Result();
    }

    private float GetDitherAlpha(Camera avatarCamera, MysekaiGraphicsConfig config)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        UnresolvedCall();

    B19:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B16;
        UnityEngine.Camera.WorldToScreenPoint(/* … */);
        _ = UnityEngine.Camera.nearClipPlane;
        if (w8 == 0) goto B9;
        Mysekai.MysekaiUtility.IsPhotoShotMode(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B6:
        if (x19 == 0) goto B16;
        if (w8 != 0) goto B13;
        goto B12;

    B9:
        UnresolvedCall();
        Mysekai.MysekaiUtility.IsPhotoShotMode(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B10:
        if (x19 == 0) goto B16;
        if (w8 != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        Mysekai.MysekaiUtility.IsPhotoShotMode(/* … */);
        // cmp w0, #0
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s0, s1
        // fcmp s0, #0.0
        return Result();

    B16:
        UnresolvedCall();
    }

    public Transform GetIKTarget()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool HasAnimation(string animationName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey);

    B4:
        UnresolvedCall();
    }

    public bool HasNextCorner()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);
    }

    public void Hide()
    {
        // Generated implementations: 1, 48 bytes total.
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B17;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B8:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B17;
        _ = UnityEngine.GameObject.transform;
        SRF.SRFTransformExtensions.GetChildren(/* … */);
        if (w8 == 0) goto B12;
        if (x20 != 0) goto B16;
        goto B13;

    B12:
        UnresolvedCall();
        if (x20 != 0) goto B16;

    B13:
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B17:
        UnresolvedCall();
    }

    private bool IsCurrentPlayingAnimationSameAs(string animationName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiUtility.GetOriginAnimationName(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        // cmp w0, #0
        TailCall(System.String.op_Equality);
    }

    private bool IsDitherEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return Result();

    B7:
        if (x19 == 0) goto B13;
        _ = Mysekai.NPCAvatarPresenter.IsTalking;
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return Result();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        Mysekai.MysekaiUtility.IsPhotoShotMode(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    private bool IsNearNPC()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B19;
        UnresolvedCall();
        if (w0 == 0) goto B6;
        // cmp w2, #1
        if (ArmCondition.LT) goto B7;
        System.Array.Clear(/* … */);
        goto B7;

    B6:

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        goto B10;

    B20:
        UnresolvedCall();

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;

    B10:
        if (x8 == 0) goto B19;
        // cmp w20, w8
        if (ArmCondition.GE) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x1 == 0) goto B19;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B9;
        if (x0 != 0) goto B20;

    B19:
        UnresolvedCall();

    B18:
        Mysekai.NPCAvatarView.IsValidNPCDistanceTransparent(/* … */);
        return Result();
    }

    private bool IsNearPlayer()
    {
        TailCall(Sekai.Mysekai.NPCAvatarView.IsValidPlayerDistanceTransparent);
    }

    private bool IsPlayFixtureAction()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B25;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0xb
        if (ArmCondition.NE) goto B6;
        return Result();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B25;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0xc
        if (ArmCondition.NE) goto B10;
        return Result();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B25;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0x12
        if (ArmCondition.NE) goto B14;
        return Result();

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B25;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0x13
        if (ArmCondition.NE) goto B18;
        return Result();

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B25;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0x10
        if (ArmCondition.NE) goto B22;
        return Result();

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B25;
        _ = Mysekai.NPCAvatarPresenter.CurrentStateType;
        // cmp w0, #0x11
        return Result();

    B25:
        UnresolvedCall();
    }

    private bool IsValidNPCDistanceTransparent(float npcTransparentDistance, IReadOnlyList<NPCAvatarPresenter> otherNPCs)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B16;
        if (x19 == 0) goto B46;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B10;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 != 0) goto B11;
        goto B16;

    B10:
        CallIndirect(x8);
        if (w0 == 0) goto B16;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B46;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x21 == 0) goto B46;
        _ = Mysekai.NPCAvatarPresenter.IsTalking;
        if ((w0 & (1UL << 0)) != 0) goto B15;
        Mysekai.NPCAvatarView.IsPlayFixtureAction(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;

    B15:

    B16:
        return Result();

    B24:
        goto B27;

    B48:
        if (w8 == 0) goto B45;

    B26:
        // fcmp s0, s8
        if (ArmCondition.MI) goto B16;

    B27:
        if (x9 == 0) goto B31;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B29;

    B31:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.LT) goto B34;
        goto B16;

    B45:
        UnresolvedCall();
        goto B26;

    B33:
        CallIndirect(x8);
        // cmp w21, w0
        if (ArmCondition.GE) goto B16;

    B34:
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B41;
        goto B46;

    B40:
        CallIndirect(x8);
        if (x0 == 0) goto B46;

    B41:
        _ = Mysekai.NPCAvatarPresenter.HipTransform;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        goto B48;

    B46:
        UnresolvedCall();
    }

    private bool IsValidPlayerDistanceTransparent()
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
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B70;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;
        if (x20 == 0) goto B53;
        _ = Mysekai.NPCAvatarPresenter.IsTalking;
        if ((w0 & (1UL << 0)) != 0) goto B51;
        if (w8 == 0) goto B10;
        Mysekai.MysekaiUtility.IsPhotoShotMode(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B51;

    B10:
        UnresolvedCall();
        Mysekai.MysekaiUtility.IsPhotoShotMode(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        goto B57;

    B13:

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;

    B57:
        if (x23 == 0) goto B53;
        if (x9 == 0) goto B58;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B59;
        if (ArmCondition.NE) goto B18;

    B58:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.LT) goto B23;
        goto B69;

    B59:
        CallIndirect(x8);
        // cmp w20, w0
        if (ArmCondition.GE) goto B69;

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        if (x23 == 0) goto B53;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B32;
        goto B70;

    B31:
        CallIndirect(x8);
        if (x0 == 0) goto B70;

    B32:
        _ = Mysekai.PlayerAvatarPresenter.Position;
        if (x0 == 0) goto B53;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();

    B64:
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B13;
        // fcmp s15, s0
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        // fcmp s0, s1
        // fcmp s0, s1
        // fcmp s1, s0
        if (ArmCondition.MI) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        // cmp x23, x8
        if (ArmCondition.EQ) goto B46;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        Mysekai.GameStateManager.HasContext(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B51;
        goto B47;

    B46:

    B47:
        UnresolvedCall();
        goto B14;

    B69:
        if ((w25 & (1UL << 0)) == 0) goto B50;
        goto B70;

    B50:
        UnresolvedCall();

    B51:

    B70:
        return Result();

    B53:
        UnresolvedCall();
    }

    public void KillRotationTween()
    {
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        TailCall(DG.Tweening.TweenExtensions.Kill);

    B3:
        return;
    }

    private UniTask LipSync()
    {
        // Async MoveNext: 5356 bytes, 359 blocks, 148 conditional branches.
        // Async call: CriWare.CriAtomExOutputAnalyzer.GetRms x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x2
        // Async call: Sekai.Mysekai.NPCAvatarView.ChangeMouthTexture x4
        // Async call: Sekai.Mysekai.NPCAvatarView.ChangeMouthTextureRandomTime x2
        // Async call: Sekai.Mysekai.NPCAvatarView.get__ct x1
        // Async call: System.Threading.CancellationTokenSource.get_IsCancellationRequested x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Async call: UnityEngine.Random.Range x2
        // Generated implementations: 2, 5368 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void LookAt(Vector3 targetPosition)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.LookAt);

    B2:
        UnresolvedCall();
    }

    public void LookAtNavMeshCorner(float npcLookAtTime)
    {
        if (x0 == 0) goto B26;
        _ = UnityEngine.AI.NavMeshAgent.isStopped;
        if ((w0 & (1UL << 0)) != 0) goto B17;
        if (x0 == 0) goto B26;
        _ = UnityEngine.AI.NavMeshAgent.path;
        if (x0 == 0) goto B26;
        _ = UnityEngine.AI.NavMeshPath.corners;
        if (x0 == 0) goto B26;
        // cmp w8, #2
        if (ArmCondition.LT) goto B17;
        if (x0 == 0) goto B26;
        _ = UnityEngine.AI.NavMeshAgent.path;
        if (x0 == 0) goto B26;
        _ = UnityEngine.AI.NavMeshPath.corners;
        if (x0 == 0) goto B26;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B27;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B32;
        goto B21;

    B17:
        return;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:

    B21:
        if (x0 == 0) goto B26;
        _ = UnityEngine.AI.NavMeshAgent.path;
        if (x0 == 0) goto B26;
        _ = UnityEngine.AI.NavMeshPath.corners;
        if (x0 == 0) goto B26;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B27;
        TailCall(Sekai.Mysekai.NPCAvatarView.DoLookAt);

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
    }

    private void OnDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B10;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void OnEnable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        if (x0 == 0) goto B10;
        TailCall(Unresolved);

    B10:
        UnresolvedCall();
    }

    public void OnPlayerCollisionEnter()
    {
        return;
    }

    public void OnPlayerCollisionExit()
    {
        return;
    }

    private List<MovePositionData> OrderByStartDistance(IList<MovePositionData> positionDataList)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        System.Linq.Enumerable.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public UniTask PlayAnimationAsync(string animationName, Action onEndCallback, float animationSpeed = 1, float animationBlendTime = 0.5, CancellationToken ct)
    {
        // Async MoveNext: 1960 bytes, 117 blocks, 49 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Mysekai.NPCAvatarView.CrossFadeAnimation x1
        // Async call: System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: UnityEngine.AnimationClip.get_length x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1972 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayEyeTextureTransitionBlink(int generation, NPCAvatarEyeData fromPattern, NPCAvatarEyeData toPattern)
    {
        // Async MoveNext: 1368 bytes, 74 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.Mysekai.NPCAvatarView.ChangeEyeTexture x3
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x2
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1380 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlayOneShotAnimationAsync(string animationName, float crossFadeTime, CancellationToken ct, Action onEndCallback, float animationSpeed = 1)
    {
        // Async MoveNext: 1320 bytes, 79 blocks, 31 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Mysekai.NPCAvatarView.CrossFadeAnimation x1
        // Async call: System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.String.Concat x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.AnimationClip.get_length x1
        // Async call: UnityEngine.Debug.LogError x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 1332 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PlaySuffixAnimationAsync(string animationName, string suffix, float crossFadeTime, CancellationToken ct, Action onEndCallback, float animationSpeed = 1)
    {
        // Async MoveNext: 1424 bytes, 87 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Mysekai.NPCAvatarView.CrossFadeAnimation x1
        // Async call: System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType> x1
        // Async call: System.String.Concat x2
        // Async call: System.String.op_Equality x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.AnimationClip.get_length x1
        // Async call: UnityEngine.Debug.LogError x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Generated implementations: 2, 1436 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask PoseContinuityBlendAsync(Transform hips, float durationSeconds, bool blendHipsPosition)
    {
        // Async MoveNext: 2220 bytes, 158 blocks, 53 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: UnityEngine.Animator.get_cullingMode x1
        // Async call: UnityEngine.Animator.set_cullingMode x1
        // Async call: UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Async call: UnityEngine.Object.op_Inequality x2
        // Async call: UnityEngine.Quaternion.Slerp x2
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Async call: UnityEngine.Transform.get_localRotation x2
        // Async call: UnityEngine.Transform.get_position x2
        // Async call: UnityEngine.Transform.get_rotation x2
        // Async call: UnityEngine.Transform.set_localRotation x1
        // Async call: UnityEngine.Transform.set_position x1
        // Async call: UnityEngine.Transform.set_rotation x1
        // Generated implementations: 2, 2232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void RequestEyeTexturesFullMipmap()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Mysekai.NPCAvatarView.RequestFullMipmap(/* … */);
        Mysekai.NPCAvatarView.RequestFullMipmap(/* … */);
        if (x22 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;
        goto B10;

    B9:
        Mysekai.NPCAvatarView.RequestFullMipmap(/* … */);
        Mysekai.NPCAvatarView.RequestFullMipmap(/* … */);
        // cmp x23, x8
        if (ArmCondition.GE) goto B12;

    B10:
        if (w8 != 0) goto B9;
        UnresolvedCall();
        goto B9;

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    private static void RequestFullMipmap(Texture texture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        // cmp x10, x9

    B4:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B11;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B8:
        if (x19 == 0) goto B12;
        _ = UnityEngine.Texture2D.streamingMipmaps;
        if (w0 == 0) goto B11;
        TailCall(UnityEngine.Texture2D.set_requestedMipmapLevel);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void ResetAnimatorParameters()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B6:
        if (x0 == 0) goto B18;
        _ = UnityEngine.Animator.parameters;
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B12;

    B11:
        // cmp w23, w8
        if (ArmCondition.GE) goto B19;

    B12:
        if (x21 == 0) goto B18;
        _ = UnityEngine.AnimatorControllerParameter.type;
        // cmp w0, #4
        if (ArmCondition.NE) goto B16;
        _ = UnityEngine.AnimatorControllerParameter.name;
        if (x22 == 0) goto B18;
        UnityEngine.Animator.SetBool(/* … */);
        goto B11;

    B16:
        _ = UnityEngine.AnimatorControllerParameter.type;
        // cmp w0, #9
        if (ArmCondition.NE) goto B11;
        _ = UnityEngine.AnimatorControllerParameter.name;
        if (x22 == 0) goto B18;
        UnityEngine.Animator.ResetTrigger(/* … */);
        goto B11;

    B19:
        return;

    B18:
        UnresolvedCall();
    }

    public void ResetMagicaBoneCloth()
    {
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();

    B12:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B8:
        if (x0 == 0) goto B11;
        MagicaCloth.BaseCloth.ResetCloth(/* … */);
        // cmp w20, w8
        if (ArmCondition.LT) goto B8;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void RestoreAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        UnityEngine.Animator.GetCurrentAnimatorClipInfo(/* … */);
        if (x0 == 0) goto B10;
        if (x8 == 0) goto B6;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.MysekaiUtility.GetOriginAnimationName(/* … */);
        System.String.Concat(/* … */);
        Mysekai.NPCAvatarView.PlayAnimationAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B10:
        UnresolvedCall();
    }

    public void SendTransformForce()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        CP.Realtime.NetworkTransformView.Warp(/* … */);
        if (x0 == 0) goto B9;
        TailCall(CP.Realtime.NetworkTransformView.ForceSend);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SetAnimatorParameter(string name, bool sts)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B20;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B6:
        Mysekai.NPCAvatarView.ResetAnimatorParameters(/* … */);
        if (x0 == 0) goto B21;
        _ = UnityEngine.Animator.parameters;
        if (x0 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        goto B11;

    B10:
        // cmp w25, w8
        if (ArmCondition.GE) goto B20;

    B11:
        if (x23 == 0) goto B21;
        _ = UnityEngine.AnimatorControllerParameter.type;
        // cmp w0, #4
        if (ArmCondition.NE) goto B16;
        _ = UnityEngine.AnimatorControllerParameter.name;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B16;
        _ = UnityEngine.AnimatorControllerParameter.name;
        if (x24 == 0) goto B21;
        UnityEngine.Animator.SetBool(/* … */);
        goto B10;

    B16:
        _ = UnityEngine.AnimatorControllerParameter.type;
        // cmp w0, #9
        if (ArmCondition.NE) goto B10;
        _ = UnityEngine.AnimatorControllerParameter.name;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B10;
        _ = UnityEngine.AnimatorControllerParameter.name;
        if (x24 == 0) goto B21;
        UnityEngine.Animator.SetTrigger(/* … */);
        goto B10;

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    public void SetBlinkEnabled(bool blinkEnabled)
    {
        return;
    }

    public void SetBlinkEnabled(string patternName, bool blinkEnabled)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        Mysekai.NPCAvatarEyeDataStore.FindBy(/* … */);
        UnresolvedCall();
        Mysekai.NPCAvatarView.ChangeEyeTexture(/* … */);
        return;
    }

    public void SetCharaIKTarget(Transform target)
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
        TailCall(Sekai.Mysekai.MysekaiCharacterIK.SetIKTarget);

    B8:
        UnresolvedCall();
    }

    public UniTask<bool> SetCharaIKTargetAsync(Transform target, CancellationToken ct)
    {
        // Async MoveNext: 736 bytes, 36 blocks, 11 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiCharacterIK.SetIKTargetAsync x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 828 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetCharacterIsEnableIK(bool isOn)
    {
        if (w1 == 0) goto B3;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiCharacterIK.EnableIK);

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiCharacterIK.DisableIK);

    B5:
        UnresolvedCall();
    }

    public void SetDitherAlpha(float alpha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B6;

    B5:
        // cmp x21, x8
        if (ArmCondition.GE) goto B11;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B10:
        Mysekai.MysekaiMaterialExtension.SetDitherAlpha(/* … */);
        goto B5;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void SetEmoticonTransform(AvatarEmoticonParticleView emoticonParticle, Camera camera, bool useRootTransform, bool isPlaySE)
    {
        if (w3 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 != 0) goto B4;
        goto B6;

    B3:
        if (x0 == 0) goto B6;

    B4:
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B6;
        TailCall(Sekai.Mysekai.AvatarEmoticonParticleView.Setup);

    B6:
        UnresolvedCall();
    }

    public void SetLipSyncEnabled(bool isEnabled, CriAtomExOutputAnalyzer analyzer)
    {
        TailCall(Unresolved);
    }

    public void SetLocalRotation(Quaternion euler)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.set_localRotation);

    B2:
        UnresolvedCall();
    }

    public void SetMeshRendererUpdateWhenOffScreen(bool isEnable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B8;

    B4:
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
        if (x0 == 0) goto B13;
        UnityEngine.SkinnedMeshRenderer.set_updateWhenOffscreen(/* … */);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.SkinnedMeshRenderer.set_updateWhenOffscreen);

    B13:
        UnresolvedCall();
    }

    public void SetNavMeshAgentActive(bool isActive)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        if (w20 == 0) goto B8;
        if (x0 == 0) goto B12;
        UnityEngine.AI.NavMeshAgent.set_angularSpeed(/* … */);
        if (x0 == 0) goto B12;
        goto B11;

    B8:
        if (x0 == 0) goto B12;
        UnityEngine.AI.NavMeshAgent.set_angularSpeed(/* … */);
        if (x0 == 0) goto B12;

    B11:
        UnityEngine.AI.NavMeshAgent.set_acceleration(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarView.SetStopNavMeshAgent);

    B12:
        UnresolvedCall();
    }

    public void SetParent(Transform parent, bool worldPositionStays = true)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Transform.SetParent);

    B2:
        UnresolvedCall();
    }

    public void SetParent(Transform parent, bool worldPositionStays, Vector3 localPosition)
    {
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        UnityEngine.Transform.SetParent(/* … */);
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.Transform.set_localPosition);

    B3:
        UnresolvedCall();
    }

    private void SetParentEmoticon(AvatarEmoticonParticleView emoticonParticle)
    {
        if (x1 == 0) goto B11;
        _ = UnityEngine.Component.transform;
        // cmp w20, #2
        if (ArmCondition.EQ) goto B16;
        // cmp w20, #1
        if (ArmCondition.EQ) goto B17;
        if (w20 != 0) goto B16;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Transform.SetParent);

    B16:
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Transform.SetParent);

    B17:
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Transform.SetParent);

    B11:
        UnresolvedCall();
    }

    public void SetStopNavMeshAgent(bool stop)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B13;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x21 == 0) goto B13;
        UnityEngine.AI.NavMeshAgent.set_velocity(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.AI.NavMeshAgent.set_speed(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.AI.NavMeshAgent.set_acceleration(/* … */);
        if (x0 == 0) goto B13;
        TailCall(UnityEngine.AI.NavMeshAgent.set_isStopped);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void SetTransparencyEnabled(bool isShow)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        if (w8 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnityEngine.Renderer.set_enabled(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(int characterUnitId, MysekaiUniqueID uid, float defaultSpeed)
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

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        Mysekai.ObjectCollisionManager.RegisterTarget(/* … */);

    B5:
        UnresolvedCall();
        Mysekai.NPCAvatarView.SetupNavMeshAgent(/* … */);
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        Mysekai.NPCAvatarView.SetupMaterials(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.NPCAvatarDefaultFacialDataStore.FindBy(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        Mysekai.NPCAvatarEyeDataStore.FindBy(/* … */);
        UnresolvedCall();
        Mysekai.NPCAvatarDefaultFacialDataStore.FindBy(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.NPCAvatarLipSyncDataStore.FindBy(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        Mysekai.NPCAvatarView.FindMeshRenderersRecursively(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B23;
        Mysekai.NPCAvatarView.SetupAnimationNameMap(/* … */);
        if (x0 == 0) goto B23;
        UnresolvedCall();
        Mysekai.NPCAvatarView.SetupCollisionBox2D(/* … */);
        if (w9 == 0) goto B26;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B19;
        goto B21;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B19:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B21:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B23:
        UnresolvedCall();
    }

    private void SetupAnimationNameMap()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Animator.runtimeAnimatorController;
        if (x0 == 0) goto B16;
        _ = UnityEngine.RuntimeAnimatorController.animationClips;
        if (x0 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B9:
        if (x21 == 0) goto B16;
        _ = UnityEngine.Object.name;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        Mysekai.MysekaiUtility.GetOriginAnimationName(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B9;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void SetupCollisionBox2D()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiCollisionBox2D>(/* … */);
        TailCall(Unresolved);
    }

    public void SetupMaterials()
    {
        // Generated implementations: 2, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B34;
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

    B34:
        Mysekai.NPCAvatarView.CacheFaceMaterials(/* … */);
        if (w8 != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        UnityEngine.Object.op_Equality(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B38;
        if (x20 != 0) goto B10;
        goto B39;

    B38:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B39:
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x20 != 0) goto B45;
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B45:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B27;
        // cmp w8, #1
        if (ArmCondition.LT) goto B48;

    B47:
        Mysekai.MysekaiMaterialExtension.ResetDither(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B47;

    B48:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B27;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B27;
        TailCall(Sekai.Mysekai.NPCAvatarHeadLocator.Setup);

    B27:
        UnresolvedCall();
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        CP.LogUtility.LogException(/* … */);
        if (w8 != 0) goto B36;
        goto B35;

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupNavMeshAgent(float defaultSpeed)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        UnityEngine.AI.NavMeshAgent.set_radius(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.AI.NavMeshAgent.set_height(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.AI.NavMeshAgent.set_avoidancePriority(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.AI.NavMeshAgent.set_autoBraking(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.AI.NavMeshAgent.set_stoppingDistance(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.AI.NavMeshAgent.set_speed(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        Mysekai.MysekaiUtility.GetMysekaiAgentTypeId(/* … */);
        if (x19 == 0) goto B15;
        TailCall(UnityEngine.AI.NavMeshAgent.set_agentTypeID);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void Show()
    {
        // Generated implementations: 1, 48 bytes total.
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B20;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B8:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        _ = UnityEngine.GameObject.transform;
        SRF.SRFTransformExtensions.GetChildren(/* … */);
        if (w8 == 0) goto B23;
        if (x1 == 0) goto B24;

    B22:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;

    B13:
        Mysekai.NPCAvatarView.RestoreAnimation(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B20;
        TailCall(Sekai.Mysekai.MysekaiMagicaClothManager.RequestReset);

    B23:
        UnresolvedCall();
        if (x1 != 0) goto B22;

    B24:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B13;

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public void ShowEditor()
    {
        // Generated implementations: 1, 48 bytes total.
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B25;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B8:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B25;
        _ = UnityEngine.GameObject.transform;
        SRF.SRFTransformExtensions.GetChildren(/* … */);
        if (w8 == 0) goto B13;
        if (x21 != 0) goto B28;
        goto B14;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B28;

    B14:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B28:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        Mysekai.NPCAvatarView.RestoreAnimation(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;

    B22:
        return;

    B23:
        if (x0 == 0) goto B25;
        TailCall(Unresolved);

    B25:
        UnresolvedCall();
    }

    public void ShowEmoticon(AvatarEmoticonParticleView emoticonParticle, Camera camera, bool isPlaySE = true, bool useRootTransform = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnresolvedCall();
        Mysekai.NPCAvatarView.SetEmoticonTransform(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarView.SetParentEmoticon);

    B4:
        UnresolvedCall();
    }

    public void ShowEmoticon(AvatarEmoticonSpriteView emoticonSpriteView, Camera camera, bool isPlaySE = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B6;
        TailCall(Sekai.Mysekai.AvatarEmoticonSpriteView.Setup);

    B6:
        UnresolvedCall();
    }

    public UniTask ShowWarpEffect(bool showsAvatar, float animationDelayTime, CancellationToken token, Action onFinish)
    {
        // Async MoveNext: 1616 bytes, 92 blocks, 30 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x2
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x2
        // Async call: Sekai.Mysekai.EffectManager.Emit x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.TimeSpan.FromSeconds x2
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 2, 1628 bytes total.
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

    public void ShowWarpEffectImmediately()
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (w9 == 0) goto B15;

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        SoundManager.PlaySEOneShot(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B10;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B10;
        TailCall(Sekai.Mysekai.EffectManager.Emit);

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (w9 != 0) goto B13;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public void StartPoseContinuityBlend(float durationSeconds, bool blendHipsPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B10;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B10:
        return;
    }

    public MovePositionData StepNextPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B4;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public void StopMotion()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public bool TryGetAnimationClipLength(string fullAnimationName, out float length)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Collections.Generic.CollectionExtensions.GetValueOrDefault<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x20 == 0) goto B10;
        _ = UnityEngine.AnimationClip.length;

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private UniTask<bool> TryPlayPrevEndAnimationAsync(bool hasExitTime, CancellationToken ct, float animationBlendTime)
    {
        // Async MoveNext: 1616 bytes, 94 blocks, 36 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: ImprovedLinq.Any<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.NPCAvatarView.PlaySuffixAnimationAsync x1
        // Async call: Sekai.Mysekai.NPCAvatarView.get__ct x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.String.Concat x2
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Animator.get_runtimeAnimatorController x1
        // Async call: UnityEngine.RuntimeAnimatorController.get_animationClips x1
        // Generated implementations: 3, 1812 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void UpdateBlink()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B8:
        return;
    }

    public void UpdateCollisionBox2D()
    {
        if (x19 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        _ = UnityEngine.Transform.position;
        TailCall(Sekai.Mysekai.MysekaiCollisionBox2D.SetCenter);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void UpdateDitherAlpha(Camera avatarCamera, MysekaiGraphicsConfig config)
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

    B2:
        Mysekai.NPCAvatarView.IsNearNPC(/* … */);
        Mysekai.NPCAvatarView.IsValidPlayerDistanceTransparent(/* … */);
        if (w23 == 0) goto B25;
        if (x0 == 0) goto B91;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B112:

    B113:
        if (w8 == 0) goto B18;

    B5:
        // fcmp s8, s0
        if (ArmCondition.MI) goto B19;

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B114;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B114:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B88;
        _ = Mysekai.NPCAvatarPresenter.Position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B89;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B113;
        UnresolvedCall();
        goto B112;

    B18:
        UnresolvedCall();
        goto B5;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        // fcmp s8, s0
        if (ArmCondition.PL) goto B25;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B117;
        if (x0 == 0) goto B91;
        UnityEngine.AI.NavMeshAgent.set_obstacleAvoidanceType(/* … */);

    B117:
        // fcmp s0, s1
        // fcmp s0, #0.0

    B25:
        if (w22 == 0) goto B39;
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        if (x0 == 0) goto B91;
        _ = Mysekai.PlayerAvatarPresenter.IsVisible;
        if (w0 == 0) goto B62;
        // cmp w8, #1
        if (ArmCondition.HI) goto B40;
        if (x0 == 0) goto B91;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B91;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if (w8 != 0) goto B119;
        UnresolvedCall();

    B119:
        // fcmp s0, s1
        // fcmp s0, s1
        goto B40;

    B39:

    B40:
        // fcmp s8, s15
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        if (x0 == 0) goto B91;
        _ = Mysekai.PlayerAvatarPresenter.IsVisible;
        if (w0 == 0) goto B47;
        Mysekai.NPCAvatarView.IsDitherEnable(/* … */);
        if (w0 == 0) goto B47;
        Mysekai.NPCAvatarView.GetDitherAlpha(/* … */);
        // fcmp s8, s0

    B47:
        Mysekai.NPCAvatarView.SetDitherAlpha(/* … */);
        if (x0 == 0) goto B61;
        // fcmp s8, #0.0
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B49:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B60;
        if ((w9 & (1UL << 0)) != 0) goto B120;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B54;
        goto B55;

    B120:
        if ((w9 & (1UL << 0)) != 0) goto B55;

    B54:
        UnresolvedCall();

    B55:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B49;
        if (x20 == 0) goto B87;
        UnityEngine.Renderer.set_shadowCastingMode(/* … */);
        goto B49;

    B60:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B61:
        return;

    B62:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B65;
        // cmp w8, #1
        if (ArmCondition.NE) goto B72;
        Mysekai.NPCAvatarView.GetDitherAlpha(/* … */);
        goto B72;

    B65:
        if (x0 == 0) goto B91;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B91;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();

    B69:
        if (w8 != 0) goto B122;
        UnresolvedCall();

    B122:
        // fcmp s0, s1
        // fcmp s0, s1

    B72:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;
        if (x0 == 0) goto B91;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B91;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) == 0) goto B80;
        if (w8 == 0) goto B81;

    B77:
        if ((w8 & (1UL << 0)) == 0) goto B82;

    B78:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B83;
        goto B91;

    B80:
        UnresolvedCall();
        if (w8 != 0) goto B77;

    B81:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B78;

    B82:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B91;

    B83:
        if (x0 == 0) goto B91;
        _ = Mysekai.PlayerAvatarPresenter.IsVisible;
        if ((w0 & (1UL << 0)) != 0) goto B40;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B40;
        Mysekai.NPCAvatarView.GetDitherAlpha(/* … */);
        // fcmp s0, s8
        goto B40;

    B87:
        UnresolvedCall();
        goto B90;

    B88:
        UnresolvedCall();
        goto B90;

    B89:
        UnresolvedCall();

    B90:

    B91:
        UnresolvedCall();
        goto B101;
        goto B107;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B101;
        goto B107;
        goto B107;

    B101:
        // cmp w1, #1
        if (ArmCondition.NE) goto B104;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B20;
        UnresolvedCall();

    B104:
        UnresolvedCall();
        goto B111;
        goto B107;
        goto B107;

    B107:
        // cmp w1, #1
        if (ArmCondition.NE) goto B110;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B61;
        UnresolvedCall();

    B110:
        UnresolvedCall();

    B111:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateMaterialBrightness(float brightness)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        Mysekai.NPCAvatarView.CacheMaterialsIfNeeded(/* … */);
        if (x20 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        goto B8;

    B6:
        Mysekai.MysekaiMaterialExtension.TrySetFloat(/* … */);

    B7:
        // cmp x21, x8
        if (ArmCondition.GE) goto B14;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B12:
        if (w8 != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void UpdateMaterialStencil(int stencil)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.NPCAvatarView.CacheMaterialsIfNeeded(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x21 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;
        goto B8;

    B6:
        Mysekai.MysekaiMaterialExtension.TrySetInt(/* … */);

    B7:
        // cmp x22, x8
        if (ArmCondition.GE) goto B14;

    B8:
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        goto B12;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B12:
        if (w8 != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    private void UpdateMouth()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B8:
        return;
    }

    public void UpdateMovePositionList(IList<MovePositionData> positions, bool needToOrder = true)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B4;
        Mysekai.NPCAvatarView.OrderByStartDistance(/* … */);

    B4:
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);
    }

    public void UpdateView()
    {
        Mysekai.NPCAvatarView.UpdateBlink(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarView.UpdateMouth);
    }

    public Animator get_Animator()
    {
        return Result();
    }

    public int get_CharacterUnitId()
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

    public string get_CurrentAnimationClipName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        UnityEngine.Animator.GetCurrentAnimatorClipInfo(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.AnimatorClipInfo.clip;
        if (w9 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B5:
        _ = UnityEngine.AnimatorClipInfo.clip;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Object.name;
        return Result();

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public string get_CurrentOriginalAnimationName()
    {
        return Result();
    }

    public Transform get_HipObject()
    {
        return Result();
    }

    public bool get_Initialized()
    {
        return Result();
    }

    public bool get_IsEnabledIK()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool get_IsTpsMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.PlayerAvatarPresenter.get_IsVisible);

    B5:
        UnresolvedCall();
    }

    public bool get_IsWaitMoveIK()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public IReadOnlyList<MovePositionData> get_MovePositionList()
    {
        return Result();
    }

    public float get_MoveSpeed()
    {
        return Result();
    }

    public NavMeshAgent get_NavMeshAgent()
    {
        return Result();
    }

    public NPCAvatarView get_NpcAvatarView()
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

    public MysekaiNetworkTransformView get_TransformView()
    {
        return Result();
    }

    public MysekaiUniqueID get_UniqueId()
    {
        return Result();
    }

    private CancellationToken get__ct()
    {
        if (x0 == 0) goto B5;
        TailCall(System.Threading.CancellationTokenSource.get_Token);

    B5:
        UnresolvedCall();
    }

    private void set_CharacterUnitId(int value)
    {
        return;
    }

    private void set_Initialized(bool value)
    {
        return;
    }

    private void set_MoveSpeed(float value)
    {
        return;
    }

    // Generated implementations without a unique parent method: 4.
}
