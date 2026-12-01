// Sekai.SuperVirtualLive.LivePlayerController
namespace Sekai.SuperVirtualLive;

class LivePlayerController
{
    public LivePlayerController(SuperVirtualLiveBaseController controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<UnityEngine.AI.NavMeshPath>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    private ShoutEffect CreateShoutEffect(Object effectPrefab)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B20;

    B19:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B19;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        UIUtility.GetBelongedCanvas(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnityEngine.Object.Instantiate(/* … */);
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        return Result();

    B14:
        if (x19 == 0) goto B18;
        // cmp x9, x8
        if (ArmCondition.NE) goto B18;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B18;
        SuperVirtualLive.ShoutEffect.Setup(/* … */);
        return Result();

    B18:
        UnresolvedCall();
    }

    public void FinishActionTime()
    {
        return;
    }

    public void FinishJumpTime()
    {
        return;
    }

    public void FinishPenlightTime()
    {
        return;
    }

    public void FinishShoutTime()
    {
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.SuperVirtualLive.LivePlayerController.ReleaseShoutEffect);
    }

    public void OnTimeEventAction(float power)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B83;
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

    B83:
        // cmp w8, #2
        if (ArmCondition.GT) goto B90;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #2
        if (ArmCondition.NE) goto B41;
        if ((w8 & (1UL << 0)) != 0) goto B88;
        UnresolvedCall();

    B88:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B41;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        SuperVirtualLive.LivePlayerController.SetEmote(/* … */);
        if (x8 == 0) goto B80;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B80;
        Core.VirtualLive.VirtualLiveLogManager.SetAvatarMotionUsage(/* … */);
        goto B41;

    B90:
        // cmp w8, #3
        if (ArmCondition.EQ) goto B99;
        // cmp w8, #4
        if (ArmCondition.NE) goto B41;
        if (x8 == 0) goto B41;
        if (x0 == 0) goto B95;
        DG.Tweening.TweenExtensions.IsPlaying(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;
        if (x8 == 0) goto B80;

    B95:
        if ((w9 & (1UL << 0)) != 0) goto B47;
        if (x9 == 0) goto B80;
        if (x0 == 0) goto B80;
        ScreenLayerVirtualLiveFrontView.PlayStamp(/* … */);
        if (x8 == 0) goto B80;

    B47:
        SuperVirtualLive.LivePlayerController.SetEmote(/* … */);
        if (w8 == 0) goto B51;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B52;

    B49:
        if (x8 != 0) goto B54;
        goto B65;

    B6:
        if (x0 == 0) goto B80;
        SuperVirtualLive.PlayerView.Jump(/* … */);
        if (w0 == 0) goto B41;
        if (x0 == 0) goto B80;
        CallIndirect(x9);
        if (x0 == 0) goto B11;
        SuperVirtualLive.LiveRoomBase.SendJump(/* … */);

    B11:
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        TailCall(Sekai.Core.VirtualLive.VirtualLiveLogManager.SetJumpCount);

    B99:
        if ((w8 & (1UL << 0)) != 0) goto B100;
        UnresolvedCall();

    B100:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B41;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x8 == 0) goto B80;
        if (x8 == 0) goto B80;
        if (x0 == 0) goto B80;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        if (x8 == 0) goto B80;
        if (w8 != 0) goto B36;
        UnresolvedCall();

    B36:
        if (x19 == 0) goto B80;
        Core.VirtualLive.VirtualLiveLogManager.SetPenlightColorChangeUsage(/* … */);

    B41:
        return;

    B51:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B49;

    B52:
        if (x0 == 0) goto B80;
        SuperVirtualLive.ShoutEffect.Play(/* … */);
        if (x8 == 0) goto B65;

    B54:
        goto B56;

    B55:
        if (x8 == 0) goto B80;

    B56:
        // cmp x24, x9
        if (ArmCondition.GE) goto B65;
        if (w8 == 0) goto B60;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B55;
        goto B61;

    B60:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B55;

    B61:
        if (x8 == 0) goto B80;
        // cmp x24, x9
        if (ArmCondition.HS) goto B81;
        if (x0 == 0) goto B80;
        SuperVirtualLive.ShoutEffect.Play(/* … */);
        goto B55;

    B65:
        if (x8 == 0) goto B80;
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B69;
        if (x8 == 0) goto B80;
        goto B70;

    B69:

    B70:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B80;
        SoundManager.PlayVirtualLiveSEOneShot(/* … */);
        if (x8 == 0) goto B80;
        // cmp w9, #1
        if (ArmCondition.NE) goto B76;
        if (x9 == 0) goto B80;
        if (x0 == 0) goto B80;
        Core.VirtualLive.VirtualLiveCameraManager.ShakeVertical(/* … */);

