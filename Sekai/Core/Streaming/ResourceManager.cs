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
        if (x8 == 0) goto B16;
        // cmp w12, w11
        if (ArmCondition.HS) goto B18;

    B16:
        if (x19 == 0) goto B12;

    B17:
        UnresolvedCall();
        TailCall(Unresolved);

    B18:
        // cmp x10, x9
        if (x19 != 0) goto B17;

    B12:
        UnresolvedCall();
    }

    public void Release()
    {
        if (x0 == 0) goto B15;
        Core.Streaming.StageManager.Release(/* … */);

    B15:
        if (x0 == 0) goto B21;
        Core.Streaming.CharacterManager.Release(/* … */);

    B21:
        if (x8 == 0) goto B20;
        if (x0 == 0) goto B20;
        Core.Streaming.MobAvatarPenlightController.Dispose(/* … */);

    B20:
        if (x0 == 0) goto B18;
        TailCall(Sekai.Core.Streaming.StageSoundManager.Release);

    B18:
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
        if (x8 == 0) goto B44;
        // cmp w12, w11
        if (ArmCondition.HS) goto B59;

    B44:
        _ = UnityEngine.Component.transform;
        if (w9 != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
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
        if (w9 != 0) goto B70;
        UnresolvedCall();

    B70:
        Core.Streaming.MobAvatarManager.Create(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B51;
        goto B52;

    B51:

    B52:
        if (x0 == 0) goto B25;
        Core.Streaming.MobAvatarManager.Setup(/* … */);
        _ = UnityEngine.Component.transform;
        Core.Streaming.PlayerActionManager.Create(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B25;
        if (x22 == 0) goto B25;
        Core.Streaming.PlayerActionManager.SetupStamp(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();
        UnresolvedCall();

    B68:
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
        if (w8 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();

    B56:
        goto B39;

    B57:
        UnresolvedCall();
        // cmp x0, x20
        if (ArmCondition.EQ) goto B69;

    B39:
        System.Delegate.Combine(/* … */);
        if (x0 == 0) goto B57;
        // cmp x9, x1
        if (ArmCondition.EQ) goto B57;
        UnresolvedCall();

    B69:
        return;

    B59:
        // cmp x10, x9
        _ = UnityEngine.Component.transform;
        if (w9 != 0) goto B46;
        goto B45;

    B25:
        UnresolvedCall();
    }

    public void SetupTimelineBehaviour()
    {
        // Generated implementations: 2, 72 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B17;
        if (x19 == 0) goto B17;
        _ = Core.Streaming.StreamingLivePerformanceController.PerformancePlayableTimelineAsset;
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;

    B24:
        return;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B25:
        _ = UnityEngine.Component.transform;
        Core.Streaming.StreamingLivePerformanceController.SetupEffectClip(/* … */);
        _ = UnityEngine.Component.transform;
        Core.Streaming.StreamingLivePerformanceController.SetupMeshClip(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x22 == 0) goto B17;
        if (x0 == 0) goto B32;
        // cmp w11, w10
        if (ArmCondition.HS) goto B34;
        // cmp w12, w10
        if (ArmCondition.LO) goto B35;

    B30:
        // cmp x10, x9
        UnresolvedCall();
        if (x8 != 0) goto B36;
        goto B17;

    B32:
        UnresolvedCall();
        if (x8 != 0) goto B36;
        goto B17;

    B34:
        // cmp x8, x9
        // cmp w12, w10
        if (ArmCondition.HS) goto B30;

    B35:
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B36:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Core.Streaming.StreamingLivePerformanceController.SetupJumpTimeClip(/* … */);
        Core.Streaming.StreamingLivePerformanceController.SetupActionTimeClip(/* … */);
        if (x0 == 0) goto B17;
        CallIndirect(x9);
        if (x0 == 0) goto B17;
        if (x9 == 0) goto B19;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B19:
        UnresolvedCall();
        goto B37;

    B15:

    B37:
        CallIndirect(x9);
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
