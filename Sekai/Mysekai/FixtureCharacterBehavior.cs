// Sekai.Mysekai.FixtureCharacterBehavior
namespace Sekai.Mysekai;

class FixtureCharacterBehavior
{
    static FixtureCharacterBehavior()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public FixtureCharacterBehavior(FixtureView fixtureView, FixtureModel fixtureModel)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Random.Range(/* … */);
        return Result();
    }

    private bool CanChangeTalkWaitAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        Mysekai.FixtureView.GetFixtureIdleAnimationController(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        if (x20 == 0) goto B9;
        Scripts.FixtureIdleAnimationController.IsAnimation(/* … */);
        if (w0 == 0) goto B8;
        if (x0 == 0) goto B9;
        Mysekai.FixtureView.GetFixtureIdleAnimationState(/* … */);
        // cmp w0, #3
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private bool ChangeLayoutEditBehaviorIfNeeded()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        Mysekai.FixtureView.ForceSetRotation(/* … */);
        if (x0 == 0) goto B10;
        Mysekai.FixtureView.ChangeInitializeFixtureIdleAnimation(/* … */);

    B9:
        // cmp w20, #2
        return Result();

    B10:
        UnresolvedCall();
    }

    private NPCAvatarPresenter GetNpcTargetingSelf()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B21;
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B5;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B23;
        // cmp w8, w9
        if (ArmCondition.NE) goto B5;
        goto B19;

    B18:

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        return Result();

    B21:
        UnresolvedCall();
        goto B24;

    B22:
        UnresolvedCall();
        goto B24;

    B23:
        UnresolvedCall();

    B24:

    B25:
        UnresolvedCall();
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B34;
        goto B20;

    B34:
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool HasTargetingNpc()
    {
        Mysekai.FixtureCharacterBehavior.GetNpcTargetingSelf(/* … */);
        // cmp x0, #0
        return Result();
    }

    private bool IsAnimationPlaying(FixtureIdleAnimationState state)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        Mysekai.FixtureView.GetFixtureIdleAnimationController(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        if (x21 == 0) goto B10;
        Scripts.FixtureIdleAnimationController.IsAnimation(/* … */);
        if (w0 == 0) goto B5;
        if (x0 == 0) goto B10;
        Mysekai.FixtureView.GetFixtureIdleAnimationState(/* … */);
        // cmp w0, w19
        return Result();

    B10:
        UnresolvedCall();
    }

    private bool IsInAreaNpc(NPCAvatarPresenter npc)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        _ = Mysekai.FixtureView.Position;
        if (x19 == 0) goto B17;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (w8 == 0) goto B12;
        if (w8 == 0) goto B13;

    B8:
        if (w8 == 0) goto B14;

    B9:
        if (w8 == 0) goto B15;

    B10:
        if (w8 == 0) goto B16;

    B11:
        // fcmp s1, s0
        return Result();

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B16:
        UnresolvedCall();
        goto B11;

    B17:
        UnresolvedCall();
    }

    private void LookAtToDirection(Direction direction)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B5;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Time.deltaTime;
        UnityEngine.Quaternion.Lerp(/* … */);
        if (x19 == 0) goto B5;
        TailCall(UnityEngine.Transform.set_rotation);

    B5:
        UnresolvedCall();
    }

    private void LookAtToNpc(NPCAvatarPresenter npc)
    {
        if (x0 == 0) goto B16;
        _ = Mysekai.FixtureView.Position;
        if (x20 == 0) goto B16;
        _ = Mysekai.NPCAvatarPresenter.Position;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B8;
        goto B11;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:

    B11:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.LookRotation(/* … */);
        _ = UnityEngine.Time.deltaTime;
        UnityEngine.Quaternion.Lerp(/* … */);
        if (x20 == 0) goto B16;
        TailCall(UnityEngine.Transform.set_rotation);

    B16:
        UnresolvedCall();
    }

    private void SetupDelayTime()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Random.Range(/* … */);
        return;
    }

    public UniTask StartUpdate()
    {
        // Async MoveNext: 1468 bytes, 95 blocks, 38 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.FixtureCharacterBehavior.UpdateRandomActionBehavior x1
        // Async call: Sekai.Mysekai.FixtureCharacterBehavior.UpdateTalkingBehavior x1
        // Async call: Sekai.Mysekai.FixtureCharacterBehavior.UpdateTargetingBehavior x1
        // Async call: Sekai.Mysekai.FixtureCharacterBehavior.UpdateWaitBehavior x1
        // Async call: Sekai.Mysekai.FixtureView.UpdateMouth x1
        // Async call: Sekai.Mysekai.GameStateManager.get_CurrentType x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1480 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void StopUpdate()
    {
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    private void UpdateBehavior()
    {
        // cmp w8, #4
        if (ArmCondition.HI) goto B11;
        TailJumpIndirect(x10);
        TailCall(Sekai.Mysekai.FixtureCharacterBehavior.UpdateWaitBehavior);
        TailCall(Sekai.Mysekai.FixtureCharacterBehavior.UpdateRandomActionBehavior);
        TailCall(Sekai.Mysekai.FixtureCharacterBehavior.UpdateTargetingBehavior);
        TailCall(Sekai.Mysekai.FixtureCharacterBehavior.UpdateTalkingBehavior);
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B11;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void UpdateLayoutEditBehavior()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B5;

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    private void UpdateRandomActionBehavior()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.FixtureCharacterBehavior.ChangeLayoutEditBehaviorIfNeeded(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        Mysekai.FixtureCharacterBehavior.GetNpcTargetingSelf(/* … */);
        if (x0 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnityEngine.Random.Range(/* … */);
        if (x0 == 0) goto B24;
        TailCall(Sekai.Mysekai.FixtureView.ChangeIdleIfNeeded);

    B11:
        if (x0 == 0) goto B24;
        Mysekai.FixtureView.GetFixtureIdleAnimationController(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B14:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B3;
        return;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B14;

    B17:
        if (x0 == 0) goto B24;
        Mysekai.FixtureView.GetFixtureIdleAnimationController(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x20 == 0) goto B24;
        Scripts.FixtureIdleAnimationController.IsAnimation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B21:
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B24;
        TailCall(Sekai.Mysekai.FixtureCharacterBehavior.LookAtToDirection);

    B24:
        UnresolvedCall();
    }

    private void UpdateTalkingBehavior()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.FixtureCharacterBehavior.ChangeLayoutEditBehaviorIfNeeded(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #3
        if (ArmCondition.NE) goto B14;
        if (x0 == 0) goto B16;
        Mysekai.FixtureView.GetFixtureIdleAnimationState(/* … */);
        // cmp w0, #3
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B16;
        Mysekai.FixtureView.GetFixtureIdleAnimationController(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x20 == 0) goto B16;
        Scripts.FixtureIdleAnimationController.IsAnimation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B12:
        if (x0 == 0) goto B16;
        TailCall(Sekai.Mysekai.FixtureView.ChangeTalkWaitAnimation);

    B14:
        if (x0 == 0) goto B16;
        TailCall(Sekai.Mysekai.FixtureView.ChangeIdleIfNeeded);

    B16:
        UnresolvedCall();
    }

    private void UpdateTargetingBehavior()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.FixtureCharacterBehavior.ChangeLayoutEditBehaviorIfNeeded(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        Mysekai.FixtureCharacterBehavior.GetNpcTargetingSelf(/* … */);
        if (x0 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #3
        if (ArmCondition.NE) goto B12;

    B7:
        return;

    B8:
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        TailCall(Sekai.Mysekai.FixtureView.LookAtToDirection);

    B12:
        Mysekai.FixtureCharacterBehavior.IsInAreaNpc(/* … */);
        if (w0 == 0) goto B17;
        Mysekai.FixtureCharacterBehavior.CanChangeTalkWaitAnimation(/* … */);
        if (w0 == 0) goto B16;
        if (x0 == 0) goto B23;
        Mysekai.FixtureView.ChangeTalkWaitAnimation(/* … */);

    B16:
        TailCall(Sekai.Mysekai.FixtureCharacterBehavior.LookAtToNpc);

    B17:
        if (x0 == 0) goto B23;
        Mysekai.FixtureView.GetFixtureIdleAnimationController(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        if (x20 == 0) goto B23;
        Scripts.FixtureIdleAnimationController.IsAnimation(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B21:
        if (x0 == 0) goto B23;
        TailCall(Sekai.Mysekai.FixtureView.ChangeIdleIfNeeded);

    B23:
        UnresolvedCall();
    }

    private void UpdateWaitBehavior()
    {
        Mysekai.FixtureCharacterBehavior.ChangeLayoutEditBehaviorIfNeeded(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;

    B1:
        return;

    B2:
        Mysekai.FixtureCharacterBehavior.GetNpcTargetingSelf(/* … */);
        if (x0 == 0) goto B6;

    B4:
        if (x0 == 0) goto B18;
        TailCall(Sekai.Mysekai.FixtureView.ChangeIdleIfNeeded);

    B6:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        Mysekai.FixtureCharacterBehavior.LookAtToDirection(/* … */);
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B11;
        Mysekai.FixtureCharacterBehavior.IsAnimationPlaying(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B1;
        goto B4;

    B11:
        Mysekai.FixtureCharacterBehavior.IsAnimationPlaying(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B1;
        if (x0 == 0) goto B18;
        Mysekai.FixtureView.ChangeNotTalkAnimation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Random.Range(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

}
