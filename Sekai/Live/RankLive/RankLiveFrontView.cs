// Sekai.Live.RankLive.RankLiveFrontView
namespace Sekai.Live.RankLive;

class RankLiveFrontView
{
    public RankLiveFrontView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.Core.Live.LiveViewBase..ctor);
    }

    private static Vector2 CalcSafeAreaOffset(float screenWidth, float screenHeight, Rect safeArea, float cameraSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s10, s11
        return Result();
    }

    private bool CheckPlayedHaptic()
    {
        return Result();
    }

    public override void Countdown()
    {
        return;
    }

    public override void CreateNotePool(Dictionary<ValueTuple<NoteCategory, NoteType>, int> notePoolCount)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Live.NotesViewManager.CreateNotePool);

    B6:
        UnresolvedCall();
    }

    private void Effect(INote note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B5;
        TapEffectView.Excute(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Live.ScreenEffectView.Excute);

    B5:
        UnresolvedCall();
    }

    private void FadeOut()
    {
        // Generated implementations: 1, 244 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        UnityEngine.Renderer.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<CP.TweenFloat.ValueChangeCallback>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.TweenFloat>(/* … */);
        if (x19 == 0) goto B5;
        TailJumpIndirect(x2);

    B5:
        UnresolvedCall();
    }

    public override void Finish()
    {
        TailCall(Sekai.Live.RankLive.RankLiveFrontView.FadeOut);
    }

    public override void JudgmentNote(INote note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Live.RankLive.RankLiveFrontView.Effect(/* … */);
        if (x19 == 0) goto B17;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B10;
        goto B17;

    B9:
        CallIndirect(x8);
        if (x21 == 0) goto B17;

    B10:
        JudgmentView.Excute(/* … */);
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        CallIndirect(x8);
        if (x20 == 0) goto B17;

    B15:
        TailCall(Sekai.JudgmentDescriptionView.Excute);

    B16:
        CallIndirect(x8);
        if (x20 != 0) goto B15;

    B17:
        UnresolvedCall();
    }

    private void LateUpdate()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        _ = Scripts.Live.CutIn.CutInTransition.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Scripts.Live.CutIn.CutInTransition.ApplyMaterialProperty);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    public override void MusicStart(float time)
    {
        // Generated implementations: 7, 1800 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CP.Tween.Callback>(/* … */);
        CP.DelayCall.Reserve(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Live.RankLive.RankLiveFrontView.UpdateDiffScoreColor(/* … */);
        if (x8 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B6:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;
        TailCall(UnityEngine.Object.Destroy);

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
        TailCall(UnityEngine.Object.Destroy);
    }

    private void OnFinishViewGroupFade()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B8;
        TailCall(Sekai.SoundManager.PlayIngameVoiceOneShot);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override void OnLoad()
    {
        Live.RankLive.RankLiveFrontView.SetupTapEffect(/* … */);
        TailCall(Sekai.Live.RankLive.RankLiveFrontView.UpdateSpriteAlpha);
    }

    public override void OnUnload()
    {
        if (x0 == 0) goto B7;
        TapEffectView.Dispose(/* … */);
        if (x8 == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B19;

    B16:
        if (x0 != 0) goto B20;
        goto B7;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B16;

    B19:
        UnresolvedCall();
        if (x21 == 0) goto B7;

    B20:
        AssetManager.Dispose(/* … */);
        if (x0 == 0) goto B7;
        TailCall(Sekai.Core.Live.CollaborationComboVoicePlayer.Dispose);

    B7:
        UnresolvedCall();
    }

    public override void OnUpdate(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        Live.NotesViewManager.OnUpdate(/* … */);
        if (x0 == 0) goto B10;
        LongTapEffectView.Excute(/* … */);
        if (x0 == 0) goto B10;
        TailCall(Sekai.FSM.StateMachine<__Il2CppFullySharedGenericType>.Update);

    B10:
        UnresolvedCall();
    }

    public void PlayChangeStateEffect(ScoreLeadType leadType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        UnresolvedCall();

    B44:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B46;
        // cmp w20, #2
        if (ArmCondition.NE) goto B47;
        if (x0 == 0) goto B43;

    B6:
        // cmp w20, w8
        if (ArmCondition.GE) goto B22;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B43;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x0 != 0) goto B6;
        goto B43;

    B46:
        if (x0 == 0) goto B43;

    B12:
        // cmp w20, w8
        if (ArmCondition.GE) goto B28;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B43;
        UnityEngine.ParticleSystem.Play(/* … */);
        if (x0 != 0) goto B12;
        goto B43;

    B47:
        if (x0 == 0) goto B43;

    B18:
        // cmp w20, w8
        if (ArmCondition.GE) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B43;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x0 != 0) goto B18;
        goto B43;

    B22:
        if (x0 == 0) goto B43;

    B24:
        // cmp w20, w8
        if (ArmCondition.GE) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B43;
        UnityEngine.ParticleSystem.Play(/* … */);
        if (x0 != 0) goto B24;
        goto B43;

    B28:
        if (x0 == 0) goto B43;

    B30:
        // cmp w20, w8
        if (ArmCondition.GE) goto B42;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B43;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x0 != 0) goto B30;
        goto B43;

    B34:
        if (x0 == 0) goto B43;

    B36:
        // cmp w20, w8
        if (ArmCondition.GE) goto B40;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B43;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x0 != 0) goto B36;

    B43:
        UnresolvedCall();

    B40:
        if (x0 == 0) goto B43;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B42:
        return;
    }

    public void PlayDominantEffect(ScoreLeadType leadType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w20, #1
        if (ArmCondition.NE) goto B10;
        if (x0 == 0) goto B15;
        UnityEngine.ParticleSystem.Play(/* … */);
        goto B10;

    B6:
        if (x0 == 0) goto B15;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if (w0 == 0) goto B10;
        if (x0 == 0) goto B15;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B10:
        if (x0 == 0) goto B15;

    B12:
        // cmp w20, w8
        if (ArmCondition.GE) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B15;
        UnityEngine.ParticleSystem.Stop(/* … */);
        if (x0 != 0) goto B12;

    B15:
        UnresolvedCall();

    B16:
        return;
    }

    public override void Result(LiveResultAnimationType animationType)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Live.LiveResultView.Execute);

    B6:
        UnresolvedCall();
    }

    public override void Retry()
    {
        return;
    }

    public override void RhythmGameStart()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.LifeView.CalculateButtonBounds);

    B5:
        UnresolvedCall();
    }

    public override void Setup(BaseLiveController baseController)
    {
        // Generated implementations: 2, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B66;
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

    B66:
        Core.Live.LiveViewBase.Setup(/* … */);
        if (x20 == 0) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B62;
        if (w9 == 0) goto B63;
        // cmp w9, #0xa
        if (ArmCondition.LS) goto B63;
        UnresolvedCall();
        if (x0 == 0) goto B62;
        LifeView.Setup(/* … */);
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B62;
        ComboView.Setup(/* … */);
        if (x0 == 0) goto B62;
        Live.ScreenEffectView.Setup(/* … */);
        if (x0 == 0) goto B62;
        NoteShowRateView.Setup(/* … */);
        if (x0 == 0) goto B62;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B62;
        Live.MusicInfoView.Setup(/* … */);
        if (x0 == 0) goto B62;
        _ = CameraSizeUpdater.OrthographicSize;
        if (x0 == 0) goto B62;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (x22 == 0) goto B62;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B62;
        _ = UnityEngine.Renderer.material;
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B62;
        UnityEngine.Renderer.set_material(/* … */);
        if (x0 == 0) goto B62;
        UnityEngine.Material.set_mainTexture(/* … */);
        if (x0 == 0) goto B62;
        UnityEngine.Material.set_color(/* … */);
        if (x0 == 0) goto B62;
        UnityEngine.Renderer.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<Live.NotesViewManager>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B62;
        Live.NotesViewManager.Setup(/* … */);
        if (x0 == 0) goto B62;
        LaneView.Setup(/* … */);
        if (x0 == 0) goto B62;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B42;
        if (x22 == 0) goto B90;

    B27:
        if (w8 == 0) goto B46;

    B80:
        if (x2 != 0) goto B82;
        if (w9 != 0) goto B81;
        UnresolvedCall();

    B81:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B82:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        // cmp w11, w10
        if (ArmCondition.LO) goto B62;
        // cmp x9, x8
        if (ArmCondition.NE) goto B62;
        System.Int64.ToString(/* … */);
        if (w9 != 0) goto B85;
        UnresolvedCall();

    B85:
        ColorUtility.GetRankLiveThumbnailPlayerColor(/* … */);
        if (x21 == 0) goto B62;
        Core.Live.MultiThumbnailView.Setup(/* … */);
        _ = Core.Live.RankLiveController.OpponentInfo;
        System.Int64.ToString(/* … */);
        _ = Core.Live.RankLiveController.OpponentInfo;
        _ = Core.Live.RankLiveController.OpponentInfo;
        ColorUtility.GetRankLiveThumbnailPlayerColor(/* … */);
        _ = Core.Live.RankLiveController.OpponentInfo;
        if (x21 == 0) goto B62;
        Core.Live.MultiThumbnailView.Setup(/* … */);
        if (x0 == 0) goto B62;
        RankLive.PlayerInfoView.Refresh(/* … */);
        _ = Core.Live.RankLiveController.OpponentInfo;
        if (x21 == 0) goto B62;
        RankLive.PlayerInfoView.Refresh(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B47;
        goto B87;

    B47:
        UnresolvedCall();

    B87:
        UnresolvedCall();
        CallConstructor<FSM.StateMachine<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.RankLive.LiveSuperLeadEffectRatio;
        if (x21 == 0) goto B62;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.RankLive.LiveSuperLeadEffectRatio;
        if (x21 == 0) goto B62;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        _ = ClientConfig.RankLive.LiveSuperLeadEffectRatio;
        if (x21 == 0) goto B62;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B62;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        if (x0 == 0) goto B62;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B62;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B62;
        UnityEngine.GameObject.SetActive(/* … */);
        Live.RankLive.RankLiveFrontView.UpdateGauge(/* … */);
        Live.RankLive.RankLiveFrontView.UpdateSpriteAlpha(/* … */);
        Live.RankLive.RankLiveFrontView.UpdateDiffScoreColor(/* … */);
        if (x1 == 0) goto B62;
        if (x0 == 0) goto B62;
        TMPro.TMP_Text.SetCharArray(/* … */);
        if (x0 == 0) goto B62;
        TMPro.TMP_Text.SetCharArray(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B62;
        if (x8 == 0) goto B62;
        AnotherCutInUtility.IsCutInEnable(/* … */);
        if (x25 == 0) goto B62;
        if (x8 == 0) goto B62;
        UnresolvedCall();
        // cmp w21, #1
        CallConstructor<Core.Live.CollaborationComboVoicePlayer>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B62;
        // cmp w9, #1
        return;

    B42:
        UnresolvedCall();
        if (x22 != 0) goto B27;

    B90:
        if (w9 != 0) goto B45;
        UnresolvedCall();

    B45:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B80;

    B46:
        UnresolvedCall();
        goto B80;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
    }

    public override void SetupScore(LiveScore score)
    {
        TailCall(Unresolved);
    }

    private void SetupTapEffect()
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
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B27;
        TapEffectView.Setup(/* … */);
        UnresolvedCall();
        if (w9 != 0) goto B32;
        UnresolvedCall();

    B32:
        System.Type.GetTypeFromHandle(/* … */);
        if (x20 == 0) goto B27;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B10:
        if (w8 == 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B27;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B27;
        LongTapEffectView.Setup(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Transform.position;
        if (x20 == 0) goto B27;
        UnityEngine.Transform.set_position(/* … */);
        if (x20 == 0) goto B27;
        _ = UnityEngine.Camera.fieldOfView;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        Core.SekaiCameraAspect.CalculateVerticalFov(/* … */);
        UnityEngine.Camera.set_fieldOfView(/* … */);
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Camera.worldToCameraMatrix;
        UnityEngine.Shader.SetGlobalMatrix(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Camera.projectionMatrix;
        UnityEngine.GL.GetGPUProjectionMatrix(/* … */);
        UnityEngine.Shader.SetGlobalMatrix(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void SpawnNote(INote note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        Live.NotesViewManager.SpawnNote(/* … */);
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.LongTapEffectView.Add);

    B9:
        UnresolvedCall();
    }

    public void StopDominantEffect()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        _ = UnityEngine.ParticleSystem.isPlaying;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B11;
        UnityEngine.ParticleSystem.Stop(/* … */);

    B6:
        if (x0 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B10;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Sekai.Live.RankLive.RankLiveFrontView.PlayChangeStateEffect);

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public override void Unpicked(int lane, ref LiveTouch touch)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.TapEffectView.Unpicked);

    B5:
        UnresolvedCall();
    }

    public override void UnspawnNote(INote note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        Live.NotesViewManager.UnspawnNote(/* … */);
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        if (x0 == 0) goto B9;
        TailCall(Sekai.LongTapEffectView.Remove);

    B9:
        UnresolvedCall();
    }

    public override void UpdateCombo(LiveScore score)
    {
        if (x0 == 0) goto B2;
        Core.Live.CollaborationComboVoicePlayer.PlayComboVoice(/* … */);
        if (x0 == 0) goto B2;
        ComboView.Excute(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    private void UpdateDiffScoreColor(Color outlineColor, float alpha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B10;
        TMPro.TMP_Text.set_alpha(/* … */);
        if (x0 == 0) goto B10;
        TMPro.TMP_Text.set_alpha(/* … */);
        if (x0 == 0) goto B10;
        CallIndirect(x9);
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        if (x0 == 0) goto B10;
        UnityEngine.Material.SetColor(/* … */);
        if (x0 == 0) goto B10;
        TailJumpIndirect(x2);

    B10:
        UnresolvedCall();
    }

    private void UpdateDiffScoreText(ScoreLeadType leadType, int absDiffScore)
    {
        if (w2 == 0) goto B5;
        UnresolvedCall();
        // cmp w20, #1
        if (ArmCondition.EQ) goto B22;

    B2:
        // cmp w20, #2
        if (ArmCondition.NE) goto B11;
        // cmp w14, w11
        if (ArmCondition.GT) goto B23;
        goto B11;

    B5:
        // cmp w20, #1
        if (ArmCondition.NE) goto B2;

    B22:
        // cmp w14, w11
        if (ArmCondition.LE) goto B11;

    B23:
        if (x10 == 0) goto B19;

    B24:
        // cmp x14, x10
        if (ArmCondition.HS) goto B18;
        // cmp x14, x11
        if (ArmCondition.GT) goto B24;

    B11:
        if (w20 == 0) goto B14;
        // cmp w20, #2
        if (x0 != 0) goto B16;
        goto B19;

    B14:
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;

    B16:
        TMPro.TMP_Text.SetCharArray(/* … */);
        if (x0 == 0) goto B19;
        TailCall(TMPro.TMP_Text.SetCharArray);

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public void UpdateGauge(ScoreLeadType scoreLeadType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        UnresolvedCall();

    B37:
        // fcmp s0, s1
        // fcmp s0, #0.0
        // cmp w20, #2
        if (ArmCondition.EQ) goto B8;
        // cmp w20, #1
        if (x20 == 0) goto B34;
        _ = UnityEngine.SpriteRenderer.size;
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 != 0) goto B12;
        goto B34;

    B8:
        if (x20 == 0) goto B34;
        _ = UnityEngine.SpriteRenderer.size;
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (x0 == 0) goto B34;

    B12:
        _ = UnityEngine.SpriteRenderer.size;
        if (x20 == 0) goto B34;
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if (x8 == 0) goto B34;

    B15:
        // cmp w21, w8
        if (ArmCondition.GE) goto B24;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B34;
        _ = UnityEngine.SpriteRenderer.size;
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B34;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 != 0) goto B15;
        goto B34;

    B24:
        if (x8 == 0) goto B34;

    B26:
        // cmp w21, w8
        if (ArmCondition.GE) goto B48;
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if (x0 == 0) goto B34;
        _ = UnityEngine.SpriteRenderer.size;
        if (x0 == 0) goto B34;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B34;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B34;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x8 != 0) goto B26;

    B34:
        UnresolvedCall();

    B48:
        return;
    }

    public override void UpdateLife(int life)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.LifeView.Excute);

    B5:
        UnresolvedCall();
    }

    public override void UpdateRankLiveScore(ref LiveScore ownScroe, ref RankLiveScoreInfo opponentScore, int addScore, bool checkUpdateEffect)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        Core.Live.MultiThumbnailView.UpdateScore(/* … */);
        if (x0 == 0) goto B25;
        Core.Live.MultiThumbnailView.UpdateRankLiveScore(/* … */);
        if (w22 == 0) goto B35;
        if ((w8 & (1UL << 0)) == 0) goto B41;
        if (w8 == 0) goto B22;

    B7:
        // cmp w21, #0
        if (ArmCondition.LE) goto B23;

    B8:

    B9:
        _ = ClientConfig.RankLive.LiveHalfGaugeScore;
        // fcmp s0, s10
        // fcmp s0, #0.0
        // fcmp s0, s10
        if (ArmCondition.LT) goto B11;
        _ = ClientConfig.RankLive.LiveMaxGaugeScore;
        // fcmp s0, s10
        // fcmp s0, #0.0

    B11:
        if (x0 == 0) goto B25;

    B12:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.EQ) goto B39;
        if (x0 == 0) goto B25;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);

    B39:
        if (w21 == 0) goto B42;
        // cmp w21, #1
        if (ArmCondition.NE) goto B43;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        goto B32;

    B41:
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B22:
        UnresolvedCall();
        // cmp w21, #0
        if (ArmCondition.GT) goto B8;

    B23:
        if ((w21 & (1UL << 31)) != 0) goto B36;
        if (x0 != 0) goto B12;

    B25:
        UnresolvedCall();

    B42:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        goto B44;

    B43:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:

    B32:
        ColorUtility.GetRankLiveThumbnailPlayerColor(/* … */);

    B44:
        Live.RankLive.RankLiveFrontView.UpdateDiffScoreColor(/* … */);
        Live.RankLive.RankLiveFrontView.UpdateDiffScoreText(/* … */);

    B35:
        return;

    B36:
        goto B9;
    }

    public override void UpdateScore(ref LiveScore score, int addScore)
    {
        TailCall(Unresolved);
    }

    public override void UpdateSkill(SkillData skillData, float time, LiveScore score, bool isEncore = false)
    {
        return;
    }

    private void UpdateSpriteAlpha(float alpha)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B33;

    B4:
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
        if ((w0 & (1UL << 0)) != 0) goto B33;

    B6:
        if (x0 == 0) goto B37;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B49;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B49:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B18;
        goto B19;

    B50:
        if ((w9 & (1UL << 0)) != 0) goto B19;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B34;
        _ = UnityEngine.SpriteRenderer.color;
        if ((w9 & (1UL << 0)) != 0) goto B51;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B51:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B52;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B52:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B35;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        goto B8;

    B32:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        return;

    B34:
        UnresolvedCall();
        goto B36;

    B35:
        UnresolvedCall();

    B36:

    B37:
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
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B33;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_IsPlayingDominantEffect()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.ParticleSystem.get_isPlaying);

    B5:
        UnresolvedCall();
    }

    public float get_LeadScoreGaugeRatio()
    {
        return Result();
    }

    public MusicInfoView get_MusicInfoView()
    {
        return Result();
    }

    private void set_LeadScoreGaugeRatio(float value)
    {
        return;
    }

}
