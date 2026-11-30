// Sekai.Core.Streaming.ResourceManager
namespace Sekai.Core.Streaming;

class ResourceManager
{
    public ResourceManager()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public static ResourceManager Create(Transform parent)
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Type.GetTypeFromHandle(/* … */);
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B14;

    B7:
        if (w8 == 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B12;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B12;
        UnityEngine.Transform.SetParent(/* … */);
        return Result();

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnCompleteSetupController()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B9;
        // cmp w12, w11
        if (ArmCondition.HS) goto B11;

    B9:
        if (x19 == 0) goto B12;

    B10:
        UnresolvedCall();
        TailCall(Unresolved);

    B11:
        // cmp x10, x9
        if (x19 != 0) goto B10;

    B12:
        UnresolvedCall();
    }

    public void Release()
    {
        if (x0 == 0) goto B2;
        Core.Streaming.StageManager.Release(/* … */);

    B2:
        if (x20 == 0) goto B8;
        if (x8 == 0) goto B7;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B8;
        Core.Streaming.CharacterManager.DestroyCharacter(/* … */);
        if (x8 != 0) goto B5;

    B7:
        UnresolvedCall();

    B8:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        Core.Streaming.MobAvatarPenlightController.Dispose(/* … */);

    B11:
        if (x0 == 0) goto B13;
        TailCall(Sekai.Core.Streaming.StageSoundManager.Release);

    B13:
        return;
    }

    public void Setup(VirtualLiveBootData bootData, StreamingLiveController controller)
    {
        // Generated implementations: 1, 336 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x19 == 0) goto B25;
        if (x8 == 0) goto B25;
        if (x8 == 0) goto B6;
        // cmp w12, w11
        if (ArmCondition.HS) goto B7;

    B6:
        goto B8;

    B7:
        // cmp x10, x9

    B8:
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        Core.Streaming.CharacterManager.Create(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B25;
        if (x0 == 0) goto B25;
        Core.Streaming.CharacterManager.Setup(/* … */);
        _ = UnityEngine.Component.transform;
        Core.Streaming.StageManager.Create(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B25;
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B25;
        Core.Streaming.StageManager.Setup(/* … */);
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Core.Streaming.MobAvatarManager.Create(/* … */);
        UnresolvedCall();
        _ = Core.Streaming.StreamingLiveController.IsAfterEvent;
        if (x22 == 0) goto B25;
        Core.Streaming.MobAvatarManager.Setup(/* … */);
        _ = UnityEngine.Component.transform;
        Core.Streaming.PlayerActionManager.Create(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B25;
        if (x22 == 0) goto B25;
        Core.Streaming.PlayerActionManager.SetupStamp(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();

    B21:
        UnityEngine.Resources.Load<object>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        Core.Streaming.StageSoundManager.Create(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B25;
        Core.Streaming.StageSoundManager.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B25;
        UnresolvedCall();
        if (x8 == 0) goto B25;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Core.Streaming.StreamingLiveController.add_OnCompleteSetupHandler);

    B25:
        UnresolvedCall();
    }

    public void SetupTimelineBehaviour()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B17;
        if (x19 == 0) goto B17;
        _ = Core.Streaming.StreamingLivePerformanceController.PerformancePlayableTimelineAsset;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;

    B8:
        _ = UnityEngine.Component.transform;
        Core.Streaming.StreamingLivePerformanceController.SetupEffectClip(/* … */);
        _ = UnityEngine.Component.transform;
        Core.Streaming.StreamingLivePerformanceController.SetupMeshClip(/* … */);
        Core.Streaming.StreamingLivePerformanceController.SetupJumpTimeClip(/* … */);
        Core.Streaming.StreamingLivePerformanceController.SetupActionTimeClip(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x8);
        TailCall(Sekai.Core.Streaming.StreamingLivePerformanceController.SetupShoutTimeClip);

    B17:
        UnresolvedCall();
    }

    public CharacterManager get_CharacterManager()
    {
        return Result();
    }

    public MobAvatarManager get_MobAvatarManager()
    {
        return Result();
    }

    public IMusicManipulator get_MusicManipulator()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (x8 == 0) goto B8;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public PlayerActionManager get_PlayerActionManager()
    {
        return Result();
    }

    public StageManager get_StageManager()
    {
        return Result();
    }

    public StageSoundManager get_StageSoundManager()
    {
        return Result();
    }

    private void set_CharacterManager(CharacterManager value)
    {
        TailCall(Unresolved);
    }

    private void set_MobAvatarManager(MobAvatarManager value)
    {
        TailCall(Unresolved);
    }

    private void set_PlayerActionManager(PlayerActionManager value)
    {
        TailCall(Unresolved);
    }

    private void set_StageManager(StageManager value)
    {
        TailCall(Unresolved);
    }

    private void set_StageSoundManager(StageSoundManager value)
    {
        TailCall(Unresolved);
    }

}
