// Sekai.Avatar.AvatarBase
namespace Sekai.Avatar;

class AvatarBase
{
    protected AvatarBase()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public bool ChangeMotion(AvatarMotionData motion, float fadeTime = 0.25, PlayableAnimatorLoopType loopType = (PlayableAnimatorLoopType)0, int layerIndex = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        Avatar.AvatarBase.ChangeMotion(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool ChangeMotion(MasterAvatarMotion motion, float fadeTime = 0.25, PlayableAnimatorLoopType loopType = (PlayableAnimatorLoopType)0)
    {
        CallConstructor<Avatar.AvatarMotionData>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        Avatar.AvatarBase.ChangeMotion(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public bool ChangeMotion(string motionName, float fadeTime = 0.25, PlayableAnimatorLoopType loopType = (PlayableAnimatorLoopType)0, int layerIndex = 0)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B6:
        if (x0 == 0) goto B19;
        CP.PlayableAnimator.ExistsAnimation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        if (x0 == 0) goto B19;
        Avatar.AvatarMotionLoader.LoadMotion(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B11:
        goto B18;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B13:
        if (x0 == 0) goto B19;
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);

    B15:
        Avatar.AvatarBase.SetupLoopMotion(/* … */);
        if (x0 == 0) goto B19;
        CP.PlayableAnimator.SetSpeed(/* … */);
        if (x0 == 0) goto B19;
        CP.PlayableAnimator.ChangeAnimation(/* … */);

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public void GestureMotion(AvatarMotionData motion, float progress, float speed)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B24;
        CP.PlayableAnimator.GetCurrentAnimationName(/* … */);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B24;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        Avatar.AvatarBase.ChangeMotion(/* … */);
        goto B10;

    B8:
        if (x0 == 0) goto B24;
        CP.PlayableAnimator.GetAnimationNormalizeTime(/* … */);

    B10:
        if (x0 == 0) goto B24;
        CP.PlayableAnimator.SetSpeed(/* … */);
        if (x0 == 0) goto B24;
        CP.PlayableAnimator.SetAnimationNormalizeTime(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x8 == 0) goto B24;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B17;
        CallIndirect(x9);

    B17:
        if (x0 == 0) goto B20;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B24;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B20:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B24;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    private UniTask GestureWeightTask(CancellationToken token)
    {
        // Async MoveNext: 1536 bytes, 98 blocks, 38 conditional branches.
        // Async call: CP.PlayableAnimator.SetLayerWeight x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x2
        // Generated implementations: 3, 1600 bytes total.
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

    public float GetAnimationTime(string motionName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        CP.PlayableAnimator.ExistsAnimation(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x0 == 0) goto B13;
        TailCall(CP.PlayableAnimator.GetAnimationTime);

    B6:
        if (x0 == 0) goto B13;
        Avatar.AvatarMotionLoader.LoadMotion(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B9:
        if (x19 == 0) goto B13;
        TailCall(UnityEngine.AnimationClip.get_length);

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    protected bool IsDisposed()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        goto B10;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B10:
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.Destroy(/* … */);
        return Result();
    }

    private void OnDestroy()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B4;
        TailCall(System.Threading.CancellationTokenSource.Dispose);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    protected void OnFinishMotion(string motionName, int loopCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        CP.PlayableAnimator.GetCurrentAnimationClip(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Motion.isLooping;
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w8 == 0) goto B11;
        if (x0 == 0) goto B14;
        CP.PlayableAnimator.ChangeAnimation(/* … */);
        if (x0 == 0) goto B14;
        CP.PlayableAnimator.PlayableBlender.Update(/* … */);

    B10:
        return;

    B11:
        if (x0 == 0) goto B14;
        CP.PlayableAnimator.GetAnimationNormalizeTime(/* … */);
        // fcmp s0, s1
        if (ArmCondition.LT) goto B10;
        CP.SystemUtility.SafeCallback(/* … */);
        CallIndirect(x9);
        return;

    B14:
        UnresolvedCall();
    }

    public void SetAnimatorCullingMode(AnimatorCullingMode cullingMode)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.Animator.set_cullingMode);

    B2:
        UnresolvedCall();
    }

    public void SetAvatarAlpha(float alpha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B7;
        TailCall(UnityEngine.Material.SetFloat);

    B7:
        UnresolvedCall();
    }

    public void SetControlMode(AvatarControlMode controlMode)
    {
        return;
    }

    protected void SetLeftPenlightColor(PenlightColorData colorData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        if (x21 != 0) goto B9;
        goto B27;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        if (x21 == 0) goto B27;

    B9:
        // cmp w8, #0
        UnityEngine.Material.SetInt(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 == 0) goto B25;
        if (w8 == 0) goto B26;

    B12:
        _ = Core.VirtualLive.PenlightColorData.ExistMasterPenlightColor;
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x11 == 0) goto B27;
        goto B21;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x11 == 0) goto B27;

    B21:
        if (x21 == 0) goto B27;
        UnityEngine.Material.SetColor(/* … */);
        if (x0 == 0) goto B24;
        Core.VirtualLive.Penlight.ChangeColor(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B26:
        UnresolvedCall();
        goto B12;

    B27:
        UnresolvedCall();
    }

    public void SetPlayableUpdateMode(PlayableUpdateMode updateMode)
    {
        if (x0 == 0) goto B2;
        TailCall(CP.PlayableAnimator.SetUpdateMode);

    B2:
        UnresolvedCall();
    }

    protected void SetRightPenlightColor(PenlightColorData colorData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 == 0) goto B7;
        if (w8 == 0) goto B8;

    B5:
        if (x21 != 0) goto B9;
        goto B27;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B8:
        UnresolvedCall();
        if (x21 == 0) goto B27;

    B9:
        // cmp w8, #0
        UnityEngine.Material.SetInt(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 == 0) goto B25;
        if (w8 == 0) goto B26;

    B12:
        _ = Core.VirtualLive.PenlightColorData.ExistMasterPenlightColor;
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x11 == 0) goto B27;
        goto B21;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x11 == 0) goto B27;

    B21:
        if (x21 == 0) goto B27;
        UnityEngine.Material.SetColor(/* … */);
        if (x0 == 0) goto B24;
        Core.VirtualLive.Penlight.ChangeColor(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B12;

    B26:
        UnresolvedCall();
        goto B12;

    B27:
        UnresolvedCall();
    }

    public void SetVisible(bool isVisible)
    {
        // cmp w8, w1
        if (ArmCondition.NE) goto B2;
        return;

    B2:
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.Renderer.set_enabled);

    B4:
        UnresolvedCall();
    }