    B76:
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        DG.Tweening.DOTween.Sequence(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B80;
        DG.Tweening.TweenSettingsExtensions.AppendInterval(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        TailCall(DG.Tweening.TweenExtensions.Play<object>);

    B80:
        UnresolvedCall();

    B81:
        UnresolvedCall();
    }

    protected override StateBehaviour PadMoveState()
    {
        // Generated implementations: 1, 1304 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();

    B8:
        SuperVirtualLive.PlayerControllerBase.PadMoveState(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private void ReleaseShoutEffect()
    {
        if ((w8 & (1UL << 0)) == 0) goto B18;
        if (w8 == 0) goto B19;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B20;

    B3:
        if (x8 == 0) goto B22;

    B4:
        goto B6;

    B25:
        UnresolvedCall();

    B5:
        if (x8 == 0) goto B23;

    B6:
        // cmp x24, x9
        if (ArmCondition.GE) goto B17;
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;
        goto B11;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B5;

    B11:
        if (x8 == 0) goto B23;
        // cmp x24, x9
        if (ArmCondition.HS) goto B27;
        if (x0 == 0) goto B23;
        SuperVirtualLive.ShoutEffect.Destroy(/* … */);
        if (x8 == 0) goto B23;
        // cmp x24, x9
        if (ArmCondition.LO) goto B25;

    B27:
        UnresolvedCall();

    B17:
        TailCall(Unresolved);

    B18:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B3;

    B20:
        if (x0 == 0) goto B23;
        SuperVirtualLive.ShoutEffect.Destroy(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B4;

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public void SetEmote(int actionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterAvatarMotion(/* … */);
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        TailCall(Sekai.SuperVirtualLive.PlayerControllerBase.ChangeStatus);

    B7:
        UnresolvedCall();
    }

    public void SetLeftPenlightColor(PenlightColorData colorData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public void SetRightPenlightColor(PenlightColorData colorData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        SuperVirtualLive.PlayerNotifyProperty<__Il2CppFullySharedGenericType>.Set(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public override void Setup(PlayerView playerView)
    {
        SuperVirtualLive.PlayerControllerBase.Setup(/* … */);
        if (x8 == 0) goto B7;
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B7;
        Core.VirtualLive.VirtualLiveCameraManager.SetTarget(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B7;
        _ = ApplicationLocalSettings.StreamingLiveCameraShake;
        if (x19 == 0) goto B7;
        return;

    B7:
        UnresolvedCall();
    }

    public void StartActionTime(int avatarMotionId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x0 == 0) goto B6;
        _ = ApplicationLocalSettings.VirtualLiveAutoAction;
        if (w0 == 0) goto B5;
        SuperVirtualLive.LivePlayerController.SetEmote(/* … */);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void StartJumpTime()
    {
        return;
    }

    public void StartJumpTime(float maxHeight, float powerMin, float powerMax, float gravity, bool isInfinite)
    {
        if (x8 == 0) goto B9;
        if (x9 == 0) goto B9;
        if (x20 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void StartPenlightTime(int penlightColorId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterPenlightColor(/* … */);
        UnresolvedCall();
        CallConstructor<MasterPenlightColorModel>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        CallConstructor<Core.VirtualLive.PenlightColorData>(/* … */);
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        UnresolvedCall();
        return;

    B6:
        UnresolvedCall();
    }

    public void StartShoutTime(ShoutTimeBehaviour.EventData shoutTimeEvent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        SuperVirtualLive.LivePlayerController.ReleaseShoutEffect(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B28;
        SuperVirtualLive.LivePlayerController.CreateShoutEffect(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = ScreenLayerVirtualLiveFrontView.TimeEventButtonTransforms;
        if (x0 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;
        goto B10;

    B9:
        // cmp x9, x8
        if (ArmCondition.GE) goto B27;

    B10:
        SuperVirtualLive.LivePlayerController.CreateShoutEffect(/* … */);
        if (x28 == 0) goto B28;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B13:
        // cmp x27, x8
        if (ArmCondition.HS) goto B35;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        // cmp x27, x9
        if (ArmCondition.HS) goto B35;
        if (w9 == 0) goto B32;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;
        goto B20;

    B32:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;

    B20:
        if (x8 == 0) goto B28;
        // cmp x27, x9
        if (ArmCondition.HS) goto B35;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.transform;
        // cmp x27, x8
        if (ArmCondition.HS) goto B35;
        if (x0 == 0) goto B28;
        _ = UnityEngine.Transform.position;
        if (x23 == 0) goto B28;
        UnityEngine.Transform.set_position(/* … */);
        goto B9;

    B27:
        return;

    B28:
        UnresolvedCall();

    B35:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SwingPenlights()
    {
        if (x0 == 0) goto B5;
        SuperVirtualLive.PlayerView.SwingPenlights(/* … */);
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x0 == 0) goto B4;
        TailCall(Sekai.SuperVirtualLive.LiveRoomBase.SendGesture);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void UpdateRotation()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B42;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B42;

    B6:
        if (x8 == 0) goto B43;
        if (x8 == 0) goto B43;
        if (x20 == 0) goto B43;
        if (x9 == 0) goto B13;

    B11:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B11;

    B13:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B44;
        goto B43;

    B15:
        CallIndirect(x8);
        if (x0 == 0) goto B43;

    B44:
        _ = UnityEngine.Transform.rotation;
        if ((w8 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();

    B45:
        UnityEngine.Quaternion.op_Multiply(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B47;
        UnresolvedCall();

    B47:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        // fcmp s3, s1
        if (ArmCondition.LE) goto B49;
        // fcmp s0, #0.0
        if (ArmCondition.GT) goto B26;
        goto B33;

    B49:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        // fcmp s0, #0.0
        if (ArmCondition.LE) goto B33;

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        if (x0 == 0) goto B43;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B43;
        _ = UnityEngine.Transform.rotation;
        UnityEngine.Quaternion.Internal_ToEulerRad(/* … */);
        UnityEngine.Quaternion.Internal_MakePositive(/* … */);
        if (x0 == 0) goto B43;
        _ = UnityEngine.Component.transform;
        UnityEngine.Quaternion.Internal_FromEulerRad(/* … */);
        if (x20 == 0) goto B43;
        UnityEngine.Transform.set_rotation(/* … */);

    B33:
        if (x8 == 0) goto B43;
        if (w9 == 0) goto B52;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B42;

    B36:
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        TailCall(Sekai.Avatar.AudienceAvatar.UpdateFirstPersonMode);

    B52:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B36;

    B42:
        return;

    B43:
        UnresolvedCall();
    }

    public bool UseItem(MasterVirtualItem virtualItem)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B42;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.forward;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B42;
        _ = UnityEngine.Transform.position;
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        if (x0 == 0) goto B42;
        if (x9 == 0) goto B48;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B49;
        if (ArmCondition.NE) goto B13;

    B48:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B18;
        goto B42;

    B49:
        CallIndirect(x9);
        if (x0 == 0) goto B42;

    B18:
        if (x21 == 0) goto B42;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        SuperVirtualLive.LivePlayerController.ItemThrowCalculator.GetSpawnPoint(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();

    B50:
        UnresolvedCall();
        if ((w21 & (1UL << 0)) == 0) goto B38;
        if (x0 == 0) goto B42;
        CallIndirect(x9);
        if (x0 == 0) goto B32;
        if (x19 == 0) goto B42;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        SuperVirtualLive.LiveRoomBase.SendItem(/* … */);

    B32:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        if (x8 == 0) goto B42;
        if (x8 == 0) goto B42;
        System.String.Concat(/* … */);
        if (x8 == 0) goto B42;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x20 == 0) goto B42;
        Core.VirtualLive.AvatarManager.UseItem(/* … */);
        goto B54;

    B38:
        if (x0 == 0) goto B42;
        if (x0 == 0) goto B42;
        ScreenLayerVirtualLiveFrontView.OnRejectedItem(/* … */);

    B54:
        return Result();

    B42:
        UnresolvedCall();
    }

    public void UsePenlightTalkStamp(int selectedColorID)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        if (x0 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        TailCall(Sekai.StreamingLive.LiveRoom.SendPenlightTalkStamp);

    B8:
        UnresolvedCall();
    }

    public void UseStamp(int stampId)
    {
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        TailCall(Sekai.SuperVirtualLive.LiveRoomBase.SendStamp);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void UseStamp(string stampName, int balloonId)
    {
        if (x0 == 0) goto B4;
        CallIndirect(x9);
        if (x0 == 0) goto B3;
        TailCall(Sekai.SuperVirtualLive.LiveRoomBase.SendCustomStamp);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public void WarpTo(Vector3 to)
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.AI.NavMeshAgent.Warp);

    B3:
        UnresolvedCall();
    }

    public Transform get_Transform()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Component.get_transform);

    B5:
        UnresolvedCall();
    }

}
