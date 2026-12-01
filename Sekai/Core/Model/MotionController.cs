// Sekai.Core.Model.MotionController
namespace Sekai.Core.Model;

class MotionController
{
    static MotionController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B9;
        if (w8 == 0) goto B8;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B8;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B8;
        UnresolvedCall();
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B8;
        UnresolvedCall();
        TailCall(Unresolved);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public MotionController()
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.MonoBehaviour>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    private void ChangeBlinkDisableFlagImpl(MotionController.BLINK_DISABLE_BIT_FLAG type, bool flag)
    {
        // cmp w2, #0
        if (w10 != 0) goto B6;
        // cmp w10, #1
        // ccmp w8, #0, #4, eq
        // ccmp w9, #0, #0, ne
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        TailCall(Sekai.Core.Model.MotionController.SetupAutoBlinkInterval);
    }

    public MotionController.ChangeMotionResult ChangeMotion(MotionController.PLAYABLE_LAYER layer, string bundleName, string motionName, float fadeTime = 0, float startTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #3
        if (ArmCondition.NE) goto B5;
        if (w8 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        goto B38;

    B5:
        System.String.Concat(/* … */);
        if (x0 == 0) goto B39;
        CP.PlayableAnimator.ExistsAnimation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        Core.Model.MotionController.LoadMotionClip(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B11:
        goto B38;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B13:
        if (x0 == 0) goto B39;
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);

    B15:
        if (x0 == 0) goto B39;
        CP.PlayableAnimator.ChangeAnimation(/* … */);
        if (x0 == 0) goto B39;
        CP.PlayableAnimator.PlayableBlender.Update(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        // cmp w21, #3
        if (ArmCondition.NE) goto B36;
        if (x0 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w10 != 0) goto B26;
        // cmp w10, #1
        if (ArmCondition.NE) goto B26;
        if (w9 == 0) goto B26;
        if (w8 != 0) goto B26;
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnityEngine.Random.Range(/* … */);

    B26:
        if (x23 == 0) goto B39;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B32;
        goto B35;

    B32:
        // fcmp s0, s1
        if (ArmCondition.NE) goto B34;
        if (w8 == 0) goto B36;

    B34:

    B35:

    B36:
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B38:
        return Result();

    B39:
        UnresolvedCall();
    }

    public void ChangeMotion(MotionController.PLAYABLE_LAYER layer, string bundleName, string motionName, string loopMotionName, float fadeTime = 0, float startTime = 0)
    {
        Core.Model.MotionController.SetLoopMotion(/* … */);
        Core.Model.MotionController.ChangeMotion(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B2;
        TailCall(Sekai.Core.Model.MotionController.ChangeMotion);

    B2:
        return;
    }

    public void ClearBlinkDisableFaceList()
    {
        UnresolvedCall();
        if (w9 == 0) goto B5;

    B1:
        return;

    B5:
        // cmp w9, #1
        // ccmp w8, #1, #0, eq
        if (ArmCondition.NE) goto B1;
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnityEngine.Random.Range(/* … */);
        return;
    }

    private void ClearMoveEye()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        if (x0 == 0) goto B13;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void CreateMotion(MotionController.PLAYABLE_LAYER layer, string bundleName, string motionName, bool isAddMixer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        Core.Model.MotionController.LoadMotionClip(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B14:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B8:
        System.String.Concat(/* … */);
        if (x0 == 0) goto B10;
        TailCall(CP.PlayableAnimator.RegisterAnimationClip);

    B10:
        UnresolvedCall();
    }

    public void DisableEyeballControl()
    {
        if (w8 == 0) goto B2;
        Core.Model.MotionController.GetCurrentEyePosition(/* … */);

    B2:
        return;
    }

    public void EnableEyeballControl()
    {
        if (w8 == 0) goto B2;
        return;

    B2:
        Core.Model.MotionController.GetCurrentEyePosition(/* … */);
        return;
    }

    private Vector2 GetCurrentEyePosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.SkinnedMeshRenderer.GetBlendShapeWeight(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.SkinnedMeshRenderer.GetBlendShapeWeight(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.SkinnedMeshRenderer.GetBlendShapeWeight(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.SkinnedMeshRenderer.GetBlendShapeWeight(/* … */);
        return Result();

    B11:
        UnresolvedCall();
    }

    public string GetCurrentMotionBundleName(MotionController.PLAYABLE_LAYER layer)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public string GetCurrentMotionName(MotionController.PLAYABLE_LAYER layer)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.PlayableAnimator.GetCurrentAnimationName);

    B5:
        UnresolvedCall();
    }

    public float GetLayerWeight(MotionController.PLAYABLE_LAYER layer)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.PlayableAnimator.GetLayerWeight);

    B5:
        UnresolvedCall();
    }

    public bool IsEyeballControlFace(string animationName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains);

    B4:
        return Result();
    }

    private void LateUpdate()
    {
        Core.Model.MotionController.UpdateLipSync(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (w8 == 0) goto B4;

    B3:
        Core.Model.MotionController.UpdateBlink(/* … */);
        TailCall(Sekai.Core.Model.MotionController.UpdateMoveEye);

    B4:
        if (w8 != 0) goto B3;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s2, s0
        if (ArmCondition.PL) goto B3;
        Core.Model.MotionController.PlayBlinkImpl(/* … */);
        Core.Model.MotionController.UpdateBlink(/* … */);
        TailCall(Sekai.Core.Model.MotionController.UpdateMoveEye);
    }

    private AnimationClip LoadMotionClip(string bundleName, string motionName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B10;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B8:
        if (x20 == 0) goto B12;
        UnresolvedCall();
        CallIndirect(x8);
        return Result();

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        AssetManager.DisposeImmediate(/* … */);
        return Result();

    B12:
        UnresolvedCall();
    }

    public void MoveEye(Vector2 late)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;

    B2:
        return;
    }

    private void OnDestroy()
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
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B15;
        if (x0 == 0) goto B18;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Keys;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary.KeyCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        AssetManager.DisposeImmediate(/* … */);
        goto B6;

    B14:
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B22;
        goto B22;
        goto B22;
        goto B22;

    B22:
        // cmp w1, #1
        if (ArmCondition.NE) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.KeyCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnFinishBlink()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        CP.PlayableAnimator.ChangeAnimationOff(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        goto B11;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B8:
        // cmn w1, #1
        if (ArmCondition.EQ) goto B11;
        if (x0 == 0) goto B21;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);

    B11:

    B23:
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        if (w8 == 0) goto B27;

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B15:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        Core.Model.MotionController.ChangeMotion(/* … */);

    B26:
        return;

    B27:
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnityEngine.Random.Range(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B25;

    B21:
        UnresolvedCall();
    }

    private void OnFinishMotion(MotionController.PLAYABLE_LAYER layer, string motionName, int loopCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #5
        if (ArmCondition.NE) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;

    B5:
        return;

    B6:
        if (x0 == 0) goto B28;
        CP.PlayableAnimator.GetCurrentAnimationClip(/* … */);
        if (x0 == 0) goto B28;
        _ = UnityEngine.Motion.isLooping;
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B28;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B28;
        CP.PlayableAnimator.ExistsAnimation(/* … */);
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B28;
        CP.PlayableAnimator.ChangeAnimation(/* … */);
        if (x0 == 0) goto B28;
        CP.PlayableAnimator.PlayableBlender.Update(/* … */);
        return;

    B16:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B24;
        if ((w8 & (1UL << 0)) == 0) goto B25;

    B18:
        if (w8 == 0) goto B26;

    B19:
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        CP.LogUtility.LogError(/* … */);
        return;

    B24:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B28:
        UnresolvedCall();
    }

    public void PlayBlink()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (w8 != 0) goto B3;
        if (w8 == 0) goto B4;

    B3:
        return;

    B4:
        TailCall(Sekai.Core.Model.MotionController.PlayBlinkImpl);
    }

