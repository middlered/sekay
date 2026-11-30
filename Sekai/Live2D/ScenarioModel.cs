// Sekai.Live2D.ScenarioModel
namespace Sekai.Live2D;

class ScenarioModel
{
    public ScenarioModel()
    {
        TailCall(Sekai.Live2D.Live2DModel..ctor);
    }

    public override void ChangeFacial(string motionName)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        Live2D.Live2DModel.RegisterMotion(/* … */);

    B2:
        Live2D.Live2DModel.GetBlendInTime(/* … */);
        if (x20 == 0) goto B4;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B4:
        UnresolvedCall();
    }

    public override void ChangeFacial(string motionName, PlayableAnimatorLoopType loopType)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        Live2D.Live2DModel.RegisterMotion(/* … */);

    B2:
        Live2D.Live2DModel.GetBlendInTime(/* … */);
        if (x22 == 0) goto B4;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B4:
        UnresolvedCall();
    }

    public override void ChangeFacial(string motionName, float blendTime)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        Live2D.Live2DModel.RegisterMotion(/* … */);

    B2:
        if (x0 == 0) goto B4;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B4:
        UnresolvedCall();
    }

    public override void ChangeFacial(string motionName, float blendTime, PlayableAnimatorLoopType loopType)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        Live2D.Live2DModel.RegisterMotion(/* … */);

    B2:
        if (x0 == 0) goto B4;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B4:
        UnresolvedCall();
    }

    public override void ChangeFacialForce(string motionName)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        Live2D.Live2DModel.RegisterMotion(/* … */);

    B2:
        if (x0 == 0) goto B4;
        TailCall(CP.PlayableAnimator.ChangeAnimation);

    B4:
        UnresolvedCall();
    }

    public override void ChangeMotion(string motionName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B39;
        if (x0 == 0) goto B40;
        CP.PlayableAnimator.GetCurrentAnimationName(/* … */);
        Live2D.ScenarioModel.GetCategoryName(/* … */);
        Live2D.ScenarioModel.GetCategoryName(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B6:
        System.String.Format(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        System.Text.RegularExpressions.Regex.IsMatch(/* … */);
        if (x0 == 0) goto B40;
        CP.PlayableAnimator.IsFinishedAnimation(/* … */);
        if (w25 == 0) goto B14;
        Live2D.ScenarioModel.GetLastCategoryName(/* … */);
        if (x23 == 0) goto B40;
        UnresolvedCall();
        if (w0 == 0) goto B16;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        System.Array.Clear(/* … */);
        goto B17;

    B14:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B16:

    B17:
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;

    B18:
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B27;

    B19:
        if (x21 == 0) goto B40;
        UnresolvedCall();
        if (w0 == 0) goto B24;
        // cmp w2, #1
        if (ArmCondition.LT) goto B25;
        System.Array.Clear(/* … */);
        if ((w24 & (1UL << 0)) != 0) goto B26;
        goto B39;

    B24:

    B25:
        if ((w24 & (1UL << 0)) == 0) goto B39;

    B26:
        return;

    B27:
        UnresolvedCall();
        CallConstructor<System.Text.StringBuilder>(/* … */);
        if (x23 == 0) goto B40;
        System.Text.StringBuilder.Append(/* … */);
        System.Text.StringBuilder.Append(/* … */);
        System.Text.StringBuilder.Append(/* … */);
        CallIndirect(x9);
        if (x0 == 0) goto B40;
        CP.PlayableAnimator.ExistsAnimation(/* … */);
        if (w0 == 0) goto B36;
        if (w24 == 0) goto B33;
        if (x0 == 0) goto B40;
        UnresolvedCall();

    B33:
        if (x0 == 0) goto B40;
        UnresolvedCall();
        if ((w24 & (1UL << 0)) != 0) goto B26;
        goto B39;

    B36:
        if (w24 == 0) goto B39;
        if (x0 == 0) goto B40;
        TailCall(Unresolved);

    B39:
        TailCall(Sekai.Live2D.ScenarioModel.ChangeMotionCore);

    B40:
        UnresolvedCall();
    }

    private void ChangeMotionCore(string motionName, float blendTime = -1, float startTime = 0)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B2;
        Live2D.Live2DModel.RegisterMotion(/* … */);

    B2:
        if (x0 == 0) goto B30;
        CP.PlayableAnimator.GetCurrentAnimationName(/* … */);
        if (x0 == 0) goto B30;
        CP.PlayableAnimator.ExistsAnimation(/* … */);
        if (w0 == 0) goto B19;
        if (x0 == 0) goto B30;
        CP.PlayableAnimator.GetCurrentAnimationName(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        System.String.Format(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        System.Text.RegularExpressions.Regex.IsMatch(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        System.String.Format(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        System.Text.RegularExpressions.Regex.IsMatch(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B20;
        Live2D.ScenarioModel.GetCategoryName(/* … */);
        Live2D.ScenarioModel.GetCategoryName(/* … */);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B20;
        // fcmp s9, #0.0
        if (ArmCondition.PL) goto B20;
        Live2D.Live2DModel.GetBlendInTime(/* … */);
        if (x21 == 0) goto B30;
        goto B22;

    B19:
        CallIndirect(x9);
        goto B23;

    B20:
        if (x0 == 0) goto B30;

    B22:
        CP.PlayableAnimator.ChangeAnimation(/* … */);

    B23:
        if (x8 == 0) goto B30;
        if (w9 == 0) goto B28;
        // cmp w9, #1
        if (ArmCondition.EQ) goto B27;

    B26:

    B27:
        return;

    B28:
        // cmp w9, #1
        if (ArmCondition.NE) goto B26;
        goto B27;

    B30:
        UnresolvedCall();
    }

    public void ChangeMotionForce(string motionName, float blendTime = -1)
    {
        TailCall(Sekai.Live2D.ScenarioModel.ChangeMotionCore);
    }

    public void ChangeMotionForce(string motionName, float startTime, float blendTime = -1)
    {
        Live2D.ScenarioModel.ChangeMotionCore(/* … */);
        if (x0 == 0) goto B2;
        TailCall(CP.PlayableAnimator.ForceUpdate);

    B2:
        UnresolvedCall();
    }

    private Live2DCategoryBlendExtentionRule GetCategoryBlendRule(string categoryFrom, string categoryTo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private string GetCategoryName(string motionName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B4;
        return Result();

    B4:
        System.String.Format(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Text.RegularExpressions.Regex.Match(/* … */);
        if (x0 == 0) goto B8;
        TailCall(System.Text.RegularExpressions.Capture.get_Value);

    B8:
        UnresolvedCall();
    }

    private string GetLastCategoryName(string motionName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if (w0 == 0) goto B4;
        return Result();

    B4:
        System.String.Format(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        System.Text.RegularExpressions.Regex.Match(/* … */);
        if (x0 == 0) goto B8;
        TailCall(System.Text.RegularExpressions.Capture.get_Value);

    B8:
        UnresolvedCall();
    }

    public static string GetMotionSyncFacialMotion(string motionName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(System.String.Concat);
    }

    public override void Initialize(CubismModel model)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Live2D.Live2DModel.Initialize);
    }

    public static bool IsLinkMotion(string motionName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        System.String.Format(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        TailCall(System.Text.RegularExpressions.Regex.IsMatch);
    }

    protected override void OnFinishMotion(string motionName, int loopCount)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);
        Live2D.ScenarioModel.ChangeMotionCore(/* … */);

    B6:
        return;

    B7:
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B11:
        if (x0 == 0) goto B21;
        CP.PlayableAnimator.GetCurrentAnimationClip(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        if (x20 == 0) goto B21;
        _ = UnityEngine.Motion.isLooping;
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x8 == 0) goto B21;
        // cmp w9, #3
        if (ArmCondition.NE) goto B20;

    B20:
        return;

    B21:
        UnresolvedCall();
    }

    protected override void OnLive2DInvokeUserData(string parameter)
    {
        TailCall(Sekai.Live2D.Live2DModel.OnLive2DInvokeUserData);
    }

    public void SetAnimationNormalizeTime(int layerIndex, float time)
    {
        if (x0 == 0) goto B2;
        TailCall(CP.PlayableAnimator.SetAnimationNormalizeTime);

    B2:
        UnresolvedCall();
    }

    public void SetCharacterId(int character2dId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Character2DModel>(/* … */);
        TailCall(Sekai.Live2D.ScenarioModel.SetLipSyncPowKValue);
    }

    private void SetGameCharacterLipSyncPowKValue(int gameCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, #4
        if (ArmCondition.LE) goto B11;
        // cmp w9, #0xc
        if (ArmCondition.EQ) goto B12;
        // cmp w8, #1
        if (ArmCondition.LS) goto B12;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x19 != 0) goto B15;

    B10:
        UnresolvedCall();

    B11:
        // cmp w8, #1
        // ccmp w8, #4, #4, ne
        if (ArmCondition.NE) goto B7;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x19 == 0) goto B10;

    B15:
        return;
    }

    private void SetLipSyncPowKValue(Character2DModel character2D)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B10;
        _ = Character2DModel.CharacterId;
        TailCall(Sekai.Live2D.ScenarioModel.SetGameCharacterLipSyncPowKValue);

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x19 == 0) goto B11;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void SetupBlendCategoryRule(Live2DModelLoader modelLoader, Live2DMotionLoader motionLoader)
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

    B2:
        if (x20 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B31;
        // cmp w8, #1
        if (ArmCondition.LT) goto B31;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B32;
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if (x0 == 0) goto B35;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B36;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B27;
        if (x0 == 0) goto B39;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B41;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B9;

    B24:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B34;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B9;

    B27:
        if (x0 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B40;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        goto B9;

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        return;

    B32:
        UnresolvedCall();
        goto B42;

    B33:
        UnresolvedCall();
        goto B42;

    B34:
        UnresolvedCall();
        goto B42;

    B35:
        UnresolvedCall();
        goto B42;

    B36:
        UnresolvedCall();
        goto B42;

    B37:
        UnresolvedCall();
        goto B42;

    B38:
        UnresolvedCall();
        goto B42;

    B39:
        UnresolvedCall();
        goto B42;

    B40:
        UnresolvedCall();
        goto B42;

    B41:
        UnresolvedCall();

    B42:

    B43:
        UnresolvedCall();
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B31;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetupMotion(Live2DModelLoader modelLoader, Live2DMotionLoader motionLoader)
    {
        UnresolvedCall();
        UnresolvedCall();
        Live2D.Live2DModel.SetupMotion(/* … */);
        TailCall(Sekai.Live2D.ScenarioModel.SetupBlendCategoryRule);
    }

    public void SetupMotionOnDemand(Live2DModelLoader modelLoader, Live2DMotionLoader motionLoader)
    {
        UnresolvedCall();
        UnresolvedCall();
        Live2D.Live2DModel.SetupMotionSimple(/* … */);
        TailCall(Sekai.Live2D.ScenarioModel.SetupBlendCategoryRule);
    }

    public ScenarioModel.MotionTransitionType get_BodyMotionTransitionType()
    {
        return Result();
    }

    public bool get_IsMotionFinished()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(CP.PlayableAnimator.IsFinishedAnimation);

    B8:
        UnresolvedCall();
    }

    public PlayableAnimatorLoopType get_IsMotionLoop()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B8;
        TailCall(CP.PlayableAnimator.GetLoopType);

    B8:
        UnresolvedCall();
    }

    public string get_NextMotion()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void set_BodyMotionTransitionType(ScenarioModel.MotionTransitionType value)
    {
        return;
    }

}
