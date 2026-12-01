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
        if (w9 == 0) goto B90;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B22;
        goto B24;

    B90:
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
        if (w9 == 0) goto B93;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B39;
        goto B41;

    B93:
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
        if (x8 == 0) goto B85;
        if (w9 == 0) goto B103;
        // cmp w9, #1
        if (ArmCondition.NE) goto B104;

    B101:
        if (x0 != 0) goto B49;
        goto B85;

    B103:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B101;

    B104:
        if (x0 == 0) goto B85;

    B49:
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

    B94:
        if (w9 == 0) goto B97;

    B95:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B84;

    B79:
        return;

    B80:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B94;

    B81:
        if (x0 == 0) goto B85;
        _ = Live2D.Cubism.Core.CubismModel.Parameters;
        Live2D.Cubism.Core.ArrayExtensionMethods.FindById(/* … */);
        UnresolvedCall();
        if (w9 != 0) goto B95;

    B97:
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
        if (x0 == 0) goto B5;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B5:
        UnresolvedCall();
    }

    public virtual void ChangeArm(string motionName, float blendTime, PlayableAnimatorLoopType loopType)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B5:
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
        if (x0 == 0) goto B5;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B5:
        UnresolvedCall();
    }

    public virtual void ChangeFacial(string motionName, float blendTime, PlayableAnimatorLoopType loopType)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B5:
        UnresolvedCall();
    }

    public virtual void ChangeFacialForce(string motionName)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B5:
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
        if (x8 == 0) goto B8;
        if (w9 == 0) goto B15;
        // cmp w9, #1
        if (ArmCondition.NE) goto B16;

    B14:
        return;

    B15:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B14;

    B16:
        return;

    B8:
        UnresolvedCall();
    }

    public virtual void ChangeMotion(string motionName, PlayableAnimatorLoopType loopType)
    {
        Live2D.Live2DModel.GetBlendInTime(/* … */);
        if (x22 == 0) goto B7;
        CP.PlayableAnimator.ChangeAnimation(/* … */);
        if (x8 == 0) goto B7;
        if (w9 == 0) goto B14;
        // cmp w9, #1
        if (ArmCondition.NE) goto B15;

    B13:
        return;

    B14:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B13;

    B15:
        return;

    B7:
        UnresolvedCall();
    }

    public virtual void ChangeMotion(string motionName, float blendTime)
    {
        if (x0 == 0) goto B7;
        CP.PlayableAnimator.ChangeAnimation(/* … */);
        if (x8 == 0) goto B7;
        if (w9 == 0) goto B14;
        // cmp w9, #1
        if (ArmCondition.NE) goto B15;

    B13:
        return;

    B14:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B13;

    B15:
        return;

    B7:
        UnresolvedCall();
    }

    public virtual void ChangeMotion(string motionName, float blendTime, PlayableAnimatorLoopType loopType)
    {
        if (x0 == 0) goto B7;
        CP.PlayableAnimator.ChangeAnimation(/* … */);
        if (x8 == 0) goto B7;
        if (w9 == 0) goto B14;
        // cmp w9, #1
        if (ArmCondition.NE) goto B15;

    B13:
        return;

    B14:
        // cmp w9, #1
        if (ArmCondition.EQ) goto B13;

    B15:
        return;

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

    B22:
        _ = UnityEngine.Component.gameObject;
        if (w19 == 0) goto B26;

    B23:
        if (w9 == 0) goto B28;
        TailCall(UnityEngine.Object.DestroyImmediate);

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
        if (w0 == 0) goto B22;

    B12:
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        _ = UnityEngine.Component.gameObject;
        if (w19 != 0) goto B23;

    B26:
        if (w9 == 0) goto B29;
        TailCall(UnityEngine.Object.Destroy);

    B28:
        UnresolvedCall();
        TailCall(UnityEngine.Object.DestroyImmediate);

    B29:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B21:
        UnresolvedCall();
    }

    public virtual bool ExistsMotion(string motionName)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.PlayableAnimator.ExistsAnimation);

    B5:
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
        if (w0 != 0) goto B12;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B12:
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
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
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B8;
        // cmp w9, #3
        if (ArmCondition.NE) goto B16;

    B16:

    B7:
        return;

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
        CallIndirect(x9);
        if (w0 == 0) goto B46;
        if (x24 == 0) goto B40;
        UnresolvedCall();
        CallIndirect(x8);
        if (x25 == 0) goto B40;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 != 0) goto B11;
        goto B14;

    B46:
        if (w8 == 0) goto B14;

    B11:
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
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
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
        if (x0 == 0) goto B5;
        TailCall(CP.PlayableAnimator.ChangeAnimationOff);

    B5:
        UnresolvedCall();
    }

    public virtual void RemoveFacial(float blendTime)
    {
        if (x0 == 0) goto B5;
        TailCall(CP.PlayableAnimator.ChangeAnimationOff);

    B5:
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
        if (x19 == 0) goto B401;
        goto B191;

    B189:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);

    B190:

    B191:
        if ((w8 & (1UL << 0)) == 0) goto B195;
        if (w8 == 0) goto B196;

    B193:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B315;
        goto B401;

    B195:
        UnresolvedCall();
        if (w8 != 0) goto B193;

    B196:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B401;

    B315:
        if (x0 == 0) goto B401;
        if (x8 == 0) goto B401;
        // cmp w24, w8
        if (ArmCondition.GE) goto B262;
        if ((w8 & (1UL << 0)) == 0) goto B319;
        if (w9 == 0) goto B320;

    B318:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B206;
        goto B401;

    B319:
        UnresolvedCall();
        if (w9 != 0) goto B318;

    B320:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B401;

    B206:
        if (x8 == 0) goto B401;
        if (x8 == 0) goto B401;
        // cmp w24, w9
        if (ArmCondition.HS) goto B144;
        if (x8 == 0) goto B401;
        if (x22 == 0) goto B401;
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B214;
        if (w8 == 0) goto B215;

    B212:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B216;
        goto B401;

    B214:
        UnresolvedCall();
        if (w8 != 0) goto B212;

    B215:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B401;

    B216:
        if (x8 == 0) goto B401;
        if (x8 == 0) goto B401;
        // cmp w24, w9
        if (ArmCondition.HS) goto B144;
        if (x8 == 0) goto B401;
        if (x0 == 0) goto B401;
        _ = UnityEngine.Object.name;
        if (x22 == 0) goto B401;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B225;
        if ((w8 & (1UL << 0)) == 0) goto B229;
        if (w8 == 0) goto B230;

    B223:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B231;
        goto B401;

    B225:
        if ((w8 & (1UL << 0)) == 0) goto B330;
        if (w8 == 0) goto B331;

    B227:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B332;
        goto B401;

    B229:
        UnresolvedCall();
        if (w8 != 0) goto B223;

    B230:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B401;

    B231:
        if (x8 == 0) goto B401;
        if (x8 == 0) goto B401;
        // cmp w24, w9
        if (ArmCondition.HS) goto B144;
        if (x8 == 0) goto B401;
        if (x0 == 0) goto B401;
        _ = UnityEngine.Object.name;
        if ((w8 & (1UL << 0)) == 0) goto B341;
        if (w9 == 0) goto B342;

    B328:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B343;
        goto B401;

    B330:
        UnresolvedCall();
        if (w8 != 0) goto B227;

    B331:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B401;

    B332:
        if (x8 == 0) goto B401;
        if (x8 == 0) goto B401;
        // cmp w24, w9
        if (ArmCondition.HS) goto B144;
        if (x8 == 0) goto B401;
        if (x0 == 0) goto B401;
        _ = UnityEngine.Object.name;
        if ((w8 & (1UL << 0)) == 0) goto B349;
        if (w9 == 0) goto B350;

    B339:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B351;
        goto B401;

    B341:
        UnresolvedCall();
        if (w9 != 0) goto B328;

    B342:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B401;

    B343:
        if (x8 == 0) goto B401;
        if (x8 == 0) goto B401;
        // cmp w24, w9
        if (ArmCondition.HS) goto B144;
        if (x8 == 0) goto B401;
        if (x22 != 0) goto B189;
        goto B401;

    B349:
        UnresolvedCall();
        if (w9 != 0) goto B339;

    B350:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B401;

    B351:
        if (x8 == 0) goto B401;
        if (x8 == 0) goto B401;
        // cmp w24, w9
        if (ArmCondition.HS) goto B144;
        if (x8 == 0) goto B401;
        if (x22 == 0) goto B401;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B190;

    B262:
        goto B359;

    B357:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B358:

    B359:
        if ((w8 & (1UL << 0)) == 0) goto B363;
        if (w8 == 0) goto B364;

    B361:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B365;
        goto B401;

    B363:
        UnresolvedCall();
        if (w8 != 0) goto B361;

    B364:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B401;

    B365:
        if (x23 == 0) goto B401;
        if (x8 == 0) goto B401;
        // cmp w27, w8
        if (ArmCondition.GE) goto B143;
        if ((w8 & (1UL << 0)) == 0) goto B372;
        if (w8 == 0) goto B373;

    B370:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B374;
        goto B401;

    B372:
        UnresolvedCall();
        if (w8 != 0) goto B370;

    B373:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B401;

    B374:
        if (x8 == 0) goto B401;
        if (x8 == 0) goto B401;
        // cmp w27, w9
        if (ArmCondition.HS) goto B144;
        if (x8 == 0) goto B401;
        if (x22 == 0) goto B401;
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B383;
        if (w8 == 0) goto B384;

    B381:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B385;
        goto B401;

    B383:
        UnresolvedCall();
        if (w8 != 0) goto B381;

    B384:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B401;

    B385:
        if (x8 == 0) goto B401;
        if (x8 == 0) goto B401;
        // cmp w27, w9
        if (ArmCondition.HS) goto B144;
        if (x8 == 0) goto B401;
        if (x0 == 0) goto B401;
        _ = UnityEngine.Object.name;
        if (x22 == 0) goto B401;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B358;
        if ((w8 & (1UL << 0)) == 0) goto B395;
        if (w9 == 0) goto B396;

    B393:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B397;
        goto B401;

    B395:
        UnresolvedCall();
        if (w9 != 0) goto B393;

    B396:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B401;

    B397:
        if (x8 == 0) goto B401;
        if (x8 == 0) goto B401;
        // cmp w27, w9
        if (ArmCondition.HS) goto B144;
        if (x8 == 0) goto B401;
        if (x0 == 0) goto B401;
        _ = UnityEngine.Object.name;
        if ((w8 & (1UL << 0)) == 0) goto B238;
        if (w8 == 0) goto B239;

    B236:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B240;
        goto B401;

    B238:
        UnresolvedCall();
        if (w8 != 0) goto B236;

    B239:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B401;

    B240:
        if (x8 == 0) goto B401;
        if (x8 == 0) goto B401;
        // cmp w27, w9
        if (ArmCondition.HS) goto B144;
        if (x8 == 0) goto B401;
        if (x22 != 0) goto B357;

    B401:
        UnresolvedCall();

    B143:
        return;

    B144:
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
        if ((w0 & (1UL << 0)) == 0) goto B143;
        goto B69;

    B100:
        UnresolvedCall();
        if (w8 != 0) goto B98;

    B101:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B69;

    B143:
        if (x0 == 0) goto B69;
        if (x8 == 0) goto B69;
        // cmp w25, w8
        if (ArmCondition.GE) goto B115;
        if ((w8 & (1UL << 0)) == 0) goto B146;
        if (w9 == 0) goto B147;

    B145:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B111;
        goto B69;

    B146:
        UnresolvedCall();
        if (w9 != 0) goto B145;

    B147:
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

    public string get_SourceBundleName()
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

    internal void set_SourceBundleName(string value)
    {
        TailCall(Unresolved);
    }

}
