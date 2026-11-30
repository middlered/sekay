// Sekai.Live2D.Live2DModel
namespace Sekai.Live2D;

class Live2DModel
{
    public Live2DModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B5;
        if (w8 == 0) goto B6;
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
    }

    public virtual void BuildModelComponent()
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

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B85;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B85;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B85;
        Live2D.Cubism.Rendering.CubismRenderController.set_SortingMode(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B85;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (x0 == 0) goto B85;
        _ = Live2D.Cubism.Core.CubismModel.Parameters;
        Live2D.Cubism.Core.ArrayExtensionMethods.FindById(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;

    B10:
        if (w8 == 0) goto B16;

    B11:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B24;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B14:
        if (x0 == 0) goto B85;
        _ = Live2D.Cubism.Core.CubismModel.Parameters;
        Live2D.Cubism.Core.ArrayExtensionMethods.FindById(/* … */);
        if (w8 != 0) goto B11;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B24;

    B17:
        if (x20 == 0) goto B85;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B22;
        goto B24;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B24;

    B22:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B85;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B24:
        if (x0 == 0) goto B85;
        _ = Live2D.Cubism.Core.CubismModel.Parameters;
        Live2D.Cubism.Core.ArrayExtensionMethods.FindById(/* … */);
        if (w8 == 0) goto B30;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B31;

    B27:
        if (w8 == 0) goto B33;

    B28:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B34;
        goto B41;

    B30:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B27;

    B31:
        if (x0 == 0) goto B85;
        _ = Live2D.Cubism.Core.CubismModel.Parameters;
        Live2D.Cubism.Core.ArrayExtensionMethods.FindById(/* … */);
        if (w8 != 0) goto B28;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B41;

    B34:
        if (x20 == 0) goto B85;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B38;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B39;
        goto B41;

    B38:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B41;

    B39:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B85;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B41:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B85;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B85;
        Live2D.Live2DEyeBlinkController.Sleep(/* … */);
        if (x0 == 0) goto B85;
        _ = Live2D.Cubism.Core.CubismModel.Parameters;
        Live2D.Cubism.Core.ArrayExtensionMethods.FindById(/* … */);
        if (w8 == 0) goto B54;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B55;

    B51:
        if (w8 == 0) goto B57;

    B52:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B58;
        goto B61;

    B54:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B51;

    B55:
        if (x0 == 0) goto B85;
        _ = Live2D.Cubism.Core.CubismModel.Parameters;
        Live2D.Cubism.Core.ArrayExtensionMethods.FindById(/* … */);
        if (w8 != 0) goto B52;

    B57:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B61;

    B58:
        if (x20 == 0) goto B85;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B85;
        UnityEngine.GameObject.AddComponent<object>(/* … */);

    B61:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();

    B63:
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x22 == 0) goto B85;
        if ((w8 & (1UL << 0)) == 0) goto B70;
        if (w8 == 0) goto B71;

    B68:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B72;
        goto B74;

    B70:
        UnresolvedCall();
        if (w8 != 0) goto B68;

    B71:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B74;

    B72:
        UnresolvedCall();
        if (x8 == 0) goto B85;

    B74:
        if (x0 == 0) goto B85;
        _ = Live2D.Cubism.Core.CubismModel.Parameters;
        Live2D.Cubism.Core.ArrayExtensionMethods.FindById(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B80;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B81;

    B77:
        if (w8 == 0) goto B83;

    B78:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B84;

    B79:
        return;

    B80:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B77;

    B81:
        if (x0 == 0) goto B85;
        _ = Live2D.Cubism.Core.CubismModel.Parameters;
        Live2D.Cubism.Core.ArrayExtensionMethods.FindById(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B78;

    B83:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B79;

    B84:
        UnityEngine.Random.Range(/* … */);
        return;

    B85:
        UnresolvedCall();
    }

    public virtual void ChangeArm(string motionName)
    {
        Live2D.Live2DModel.GetBlendInTime(/* … */);
        if (x20 == 0) goto B2;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B2:
        UnresolvedCall();
    }

    public virtual void ChangeArm(string motionName, PlayableAnimatorLoopType loopType)
    {
        Live2D.Live2DModel.GetBlendInTime(/* … */);
        if (x21 == 0) goto B2;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B2:
        UnresolvedCall();
    }

    public virtual void ChangeArm(string motionName, float blendTime)
    {
        if (x0 == 0) goto B2;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B2:
        UnresolvedCall();
    }

    public virtual void ChangeArm(string motionName, float blendTime, PlayableAnimatorLoopType loopType)
    {
        if (x0 == 0) goto B2;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B2:
        UnresolvedCall();
    }

    public virtual void ChangeFacial(string motionName)
    {
        Live2D.Live2DModel.GetBlendInTime(/* … */);
        if (x20 == 0) goto B2;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B2:
        UnresolvedCall();
    }

    public virtual void ChangeFacial(string motionName, PlayableAnimatorLoopType loopType)
    {
        Live2D.Live2DModel.GetBlendInTime(/* … */);
        if (x21 == 0) goto B2;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B2:
        UnresolvedCall();
    }

    public virtual void ChangeFacial(string motionName, float blendTime)
    {
        if (x0 == 0) goto B2;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B2:
        UnresolvedCall();
    }

    public virtual void ChangeFacial(string motionName, float blendTime, PlayableAnimatorLoopType loopType)
    {
        if (x0 == 0) goto B2;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B2:
        UnresolvedCall();
    }

    public virtual void ChangeFacialForce(string motionName)
    {
        if (x0 == 0) goto B2;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B2:
        UnresolvedCall();
    }

    public virtual void ChangeMotion(string motionName)
    {
        if (x0 == 0) goto B8;
        CP.PlayableAnimator.GetCurrentAnimationName(/* … */);
        Live2D.Live2DModel.GetBlendInTime(/* … */);
        Live2D.Live2DModel.GetBlendOutTime(/* … */);
        if (x21 == 0) goto B8;
        CP.PlayableAnimator.ChangeAnimation(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Live2D.Live2DEyeBlinkController.Sleep);

    B8:
        UnresolvedCall();
    }

    public virtual void ChangeMotion(string motionName, PlayableAnimatorLoopType loopType)
    {
        Live2D.Live2DModel.GetBlendInTime(/* … */);
        if (x22 == 0) goto B7;
        CP.PlayableAnimator.ChangeAnimation(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.Live2D.Live2DEyeBlinkController.Sleep);

    B7:
        UnresolvedCall();
    }

    public virtual void ChangeMotion(string motionName, float blendTime)
    {
        if (x0 == 0) goto B7;
        CP.PlayableAnimator.ChangeAnimation(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.Live2D.Live2DEyeBlinkController.Sleep);

    B7:
        UnresolvedCall();
    }

    public virtual void ChangeMotion(string motionName, float blendTime, PlayableAnimatorLoopType loopType)
    {
        if (x0 == 0) goto B7;
        CP.PlayableAnimator.ChangeAnimation(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.Live2D.Live2DEyeBlinkController.Sleep);

    B7:
        UnresolvedCall();
    }

    public void Destroy(bool immediate = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B3:
        if (w8 == 0) goto B11;

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B14;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B8:
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B21;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B4;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B12:
        if (x0 == 0) goto B21;
        CallIndirect(x9);

    B14:
        _ = UnityEngine.Component.gameObject;
        if (w19 == 0) goto B17;
        if (w8 == 0) goto B19;
        TailCall(UnityEngine.Object.DestroyImmediate);

    B17:
        if (w8 == 0) goto B20;
        TailCall(UnityEngine.Object.Destroy);

    B19:
        UnresolvedCall();
        TailCall(UnityEngine.Object.DestroyImmediate);

    B20:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B21:
        UnresolvedCall();
    }

    public virtual bool ExistsMotion(string motionName)
    {
        if (x0 == 0) goto B2;
        TailCall(CP.PlayableAnimator.ExistsAnimation);

    B2:
        UnresolvedCall();
    }

    protected float GetBlendInTime(string motionName, float baseTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    protected float GetBlendOutTime(string motionName, float baseTime)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public virtual void Initialize(CubismModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailJumpIndirect(x2);
    }

    protected virtual void LateUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        Live2D.Live2DVoice.UpdateParam(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        // fcmp s0, s2
        if (x20 == 0) goto B11;
        UnresolvedCall();
        return;

    B11:
        UnresolvedCall();
    }

    protected void OnDestroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    protected virtual void OnFinishMotion(string motionName, int loopCount)
    {
        if (x0 == 0) goto B8;
        CP.PlayableAnimator.GetCurrentAnimationClip(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Motion.isLooping;
        if ((w0 & (1UL << 0)) == 0) goto B10;
        return;

    B10:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Live2D.Live2DEyeBlinkController.WakeUp);

    B8:
        UnresolvedCall();
    }

    protected virtual void OnLive2DInvokeUserData(string parameter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B20;
        System.String.Split(/* … */);
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (w8 == 0) goto B21;
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w8 == 0) goto B11;

    B7:
        return;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnityEngine.Debug.LogError(/* … */);
        goto B7;

    B11:
        // cmp w8, #3
        if (ArmCondition.GT) goto B15;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Debug.LogError(/* … */);

    B15:
        // tst x8, #0xfffffffe
        if (ArmCondition.EQ) goto B22;
        System.Single.TryParse(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B23;
        System.Single.TryParse(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B24;
        System.Single.TryParse(/* … */);
        if (x0 == 0) goto B25;
        Live2D.Live2DEyeBlinkController.PlayCommand(/* … */);
        goto B7;

    B20:
        UnresolvedCall();
        goto B43;

    B21:
        UnresolvedCall();
        goto B43;

    B22:
        UnresolvedCall();
        goto B43;

    B23:
        UnresolvedCall();
        goto B43;

    B24:
        UnresolvedCall();
        goto B43;

    B25:
        UnresolvedCall();
        goto B43;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CP.LogUtility.LogException(/* … */);
        return;

    B42:
        UnresolvedCall();
        UnresolvedCall();

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnValidate()
    {
        return;
    }

    public void RegisterMotion(Live2DModelLoader modelLoader, Live2DMotionLoader motionLoader, Live2DModel.MotionLayer layer, string motionName)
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
        if (x0 == 0) goto B40;
        CP.PlayableAnimator.ExistsAnimation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B33;
        System.String.Concat(/* … */);
        System.String.Concat(/* … */);
        if (x25 == 0) goto B40;
        if (x0 == 0) goto B40;
        AssetBundleLoader.ExistsAsset(/* … */);
        if (w0 == 0) goto B10;
        if (x24 == 0) goto B40;
        UnresolvedCall();
        CallIndirect(x8);
        if (x25 == 0) goto B40;
        UnresolvedCall();
        CallIndirect(x8);

    B10:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B15;

    B12:
        if (x0 != 0) goto B30;
        goto B40;

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B12;

    B15:
        if (x21 == 0) goto B40;
        if (x24 == 0) goto B40;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B28;

    B19:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B36;
        if ((w8 & (1UL << 0)) == 0) goto B37;

    B21:
        if (w8 == 0) goto B38;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        TailCall(CP.LogUtility.LogError);

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B19;

    B28:
        if (x21 == 0) goto B40;
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B40;

    B30:
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);
        if (x24 == 0) goto B40;
        _ = UnityEngine.Object.name;
        if (x20 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;

    B33:
        return;

    B34:
        _ = UnityEngine.Object.name;
        if (x19 == 0) goto B40;
        TailCall(System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add);

    B36:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B37:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B38:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;

    B40:
        UnresolvedCall();
    }

    public virtual void RemoveArm(float blendTime)
    {
        if (x0 == 0) goto B2;
        TailCall(CP.PlayableAnimator.ChangeAnimationOff);

    B2:
        UnresolvedCall();
    }

    public virtual void RemoveFacial(float blendTime)
    {
        if (x0 == 0) goto B2;
        TailCall(CP.PlayableAnimator.ChangeAnimationOff);

    B2:
        UnresolvedCall();
    }

    public void SetBreathCycle(float second)
    {
        return;
    }

    public void SetBreathInfluence(float k)
    {
        return;
    }

    public virtual void SetRenderStudioReference(Live2DRenderStudio renderStudio)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B4:
        if (x20 == 0) goto B8;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public virtual void SetupAdditionalMotion(Live2DMotionLoader motionLoader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B144;
        goto B191;

    B189:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B190:

    B191:
        if ((w8 & (1UL << 0)) == 0) goto B195;
        if (w8 == 0) goto B196;

    B193:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B197;
        goto B144;

    B195:
        UnresolvedCall();
        if (w8 != 0) goto B193;

    B196:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B144;

    B197:
        if (x23 == 0) goto B144;
        if (x8 == 0) goto B144;
        // cmp w28, w8
        if (ArmCondition.GE) goto B262;
        if ((w8 & (1UL << 0)) == 0) goto B204;
        if (w8 == 0) goto B205;

    B202:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B206;
        goto B144;

    B204:
        UnresolvedCall();
        if (w8 != 0) goto B202;

    B205:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B144;

    B206:
        if (x8 == 0) goto B144;
        if (x8 == 0) goto B144;
        // cmp w28, w9
        if (ArmCondition.HS) goto B314;
        if (x8 == 0) goto B144;
        if (x22 == 0) goto B144;
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B214;
        if (w8 == 0) goto B215;

    B212:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B216;
        goto B144;

    B214:
        UnresolvedCall();
        if (w8 != 0) goto B212;

    B215:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B144;

    B216:
        if (x8 == 0) goto B144;
        if (x8 == 0) goto B144;
        // cmp w28, w9
        if (ArmCondition.HS) goto B314;
        if (x8 == 0) goto B144;
        if (x0 == 0) goto B144;
        _ = UnityEngine.Object.name;
        if (x22 == 0) goto B144;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B225;
        if ((w8 & (1UL << 0)) == 0) goto B229;
        if (w8 == 0) goto B230;

    B223:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B231;
        goto B144;

    B225:
        if ((w8 & (1UL << 0)) == 0) goto B238;
        if (w8 == 0) goto B239;

    B227:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B240;
        goto B144;

    B229:
        UnresolvedCall();
        if (w8 != 0) goto B223;

    B230:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B144;

    B231:
        if (x8 == 0) goto B144;
        if (x8 == 0) goto B144;
        // cmp w28, w9
        if (ArmCondition.HS) goto B314;
        if (x8 == 0) goto B144;
        if (x0 == 0) goto B144;
        _ = UnityEngine.Object.name;
        if ((w8 & (1UL << 0)) == 0) goto B247;
        if (w8 == 0) goto B248;

    B236:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B249;
        goto B144;

    B238:
        UnresolvedCall();
        if (w8 != 0) goto B227;

    B239:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B144;

    B240:
        if (x8 == 0) goto B144;
        if (x8 == 0) goto B144;
        // cmp w28, w9
        if (ArmCondition.HS) goto B314;
        if (x8 == 0) goto B144;
        if (x0 == 0) goto B144;
        _ = UnityEngine.Object.name;
        if ((w8 & (1UL << 0)) == 0) goto B254;
        if (w8 == 0) goto B255;

    B245:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B256;
        goto B144;

    B247:
        UnresolvedCall();
        if (w8 != 0) goto B236;

    B248:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B144;

    B249:
        if (x8 == 0) goto B144;
        if (x8 == 0) goto B144;
        // cmp w28, w9
        if (ArmCondition.HS) goto B314;
        if (x8 == 0) goto B144;
        if (x22 != 0) goto B189;
        goto B144;

    B254:
        UnresolvedCall();
        if (w8 != 0) goto B245;

    B255:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B144;

    B256:
        if (x8 == 0) goto B144;
        if (x8 == 0) goto B144;
        // cmp w28, w9
        if (ArmCondition.HS) goto B314;
        if (x8 == 0) goto B144;
        if (x22 == 0) goto B144;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B190;

    B262:
        goto B264;

    B263:

    B264:
        if ((w8 & (1UL << 0)) == 0) goto B268;
        if (w8 == 0) goto B269;

    B266:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B270;
        goto B144;

    B268:
        UnresolvedCall();
        if (w8 != 0) goto B266;

    B269:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B144;

    B270:
        if (x23 == 0) goto B144;
        if (x8 == 0) goto B144;
        // cmp w25, w8
        if (ArmCondition.GE) goto B143;
        if ((w8 & (1UL << 0)) == 0) goto B277;
        if (w8 == 0) goto B278;

    B275:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B279;
        goto B144;

    B277:
        UnresolvedCall();
        if (w8 != 0) goto B275;

    B278:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B144;

    B279:
        if (x8 == 0) goto B144;
        if (x8 == 0) goto B144;
        // cmp w25, w9
        if (ArmCondition.HS) goto B314;
        if (x8 == 0) goto B144;
        if (x22 == 0) goto B144;
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B287;
        if (w8 == 0) goto B288;

    B285:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B289;
        goto B144;

    B287:
        UnresolvedCall();
        if (w8 != 0) goto B285;

    B288:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B144;

    B289:
        if (x8 == 0) goto B144;
        if (x8 == 0) goto B144;
        // cmp w25, w9
        if (ArmCondition.HS) goto B314;
        if (x8 == 0) goto B144;
        if (x0 == 0) goto B144;
        _ = UnityEngine.Object.name;
        if (x22 == 0) goto B144;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B263;
        if ((w8 & (1UL << 0)) == 0) goto B298;
        if (w8 == 0) goto B299;

    B296:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B300;
        goto B144;

    B298:
        UnresolvedCall();
        if (w8 != 0) goto B296;

    B299:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B144;

    B300:
        if (x8 == 0) goto B144;
        if (x8 == 0) goto B144;
        // cmp w25, w9
        if (ArmCondition.HS) goto B314;
        if (x8 == 0) goto B144;
        if (x0 == 0) goto B144;
        _ = UnityEngine.Object.name;
        if ((w8 & (1UL << 0)) == 0) goto B307;
        if (w8 == 0) goto B308;

    B305:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B309;
        goto B144;

    B307:
        UnresolvedCall();
        if (w8 != 0) goto B305;

    B308:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B144;

    B309:
        if (x8 == 0) goto B144;
        if (x8 == 0) goto B144;
        // cmp w25, w9
        if (ArmCondition.HS) goto B314;
        if (x8 == 0) goto B144;
        if (x22 == 0) goto B144;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B263;

    B143:
        return;

    B144:
        UnresolvedCall();

    B314:
        UnresolvedCall();
    }

    public virtual void SetupMotion(Live2DModelLoader modelLoader, Live2DMotionLoader motionLoader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B69;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x22 == 0) goto B69;
        CP.PlayableAnimator.Initialize(/* … */);
        if (x0 == 0) goto B69;
        CP.PlayableAnimator.SetTimeUpdateMode(/* … */);
        if (x20 == 0) goto B69;
        if ((w8 & (1UL << 0)) == 0) goto B92;
        if (w8 == 0) goto B93;

    B90:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B94;
        goto B115;

    B92:
        UnresolvedCall();
        if (w8 != 0) goto B90;

    B93:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B115;

    B94:
        if (x8 == 0) goto B69;
        if (x8 == 0) goto B115;
        if ((w8 & (1UL << 0)) == 0) goto B100;

    B97:
        if (w8 == 0) goto B101;

    B98:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B102;
        goto B69;

    B100:
        UnresolvedCall();
        if (w8 != 0) goto B98;

    B101:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B69;

    B102:
        if (x23 == 0) goto B69;
        if (x8 == 0) goto B69;
        // cmp w25, w8
        if (ArmCondition.GE) goto B115;
        if ((w8 & (1UL << 0)) == 0) goto B109;
        if (w8 == 0) goto B110;

    B107:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B111;
        goto B69;

    B109:
        UnresolvedCall();
        if (w8 != 0) goto B107;

    B110:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B69;

    B111:
        if (x8 == 0) goto B69;
        if (x8 == 0) goto B69;
        // cmp w25, w9
        if (ArmCondition.HS) goto B70;
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        _ = UnityEngine.Object.name;
        Live2D.Live2DModel.RegisterMotion(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B100;
        goto B97;

    B115:
        if ((w8 & (1UL << 0)) == 0) goto B119;
        if (w8 == 0) goto B120;

    B117:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B121;
        goto B66;

    B119:
        UnresolvedCall();
        if (w8 != 0) goto B117;

    B120:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B66;

    B121:
        if (x8 == 0) goto B69;
        if (x8 == 0) goto B66;
        if ((w8 & (1UL << 0)) == 0) goto B127;

    B124:
        if (w8 == 0) goto B128;

    B125:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B129;
        goto B69;

    B127:
        UnresolvedCall();
        if (w8 != 0) goto B125;

    B128:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B69;

    B129:
        if (x23 == 0) goto B69;
        if (x8 == 0) goto B69;
        // cmp w25, w8
        if (ArmCondition.GE) goto B66;
        if ((w8 & (1UL << 0)) == 0) goto B136;
        if (w8 == 0) goto B137;

    B134:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B138;
        goto B69;

    B136:
        UnresolvedCall();
        if (w8 != 0) goto B134;

    B137:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B69;

    B138:
        if (x8 == 0) goto B69;
        if (x8 == 0) goto B69;
        // cmp w25, w9
        if (ArmCondition.HS) goto B70;
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        _ = UnityEngine.Object.name;
        Live2D.Live2DModel.RegisterMotion(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B127;
        goto B124;

    B66:
        if (x0 == 0) goto B69;
        CP.PlayableAnimator.FinalizeSetup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B69;
        TailCall(CP.PlayableAnimator.RegisterAnimationFinishCallBack);

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
    }

    public virtual void SetupMotionSimple(Live2DMotionLoader motionLoader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B8;
        _ = UnityEngine.Object.name;
        System.String.Concat(/* … */);
        if (x20 == 0) goto B8;
        CP.PlayableAnimator.Initialize(/* … */);
        if (x0 == 0) goto B8;
        CP.PlayableAnimator.SetTimeUpdateMode(/* … */);
        if (x0 == 0) goto B8;
        CP.PlayableAnimator.FinalizeSetup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B8;
        TailCall(CP.PlayableAnimator.RegisterAnimationFinishCallBack);

    B8:
        UnresolvedCall();
    }

    public void UpdateRenderOrientation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Live2D.Live2DRenderStudio.UpdateRenderOrientation);

    B5:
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

    public void add_OnChangeRenderActive(Action<Live2DModel> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

    public void add_OnDestroyModel(Action<Live2DModel> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

    public Animator get_Animator()
    {
        return Result();
    }

    public string get_CurrentFacialName()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(CP.PlayableAnimator.GetCurrentAnimationName);

    B8:
        UnresolvedCall();
    }

    public string get_CurrentMotionName()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(CP.PlayableAnimator.GetCurrentAnimationName);

    B8:
        UnresolvedCall();
    }

    public bool get_IsRender()
    {
        return Result();
    }

    public CubismModel get_Model()
    {
        return Result();
    }

    public RenderOrientation get_RenderOrientation()
    {
        return Result();
    }

    public Live2DRenderStudio get_RenderStudio()
    {
        return Result();
    }

    public RenderTexture get_RenderTexture()
    {
        return Result();
    }

    public Live2DVoice get_Voice()
    {
        return Result();
    }

    public void remove_OnChangeRenderActive(Action<Live2DModel> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

    public void remove_OnDestroyModel(Action<Live2DModel> value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        goto B5;

    B3:

    B4:
        UnresolvedCall();
        // cmp x0, x21
        if (ArmCondition.EQ) goto B8;

    B5:
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B3;
        UnresolvedCall();
        if (x0 != 0) goto B4;
        UnresolvedCall();

    B8:
        return;
    }

    public void set_IsRender(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);

    B4:
        UnresolvedCall();
    }

    protected void set_Model(CubismModel value)
    {
        TailCall(Unresolved);
    }

    public void set_RenderOrientation(RenderOrientation value)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Live2D.Live2DRenderStudio.UpdateRenderOrientation);

    B5:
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

}
