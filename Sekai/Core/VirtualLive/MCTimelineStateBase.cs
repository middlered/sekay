// Sekai.Core.VirtualLive.MCTimelineStateBase
namespace Sekai.Core.VirtualLive;

class MCTimelineStateBase
{
    public MCTimelineStateBase(BaseMCTimelineData timelineData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    public virtual void Execute(long timeMs)
    {
        return;
    }

    public virtual void FadeIn(float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        if (x9 == 0) goto B16;

    B14:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B14;

    B16:
        UnresolvedCall();
        goto B18;

    B17:

    B18:
        CallIndirect(x8);
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        TailJumpIndirect(x2);

    B21:
        UnresolvedCall();
    }

    public virtual void FadeOut(float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B12;
        TailCall(Sekai.Core.VirtualLive.LivePerformanceManager.TryChangeSekai);

    B12:
        UnresolvedCall();
    }

    public virtual void Init(long timeMs, LivePerformanceManager livePerformanceManager)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        Core.VirtualLive.MasterOfCeremonyTimelineManager.SetTimelineAsset(/* … */);
        if (x0 == 0) goto B54;
        CallIndirect(x9);
        if (x0 == 0) goto B54;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B14;
        goto B54;

    B13:
        CallIndirect(x8);
        if (x0 == 0) goto B54;

    B14:
        CallIndirect(x9);
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        goto B22;

    B21:

    B22:
        CallIndirect(x8);
        if (x0 == 0) goto B54;
        CallIndirect(x9);
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x9);
        if (x8 == 0) goto B54;
        if (x9 == 0) goto B54;
        if (x9 == 0) goto B54;
        if (x0 == 0) goto B54;
        Core.VirtualLive.AvatarManager.RelayoutStage(/* … */);
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        ScreenLayerVirtualLiveFrontView.SetActiveItemSelector(/* … */);
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B42;
        Core.VirtualLive.AutoOtherRoomAction.SetPlay(/* … */);

    B42:
        if (x8 == 0) goto B54;
        if (x21 == 0) goto B54;
        // cmp w8, #1
        if (ArmCondition.LT) goto B49;

    B46:
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        Core.VirtualLive.MasterOfCeremonyTimelineManager.SetupCharacter(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B46;

    B49:
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        Core.VirtualLive.MasterOfCeremonyTimelineManager.SetupTracks(/* … */);
        if (x8 == 0) goto B54;
        if (x0 == 0) goto B54;
        Core.VirtualLive.MasterOfCeremonyTimelineManager.Play(/* … */);
        return;

    B54:
        UnresolvedCall();
    }

    public virtual void Pause()
    {
        return;
    }

    public override void PreLoad(int index, LivePerformanceManager manager)
    {
        if ((w8 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B52:
        UnresolvedCall();
        if (x19 == 0) goto B38;
        UnresolvedCall();
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        CallIndirect(x9);
        // fcmp d0, d1
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        _ = UnityEngine.Object.name;
        // cmp x0, #0
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetVirtualLivePerformerVoiceBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        SoundManager.LoadSoundBundle(/* … */);

    B12:
        if (x0 == 0) goto B38;
        BaseMCTimelineData.GetBGMList(/* … */);
        if (x0 == 0) goto B38;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        AssetBundleNames.GetVirtualLivePerformerBGMBundleName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        SoundManager.LoadSoundBundle(/* … */);
        goto B15;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac(/* … */);
        if (x8 == 0) goto B38;
        if (x0 == 0) goto B38;
        Core.VirtualLive.AvatarManager.UpdateVirtualLiveAisac(/* … */);
        return;

    B37:
        UnresolvedCall();
        goto B40;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();

    B40:
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;
        goto B54;

    B54:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public virtual void Resume(long timeMs)
    {
        return;
    }

    public virtual void Skip()
    {
        return;
    }

    public virtual void StopAllVoices()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.VirtualLive.MasterOfCeremonyTimelineManager.StopAllVoices);

    B3:
        UnresolvedCall();
    }

    public virtual void Uninit(bool exit = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        Core.VirtualLive.MasterOfCeremonyTimelineManager.Stop(/* … */);
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B13;
        goto B23;

    B12:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;

    B13:
        SoundManager.StopBGM(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        Core.VirtualLive.MasterOfCeremonyTimelineManager.UnLoad(/* … */);
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        if (x9 == 0) goto B24;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B26;
        if (ArmCondition.NE) goto B19;

    B24:
        UnresolvedCall();
        CallIndirect(x8);
        if (x8 != 0) goto B27;
        goto B23;

    B26:
        CallIndirect(x8);
        if (x8 == 0) goto B23;

    B27:
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        Core.VirtualLive.FarAvatarGroup.ResetPenlightVisibleOverride(/* … */);
        if (x0 == 0) goto B23;
        CallIndirect(x9);
        if (x0 == 0) goto B23;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B23;

    B36:
        TailCall(Sekai.SekaiGlobalSpotLight.Reset);

    B37:
        CallIndirect(x8);
        if (x0 != 0) goto B36;

    B23:
        UnresolvedCall();
    }

    public BaseVirtualLiveData get_LiveDate()
    {
        return Result();
    }

    public Nullable<int> get_StageId()
    {
        return Result();
    }

    public float get_startMCSec()
    {
        return Result();
    }

    private void set_StageId(Nullable<int> value)
    {
        return;
    }

    public void set_startMCSec(float value)
    {
        return;
    }

}
