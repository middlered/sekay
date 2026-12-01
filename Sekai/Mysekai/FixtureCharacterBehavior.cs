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
        if ((w9 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B21;
        _ = Mysekai.NPCAvatarPresenter.TargetFixture;
        if (x0 == 0) goto B12;

    B14:
        if (x8 == 0) goto B23;
        if (x9 == 0) goto B22;
        // cmp w8, w9
        if (ArmCondition.NE) goto B5;
        goto B19;

    B12:
        _ = Mysekai.NPCAvatarPresenter.TalkData;
        if (x0 == 0) goto B5;
        _ = Mysekai.NPCAvatarAITalkData.TargetFixture;
        if (x0 != 0) goto B14;
        goto B5;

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
        if (x19 != 0) goto B47;
        goto B20;

    B47:
        UnresolvedCall();

    B48:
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
        if ((w8 & (1UL << 0)) == 0) goto B24;
        if (w8 == 0) goto B12;

    B10:
        if (w8 == 0) goto B25;

    B20:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B21:
        if (w8 == 0) goto B15;

    B22:
        if (w8 == 0) goto B16;

    B23:
        // fcmp s1, s0
        return Result();

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B10;

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B20;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B14:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B16:
        UnresolvedCall();
        goto B23;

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
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        // fcmp s0, s1
        if (ArmCondition.LE) goto B20;
        goto B11;

    B20:
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:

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
        // Async MoveNext: 1296 bytes, 83 blocks, 34 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.FixtureCharacterBehavior.UpdateBehavior x1
        // Async call: Sekai.Mysekai.FixtureView.UpdateMouth x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1308 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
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
        // cmp w8, #1
        if (ArmCondition.LE) goto B19;
        // cmp w8, #2
        if (ArmCondition.EQ) goto B22;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B23;
        // cmp w8, #4
        if (ArmCondition.NE) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B11;
        goto B11;

    B19:
        if (w8 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        TailCall(Sekai.Mysekai.FixtureCharacterBehavior.UpdateRandomActionBehavior);

    B11:
        return;

    B22:
        TailCall(Sekai.Mysekai.FixtureCharacterBehavior.UpdateTargetingBehavior);

    B23:
        TailCall(Sekai.Mysekai.FixtureCharacterBehavior.UpdateTalkingBehavior);

    B24:
        TailCall(Sekai.Mysekai.FixtureCharacterBehavior.UpdateWaitBehavior);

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
        if (w9 == 0) goto B27;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B17;

    B14:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.MI) goto B3;
        return;

    B27:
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