    private void PlayBlinkImpl()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;

    B3:
        return;

    B4:
        if (x20 == 0) goto B16;
        if (x0 == 0) goto B20;
        CP.PlayableAnimator.GetCurrentAnimationName(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B16;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        if (x0 == 0) goto B20;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        UnityEngine.Mesh.GetBlendShapeIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B3;
        if (x8 == 0) goto B20;

    B16:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B20;
        CP.PlayableAnimator.ChangeAnimation(/* … */);
        if (x0 == 0) goto B20;
        CP.PlayableAnimator.PlayableBlender.Update(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    public void SetBlinkDisableFaceList(List<string> list)
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x1 == 0) goto B18;
        UnresolvedCall();
        if (x0 == 0) goto B13;
        CP.PlayableAnimator.GetCurrentAnimationName(/* … */);
        if (x20 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w10 == 0) goto B21;

    B12:
        return;

    B18:
        UnresolvedCall();
        if (w9 != 0) goto B12;
        // cmp w9, #1
        if (ArmCondition.NE) goto B12;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B11;
        goto B12;

    B21:
        // cmp w10, #1
        if (ArmCondition.NE) goto B12;
        if (w9 == 0) goto B12;
        if (w8 != 0) goto B12;

    B11:
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnityEngine.Random.Range(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    public void SetEyeballControlFaceList(List<string> list)
    {
        TailCall(Unresolved);
    }

    public void SetLayerMask(MotionController.PLAYABLE_LAYER layer, AvatarMask mask)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.PlayableAnimator.SetLayerMask);

    B5:
        UnresolvedCall();
    }

