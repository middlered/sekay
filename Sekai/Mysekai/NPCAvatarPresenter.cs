// Sekai.Mysekai.NPCAvatarPresenter
namespace Sekai.Mysekai;

class NPCAvatarPresenter
{
    static NPCAvatarPresenter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        return Result();
    }

    public NPCAvatarPresenter()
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarStateMachine>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarModel>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private bool CanExecuteSomeCharacterCommunicationMain()
    {
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B3;
        if (x9 == 0) goto B16;
        // cmp w9, #2
        if (ArmCondition.LO) goto B3;

    B16:
        if (x9 == 0) goto B18;
        // cmp w9, #2
        if (ArmCondition.LO) goto B3;

    B18:
        if (x9 == 0) goto B13;
        // cmp w9, #1
        if (ArmCondition.LE) goto B22;
        // cmp w9, #0xa
        // ccmp w9, #0, #4, ls
        if (ArmCondition.NE) goto B6;
        goto B3;

    B22:
        // cmp w9, #2
        if (ArmCondition.HS) goto B3;

    B6:
        if (x8 == 0) goto B3;
        // cmp w8, #0xf
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B3;
        Mysekai.NPCAvatarPresenter.IsValidSomeCharacterCommunicationEntryGate(/* … */);
        if (w0 == 0) goto B3;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.IsValidSomeCharacterCommunicationTime);

    B3:
        return Result();

    B13:
        UnresolvedCall();
    }

    public bool CanExecuteSomeCharacterCommunicationSub()
    {
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if ((w9 & (1UL << 0)) == 0) goto B23;

    B4:
        return Result();

    B23:
        if (x9 == 0) goto B21;
        // cmp w9, #0x14
        // ccmp w9, #0, #4, ls
        if (ArmCondition.EQ) goto B19;
        if (x8 == 0) goto B19;
        // cmp w8, #0xf
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B19;
        Mysekai.NPCAvatarPresenter.IsValidSomeCharacterCommunicationEntryGate(/* … */);
        if (w0 == 0) goto B4;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B19;
        // cmp w8, #2
        if (ArmCondition.NE) goto B18;
        if (x8 == 0) goto B21;
        // cmp w8, #0xc
        if (ArmCondition.HI) goto B18;
        // tst w8, w9
        if (ArmCondition.EQ) goto B18;
        return Result();

    B18:
        // fcmp s0, s1
        if (ArmCondition.PL) goto B25;

    B19:
        return Result();

    B25:
        _ = Mysekai.NPCAvatarPresenter.CurrentObjectiveType;
        // cmp w0, #5
        return Result();

    B21:
        UnresolvedCall();
    }

    public void CancelFixtureTimeline()
    {
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel);
    }

    public UniTask ChangeAnimation(string animName, bool hasExitTime, float animationBlendTime = 0.5, float animationSpeed = 1, bool playEndAnimation = true)
    {
        // Async MoveNext: 1000 bytes, 63 blocks, 26 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarView.ChangeAnimationAsync x1
        // Generated implementations: 2, 1012 bytes total.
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

    public UniTask ChangeAnimationWithSuffixAsync(string animName, bool hasExitTime, NPCAvatarMotioSuffixType type, float animationBlendTime = 0.5, float animationSpeed = 1, bool playEndAnimation = true)
    {
        // Async MoveNext: 1004 bytes, 63 blocks, 26 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarView.ChangeAnimationWithSuffixAsync x1
        // Generated implementations: 2, 1016 bytes total.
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

    public UniTask ChangeBrightnessAsync(float startBrightness, float endBrightness, float duration, CancellationToken ct)
    {
        // Async MoveNext: 968 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarView.ChangeMaterialBrightnessAsync x1
        // Generated implementations: 2, 980 bytes total.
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

    public void ChangeEyePattern(string name)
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
        TailCall(Sekai.Mysekai.NPCAvatarView.ChangeEyePattern);

    B8:
        UnresolvedCall();
    }

    public void ChangeLipSyncPattern(string name)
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
        TailCall(Sekai.Mysekai.NPCAvatarView.ChangeLipSyncPattern);

    B8:
        UnresolvedCall();
    }

    public void ChangeMouthState(bool state, CriAtomExOutputAnalyzer analyzer)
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
        TailCall(Sekai.Mysekai.NPCAvatarView.SetLipSyncEnabled);

    B8:
        UnresolvedCall();
    }

    public void ChangeNpcAvatarSomeCharacterCommunicationStateType(NPCAvatarSomeCharacterCommunicationStateType type)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void ChangeState(NPCActionStateType stateType)
    {
        if (x8 == 0) goto B6;
        if ((w8 & (1UL << 0)) == 0) goto B8;
        return;

    B8:
        if (x8 == 0) goto B10;
        Mysekai.NPCAvatarStateMachine.ChangeStatus(/* … */);

    B10:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.UpdateIKState);

    B6:
        UnresolvedCall();
    }

    public void ClearUnmovableFixtureList()
    {
        if (x19 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        if (x19 == 0) goto B9;
        UnresolvedCall();
        if (w0 == 0) goto B7;
        // cmp w2, #1
        if (ArmCondition.LT) goto B8;
        TailCall(System.Array.Clear);

    B7:

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private MasterMysekaiCharacterTalkMotion CreateDummyTalkMotion(int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ApiData.MasterMysekaiCharacterTalkMotion>(/* … */);
        if (x19 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public UniTask DOLocalRotateAsync(Vector3 endValue, CancellationToken ct, RotateMode mode = (RotateMode)0, float time = 0)
    {
        // Async MoveNext: 1852 bytes, 121 blocks, 47 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetRotateTime x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeAnimation x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.GetRotateMotionFromTargetRotation x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ResetMagicaBoneCloth x1
        // Async call: Sekai.Mysekai.NPCAvatarView.DOLocalRotateAsync x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Quaternion.Internal_MakePositive x1
        // Async call: UnityEngine.Quaternion.Internal_ToEulerRad x1
        // Async call: UnityEngine.Transform.get_rotation x1
        // Generated implementations: 2, 1864 bytes total.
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

    private void DebugForceUpdateObjectiveForFixtureAction(int fixtureId)
    {
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarAIModel.DebugChangeFixtureActionObjective(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void DebugForceUpdateObjectiveForNoneTalkFixtureAction(int fixtureId)
    {
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarAIModel.DebugChangeNoneTalkFixtureActionObjective(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private void DebugUpdateObjectiveForCommonTalk(int talkId)
    {
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarAIModel.DebugChangeCommonTalkObjective(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void Dispose()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B5;
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.Dispose(/* … */);

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B7;
        Mysekai.NPCAvatarAIController.Dispose(/* … */);

    B7:
        UnresolvedCall();
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarStateMachine.Dispose(/* … */);

    B9:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B13;
        goto B20;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B13:
        if (x0 == 0) goto B18;
        Mysekai.NPCAvatarView.Dispose(/* … */);
        UnresolvedCall();

    B20:
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        Extensions.CancellationTokenSourceExtensions.SafeDispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B18;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        Mysekai.ObjectCollisionManager.AddRemoveTarget(/* … */);
        TailCall(Sekai.Utility.AvatarUtility.DisposeNPCAvatarAssetBundle);

    B18:
        UnresolvedCall();
    }

    private static List<Vector3> DividePath(List<Vector3> positions, int divisions)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B33;
        // cmp w8, #1
        if (x22 == 0) goto B12;
        if (ArmCondition.LT) goto B15;
        goto B35;

    B34:
        if (w8 == 0) goto B11;

    B6:
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.GE) goto B16;

    B35:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        goto B34;

    B11:
        UnresolvedCall();
        goto B6;

    B12:
        if (ArmCondition.GE) goto B37;
        // cmp w20, #1
        if (ArmCondition.LE) goto B28;
        goto B33;

    B15:

    B16:
        // cmp w20, #1
        if (ArmCondition.LE) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B25;

    B19:

    B20:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // fcmp s0, s11
        if (ArmCondition.GE) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w23, w8
        if (ArmCondition.LT) goto B20;
        goto B25;

    B23:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B33;
        // fcmp s2, s9
        // fcmp s2, #0.0
        UnresolvedCall();

    B25:
        // cmp w24, w20
        if (ArmCondition.EQ) goto B28;
        // cmp w8, #1
        if (ArmCondition.GE) goto B19;
        goto B25;

    B28:
        return Result();

    B37:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

    public UniTask DoLookAtAsync(Vector3 towards, float duration, CancellationToken token, Ease ease = (Ease)12, Nullable<Vector3> up)
    {
        // Async MoveNext: 1776 bytes, 112 blocks, 45 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeAnimation x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.GetRotateMotionFromTargetPosition x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ResetMagicaBoneCloth x1
        // Async call: Sekai.Mysekai.NPCAvatarView.DoLookAtAsync x1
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
        // Async MoveNext: 1664 bytes, 107 blocks, 43 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeAnimation x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.GetRotateMotionFromTargetPosition x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ResetMagicaBoneCloth x1
        // Async call: Sekai.Mysekai.NPCAvatarView.DoLookAtAsync x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask DoLookAtNoMotionAsync(Vector3 towards, float duration, Ease ease = (Ease)1, Nullable<Vector3> up)
    {
        // Async MoveNext: 992 bytes, 63 blocks, 26 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ResetMagicaBoneCloth x1
        // Async call: Sekai.Mysekai.NPCAvatarView.DoLookAtAsync x1
        // Generated implementations: 2, 1004 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void EndSomeCharacterCommunication()
    {
        if (x8 == 0) goto B5;
        Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.Dispose(/* … */);

    B5:
        TailCall(Unresolved);
    }

    private void ExecuteGreeting()
    {
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B5;
        if (x20 == 0) goto B5;
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAIModel.UpdateGreetingObjective(/* … */);
        Mysekai.NPCAvatarPresenter.Stop(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public bool ExecuteRandomFixtureAction()
    {
        // Generated implementations: 1, 768 bytes total.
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiTalkUtility.GetUnReadFixtureActionTalkId(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B59;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        Mysekai.FixtureManager.GetAllFixture(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        MasterDataManager.GetMysekaiCharacterTalkNoTalkMysekaiFixtureActions(/* … */);
        if (x0 == 0) goto B61;
        // cmp w8, #1
        if (x19 == 0) goto B23;
        if (ArmCondition.LT) goto B35;
        goto B13;

    B64:
        // cmp x28, x8
        if (ArmCondition.GE) goto B35;

    B13:
        if (w8 == 0) goto B72;
        Mysekai.NPCAvatarPresenter.<ExecuteRandomFixtureAction>g__IsTargetFixture|248_0(/* … */);
        if (w0 == 0) goto B64;
        goto B17;

    B72:
        UnresolvedCall();
        Mysekai.NPCAvatarPresenter.<ExecuteRandomFixtureAction>g__IsTargetFixture|248_0(/* … */);
        if (w0 == 0) goto B64;

    B17:
        if (x23 == 0) goto B61;
        // cmp w8, w9
        if (ArmCondition.NE) goto B64;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        Mysekai.MysekaiTalkUtility.GetTargetNoTalkFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();
        goto B64;

    B23:
        if (ArmCondition.LT) goto B35;
        goto B27;

    B25:
        Mysekai.MysekaiTalkUtility.GetTargetNoTalkFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if (w0 == 0) goto B61;

    B26:
        // cmp x20, x8
        if (ArmCondition.GE) goto B35;

    B27:
        if (w8 == 0) goto B74;
        Mysekai.NPCAvatarPresenter.<ExecuteRandomFixtureAction>g__IsTargetFixture|248_0(/* … */);
        if (w0 == 0) goto B26;
        goto B31;

    B74:
        UnresolvedCall();
        Mysekai.NPCAvatarPresenter.<ExecuteRandomFixtureAction>g__IsTargetFixture|248_0(/* … */);
        if (w0 == 0) goto B26;

    B31:
        if (x23 == 0) goto B61;
        // cmp w8, w9
        if (ArmCondition.NE) goto B26;
        if (w8 != 0) goto B25;
        UnresolvedCall();
        goto B25;

    B35:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B61;
        MasterDataManager.GetMasterMysekaiCharacterTalk(/* … */);
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x20, #0
        // ccmp x19, #0, #4, ne
        if (ArmCondition.NE) goto B66;
        if (x20 == 0) goto B54;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B61;
        if (x19 == 0) goto B61;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B61;
        Mysekai.NPCAvatarPresenter.ForceExecuteReadTalkFixtureTalk(/* … */);
        goto B58;

    B66:
        _ = UnityEngine.Random.value;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B69;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B61;
        if (x19 == 0) goto B61;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B61;
        Mysekai.NPCAvatarPresenter.ForceExecuteReadTalkFixtureTalk(/* … */);
        if (x8 == 0) goto B61;
        if (x8 == 0) goto B61;
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        Mysekai.NPCAvatarPresenter.TrySetTalkDataSubCharacter(/* … */);
        goto B59;

    B69:
        if (x0 == 0) goto B61;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B61;
        Mysekai.NPCAvatarPresenter.ForceExecuteNoneTalkFixtureActionObjective(/* … */);
        goto B59;

    B54:
        if (x19 == 0) goto B60;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B61;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B61;
        Mysekai.NPCAvatarPresenter.ForceExecuteNoneTalkFixtureActionObjective(/* … */);

    B58:

    B59:
        return Result();

    B60:
        goto B59;

    B61:
        UnresolvedCall();
    }

    private static FixtureController FindFixtureAtSamePosition(List<FixtureController> fixtureList, Vector3 position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B16;
        _ = Mysekai.FixtureController.GlobalPosition;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B4;
        goto B14;

    B13:

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask ForceCancelFixtureAction()
    {
        // Async MoveNext: 1584 bytes, 98 blocks, 43 conditional branches.
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_CurrentState x2
        // Generated implementations: 2, 1596 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void ForceChangePhotoMode()
    {
        if (x8 == 0) goto B8;
        // cmp w8, #0xf
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B16;

    B19:
        return;

    B16:
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B8;
        if (x8 == 0) goto B20;
        // cmp w8, #5
        if (ArmCondition.EQ) goto B19;

    B20:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.StartPhotoMode);

    B8:
        UnresolvedCall();
    }

    private void ForceExecuteNoneTalkFixtureActionObjective(MasterMysekaiCharacterTalkNoTalkMysekaiFixtureAction actionData)
    {
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B24;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarAIModel.ForceUpdateNoneTalkFixtureActionObjective(/* … */);
        if (x8 == 0) goto B9;
        if (x20 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        Mysekai.NPCAvatarPresenter.ForceSetFixtureActionPointNearPosition(/* … */);

    B24:
        return;

    B9:
        UnresolvedCall();
    }

    private void ForceExecuteReadTalkFixtureTalk(MasterMysekaiCharacterTalk masterTalk)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();

    B23:
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B33;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        Mysekai.NPCAvatarAIModel.ForceUpdateReadTalkFixtureTalk(/* … */);
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B15;
        if (w9 != 0) goto B26;
        UnresolvedCall();

    B26:
        Mysekai.NPCAvatarPresenter.TrySetTalkDataSubCharacter(/* … */);
        Mysekai.NPCAvatarPresenter.ForceSetFixtureActionPointNearPosition(/* … */);

    B33:
        return;

    B15:
        UnresolvedCall();
    }

    public void ForceSetAITalkData(NPCAvatarAITalkData talkData)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceSetAITalkData);

    B3:
        UnresolvedCall();
    }

    private bool ForceSetFixtureActionPointNearPosition()
    {
        // Generated implementations: 4, 164 bytes total.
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
        if (x8 == 0) goto B140;
        if (x9 == 0) goto B140;
        if (x9 == 0) goto B126;
        if (x0 == 0) goto B110;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B140;
        if (w8 == 0) goto B167;
        if (x21 != 0) goto B169;
        goto B11;

    B167:
        UnresolvedCall();
        if (x21 != 0) goto B169;

    B11:
        if (w9 != 0) goto B168;
        UnresolvedCall();

    B168:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B169:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B171;
        if (x21 != 0) goto B174;
        goto B172;

    B171:
        UnresolvedCall();
        if (x21 != 0) goto B174;

    B172:
        if (w9 != 0) goto B173;
        UnresolvedCall();

    B173:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B174:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B140;
        if (x8 == 0) goto B140;
        if (x8 == 0) goto B140;
        if (x0 == 0) goto B140;
        ApiData.MasterMysekaiCharacterTalk.GetMysekaiGameCharacterUnitGroup(/* … */);
        if (x0 == 0) goto B140;
        if (x20 == 0) goto B140;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x21 == 0) goto B140;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B29:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B71;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarPresenter.<>c__DisplayClass247_0>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B153;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B34;
        goto B35;

    B153:
        if ((w9 & (1UL << 0)) != 0) goto B35;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B77;
        UnresolvedCall();
        if (x20 == 0) goto B78;
        if (x8 == 0) goto B72;
        if (x8 == 0) goto B72;
        if (x8 == 0) goto B72;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B70;
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B73;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B70;
        if (x8 == 0) goto B74;
        if (x8 == 0) goto B74;
        if (x24 == 0) goto B74;
        if (x0 == 0) goto B75;
        _ = Mysekai.FixtureController.IsDisposed;
        if ((w0 & (1UL << 0)) != 0) goto B75;
        if (x0 == 0) goto B75;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B81;
        if (x9 == 0) goto B156;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B156:
        UnresolvedCall();
        goto B157;

    B57:

    B157:
        CallIndirect(x9);
        if (x0 == 0) goto B80;
        if (x0 == 0) goto B79;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B82;
        _ = UnityEngine.Transform.position;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B70;
        _ = UnityEngine.AI.NavMeshHit.position;
        if (x23 == 0) goto B76;
        if ((w8 & (1UL << 0)) != 0) goto B65;
        UnresolvedCall();

    B65:
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B29;
        if (x0 == 0) goto B76;
        Mysekai.NPCAvatarView.ForceSetPosition(/* … */);
        goto B29;

    B70:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B126;

    B71:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B127;

    B72:
        UnresolvedCall();
        goto B83;

    B73:
        UnresolvedCall();
        goto B83;

    B74:
        UnresolvedCall();
        goto B83;

    B75:
        UnresolvedCall();
        goto B83;

    B76:
        UnresolvedCall();
        goto B83;

    B77:
        UnresolvedCall();
        goto B83;

    B78:
        UnresolvedCall();
        goto B83;

    B79:
        UnresolvedCall();
        goto B83;

    B80:
        UnresolvedCall();
        goto B83;

    B81:
        UnresolvedCall();
        goto B83;

    B82:
        UnresolvedCall();

    B83:
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;
        goto B107;

    B107:
        // cmp w1, #1
        if (ArmCondition.NE) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B141;
        if (x8 == 0) goto B140;

    B110:
        if (x8 == 0) goto B140;
        if (x8 == 0) goto B140;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B126;
        if (x8 == 0) goto B140;
        if (x8 == 0) goto B140;
        if (x19 == 0) goto B140;
        if (x0 == 0) goto B140;
        _ = Mysekai.FixtureController.IsDisposed;
        if ((w0 & (1UL << 0)) != 0) goto B140;
        if (x0 == 0) goto B140;
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B140;
        if (x9 == 0) goto B160;

    B122:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B161;
        if (ArmCondition.NE) goto B122;

    B160:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B129;
        goto B140;

    B126:

    B127:
        return Result();

    B161:
        CallIndirect(x9);
        if (x0 == 0) goto B140;

    B129:
        if (x0 == 0) goto B140;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B140;
        _ = UnityEngine.Transform.position;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B127;
        _ = UnityEngine.AI.NavMeshHit.position;
        if ((w8 & (1UL << 0)) == 0) goto B184;
        if (w8 == 0) goto B185;

    B183:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B138;

    B135:
        goto B127;

    B184:
        UnresolvedCall();
        if (w8 != 0) goto B183;

    B185:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B135;

    B138:
        if (x0 == 0) goto B140;
        Mysekai.NPCAvatarView.ForceSetPosition(/* … */);
        goto B127;

    B140:
        UnresolvedCall();

    B141:
        UnresolvedCall();

    B142:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ForceSetPosition(Vector3 position)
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
        TailCall(Sekai.Mysekai.NPCAvatarView.ForceSetPosition);

    B8:
        UnresolvedCall();
    }

    public void ForceSetTweetData(int tweetId)
    {
        if (w1 == 0) goto B4;
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void ForceUpdateBirthdayWaitTalk()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.UpdateObjectiveBirthdayParty);

    B3:
        UnresolvedCall();
    }

    public void ForceUpdateCommunicationWhileDoingWaitObjective(NPCAvatarAITalkData aiModelAITalkData)
    {
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarAIModel.ForceUpdateCommunicationWhileDoingWaitObjective(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void ForceUpdateCutSceneObjective()
    {
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.NPCAvatarModel.ForceUpdateCutSceneObjective);

    B7:
        UnresolvedCall();
    }

    public void ForceUpdateFreeWalkTutorialObjective(int defaultTalkId)
    {
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarAIModel.ForceUpdateTutorialRandomWalkObjective(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void ForceUpdateObjective()
    {
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x8 == 0) goto B7;
        if ((w9 & (1UL << 0)) != 0) goto B3;
        if (x19 == 0) goto B7;
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B3;
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAIModel.UpdateObjective(/* … */);

    B3:
        return;

    B7:
        UnresolvedCall();
    }

    private void ForceUpdateObjectiveForCommonFixtureTalk(int fixtureId, MasterMysekaiCharacterTalk masterTalk)
    {
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarAIModel.ChangeFixtureCommonTalkObjective(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void ForceUpdateObjectiveImmediatelyTimeline(string timelineAssetBundleName, string timelineAssetName, MysekaiUniqueID fixtureUId, NPCAvatarPresenter mainCharacter, ICollection<NPCAvatarPresenter> npcAvatarPresenters, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
    {
        if (x8 == 0) goto B3;
        if (x25 == 0) goto B3;
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.UpdateObjectiveImmediattelyFixtureTimeline);

    B3:
        UnresolvedCall();
    }

    public void ForceUpdateRandomWalkBackObjective()
    {
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarAIModel.ForceUpdateRandomWalkBackTalkData(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void ForceUpdateSomeCharacterActionFixtureObjective(NPCAvatarAITalkData talkData)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.ForceUpdateSomeCharacterActionFixtureObjective);

    B3:
        UnresolvedCall();
    }

    public void ForceUpdateWaitingTutorialObjective(int tutorialTalkId)
    {
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarAIModel.ForceUpdateWaitingTutorialObjective(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void ForceUpdateWaitingTutorialObjective(int tutorialTalkId, Action onOverwriteTalk, bool restoreRotate = true)
    {
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarAIModel.ForceUpdateWaitingTutorialObjective(/* … */);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    private List<Vector3> GeneratePath(Vector3 target)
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
        UnresolvedCall();
        CallConstructor<UnityEngine.AI.NavMeshPath>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        UnityEngine.AI.NavMeshAgent.CalculatePath(/* … */);
        if (w0 == 0) goto B12;
        if (x21 == 0) goto B23;
        _ = UnityEngine.AI.NavMeshPath.corners;
        if (x0 == 0) goto B23;
        if (x19 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B53;

    B10:
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.LT) goto B10;
        goto B53;

    B12:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (x8 == 0) goto B23;
        _ = UnityEngine.AI.NavMeshHit.position;
        if (x20 == 0) goto B23;
        UnityEngine.AI.NavMeshAgent.CalculatePath(/* … */);
        if (w0 == 0) goto B53;
        if (x21 == 0) goto B23;
        _ = UnityEngine.AI.NavMeshPath.corners;
        System.Linq.Enumerable.Skip<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B23;
        if (x9 == 0) goto B68;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B70;
        if (ArmCondition.NE) goto B19;

    B68:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B26;
        goto B43;

    B22:
        // cmp w8, #0
        if (ArmCondition.LE) goto B53;

    B23:
        UnresolvedCall();

    B70:
        CallIndirect(x9);
        if (x0 == 0) goto B43;

    B26:

    B27:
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
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if (x20 == 0) goto B55;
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
        if (x19 == 0) goto B54;
        UnresolvedCall();
        if (x20 != 0) goto B27;

    B43:
        UnresolvedCall();
        goto B56;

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
        if (x20 != 0) goto B57;

    B53:
        return Result();

    B54:
        UnresolvedCall();
        goto B56;

    B55:
        UnresolvedCall();

    B56:

    B57:
        UnresolvedCall();
        goto B62;
        goto B62;
        goto B62;
        goto B62;
        goto B62;

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B45;
        goto B52;

    B66:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public INPCAvatarAIModel GetAIModelForCreateTalk()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private static List<Vector3> GetCandidatePositions(List<Vector3> currentPositions, Vector3 forwardDirection)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;
        if ((w9 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B71:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        UnityEngine.Quaternion.op_Multiply(/* … */);
        goto B12;

    B11:
        // fcmp s15, s0
        if (ArmCondition.HI) goto B33;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        _ = UnityEngine.AI.NavMeshHit.hit;
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if (x21 == 0) goto B41;
        UnresolvedCall();

    B22:
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        _ = UnityEngine.AI.NavMeshHit.hit;
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x21 == 0) goto B42;
        UnresolvedCall();
        // fcmp s15, s0
        if (ArmCondition.LS) goto B12;
        goto B34;

    B33:
        if (x21 == 0) goto B44;

    B34:
        if (w8 != 0) goto B37;
        if (x19 == 0) goto B45;
        UnresolvedCall();

    B37:
        Extensions.CollectionExtensions.RandomPick<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B43;
        UnresolvedCall();
        goto B4;

    B39:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B40:
        return Result();

    B41:
        UnresolvedCall();
        goto B46;

    B42:
        UnresolvedCall();
        goto B46;

    B43:
        UnresolvedCall();
        goto B46;

    B44:
        UnresolvedCall();
        goto B46;

    B45:
        UnresolvedCall();

    B46:

    B47:
        UnresolvedCall();
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B75;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B40;
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public string GetCurrentAnimationName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string GetCurrentMoveTypeMotionName()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarModel.GetCurrentMoveTypeMotionName);

    B5:
        UnresolvedCall();
    }

    public GridPosition GetCurrentSiteGridPosition()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B12;
        if (x9 == 0) goto B16;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B8;

    B16:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B14;

    B11:
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        _ = Mysekai.NPCAvatarPresenter.Position;
        TailCall(Sekai.Mysekai.ValueObjectConvertExtensions.ToGridPosition);

    B12:
        _ = Mysekai.NPCAvatarPresenter.Position;
        TailCall(Sekai.Mysekai.ValueObjectConvertExtensions.ToGridPosition);

    B17:
        CallIndirect(x9);
        if (x0 != 0) goto B11;

    B14:
        UnresolvedCall();
    }

    private float GetDistance(List<Vector3> positions)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B15;

    B14:
        if (w8 == 0) goto B10;

    B5:
        // cmp w20, w8
        if (ArmCondition.GE) goto B12;

    B15:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        goto B14;

    B10:
        UnresolvedCall();
        goto B5;

    B11:

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private void GetFixtureTalkList(List<FixtureController> result)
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
        if (x0 == 0) goto B89;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B89;
        if (x0 == 0) goto B89;
        MasterDataManager.GetMysekaiCharacterTalkFixtureCommonByCharacterUnitId(/* … */);
        if (x0 == 0) goto B89;
        if (w8 == 0) goto B80;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B72;
        if ((w9 & (1UL << 0)) != 0) goto B122;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B122:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B84;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B82;
        if (x0 == 0) goto B85;
        MasterDataManager.GetMysekaiCharacterTalkFixtureCommonMysekaiFixtureGroup(/* … */);
        if (x8 == 0) goto B83;
        if (w8 == 0) goto B8;
        if (x0 == 0) goto B87;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B88;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B22:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B123;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B123:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B55;
        if (x0 == 0) goto B56;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B22;

    B31:

    B32:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B86;
        // cmp w28, #7
        if (ArmCondition.EQ) goto B35;
        if (w28 != 0) goto B73;

    B35:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B81;
        if (x8 == 0) goto B81;
        if (x0 == 0) goto B81;
        Mysekai.FixtureManager.AnyExistsFixturesNonAlloc(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B139;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B41:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if ((w9 & (1UL << 0)) != 0) goto B126;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B46;
        goto B47;

    B126:
        if ((w9 & (1UL << 0)) != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B57;
        if (x0 == 0) goto B58;
        Mysekai.FixtureManager.GetFixtures(/* … */);
        goto B41;

    B50:

    B51:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 != 0) goto B93;
        // cmp w28, #3
        if (ArmCondition.EQ) goto B8;
        if (w28 == 0) goto B8;
        goto B73;

    B55:
        UnresolvedCall();
        goto B140;

    B56:
        UnresolvedCall();
        goto B140;

    B57:
        UnresolvedCall();
        goto B140;

    B58:
        UnresolvedCall();
        goto B140;
        goto B129;
        goto B129;
        goto B129;
        goto B129;
        goto B129;

    B129:
        // cmp w1, #1
        if (ArmCondition.NE) goto B137;
        UnresolvedCall();
        UnresolvedCall();
        goto B51;
        goto B131;
        goto B131;
        goto B131;
        goto B131;

    B131:
        // cmp w1, #1
        if (ArmCondition.NE) goto B135;
        UnresolvedCall();
        UnresolvedCall();
        goto B32;

    B72:

    B73:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B91;

    B133:
        // cmp w28, #0xa
        if (ArmCondition.EQ) goto B76;
        if (w28 != 0) goto B80;

    B76:
        if (x0 == 0) goto B89;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B89;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B89;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);

    B80:
        return;

    B135:

    B136:
        UnresolvedCall();
        goto B142;

    B137:

    B138:
        UnresolvedCall();
        goto B142;

    B81:
        UnresolvedCall();
        goto B140;

    B82:
        UnresolvedCall();
        goto B140;

    B83:
        UnresolvedCall();
        goto B140;

    B84:
        UnresolvedCall();
        goto B140;

    B85:
        UnresolvedCall();
        goto B140;

    B86:
        UnresolvedCall();
        goto B140;

    B87:
        UnresolvedCall();
        goto B140;

    B88:
        UnresolvedCall();
        goto B140;

    B89:
        UnresolvedCall();

    B93:
        UnresolvedCall();
        goto B140;

    B139:
        UnresolvedCall();

    B140:
        goto B138;
        goto B136;
        goto B153;
        goto B153;
        goto B117;
        goto B117;
        goto B153;
        goto B153;
        goto B117;
        goto B153;
        goto B153;
        goto B153;

    B117:

    B142:
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;
        goto B153;

    B153:
        // cmp w1, #1
        if (ArmCondition.NE) goto B155;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B133;

    B91:
        UnresolvedCall();

    B155:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public string GetIdleMotionName()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private string GetNameFromMaster(int characterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B7;
        _ = MasterGameCharacter.FullName;
        TailCall(System.String.Concat);

    B7:
        UnresolvedCall();
    }

    private NPCAvatarPresenter GetNearNPC()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (x0 == 0) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        goto B7;

    B40:

    B41:
        if (w8 == 0) goto B21;

    B6:
        // fcmp s0, s14
        if (ArmCondition.MI) goto B5;

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x22, x20
        if (ArmCondition.EQ) goto B7;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B26;
        _ = UnityEngine.Transform.position;
        if (x22 == 0) goto B24;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        goto B40;

    B21:
        UnresolvedCall();
        goto B6;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        return Result();

    B24:
        UnresolvedCall();
        goto B27;

    B25:
        UnresolvedCall();
        goto B27;

    B26:
        UnresolvedCall();

    B27:

    B28:
        UnresolvedCall();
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
        if (x20 == 0) goto B23;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private PlayerAvatarPresenter GetNearPlayer()
    {
        // Generated implementations: 2, 268 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        if (x20 == 0) goto B19;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (w0 == 0) goto B17;

    B9:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x21 != 0) goto B15;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        goto B18;

    B16:
        CallIndirect(x8);
        if (w0 != 0) goto B9;

    B17:

    B18:
        return Result();

    B19:
        UnresolvedCall();
    }

    public NPCRandomMoveRange GetRandomMoveDistance()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarModel.GetRandomMoveDistance);

    B5:
        UnresolvedCall();
    }

    private string GetRotateMotionFromTargetPosition(Vector3 targetPosition)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.forward;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.GetRotateMotionFromTargetRotation);

    B5:
        UnresolvedCall();
    }

    private string GetRotateMotionFromTargetRotation(float angle)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B7;
        // fcmp s8, s0
        if (ArmCondition.LS) goto B8;
        // fcmp s8, s0
        if (ArmCondition.LE) goto B9;
        // fcmp s8, s0
        if (ArmCondition.HI) goto B9;
        return Result();

    B7:
        return Result();

    B8:
        return Result();

    B9:
        // fcmp s8, s0
        if (ArmCondition.LE) goto B12;
        // fcmp s8, s0
        if (ArmCondition.HI) goto B12;
        return Result();

    B12:
        // fcmp s8, s0
        return Result();
    }

    public Transform GetViewTransform()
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
        TailCall(UnityEngine.Component.get_transform);

    B8:
        UnresolvedCall();
    }

    public void Hide()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarView.Hide);

    B3:
        UnresolvedCall();
    }

    public void HideAndCancelObjective()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        Mysekai.NPCAvatarView.Hide(/* … */);
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    public UniTask HideEmoticonAsync(bool isSendMultiplay = true)
    {
        // Async MoveNext: 1248 bytes, 83 blocks, 35 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Exsits x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x2
        // Async call: Sekai.Mysekai.NPCAvatarEmoticonPresenter.HideEmoticon x1
        // Generated implementations: 2, 1260 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool IsDisposed()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool IsEnableFreeLockOnIK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B7:
        return Result();

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B9:
        if (x8 == 0) goto B11;
        // cmp w8, #0x10
        return Result();

    B11:
        UnresolvedCall();
    }

    public bool IsEnableNavigateTalkIcon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.GetEnableTalkIcon);

    B8:
        UnresolvedCall();
    }

    private bool IsEnabledCancelCondition()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #4
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool IsFixtureActionState()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #0x13
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool IsGreetingBeforeState()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #2
        // ccmp w8, #5, #4, hs
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool IsInTargetFixtureRange(GridPosition gridPos)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B33;
        if (x8 == 0) goto B33;
        if (x20 == 0) goto B46;
        if (x0 == 0) goto B10;
        _ = Mysekai.FixtureController.IsDisposed;
        if ((w0 & (1UL << 0)) != 0) goto B46;
        if (x20 == 0) goto B46;
        Mysekai.FixtureController.GetSettableLayoutType(/* … */);
        // cmp w8, #4
        if (ArmCondition.NE) goto B11;

    B46:

    B10:
        return Result();

    B11:
        _ = Mysekai.FixtureController.SystemFixtureType;
        if ((w9 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();
        goto B14;

    B48:

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        // cmp w21, #2
        // tst w9, w8
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        _ = Mysekai.FixtureController.BoundingBox;
        Mysekai.GridPosition.op_Subtraction(/* … */);
        _ = Mysekai.FixtureController.BoundingBox;
        Mysekai.GridPosition.op_Addition(/* … */);
        // cmp w24, w25, sxtb
        if (ArmCondition.GE) goto B22;
        goto B51;

    B22:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        // cmp w9, w8, sxtb

    B51:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        // cmp w8, w21, asr #24
        if (ArmCondition.GE) goto B29;
        goto B52;

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        // cmp w8, w20, asr #24

    B52:
        goto B10;

    B33:
        UnresolvedCall();
    }

    public bool IsInitialized()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B6:
        if (x8 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        // cmp x8, #0
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private static bool IsNavigable(Vector3 position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B6;
        _ = UnityEngine.AI.NavMeshHit.hit;

    B6:
        return Result();
    }

    private bool IsNeedTeleportCurrentPosition()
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B79;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x8 == 0) goto B123;
        if (x8 == 0) goto B123;
        if (x0 == 0) goto B123;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B79;
        if (x9 == 0) goto B109;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B110;
        if (ArmCondition.NE) goto B9;

    B109:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B111;
        goto B123;

    B110:
        CallIndirect(x9);
        if (x0 == 0) goto B123;

    B111:
        _ = Mysekai.NPCAvatarView.Position;
        if (x24 == 0) goto B123;
        _ = Mysekai.MysekaiSiteModel.SitePosition;
        Mysekai.ValueObjectConvertExtensions.ToGridPosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B114;
        UnresolvedCall();

    B114:
        // cmp w8, #1
        if (ArmCondition.NE) goto B77;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B123;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B123;
        if (x9 == 0) goto B116;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B23;

    B116:
        UnresolvedCall();
        goto B117;

    B26:

    B117:
        CallIndirect(x9);

    B28:
        if (x22 == 0) goto B84;
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B121;
        if (x25 == 0) goto B85;
        if (x9 == 0) goto B41;

    B39:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B42;
        if (ArmCondition.NE) goto B39;

    B41:
        UnresolvedCall();
        goto B43;

    B42:

    B43:
        CallIndirect(x8);
        if (x0 == 0) goto B87;
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        if (w8 != 0) goto B48;
        UnresolvedCall();

    B48:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B82;
        if (x0 == 0) goto B82;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B82;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B86;
        _ = Mysekai.NPCAvatarView.Position;
        if ((w8 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();

    B53:
        if (w8 != 0) goto B57;
        UnresolvedCall();

    B57:
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B83;
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B83;
        _ = UnityEngine.AI.NavMeshAgent.radius;
        // fcmp s1, s0
        if (ArmCondition.PL) goto B28;
        if (x24 != 0) goto B68;
        goto B75;

    B121:
        if (x24 == 0) goto B75;

    B68:
        if (x9 == 0) goto B72;

    B70:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B73;
        if (ArmCondition.NE) goto B70;

    B72:
        UnresolvedCall();
        goto B74;

    B73:

    B74:
        CallIndirect(x8);

    B75:
        if (x23 != 0) goto B90;
        // cmp w8, #4
        if (ArmCondition.NE) goto B80;

    B77:
        _ = Mysekai.MysekaiSiteModel.WalkableGridPositionList;
        if (x0 == 0) goto B123;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B81;

    B79:

    B80:
        return Result();

    B81:
        Mysekai.NPCAvatarPresenter.IsInTargetFixtureRange(/* … */);
        goto B80;

    B82:
        UnresolvedCall();
        goto B88;

    B83:
        UnresolvedCall();
        goto B88;

    B123:
        UnresolvedCall();

    B84:
        UnresolvedCall();
        goto B88;

    B85:
        UnresolvedCall();
        goto B88;

    B86:
        UnresolvedCall();
        goto B88;

    B87:
        UnresolvedCall();

    B88:

    B90:
        UnresolvedCall();
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;
        goto B103;

    B103:
        // cmp w1, #1
        if (ArmCondition.NE) goto B107;
        UnresolvedCall();
        UnresolvedCall();
        if (x24 != 0) goto B68;
        goto B75;

    B107:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool IsOnNavMesh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B8;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        if (x19 == 0) goto B8;
        TailCall(UnityEngine.AI.NavMeshAgent.get_isOnNavMesh);

    B8:
        UnresolvedCall();
    }

    public void IsOverPrioritySomeCharacter(bool isOverPrioritySomeCharacter)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    private bool IsOverlapOtherNpc()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = ClientConfig.Mysekai.CharacterOverlapDistance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B32:

    B33:
        if (w8 == 0) goto B18;

    B5:
        // fcmp s0, s8
        if (ArmCondition.MI) goto B19;

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B34:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x22, x19
        if (ArmCondition.EQ) goto B6;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (x22 == 0) goto B21;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        goto B32;

    B18:
        UnresolvedCall();
        goto B5;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B30;
        goto B20;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsOverlapWithOtherCharacter(Vector3 position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = ClientConfig.Mysekai.CharacterOverlapDistance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x0 == 0) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B6;

    B31:

    B32:
        if (w8 == 0) goto B18;

    B5:
        // fcmp s0, s11
        if (ArmCondition.MI) goto B19;

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        // cmp x0, x19
        if (ArmCondition.EQ) goto B6;
        if (x0 == 0) goto B21;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        goto B31;

    B18:
        UnresolvedCall();
        goto B5;

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B26;
        goto B26;
        goto B26;
        goto B26;

    B26:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B29;
        goto B20;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsSomeCharacterTalkData()
    {
        if (x8 == 0) goto B8;
        if (x9 == 0) goto B8;
        if (x8 == 0) goto B7;
        if (x9 == 0) goto B6;
        // cmp w9, #2
        if (ArmCondition.HS) goto B6;
        return Result();

    B6:
        // cmp w8, #6
        // ccmp w8, #3, #4, ne
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private bool IsValidIKState()
    {
        if (x8 == 0) goto B8;
        // cmp w9, #0x14
        if (ArmCondition.HI) goto B7;
        // tst w10, w11
        if (ArmCondition.EQ) goto B4;
        return Result();

    B4:
        // tst w8, w9
        if (ArmCondition.EQ) goto B7;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.NPCAvatarView.get_IsEnabledIK);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private bool IsValidSomeCharacterCommunicationEntryGate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B17;
        if (x20 == 0) goto B22;
        // cmp w9, #7
        if (ArmCondition.NE) goto B13;
        if (x0 == 0) goto B25;
        _ = Mysekai.FixtureController.IsDisposed;
        if ((w0 & (1UL << 0)) == 0) goto B27;

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B11;
        goto B17;

    B27:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;

    B11:
        Mysekai.FixtureManager.GetGateFixture(/* … */);
        // cmp x20, x0
        if (ArmCondition.EQ) goto B22;
        if (x8 == 0) goto B17;

    B13:
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        // cmp w8, #3
        // ccmp w8, #0x10, #4, ne
        return Result();

    B22:
        return Result();

    B17:
        UnresolvedCall();
    }

    private bool IsValidSomeCharacterCommunicationMainStateType()
    {
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LE) goto B4;
        // cmp w8, #0xb
        if (ArmCondition.HS) goto B10;
        return Result();

    B4:
        // cmp w8, #2
        if (ArmCondition.HS) goto B10;
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    private bool IsValidSomeCharacterCommunicationSubSingleFixture()
    {
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B7;
        // cmp w8, #2
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B9;
        // cmp w8, #0xc
        if (ArmCondition.HI) goto B11;

    B7:
        return Result();

    B11:
        return Result();

    B9:
        UnresolvedCall();
    }

    private bool IsValidSomeCharacterCommunicationSubStateType()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #0x15
        return Result();

    B5:
        UnresolvedCall();
    }

    private bool IsValidSomeCharacterCommunicationTalkType()
    {
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B5;
        // cmp w8, #0xf
        if (ArmCondition.HI) goto B8;

    B5:
        return Result();

    B8:
        return Result();

    B6:
        UnresolvedCall();
    }

    private bool IsValidSomeCharacterCommunicationTime()
    {
        if (x8 == 0) goto B5;
        _ = UnityEngine.Time.time;
        // fcmp s8, s0
        if (ArmCondition.LS) goto B3;
        return Result();

    B3:
        if (x8 == 0) goto B5;
        _ = ClientConfig.Mysekai.CharacterCommunicationRefreshTime;
        _ = UnityEngine.Time.time;
        // fcmp s1, s0
        return Result();

    B5:
        UnresolvedCall();
    }

    public void LookAt(Vector3 targetPosition)
    {
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarView.LookAt(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B4:
        return;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.NPCAvatarView.ResetMagicaBoneCloth);

    B9:
        UnresolvedCall();
    }

    public void LookAtNavMeshCorner(float npcLookAtTime)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarView.LookAtNavMeshCorner);

    B5:
        UnresolvedCall();
    }

    private UniTask MoveNextPosition(MovePositionData nextPosition, CancellationToken moveStackCancellationToken, CancellationToken ct)
    {
        // Async MoveNext: 1408 bytes, 97 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.NPCAvatarAIModel.SetRecalcucatePathAndMove x1
        // Async call: Sekai.Mysekai.NPCAvatarAutoMoveState.UpdatePosition x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeState x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetDestinationIfMoving x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetupMoveNavMesh x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_CurrentState x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_CurrentStateType x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_NavMeshAgent x3
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x2
        // Async call: UnityEngine.AI.NavMeshAgent.get_isOnNavMesh x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_remainingDistance x1
        // Async call: UnityEngine.AI.NavMeshAgent.set_autoBraking x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Transform.get_position x1
        // Generated implementations: 2, 1420 bytes total.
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

    public UniTask<NPCAvatarMoveResult> MoveToTargetAsync(CancellationToken destroyCancellationToken)
    {
        // Async MoveNext: 2236 bytes, 161 blocks, 60 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCancel x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ChangeState x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.IsDisposed x2
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.MoveNextPosition x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.SetupMoveNavMesh x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.TryGeneratePath x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.get_NavMeshAgent x2
        // Async call: Sekai.Mysekai.NPCAvatarView.HasNextCorner x1
        // Async call: Sekai.Mysekai.NPCAvatarView.StepNextPosition x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x3
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_destination x1
        // Async call: UnityEngine.AI.NavMeshAgent.get_isOnNavMesh x1
        // Generated implementations: 2, 2328 bytes total.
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

    public UniTask MultiCreateFixtureTimelineForNPCAsync(NPCFixtureTimelineOccuredPayload payload, FixtureController fixture, List<NPCAvatarPresenter> characters, NPCAvatarPresenter mainCharacter, bool startedFixtureTimelineOccured)
    {
        // Async MoveNext: 1100 bytes, 67 blocks, 26 conditional branches.
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.Timeline.FixtureTimelineFactory.CreateFixtureTimelineForNPCAsync x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1112 bytes total.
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

    public UniTask MultiCreateImmediateFixtureTimelineForNPCAsync(NPCFixtureTimelineOccuredPayload payload, FixtureController fixture, List<NPCAvatarPresenter> characters, NPCAvatarPresenter mainCharacter, bool startedFixtureTimelineOccured)
    {
        // Async MoveNext: 1080 bytes, 67 blocks, 26 conditional branches.
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose x1
        // Async call: Sekai.Mysekai.Timeline.FixtureTimelineFactory.ImmediateCreateFixtureTimelineForNPCAsync x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1092 bytes total.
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

    private void OnCompleteSomeCharacterCommunication()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;
    }

    public void OnMultiPlayUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B32;
        UnresolvedCall();
        UnresolvedCall();

    B32:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B7:
        if (x8 == 0) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B31;
        Mysekai.NPCAvatarView.UpdateCollisionBox2D(/* … */);
        if (x0 == 0) goto B31;
        Mysekai.NPCAvatarView.UpdateView(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B20;
        if (x8 == 0) goto B31;

    B20:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (w8 == 0) goto B26;

    B23:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B27;
        goto B31;

    B9:
        return;

    B25:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B31;

    B27:
        if (x8 == 0) goto B31;
        if (x0 == 0) goto B31;
        UnityEngine.AI.NavMeshAgent.set_obstacleAvoidanceType(/* … */);

    B30:
        Mysekai.NPCAvatarPresenter.UpdateNpcDither(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.UpdateIK);

    B31:
        UnresolvedCall();
    }

    private void OnReceiveTweetUI(MysekaiEventDataBase obj)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B26:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarPresenter.<>c__DisplayClass101_0>(/* … */);
        if (x20 == 0) goto B23;
        if (x22 == 0) goto B8;
        // cmp w11, w9
        if (ArmCondition.HS) goto B10;
        // cmp w11, w9
        if (ArmCondition.LO) goto B11;

    B6:
        // cmp x9, x8
        UnresolvedCall();
        if (x8 != 0) goto B12;
        goto B9;

    B8:
        UnresolvedCall();
        if (x8 != 0) goto B12;

    B9:
        return;

    B10:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B6;

    B11:
        UnresolvedCall();
        if (x8 == 0) goto B9;

    B12:
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B9;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B23;
        return;

    B23:
        UnresolvedCall();
    }

    public void OnUpdate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();

    B27:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B9;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B7:
        if (x8 == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        _ = UnityEngine.Time.deltaTime;
        if (x0 == 0) goto B26;
        Mysekai.NPCAvatarView.UpdateCollisionBox2D(/* … */);
        if (x0 == 0) goto B26;
        Mysekai.NPCAvatarView.UpdateView(/* … */);
        if (x0 == 0) goto B15;
        Mysekai.NPCAvatarStateMachine.OnUpdate(/* … */);

    B15:
        if ((w8 & (1UL << 0)) == 0) goto B19;
        if (w8 == 0) goto B20;

    B17:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;
        goto B26;

    B19:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B21:
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.AI.NavMeshAgent.set_obstacleAvoidanceType(/* … */);
        Mysekai.NPCAvatarPresenter.UpdateNpcDither(/* … */);
        Mysekai.NPCAvatarPresenter.UpdateIK(/* … */);
        Mysekai.NPCAvatarPresenter.TryResetNavMesh(/* … */);
        Mysekai.NPCAvatarPresenter.TryCancelIfCharacterOverlap(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        Mysekai.NPCAvatarPresenter.TrySomeCharacterCommunication(/* … */);
        // cmp w0, #1
        if (ArmCondition.NE) goto B25;

    B9:
        return;

    B25:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.TryGreeting);

    B26:
        UnresolvedCall();
    }

    public UniTask PlayAnimation(string animName, float animationSpeed = 1, float animationBlendTime = 0.5, CancellationToken ct)
    {
        // Async MoveNext: 972 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarView.PlayAnimationAsync x1
        // Generated implementations: 2, 984 bytes total.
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

    public UniTask PlaySomeCharacterCommunication(CancellationToken ct)
    {
        // Async MoveNext: 1092 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController..ctor x1
        // Async call: Sekai.Mysekai.SomeCharacterCommunication.NPCAvatarSomeCharacterCommunicationLuaController.SetUpAndPlayAsync x1
        // Async call: System.Action..ctor x1
        // Generated implementations: 2, 1104 bytes total.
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

    public void RemoveTalkIcon()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B8:
        if (x20 == 0) goto B12;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.RemoveTalkIcon);

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void ResetFacial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.NPCAvatarDefaultFacialDataStore.FindBy(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B8;
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B12;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B10:
        if (x0 == 0) goto B20;
        Mysekai.NPCAvatarView.ChangeLipSyncPattern(/* … */);

    B12:
        Mysekai.NPCAvatarDefaultFacialDataStore.FindBy(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (w8 == 0) goto B17;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;

    B15:
        return;

    B16:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B18:
        if (x0 == 0) goto B20;
        TailCall(Sekai.Mysekai.NPCAvatarView.ChangeEyePattern);

    B20:
        UnresolvedCall();
    }

    public void ResetMagicaBoneCloth()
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
        TailCall(Sekai.Mysekai.NPCAvatarView.ResetMagicaBoneCloth);

    B8:
        UnresolvedCall();
    }

    public void SetBirthdayLua(string lua)
    {
        if (x0 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void SetBlink(string patternName, bool state)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetBlinkEnabled);

    B5:
        UnresolvedCall();
    }

    public void SetBlinkEnabled(bool isEnable)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetCanInterruptTalkData(bool enable, NPCObjectiveType type)
    {
        if (x8 == 0) goto B5;
        if (x21 == 0) goto B5;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);

    B5:
        UnresolvedCall();
    }

    public void SetChangeSiteData(MysekaiSiteType targetSiteType)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetCompleteFirstTalk()
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private void SetDestinationIfMoving(MovePositionData target)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B28;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B6:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B31;
        if (w9 == 0) goto B32;

    B30:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B15;
        goto B28;

    B31:
        UnresolvedCall();
        if (w9 != 0) goto B30;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B15:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Behaviour.enabled;
        if (w0 == 0) goto B22;
        if ((w8 & (1UL << 0)) == 0) goto B35;
        if (w9 == 0) goto B36;

    B34:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B25;
        goto B28;

    B22:
        return;

    B35:
        UnresolvedCall();
        if (w9 != 0) goto B34;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B28;

    B25:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        TailCall(UnityEngine.AI.NavMeshAgent.SetDestination);

    B28:
        UnresolvedCall();
    }

    public void SetEnableStopWhenIdleState(bool state)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetEnableSyncTransformRotate(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B11;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B7:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B11;
        TailCall(CP.Realtime.NetworkTransformView.UpdateSyncInfo);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void SetEnableTalkIcon(bool enable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.SetEnableTalkIcon);

    B8:
        UnresolvedCall();
    }

    public void SetEnableTransformView(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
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
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B10:
        UnresolvedCall();
    }

    public void SetEnableTutorialTalkIcon(bool enable)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.SetEnableTutorialTalkIcon);

    B8:
        UnresolvedCall();
    }

    private void SetFreeLookIKTarget(Transform target)
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        Mysekai.NPCAvatarView.SetCharaIKTarget(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public void SetIKEnabled(bool isOn)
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
        TailCall(Sekai.Mysekai.NPCAvatarView.SetCharacterIsEnableIK);

    B8:
        UnresolvedCall();
    }

    public void SetIKTarget(Transform target)
    {
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetCharaIKTarget);

    B2:
        UnresolvedCall();
    }

    public UniTask<bool> SetIKTargetAsync(Transform target, CancellationToken ct)
    {
        // Async MoveNext: 668 bytes, 28 blocks, 9 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarView.SetCharaIKTargetAsync x1
        // Generated implementations: 2, 760 bytes total.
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

    private bool SetIKTargetFixture()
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
        if (x8 == 0) goto B44;
        // cmp w8, #1
        if (ArmCondition.NE) goto B41;
        if (x20 == 0) goto B44;
        UnresolvedCall();
        if (w0 == 0) goto B8;
        // cmp w2, #1
        if (ArmCondition.LT) goto B9;
        System.Array.Clear(/* … */);
        goto B9;

    B8:

    B9:
        Mysekai.NPCAvatarPresenter.GetFixtureTalkList(/* … */);
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (x0 == 0) goto B44;
        Mysekai.NPCAvatarView.GetIKTarget(/* … */);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B21;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B21;

    B14:
        if (x20 == 0) goto B44;
        _ = UnityEngine.Transform.position;
        if (w8 == 0) goto B54;
        Mysekai.NPCAvatarPresenter.FindFixtureAtSamePosition(/* … */);
        if (x0 != 0) goto B19;
        goto B21;

    B54:
        UnresolvedCall();
        Mysekai.NPCAvatarPresenter.FindFixtureAtSamePosition(/* … */);
        if (x0 == 0) goto B21;

    B19:
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B21:
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B24;

    B55:

    B56:
        if (w8 == 0) goto B35;

    B23:
        // fcmp s0, s14
        // fcmp s0, s15
        // cmp w8, #0

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        if ((w9 & (1UL << 0)) != 0) goto B57;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B57:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B43;
        _ = Mysekai.FixtureController.GlobalPosition;
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        goto B55;

    B35:
        UnresolvedCall();
        goto B23;

    B36:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B37:
        if (x20 == 0) goto B41;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B44;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (x0 == 0) goto B44;
        Mysekai.NPCAvatarView.SetCharaIKTarget(/* … */);
        goto B42;

    B41:

    B42:
        return Result();

    B43:
        UnresolvedCall();

    B44:
        UnresolvedCall();
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B37;
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool SetIKTargetNpc()
    {
        Mysekai.NPCAvatarPresenter.GetNearNPC(/* … */);
        if (x0 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B16;

    B14:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B15:
        if (x19 != 0) goto B11;
        goto B13;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B8:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.transform;
        if (x19 == 0) goto B13;

    B11:
        UnresolvedCall();
        if (x0 == 0) goto B13;
        Mysekai.NPCAvatarView.SetCharaIKTarget(/* … */);
        // cmp x20, #0
        return Result();

    B13:
        UnresolvedCall();
    }

    public void SetImmediatelyExecuteNextObjective(bool enable)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void SetLastSomeCharacterCommunicationTime(float time)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetLipSyncEnabled(bool state, CriAtomExOutputAnalyzer analyzer)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetLipSyncEnabled);

    B5:
        UnresolvedCall();
    }

    public void SetLocalRotation(Quaternion euler)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetLocalRotation);

    B5:
        UnresolvedCall();
    }

    public void SetMeshRendererUpdateWhenOffScreen(bool isEnable)
    {
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B3;
        return;

    B3:
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetMeshRendererUpdateWhenOffScreen);

    B5:
        UnresolvedCall();
    }

    public void SetNavMesh(bool state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x8 == 0) goto B9;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return;

    B6:
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B9:
        UnresolvedCall();
    }

    public void SetParent(Transform parent, bool worldPositionStays = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetParent);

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

    public void SetParent(Transform parent, bool worldPositionStays, Vector3 localPosition)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetParent);

    B5:
        UnresolvedCall();
    }

    public void SetSiteChangeObjective(NPCAvatarPresenter npc)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.SetSiteChangeObjective);

    B3:
        UnresolvedCall();
    }

    public void SetTalkEnabled(bool state)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetTalkIKEnabled(bool enabled)
    {
        return;
    }

    public void SetTransparencyEnabled(bool isShow)
    {
        if (x0 == 0) goto B3;
        Mysekai.NPCAvatarView.SetTransparencyEnabled(/* … */);
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void SetTutorialForceOccurRandomMove(bool state)
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void SetUpForMulti(int characterId, NPCAvatarView npcAvatarView, int visitCount)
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
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterGameCharacterUnit(/* … */);
        if (x0 == 0) goto B61;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        MasterDataManager.GetMasterMysekaiCharacterTalkMotion(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B7;
        Mysekai.NPCAvatarPresenter.CreateDummyTalkMotion(/* … */);
        UnresolvedCall();

    B7:
        Mysekai.NPCAvatarPresenter.GetNameFromMaster(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B50;
        if (x22 == 0) goto B50;
        if (x24 == 0) goto B50;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B50;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x22 == 0) goto B50;
        Mysekai.NPCAvatarStateMachine.Setup(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        // cmp w8, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarAIController>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B50;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x21 == 0) goto B50;
        Mysekai.NPCAvatarAIController.StartAIAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        goto B68;

    B61:
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        if (w9 != 0) goto B63;
        UnresolvedCall();

    B63:
        UnityEngine.Debug.LogError(/* … */);
        Mysekai.NPCAvatarPresenter.CreateDummyTalkMotion(/* … */);
        UnresolvedCall();
        goto B75;

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        if (x0 == 0) goto B50;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B50;
        if (x9 == 0) goto B65;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B65:
        UnresolvedCall();
        goto B66;

    B32:

    B66:
        CallIndirect(x9);
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B67;
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarAIController>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B50;
        _ = UnityEngine.Component.transform;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B50;
        _ = System.Threading.CancellationTokenSource.Token;
        if (x21 == 0) goto B50;
        Mysekai.NPCAvatarAIController.StartAIAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);

    B67:

    B68:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B50;
        Mysekai.AvatarDataStore.SetNpc(/* … */);
        if (x8 == 0) goto B50;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B50;
        Mysekai.EventDispatcher.Register(/* … */);
        Mysekai.MysekaiGraphicsConfigLoader.LoadFromResource(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B45;
        if (w8 == 0) goto B46;

    B43:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
        goto B75;

    B45:
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B46:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B75;

    B47:
        if (x0 == 0) goto B50;
        Mysekai.NPCAvatarView.ResetMagicaBoneCloth(/* … */);

    B75:
        return;

    B50:
        UnresolvedCall();
    }

    public void SetVisitCount(int visitCount)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    public void SetupMoveNavMesh(NPCAvatarMoveSpeedType moveSpeedType = (NPCAvatarMoveSpeedType)1)
    {
        if (x0 == 0) goto B12;
        Mysekai.NPCAvatarModel.GetMoveSpeed(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B3:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B7;
        goto B12;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B12;

    B7:
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UnityEngine.AI.NavMeshAgent.isOnNavMesh;
        if (w0 == 0) goto B11;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetupMoveNavMeshParameter);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void SetupMoveNavMeshParameter(float speed)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B25;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B6:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.AI.NavMeshAgent.set_isStopped(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if (w9 == 0) goto B29;

    B27:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B14;
        goto B25;

    B28:
        UnresolvedCall();
        if (w9 != 0) goto B27;

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B14:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        UnityEngine.AI.NavMeshAgent.set_acceleration(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B32;
        if (w9 == 0) goto B33;

    B31:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;
        goto B25;

    B32:
        UnresolvedCall();
        if (w9 != 0) goto B31;

    B33:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B25;

    B22:
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        TailCall(UnityEngine.AI.NavMeshAgent.set_speed);

    B25:
        UnresolvedCall();
    }

    public void SetupMoveNonNavMesh(NPCAvatarMoveSpeedType moveSpeedType = (NPCAvatarMoveSpeedType)2)
    {
        if (x8 == 0) goto B5;
        return;

    B5:
        UnresolvedCall();
    }

    private NPCAvatarView SetupViewObject(int characterUnitId, int categoryId, Transform parent)
    {
        TailCall(Sekai.Utility.AvatarUtility.CreateAndSetupNPCAvatarView);
    }

    public void Show()
    {
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        Mysekai.NPCAvatarView.Show(/* … */);
        if (x8 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        Mysekai.NPCAvatarPresenter.IsNeedTeleportCurrentPosition(/* … */);
        if (w0 != 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B15:
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;

    B16:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.TryTeleportToNearestCharacterPosition);

    B17:
        Mysekai.NPCAvatarPresenter.TeleportToNearestMovablePosition(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B18:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B16;

    B19:
        return;

    B11:
        UnresolvedCall();
    }

    public void ShowEditor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B7;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (x0 == 0) goto B7;
        TailCall(Sekai.Mysekai.NPCAvatarView.ShowEditor);

    B7:
        UnresolvedCall();
    }

    public UniTask ShowEmoticonAsync(string label, Camera targetCamera, bool isPlaySE = true, CancellationToken ct, bool isSendMultiplay = true, bool useRootTransform = false)
    {
        // Async MoveNext: 1836 bytes, 127 blocks, 50 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Exsits x1
        // Async call: Sekai.Mysekai.Multi.MysekaiMultiplayRoomController.get_Room x2
        // Async call: Sekai.Mysekai.NPCAvatarEmoticonPresenter..ctor x1
        // Async call: Sekai.Mysekai.NPCAvatarEmoticonPresenter.ShowEmoticonAsync x1
        // Async call: System.Threading.CancellationToken.op_Equality x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Generated implementations: 2, 1848 bytes total.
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

    public UniTask ShowWarpEffect(bool showsAvatar, float animationDelayTime, CancellationToken token, Action onFinish)
    {
        // Async MoveNext: 968 bytes, 60 blocks, 25 conditional branches.
        // Async call: Sekai.Mysekai.NPCAvatarView.ShowWarpEffect x1
        // Generated implementations: 2, 980 bytes total.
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
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.NPCAvatarView.ShowWarpEffectImmediately);

    B2:
        return;
    }

    private void StartPhotoMode()
    {
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B14;
        if (x8 == 0) goto B5;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        Mysekai.NPCAvatarAITalkData.CreatePhotoShotTalkData(/* … */);
        Mysekai.NPCAvatarAIModel.SetAITalkData(/* … */);

    B14:
        return;

    B5:
        UnresolvedCall();
    }

    public void Stop()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;
        goto B8;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B6:
        if (x0 == 0) goto B12;
        Mysekai.NPCAvatarView.SetStopNavMeshAgent(/* … */);

    B8:
        if (x8 == 0) goto B12;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B12:
        UnresolvedCall();
    }

    public void StopMotion()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarView.StopMotion);

    B5:
        UnresolvedCall();
    }

    private void TeleportToNearestMovablePosition()
    {
        // Generated implementations: 1, 140 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B56;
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

    B56:
        UnresolvedCall();
        CallConstructor<Mysekai.NPCAvatarPresenter.<>c__DisplayClass180_0>(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        if (x0 == 0) goto B48;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B12;
        if (x9 == 0) goto B51;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B8;

    B51:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B23;
        goto B48;

    B12:
        if (x8 == 0) goto B48;
        if (x8 == 0) goto B48;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B36;

    B16:
        if (w8 == 0) goto B37;

    B17:
        if ((w8 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CP.LogUtility.LogError(/* … */);
        goto B47;

    B52:
        CallIndirect(x9);
        if (x0 == 0) goto B48;

    B23:
        _ = Mysekai.MysekaiSiteModel.WalkableGridPositionList;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B47;
        Mysekai.NPCAvatarPresenter.GetCurrentSiteGridPosition(/* … */);
        if (x20 == 0) goto B48;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (x22 == 0) goto B48;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B48;
        if (x20 == 0) goto B48;
        // cmp w8, #1
        if (ArmCondition.LT) goto B47;

    B53:
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 != 0) goto B39;
        // cmp x22, x8
        if (ArmCondition.LT) goto B53;
        goto B47;

    B35:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B36:
        UnresolvedCall();
        if (w8 != 0) goto B17;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B39:
        _ = UnityEngine.AI.NavMeshHit.position;
        if ((w8 & (1UL << 0)) == 0) goto B43;
        if (w8 == 0) goto B44;

    B41:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B45;
        goto B47;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B41;

    B44:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B47;

    B45:
        if (x0 == 0) goto B48;
        Mysekai.NPCAvatarView.ForceSetPosition(/* … */);

    B47:
        return;

    B48:
        UnresolvedCall();
    }

    private void TeleportToNearestMovablePositionWithoutOverlap()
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
        _ = Mysekai.Site.SiteManager.Instance;
        if (x8 == 0) goto B143;
        if (x8 == 0) goto B143;
        if (x0 == 0) goto B143;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B177;
        if (x9 == 0) goto B165;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B176;
        if (ArmCondition.NE) goto B8;

    B165:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 == 0) goto B177;

    B11:
        _ = Mysekai.MysekaiSiteModel.WalkableGridPositionList;
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B186;
        _ = Mysekai.NPCAvatarPresenter.Position;
        Mysekai.ValueObjectConvertExtensions.ToGridPosition(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B144;
        if (x21 == 0) goto B81;
        goto B16;

    B168:
        if (ArmCondition.EQ) goto B174;

    B16:
        if (w8 != 0) goto B169;
        UnresolvedCall();

    B169:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B20;
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B24;
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B28;
        UnresolvedCall();

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B32;
        UnresolvedCall();

    B32:
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B36;
        UnresolvedCall();

    B36:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B40;
        UnresolvedCall();

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B44;
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B48;
        UnresolvedCall();

    B48:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 == 0) goto B168;
        UnresolvedCall();
        goto B168;

    B81:
        if (w8 != 0) goto B83;
        UnresolvedCall();

    B83:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B143;
        if (w8 != 0) goto B86;
        UnresolvedCall();

    B86:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B143;
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B143;
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B143;
        if (w8 != 0) goto B95;
        UnresolvedCall();

    B95:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B143;
        if (w8 != 0) goto B98;
        UnresolvedCall();

    B98:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B143;
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B143;
        if (w8 != 0) goto B104;
        UnresolvedCall();

    B104:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B143;
        if (w8 != 0) goto B172;
        UnresolvedCall();

    B172:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B143;
        if (ArmCondition.NE) goto B81;

    B174:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (x20 == 0) goto B143;
        MasterDataManager.GetMasterMysekaiSite(/* … */);
        if (x0 == 0) goto B127;
        if (x21 == 0) goto B143;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B110:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B141;
        if ((w9 & (1UL << 0)) != 0) goto B175;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B115;
        goto B116;

    B175:
        if ((w9 & (1UL << 0)) != 0) goto B116;

    B115:
        UnresolvedCall();

    B116:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        if (w8 != 0) goto B118;
        UnresolvedCall();

    B118:
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B110;
        _ = UnityEngine.AI.NavMeshHit.position;
        Mysekai.NPCAvatarPresenter.IsOverlapWithOtherCharacter(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B110;
        if ((w8 & (1UL << 0)) != 0) goto B122;
        UnresolvedCall();

    B122:
        if (w8 != 0) goto B124;
        UnresolvedCall();

    B124:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B138;
        if (x8 == 0) goto B148;
        goto B139;

    B176:
        CallIndirect(x9);
        if (x0 != 0) goto B11;

    B177:
        if (x8 == 0) goto B183;
        if ((w8 & (1UL << 0)) == 0) goto B184;

    B179:
        if (w8 == 0) goto B63;

    B56:
        if ((w8 & (1UL << 0)) != 0) goto B58;

    B180:
        UnresolvedCall();

    B58:
        if (w8 != 0) goto B182;
        UnresolvedCall();

    B182:
        goto B191;

    B183:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B179;

    B184:
        UnresolvedCall();
        if (w8 != 0) goto B56;

    B63:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B180;
        goto B58;

    B186:
        if (x8 == 0) goto B192;
        if ((w8 & (1UL << 0)) == 0) goto B193;

    B188:
        if (w8 == 0) goto B194;

    B189:
        if ((w8 & (1UL << 0)) == 0) goto B195;

    B190:
        if (w8 == 0) goto B196;

    B77:

    B191:
        TailCall(CP.LogUtility.LogError);

    B192:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B188;

    B193:
        UnresolvedCall();
        if (w8 != 0) goto B189;

    B194:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B190;

    B195:
        UnresolvedCall();
        if (w8 != 0) goto B77;

    B196:
        UnresolvedCall();
        goto B77;

    B127:
        if (x8 == 0) goto B133;
        if ((w8 & (1UL << 0)) == 0) goto B134;

    B129:
        if (w8 == 0) goto B135;

    B130:
        if ((w8 & (1UL << 0)) == 0) goto B136;

    B131:
        if (w8 == 0) goto B137;

    B132:
        CP.LogUtility.LogError(/* … */);
        goto B142;

    B133:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B129;

    B134:
        UnresolvedCall();
        if (w8 != 0) goto B130;

    B135:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B131;

    B136:
        UnresolvedCall();
        if (w8 != 0) goto B132;

    B137:
        UnresolvedCall();
        goto B132;

    B138:

    B139:
        _ = UnityEngine.AI.NavMeshHit.position;
        if (x19 == 0) goto B147;
        UnityEngine.AI.NavMeshAgent.Warp(/* … */);

    B141:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B142:
        return;

    B143:
        UnresolvedCall();

    B144:
        if (w8 != 0) goto B197;
        UnresolvedCall();

    B197:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        UnresolvedCall();

    B147:
        UnresolvedCall();
        goto B149;

    B148:
        UnresolvedCall();

    B149:
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;
        goto B160;

    B160:
        // cmp w1, #1
        if (ArmCondition.NE) goto B163;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B142;
        UnresolvedCall();

    B163:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void TryCancelCurrentObjective(out bool isCanceled)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x21 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIController.TryCancel);

    B5:
        return;
    }

    private bool TryCancelIfCharacterOverlap()
    {
        if (x8 == 0) goto B17;
        if (x9 == 0) goto B17;
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B5;
        // cmp w9, #2
        if (ArmCondition.LO) goto B15;

    B5:
        // cmp w8, #6
        // ccmp w8, #3, #4, ne
        if (ArmCondition.EQ) goto B15;

    B6:
        Mysekai.NPCAvatarPresenter.IsOverlapOtherNpc(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        _ = ClientConfig.Mysekai.CharacterOverlapTime;
        // fcmp s8, s0
        if (ArmCondition.PL) goto B9;
        _ = UnityEngine.Time.deltaTime;
        return Result();

    B9:
        if (x8 == 0) goto B17;
        // cmp w8, #0x14
        // ccmp w8, #0, #4, ls
        if (ArmCondition.EQ) goto B15;
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if (x8 == 0) goto B17;
        if (x8 == 0) goto B17;
        return Result();

    B15:
        return Result();

    B26:
        return Result();

    B17:
        UnresolvedCall();
    }

    private bool TryGeneratePath()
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

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x8 == 0) goto B73;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x0 == 0) goto B73;
        Mysekai.NPCAvatarView.ClearMovePositions(/* … */);
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B73;
        if (x8 == 0) goto B19;
        Mysekai.NPCAvatarPresenter.GeneratePath(/* … */);
        if (x0 == 0) goto B73;
        if (w8 == 0) goto B19;
        if (x0 == 0) goto B73;
        _ = Mysekai.NPCAvatarView.Position;
        if (x0 == 0) goto B73;
        _ = Mysekai.NPCAvatarView.Position;
        if (x0 == 0) goto B73;
        _ = Mysekai.NPCAvatarView.Position;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        Mysekai.NPCAvatarPresenter.GetDistance(/* … */);
        UnityEngine.Random.Range(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B111;
        if (w8 == 0) goto B22;

    B16:
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.GE) goto B23;

    B17:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B26;
        goto B25;

    B19:

    B110:
        return Result();

    B111:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B22:
        UnresolvedCall();
        UnresolvedCall();
        // fcmp s9, #0.0
        if (ArmCondition.LT) goto B17;

    B23:
        // fcmp d0, d1
        if (ArmCondition.NE) goto B27;

    B25:
        // tst x8, #1
        goto B28;

    B26:
        goto B28;

    B27:

    B28:
        // fcmp d0, d1
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        Mysekai.NPCAvatarPresenter.DividePath(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B34;
        if (w8 == 0) goto B35;

    B32:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B36;
        goto B73;

    B34:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B73;

    B36:
        if (x0 == 0) goto B73;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B73;
        _ = UnityEngine.Transform.forward;
        Mysekai.NPCAvatarPresenter.GetCandidatePositions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x21 == 0) goto B47;

    B40:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B112;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B99;

    B112:
        if ((w9 & (1UL << 0)) != 0) goto B99;

    B45:
        UnresolvedCall();

    B99:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MovePositionData>(/* … */);
        UnresolvedCall();
        goto B40;

    B47:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B102;

    B48:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B49:
        if (x21 == 0) goto B73;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B73;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B52:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B70;
        if ((w9 & (1UL << 0)) != 0) goto B113;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B57;
        goto B114;

    B113:
        if ((w9 & (1UL << 0)) != 0) goto B114;

    B57:
        UnresolvedCall();

    B114:
        UnresolvedCall();
        UnresolvedCall();
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();

    B59:
        if (w8 != 0) goto B116;
        UnresolvedCall();

    B116:
        _ = Mysekai.NPCAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B64;
        UnresolvedCall();

    B64:
        if (w8 != 0) goto B118;
        UnresolvedCall();

    B118:
        // fcmp s4, s1
        if (ArmCondition.LE) goto B52;
        CallConstructor<Mysekai.MovePositionData>(/* … */);
        UnresolvedCall();
        goto B52;

    B70:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B71:
        if (x0 == 0) goto B73;
        Mysekai.NPCAvatarView.UpdateMovePositionList(/* … */);
        goto B110;

    B73:
        UnresolvedCall();

    B102:
        if ((w9 & (1UL << 0)) != 0) goto B104;
        UnresolvedCall();
        goto B105;

    B104:

    B105:
        if ((w9 & (1UL << 0)) != 0) goto B106;
        UnresolvedCall();

    B106:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MovePositionData>(/* … */);
        UnresolvedCall();
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B89;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B89;

    B89:
        // cmp w1, #1
        if (ArmCondition.NE) goto B92;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x23 == 0) goto B49;
        UnresolvedCall();

    B92:
        UnresolvedCall();
        goto B97;

    B93:
        // cmp w1, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B71;
        UnresolvedCall();

    B96:
        UnresolvedCall();

    B97:
        UnresolvedCall();
        UnresolvedCall();
    }

    private NPCAvatarUpdateActionType TryGreeting()
    {
        if ((w8 & (1UL << 0)) == 0) goto B45;
        if ((w8 & (1UL << 0)) == 0) goto B46;

    B43:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:

    B44:
        return Result();

    B45:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        if (x8 == 0) goto B40;
        if (x8 == 0) goto B40;
        if ((w9 & (1UL << 0)) == 0) goto B11;
        return Result();

    B11:
        if (x9 == 0) goto B40;
        // cmp w9, #0xa
        if (ArmCondition.NE) goto B14;

    B49:
        return Result();

    B14:
        if (x8 == 0) goto B17;
        // cmp w8, #5
        if (ArmCondition.EQ) goto B54;

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.EQ) goto B54;
        if (x8 == 0) goto B40;
        if ((w8 & (1UL << 0)) != 0) goto B54;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B54;
        if (x8 == 0) goto B40;
        // cmp w8, #7
        if (ArmCondition.HI) goto B44;
        // tst w8, w9
        if (ArmCondition.EQ) goto B44;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        Mysekai.GameStateManager.HasContext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;

    B54:
        return Result();

    B31:
        if (x8 == 0) goto B40;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        if (x0 == 0) goto B40;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        _ = Mysekai.NPCAvatarPresenter.Position;
        UnresolvedCall();
        if (x8 == 0) goto B40;
        // cmp w8, #2
        // ccmp w8, #5, #4, hs
        // fcmp s0, s1
        if (ArmCondition.PL) goto B44;
        if (w20 != 0) goto B44;
        if (w8 == 0) goto B44;
        Mysekai.NPCAvatarPresenter.ExecuteGreeting(/* … */);
        goto B49;

    B40:
        UnresolvedCall();
    }

    private void TryResetFreeLockOnIK()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B6:
        if (x8 == 0) goto B47;
        if (x8 == 0) goto B47;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        if (x0 == 0) goto B47;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;
        goto B51;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B51;

    B16:
        _ = Mysekai.NPCAvatarPresenter.Position;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        if (x0 == 0) goto B47;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        // fcmp s0, s1
        if (ArmCondition.GT) goto B26;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        // fcmp s8, s0
        if (ArmCondition.LE) goto B51;

    B26:
        UnresolvedCall();
        if (x0 == 0) goto B47;
        Mysekai.NPCAvatarView.SetCharaIKTarget(/* … */);
        goto B9;

    B51:
        if (w9 == 0) goto B54;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B31;
        goto B9;

    B54:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        // fcmp s8, s0
        if (ArmCondition.LE) goto B9;
        if (x8 == 0) goto B47;
        // cmp w8, #0x14
        if (ArmCondition.NE) goto B41;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        if (x0 == 0) goto B47;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B41:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B47;
        if (x0 == 0) goto B47;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;

    B9:
        return;

    B46:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetFreeLookIKTarget);

    B47:
        UnresolvedCall();
    }

    private bool TryResetNavMesh()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x8 == 0) goto B18;
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B9;
        if (w8 == 0) goto B10;

    B7:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;
        goto B18;

    B9:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B11:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.AI.NavMeshAgent.destination;
        // fcmp s0, s1
        if (ArmCondition.NE) goto B21;
        if (x0 == 0) goto B18;
        Mysekai.NPCAvatarView.SetNavMeshAgentActive(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.NPCAvatarView.SetNavMeshAgentActive(/* … */);
        return Result();

    B21:
        return Result();

    B18:
        UnresolvedCall();
    }

    private bool TrySetIKTargetPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.NPCAvatarPresenter.GetNearPlayer(/* … */);
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B4;
        return Result();

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B21;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;
        goto B19;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B19;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        if (x0 == 0) goto B21;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;
        goto B19;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B19;

    B16:
        if (x20 == 0) goto B20;
        Mysekai.PlayerAvatarPresenter.GetViewTransform(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B21;

    B18:
        Mysekai.NPCAvatarView.SetCharaIKTarget(/* … */);

    B19:
        // cmp x20, #0
        return Result();

    B20:
        UnresolvedCall();
        if (x0 != 0) goto B18;

    B21:
        UnresolvedCall();
    }

    private static void TrySetTalkDataSubCharacter(NPCAvatarAITalkData talkData, int mainCharacterUnitId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B63:
        if (x20 == 0) goto B72;
        if (x0 == 0) goto B27;
        // cmp w8, #2
        if (ArmCondition.LT) goto B72;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B65;

    B59:
        if ((w9 & (1UL << 0)) != 0) goto B65;

    B11:
        UnresolvedCall();

    B65:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B24;
        // cmp w8, w19
        if (ArmCondition.EQ) goto B6;
        Mysekai.NPCAvatarPresenter.ForceUpdateObjective(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        Mysekai.NPCAvatarAIModel.ForceUpdateSomeCharacterActionFixtureObjective(/* … */);
        if (x8 == 0) goto B23;
        if (x22 == 0) goto B23;
        if ((w8 & (1UL << 0)) != 0) goto B71;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        goto B6;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B72:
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
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B72;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private NPCAvatarUpdateActionType TrySomeCharacterCommunication()
    {
        // Generated implementations: 2, 264 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B33;
        if ((w8 & (1UL << 0)) == 0) goto B34;

    B31:
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B32:
        return Result();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B34:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B32;

    B6:
        Mysekai.NPCAvatarPresenter.CanExecuteSomeCharacterCommunicationMain(/* … */);
        if (w0 == 0) goto B36;
        if (w8 == 0) goto B47;
        Mysekai.NPCAvatarSomeCharacterCommunicationExecutor.HasNearCharacter(/* … */);
        if (w0 != 0) goto B11;

    B36:
        return Result();

    B47:
        UnresolvedCall();
        Mysekai.NPCAvatarSomeCharacterCommunicationExecutor.HasNearCharacter(/* … */);
        if (w0 == 0) goto B36;

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x21 != 0) goto B17;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B36;
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        Mysekai.NPCAvatarSomeCharacterCommunicationExecutor.IsAnyCharacterExecuting(/* … */);
        if (w0 == 0) goto B24;
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B44;

    B42:
        Mysekai.NPCAvatarPresenter.SetImmediatelyExecuteNextObjective(/* … */);
        Mysekai.NPCAvatarPresenter.SetCanInterruptTalkData(/* … */);
        return Result();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B45;
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B42;

    B44:
        return Result();

    B45:
        return Result();

    B20:
        UnresolvedCall();
    }

    private void TryTeleportToNearestCharacterPosition()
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
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B60;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B68;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B68;
        if (x9 == 0) goto B89;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B91;
        if (ArmCondition.NE) goto B7;

    B89:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B12;
        goto B63;

    B91:
        CallIndirect(x9);
        if (x0 == 0) goto B63;

    B12:
        goto B14;

    B13:
        if (x22 == 0) goto B63;

    B14:
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if (x22 == 0) goto B65;
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if (x0 == 0) goto B66;
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B61;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B64;
        _ = Mysekai.NPCAvatarView.Position;
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B62;
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        _ = UnityEngine.AI.NavMeshAgent.radius;
        // fcmp s1, s0
        if (ArmCondition.PL) goto B13;
        Mysekai.NPCAvatarPresenter.TeleportToNearestMovablePositionWithoutOverlap(/* … */);
        goto B13;

    B51:
        if (x20 == 0) goto B59;

    B52:
        if (x9 == 0) goto B56;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        CallIndirect(x8);

    B59:
        if (x19 != 0) goto B69;

    B60:
        return;

    B61:
        UnresolvedCall();
        goto B67;

    B62:
        UnresolvedCall();
        goto B67;

    B63:
        UnresolvedCall();
        goto B67;

    B64:
        UnresolvedCall();
        goto B67;

    B65:
        UnresolvedCall();
        goto B67;

    B66:
        UnresolvedCall();

    B67:

    B68:
        UnresolvedCall();

    B69:
        UnresolvedCall();
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;

    B94:
        // cmp w1, #1
        if (ArmCondition.NE) goto B96;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B52;
        goto B59;

    B96:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void TutorialResetMoveRest()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return;

    B3:
        UnresolvedCall();
    }

    public void UpdateCurrentSiteType(MysekaiSiteType siteType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B13;
        if (x9 == 0) goto B17;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B17:
        UnresolvedCall();
        goto B18;

    B11:

    B18:
        TailJumpIndirect(x4);

    B13:
        UnresolvedCall();
    }

    private void UpdateFreeLockOnIK()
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
        if (x8 == 0) goto B23;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B3;
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (w8 == 0) goto B13;

    B10:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        goto B16;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B14:
        if (x0 == 0) goto B23;
        Mysekai.NPCAvatarView.SetCharacterIsEnableIK(/* … */);

    B16:
        if (x8 == 0) goto B23;
        // cmp w8, #0xf
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        Mysekai.NPCAvatarView.SetCharaIKTarget(/* … */);
        return;

    B20:
        Mysekai.NPCAvatarPresenter.TrySetIKTargetPlayer(/* … */);
        Mysekai.NPCAvatarPresenter.TryResetFreeLockOnIK(/* … */);
        Mysekai.NPCAvatarPresenter.IsEnableFreeLockOnIK(/* … */);
        if (w0 == 0) goto B3;
        Mysekai.NPCAvatarPresenter.SetIKTargetNpc(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.SetIKTargetFixture);

    B23:
        UnresolvedCall();
    }

    private void UpdateIK()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        _ = Mysekai.NPCAvatarView.IsWaitMoveIK;
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return;

    B5:
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B7:
        // fcmp s8, #0.0
        if (ArmCondition.GT) goto B11;

    B8:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.UpdateIKState);

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B10:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B8;

    B11:
        _ = UnityEngine.Time.deltaTime;
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.UpdateIKState);

    B12:
        UnresolvedCall();
    }

    private void UpdateIKState()
    {
        if (x8 == 0) goto B15;
        // cmp w8, #0x14
        if (ArmCondition.HI) goto B7;
        // tst w8, w9
        if (ArmCondition.NE) goto B6;
        // tst w8, w9
        if (ArmCondition.EQ) goto B7;
        if (x0 == 0) goto B15;
        _ = Mysekai.NPCAvatarView.IsEnabledIK;
        if (w0 == 0) goto B7;

    B6:
        TailCall(Sekai.Mysekai.NPCAvatarPresenter.UpdateFreeLockOnIK);

    B7:
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w9 == 0) goto B19;

    B17:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B10:
        return;

    B18:
        UnresolvedCall();
        if (w9 != 0) goto B17;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetCharacterIsEnableIK);

    B15:
        UnresolvedCall();
    }

    public void UpdateNpcAvatarFixtureTimelineData(string fixtureAssetBundleName, string fixtureTimelineAssetName, MysekaiUniqueID fixtureUniqueId, int characterUnitId, bool isImmediately, List<FixtureNpcActionLocateData> fixtureNpcActionLocateDataList)
    {
        if (x8 == 0) goto B6;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        if (x19 == 0) goto B6;
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B18;
        UnresolvedCall();
        Mysekai.NPCAvatarAIModel.ResetAITalkData(/* … */);
        TailCall(Sekai.Mysekai.NPCAvatarAIModel.UpdateObjective);

    B18:
        return;

    B6:
        UnresolvedCall();
    }

    private void UpdateNpcDither()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B21;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B21;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B21;

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B17;
        if (x0 == 0) goto B22;
        TailCall(Sekai.Mysekai.NPCAvatarView.SetDitherAlpha);

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        // cmp w8, #8
        if (ArmCondition.NE) goto B21;
        if (x0 == 0) goto B22;
        TailCall(Sekai.Mysekai.NPCAvatarView.UpdateDitherAlpha);

    B21:
        return;

    B22:
        UnresolvedCall();
    }

    private void UpdateStateMachine()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Mysekai.NPCAvatarStateMachine.OnUpdate);

    B2:
        return;
    }

    public Vector3 get_Back()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B3;
        _ = UnityEngine.Transform.forward;
        return Result();

    B3:
        UnresolvedCall();
    }

    public NPCActionStateType get_BeforeStateType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_BirthDayLua()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_CharacterUnitId()
    {
        return Result();
    }

    public ICollisionObject get_CollisionObject()
    {
        return Result();
    }

    public string get_CurrentObjectiveName()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarAIController.get_CurrentObjectiveName);

    B5:
        UnresolvedCall();
    }

    public NPCObjectiveType get_CurrentObjectiveType()
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B4;
        return Result();

    B4:
        return Result();

    B5:
        UnresolvedCall();
    }

    public MysekaiSiteType get_CurrentSiteType()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public INPCAvatarState get_CurrentState()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.NPCAvatarStateMachine.get_CurrentState);

    B5:
        UnresolvedCall();
    }

    public NPCActionStateType get_CurrentStateType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public float get_ElapsedTimeSinceInitialized()
    {
        return Result();
    }

    public bool get_EnableTalk()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public Transform get_HipTransform()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsEnableTalkIK()
    {
        return Result();
    }

    public bool get_IsInFixtureTimeline()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public bool get_IsTalking()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public bool get_IsTweeting()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public bool get_IsVisible()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public string get_Name()
    {
        return Result();
    }

    public NavMeshAgent get_NavMeshAgent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w8 == 0) goto B7;
        if (x8 == 0) goto B8;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public NpcBehaviourEditorDebugData get_NpcAvatarDebugData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public Vector3 get_Position()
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
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B21;
        TailCall(UnityEngine.Transform.get_position);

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

    public NPCAvatarAITalkData get_PrevAITalkData()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public NPCAvatarAITalkData get_TalkData()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public MysekaiSiteType get_TargetMoveSiteType()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public ITimelineNPCView get_TimelineNpcCollisionObject()
    {
        return Result();
    }

    private MysekaiNetworkTransformView get_TransformView()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    public int get_TweetId()
    {
        if (x8 == 0) goto B3;
        if (x8 == 0) goto B3;
        return Result();

    B3:
        UnresolvedCall();
    }

    public MysekaiUniqueID get_UniqueID()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B3:
        if (w8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B5:
        if (w8 == 0) goto B13;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B3;

    B9:
        if (x8 == 0) goto B14;
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B6;

    B13:
        UnresolvedCall();
        return Result();

    B14:
        UnresolvedCall();
    }

    public IReadOnlyList<MysekaiUniqueID> get_UnmovableFixtureList()
    {
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private void set_IsEnableTalkIK(bool value)
    {
        return;
    }

    public void set_IsInFixtureTimeline(bool value)
    {
        if (x8 == 0) goto B2;
        return;

    B2:
        UnresolvedCall();
    }

    private void set_Name(string value)
    {
        TailCall(Unresolved);
    }

    // Generated implementations without a unique parent method: 4.
}