    public virtual void Setup(Transform parent)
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

    B2:
        UnresolvedCall();
        Avatar.AvatarBase.IsDisposed(/* … */);
        if (w0 == 0) goto B18;
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        _ = UnityEngine.Renderer.sharedMaterial;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x22 == 0) goto B19;
        UnityEngine.Material.SetTexture(/* … */);

    B8:
        UnityEngine.Random.Range(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B13;
        if (x21 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B18:
        return;

    B19:
        UnresolvedCall();
    }

    protected virtual void SetupAnimation()
    {
        return;
    }

    protected bool SetupLoopMotion(string baseMotionName, int layerIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.Concat(/* … */);
        if (x0 == 0) goto B13;
        CP.PlayableAnimator.ExistsAnimation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x0 == 0) goto B13;
        Avatar.AvatarMotionLoader.LoadMotion(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x0 == 0) goto B13;
        CP.PlayableAnimator.RegisterAnimationClip(/* … */);

    B11:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        return Result();

    B13:
        UnresolvedCall();
    }

    protected void SetupPenlight()
    {
        // Generated implementations: 2, 192 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B10;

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
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B6:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;
        goto B26;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B26;

    B10:
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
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
        UnresolvedCall();
        if (w8 == 0) goto B21;
        if (x21 != 0) goto B25;
        goto B22;

    B21:
        UnresolvedCall();
        if (x21 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B26:
        UnityEngine.Resources.Load<object>(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        return;

    B31:
        UnresolvedCall();
    }

    public Transform get_AccessoryRoot()
    {
        return Result();
    }

    public bool get_AdjustRhythm()
    {
        return Result();
    }

    public float get_AnimationLength()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        CP.PlayableAnimator.GetCurrentAnimationClip(/* … */);
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.AnimationClip.get_length);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public float get_AnimationSpeed()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(CP.PlayableAnimator.GetSpeed);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public Animator get_Animator()
    {
        return Result();
    }

    public AvatarControlMode get_ControlMode()
    {
        return Result();
    }

    public string get_CurrentAnimationName()
    {
        if (x0 == 0) goto B2;
        TailCall(CP.PlayableAnimator.GetCurrentAnimationName);

    B2:
        return Result();
    }

    public Penlight get_LeftPenlight()
    {
        return Result();
    }

    public Transform get_LeftPenlightRoot()
    {
        return Result();
    }

    public Action get_MotionCallback()
    {
        return Result();
    }

    public Penlight get_RightPenlight()
    {
        return Result();
    }

    public Transform get_RightPenlightRoot()
    {
        return Result();
    }

    public bool get_Visible()
    {
        return Result();
    }

    private void set_AccessoryRoot(Transform value)
    {
        TailCall(Unresolved);
    }

    protected void set_AdjustRhythm(bool value)
    {
        return;
    }

    public void set_AnimationSpeed(float value)
    {
        if (x0 == 0) goto B2;
        TailCall(CP.PlayableAnimator.SetSpeed);

    B2:
        return;
    }

    protected void set_Animator(Animator value)
    {
        TailCall(Unresolved);
    }

    protected void set_ControlMode(AvatarControlMode value)
    {
        return;
    }

    protected void set_LeftPenlight(Penlight value)
    {
        TailCall(Unresolved);
    }

    protected void set_LeftPenlightRoot(Transform value)
    {
        TailCall(Unresolved);
    }

    public void set_MotionCallback(Action value)
    {
        TailCall(Unresolved);
    }

    protected void set_RightPenlight(Penlight value)
    {
        TailCall(Unresolved);
    }

    protected void set_RightPenlightRoot(Transform value)
    {
        TailCall(Unresolved);
    }

}