    public void SetLayerWeight(MotionController.PLAYABLE_LAYER layer, float weight)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.PlayableAnimator.SetLayerWeight);

    B5:
        UnresolvedCall();
    }

    public void SetLipSync(CriAtomExOutputAnalyzer analyzer)
    {
        TailCall(Unresolved);
    }

    public bool SetLoopMotion(MotionController.PLAYABLE_LAYER layer, string bundleName, string motionName, float fadeTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.Concat(/* … */);
        if (x0 == 0) goto B15;
        CP.PlayableAnimator.ExistsAnimation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        Core.Model.MotionController.LoadMotionClip(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return Result();

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        if (x0 == 0) goto B15;
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);

    B13:
        if (x0 == 0) goto B15;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return Result();

    B15:
        UnresolvedCall();
    }

    public void SetSpeed(MotionController.PLAYABLE_LAYER layer, float speed)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.PlayableAnimator.SetSpeed);

    B5:
        UnresolvedCall();
    }

    public void Setup()
    {
        Core.Model.MotionController.Setup(/* … */);
        return;
    }

    public void Setup(in MotionController.SetupDescription desc)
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
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B22;

    B5:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B35;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B38;
        UnresolvedCall();

    B38:
        System.Enum.GetNames(/* … */);
        if (x0 == 0) goto B35;
        if (x23 == 0) goto B35;
        CP.PlayableAnimator.Initialize(/* … */);
        if (x0 == 0) goto B35;
        CP.PlayableAnimator.FinalizeSetup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B35;
        CP.PlayableAnimator.RegisterAnimationFinishCallBack(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B35;
        CP.PlayableAnimator.RegisterAnimationFinishCallBack(/* … */);
        Core.Model.MotionController.SetupBreath(/* … */);
        Core.Model.MotionController.SetupLipSync(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.NE) goto B42;

    B41:
        Core.Model.MotionController.SetupFaceSkinnedMeshRenderer(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B42;
        Core.Model.MotionController.SetupBlink(/* … */);

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B20:
        return;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B22:
        if (x0 == 0) goto B35;
        CP.PlayableAnimator.FinalizeSetup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B45;
        // cmp w8, #1
        if (ArmCondition.NE) goto B50;

    B45:
        Core.Model.MotionController.SetupFaceSkinnedMeshRenderer(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B50;
        // cmp w8, #1
        if (ArmCondition.NE) goto B49;
        // cmp w8, w1
        if (ArmCondition.EQ) goto B50;
        if (w1 == 0) goto B50;
        if (w8 != 0) goto B50;
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnityEngine.Random.Range(/* … */);
        goto B50;

    B49:
        Core.Model.MotionController.SetupBlink(/* … */);

    B50:
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B34:
        Core.Model.MotionController.SetupEyeMove(/* … */);
        return;

    B35:
        UnresolvedCall();
    }

    private void SetupAutoBlinkInterval()
    {
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnityEngine.Random.Range(/* … */);
        return;
    }

    private void SetupBlink(bool isAutoBlinkEnable)
    {
        // Generated implementations: 1, 8 bytes total.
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
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B14;
        CP.PlayableAnimator.RegisterAnimationFinishCallBack(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.AnimationClip>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        AssetBundleNames.GetModel3DCommonMotionBundleName(/* … */);
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B14;
        _ = UnityEngine.Object.name;
        if (x22 == 0) goto B14;
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);
        // cmp w8, w20
        if (ArmCondition.EQ) goto B12;
        if (w20 == 0) goto B12;
        if (w8 == 0) goto B13;

    B12:
        return;

    B13:
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnityEngine.Random.Range(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void SetupBreath()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleNames.GetModel3DCommonMotionBundleName(/* … */);
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.Object.name;
        if (x21 == 0) goto B11;
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);
        _ = UnityEngine.Object.name;
        if (x19 == 0) goto B11;
        CP.PlayableAnimator.ChangeAnimation(/* … */);
        if (x0 == 0) goto B11;
        TailCall(CP.PlayableAnimator.PlayableBlender.Update);

    B11:
        UnresolvedCall();
    }

    private void SetupEyeMove()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B6:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x22 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B16;

    B11:
        if (x0 == 0) goto B18;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (x0 == 0) goto B18;
        UnityEngine.Mesh.GetBlendShapeIndex(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B17;
        if (x8 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B11;

    B16:

    B17:
        return;

    B18:
        UnresolvedCall();
    }

    private void SetupFaceSkinnedMeshRenderer(GameObject objCharacterModelTop)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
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
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B8:
        if (x8 == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B10:
        if (w8 == 0) goto B35;

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        goto B46;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B8;

    B17:
        if (x20 == 0) goto B55;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B55;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B37;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B38;

    B21:
        if (x20 == 0) goto B55;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;
        if (x8 == 0) goto B51;
        if ((w8 & (1UL << 0)) == 0) goto B52;

    B27:
        if (w8 == 0) goto B53;

    B28:
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        CP.LogUtility.LogError(/* … */);
        return;

    B33:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B21;

    B38:
        if (x8 == 0) goto B47;
        if ((w8 & (1UL << 0)) == 0) goto B48;

    B40:
        if (w8 == 0) goto B49;

    B41:
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:

    B46:
        TailCall(CP.LogUtility.LogError);

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B40;

    B48:
        UnresolvedCall();
        if (w8 != 0) goto B41;

    B49:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B51:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B52:
        UnresolvedCall();
        if (w8 != 0) goto B28;

    B53:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B55:
        UnresolvedCall();
    }

    private void SetupLipSync()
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
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        AssetBundleNames.GetModel3DCommonMotionBundleName(/* … */);
        if (w9 != 0) goto B36;
        UnresolvedCall();

    B36:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        AssetBundleNames.GetModel3DCommonMotionBundleName(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        AssetBundleNames.GetModel3DCommonMotionBundleName(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        AssetBundleNames.GetModel3DCommonMotionBundleName(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        AssetBundleNames.GetModel3DCommonMotionBundleName(/* … */);
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x20 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B32;
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B32;
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B32;
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B32;
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B32;
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B32;
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);
        return;

    B32:
        UnresolvedCall();
    }

    private void UpdateAutoBlink()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (w8 != 0) goto B6;
        if (w8 != 0) goto B6;
        _ = UnityEngine.Time.realtimeSinceStartup;
        // fcmp s2, s0
        if (ArmCondition.PL) goto B6;
        TailCall(Sekai.Core.Model.MotionController.PlayBlinkImpl);

    B6:
        return;
    }

    private void UpdateBlink()
    {
        // Generated implementations: 1, 324 bytes total.
        // cmp w8, #2
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        _ = UnityEngine.Time.deltaTime;
        TailCall(Sekai.Core.Model.MotionController.<UpdateBlink>g__UpdateFacialControll|98_0);

    B12:
        _ = UnityEngine.Time.deltaTime;
        Core.Model.MotionController.<UpdateBlink>g__UpdateFacialControll|98_0(/* … */);
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B5;

    B4:
        return;

    B5:
        TailCall(Sekai.Core.Model.MotionController.OnFinishBlink);
    }

    private void UpdateBlinkDisableFlagByMotion(MotionController.PLAYABLE_LAYER layer, string animationName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w21, #3
        if (ArmCondition.NE) goto B5;
        if (x0 == 0) goto B5;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w10 == 0) goto B10;

    B5:
        return;

    B10:
        // cmp w10, #1
        if (ArmCondition.NE) goto B5;
        if (w9 == 0) goto B5;
        if (w8 != 0) goto B5;
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnityEngine.Random.Range(/* … */);
        return;
    }

    private void UpdateEyeMoveSettingByMotion(MotionController.PLAYABLE_LAYER layer, string animationName)
    {
        // cmp w1, #3
        if (ArmCondition.NE) goto B11;
        if (x20 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B7;
        goto B10;

    B7:
        // fcmp s0, s1
        if (ArmCondition.NE) goto B9;
        if (w8 == 0) goto B11;

    B9:

    B10:

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateLipSync()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        CriWare.CriAtomExOutputAnalyzer.GetRms(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B58;

    B4:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B6:
        if ((w9 & (1UL << 0)) == 0) goto B4;

    B58:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.LE) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if (x0 == 0) goto B57;
        goto B51;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B60;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B60:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.LE) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B26;
        if (x0 == 0) goto B57;
        goto B50;

    B26:
        if ((w9 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B62:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.LE) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B37;
        if (x0 == 0) goto B57;
        goto B50;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B41;
        goto B42;

    B64:
        if ((w9 & (1UL << 0)) != 0) goto B42;

    B41:
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        // fcmp s8, s0
        if (ArmCondition.LE) goto B48;
        if ((w8 & (1UL << 0)) == 0) goto B48;
        if (x0 == 0) goto B57;
        goto B50;

    B48:
        if (x0 == 0) goto B57;

    B50:

    B51:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B57;
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B57;
        CP.PlayableAnimator.ChangeAnimation(/* … */);
        if (x0 == 0) goto B57;
        CP.PlayableAnimator.PlayableBlender.Update(/* … */);
        if (x8 == 0) goto B56;
        CallIndirect(x9);

    B56:
        return;

    B57:
        UnresolvedCall();
    }

    private void UpdateMoveEye()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B61;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B61;
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B62;
        // cmp w8, #1
        if (ArmCondition.NE) goto B61;
        Core.Model.MotionController.GetCurrentEyePosition(/* … */);
        // fcmp s9, s8
        // fcmp s9, #0.0
        TailCall(Sekai.Core.Model.MotionController.WriteEyeBlendShape);

    B3:
        if (x20 == 0) goto B42;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B8;
        if ((w8 & (1UL << 0)) == 0) goto B65;

    B57:
        if (x20 == 0) goto B42;

    B47:
        if ((w8 & (1UL << 0)) == 0) goto B49;
        if (w8 == 0) goto B50;

    B48:
        if ((w8 & (1UL << 0)) == 0) goto B63;

    B58:
        // fcmp s1, s2
        if (ArmCondition.PL) goto B26;
        // fcmp s8, #0.0
        if (ArmCondition.GT) goto B66;

    B60:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B67;

    B61:
        return;

    B62:
        return;

    B8:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B46;
        if ((w8 & (1UL << 0)) != 0) goto B57;
        goto B65;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B48;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B58;

    B63:
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B60;
        goto B66;

    B46:
        if ((w8 & (1UL << 0)) != 0) goto B57;

    B65:
        UnresolvedCall();
        if (x20 != 0) goto B47;

    B42:
        UnresolvedCall();

    B26:
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B60;

    B66:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, #0.0
        // fcmp s0, s2
        // fcmp s0, #0.0
        // cmp w8, #1
        if (ArmCondition.NE) goto B61;

    B67:
        TailCall(Sekai.Core.Model.MotionController.WriteEyeBlendShape);
    }

    private void WriteEyeBlendShape(Vector2 eyeMove)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        // fcmp s9, #0.0
        if (ArmCondition.LE) goto B13;
        if (x0 == 0) goto B20;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.GT) goto B16;

    B10:
        if (x0 == 0) goto B20;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        if (x0 == 0) goto B20;
        goto B19;

    B13:
        if (x0 == 0) goto B20;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B10;

    B16:
        if (x0 == 0) goto B20;
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        if (x0 == 0) goto B20;

    B19:
        UnityEngine.SkinnedMeshRenderer.SetBlendShapeWeight(/* … */);
        return;

    B20:
        UnresolvedCall();
    }

    public bool get_AutoBlinkEnabled()
    {
        return Result();
    }

    public Dictionary<string, MotionController.BlinkFacialControllSetting> get_BlinkFacialControllSettingList()
    {
        return Result();
    }

    public Dictionary<string, int> get_EyeBlendShapeIndex()
    {
        return Result();
    }

    public bool get_EyeMoveEnabled()
    {
        return Result();
    }

    public bool get_IsBlinkDisableFlag()
    {
        // cmp w8, #0
        return Result();
    }

    private bool get_IsBlinkPlaying()
    {
        // cmp w8, #0
        return Result();
    }

    public Action get_OnUpdateLipSync()
    {
        return Result();
    }

    public void set_AutoBlinkEnabled(bool value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B9;
        // cmp w8, w1
        if (ArmCondition.EQ) goto B8;
        if (w1 == 0) goto B8;
        if (w8 == 0) goto B10;

    B8:
        return;

    B9:
        return;

    B10:
        _ = UnityEngine.Time.realtimeSinceStartup;
        UnityEngine.Random.Range(/* … */);
        return;
    }

    public void set_BlinkFacialControllSettingList(Dictionary<string, MotionController.BlinkFacialControllSetting> value)
    {
        TailCall(Unresolved);
    }

    private void set_EyeBlendShapeIndex(Dictionary<string, int> value)
    {
        TailCall(Unresolved);
    }

    public void set_EyeMoveEnabled(bool value)
    {
        // cmp w8, w1
        if (ArmCondition.EQ) goto B2;
        if ((w1 & (1UL << 0)) == 0) goto B4;

    B2:
        return;

    B4:
        TailCall(Sekai.Core.Model.MotionController.ClearMoveEye);
    }

    public void set_OnUpdateLipSync(Action value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 2.
}
