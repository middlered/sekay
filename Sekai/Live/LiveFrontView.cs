// Sekai.Live.LiveFrontView
namespace Sekai.Live;

class LiveFrontView
{
    public LiveFrontView()
    {
        TailCall(Sekai.Core.Live.LiveViewBase..ctor);
    }

    private bool CheckPlayedHaptic()
    {
        return Result();
    }

    public override void Countdown()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.CountdownView.StartCountdown);

    B5:
        UnresolvedCall();
    }

    public override void CreateNotePool(Dictionary<ValueTuple<NoteCategory, NoteType>, int> notePoolCount)
    {
        if (x8 == 0) goto B5;
        TailCall(Sekai.Live.NotesViewManager.CreateNotePool);

    B5:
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

    private void FadeIn()
    {
        // Generated implementations: 1, 100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B13;
        UnresolvedCall();
        CallConstructor<CP.TweenFloat.ValueChangeCallback>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.TweenFloat>(/* … */);
        if (x20 == 0) goto B5;
        CP.Tween.UseBasicCallback(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Tween.Callback>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        TailJumpIndirect(x2);

    B13:
        Live.LiveFrontView.UpdateSpriteAlpha(/* … */);
        if (x20 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.NE) goto B17;
        AutoLiveUtility.IsRunningConsecutiveAutoLive(/* … */);
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        return;

    B17:
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    private void FadeOut()
    {
        TailCall(Sekai.Live.LiveFrontView.FadeOut);
    }

    private void FadeOut(float duration)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.GameObject.SetActive(/* … */);

    B4:
        if (x0 == 0) goto B7;
        UnityEngine.Renderer.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<CP.TweenFloat.ValueChangeCallback>(/* … */);
        UnresolvedCall();
        CallConstructor<CP.TweenFloat>(/* … */);
        if (x19 == 0) goto B7;
        TailJumpIndirect(x2);

    B7:
        UnresolvedCall();
    }

    public override void Finish()
    {
        TailCall(Sekai.Live.LiveFrontView.FadeOut);
    }

    public override void Finish(float duration)
    {
        TailCall(Sekai.Live.LiveFrontView.FadeOut);
    }

    public override void JudgmentNote(INote note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Live.LiveFrontView.Effect(/* … */);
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
        // Generated implementations: 2, 360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B13;
        Live.LiveFrontView.UpdateSpriteAlpha(/* … */);
        UnresolvedCall();
        CallConstructor<CP.Tween.Callback>(/* … */);
        TailCall(CP.DelayCall.Reserve);

    B13:
        if (x0 == 0) goto B7;
        Live.MusicInfoView.Play(/* … */);
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.Material.set_color);

    B7:
        UnresolvedCall();
    }

    private void OnConsecutiveAutoLiveFinish()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        ConsecutiveAutoLiveView.Hide(/* … */);
        AutoLiveUtility.RemoveConsecutiveAutoLiveData(/* … */);
        if (x0 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        TailCall(Sekai.Core.Live.SoloLiveController.ShowConsecutiveAutoLiveRetireDialog);

    B8:
        UnresolvedCall();
    }

    private void OnConsecutiveAutoLivePause()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        _ = Core.Live.BaseLiveController.IsPlayableState;
        if (w0 == 0) goto B7;
        TailCall(Sekai.Core.Live.SoloLiveController.PauseLive);

    B7:
        return;
    }

    private void OnConsecutiveAutoLiveResume()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        TailCall(Sekai.Core.Live.SoloLiveController.ResumeNoCountDown);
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

    public override void OnLoad()
    {
        Live.LiveFrontView.SetupTapEffect(/* … */);
        Live.LiveFrontView.UpdateSpriteAlpha(/* … */);
        if (x0 == 0) goto B6;
        Core.Live.CutinManager.Load(/* … */);
        if (x19 == 0) goto B6;
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        Live.SkillView.LoadSkillParticle(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.ParticleSystem.Stop);

    B6:
        UnresolvedCall();
    }

    private void OnPause()
    {
        if (x0 == 0) goto B3;
        CountdownView.StopCountdown(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.Live.BaseLiveController.Pause);

    B3:
        UnresolvedCall();
    }

    private void OnResume()
    {
        if (x0 == 0) goto B3;
        Core.Live.BaseLiveController.Resume(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.CountdownView.StartCountdown);

    B3:
        UnresolvedCall();
    }

    public override void OnUnload()
    {
        if (x0 == 0) goto B16;
        TapEffectView.Dispose(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B31;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B32;

    B29:
        if (x0 != 0) goto B33;
        goto B16;

    B31:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B29;

    B32:
        UnresolvedCall();
        if (x22 == 0) goto B16;

    B33:
        AssetManager.Dispose(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B39;

    B36:
        if (x0 != 0) goto B40;
        goto B16;

    B38:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B36;

    B39:
        UnresolvedCall();
        if (x21 == 0) goto B16;

    B40:
        AssetManager.Dispose(/* … */);
        if (x0 == 0) goto B16;
        TailCall(Sekai.Core.Live.CutinManager.Unload);

    B16:
        UnresolvedCall();
    }

    public override void OnUpdate(float time)
    {
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 == 0) goto B10;
        Live.SkillView.OnUpdate(/* … */);
        if (x0 == 0) goto B10;
        Live.NotesViewManager.OnUpdate(/* … */);
        if (x0 == 0) goto B10;
        LongTapEffectView.Excute(/* … */);
        if (x0 == 0) goto B10;
        _ = UnityEngine.SpriteRenderer.color;
        if (x0 == 0) goto B10;
        // cmp w8, #0
        TailCall(UnityEngine.SpriteRenderer.set_color);

    B10:
        UnresolvedCall();
    }

    private void PlayStartVoice(int durationScale)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.NE) goto B6;
        if (w8 == 0) goto B13;
        if (x21 != 0) goto B11;
        goto B14;

    B6:
        return;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B14:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        UnresolvedCall();

    B11:
        TailCall(DG.Tweening.DOVirtual.DelayedCall);
    }

    public override void Result(LiveResultAnimationType animationType)
    {
        if (x0 == 0) goto B4;
        TailCall(Sekai.Live.LiveResultView.Execute);

    B4:
        UnresolvedCall();
    }

    public override void Retry()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        Live.NotesViewManager.Clear(/* … */);
        if (x0 == 0) goto B15;
        LongTapEffectView.Clear(/* … */);
        if (x0 == 0) goto B15;
        TapEffectView.Clear(/* … */);
        if (x0 == 0) goto B15;
        ComboView.Clear(/* … */);
        if (x0 == 0) goto B15;
        ScoreView.Clear(/* … */);
        if (x0 == 0) goto B15;
        LifeView.Clear(/* … */);
        if (x0 == 0) goto B15;
        Core.Live.CutinManager.Clear(/* … */);
        if (x0 == 0) goto B15;
        Live.SkillView.Clear(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B14;
        UnityEngine.GameObject.SetActive(/* … */);

    B14:
        TailCall(Sekai.Live.LiveFrontView.UpdateSpriteAlpha);

    B15:
        UnresolvedCall();
    }

    public override void RhythmGameStart()
    {
        if (x0 == 0) goto B3;
        LifeView.CalculateButtonBounds(/* … */);
        if (x0 == 0) goto B3;
        ConsecutiveAutoLiveView.CalculateButtonBounds(/* … */);
        TailCall(Sekai.Live.LiveFrontView.FadeIn);

    B3:
        UnresolvedCall();
    }

    public override void Setup(BaseLiveController baseController)
    {
        // Generated implementations: 4, 348 bytes total.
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
        Core.Live.LiveViewBase.Setup(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B61;
        LifeView.Setup(/* … */);
        if (x8 == 0) goto B61;
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        ScoreView.Setup(/* … */);
        if (x21 == 0) goto B61;
        if (x0 == 0) goto B61;
        UnityEngine.Renderer.set_enabled(/* … */);
        if (x0 == 0) goto B61;
        UnityEngine.Renderer.set_enabled(/* … */);
        if (x20 == 0) goto B61;
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        ComboView.Setup(/* … */);
        if (x0 == 0) goto B61;
        CountdownView.Setup(/* … */);
        if (x0 == 0) goto B61;
        Live.ScreenEffectView.Setup(/* … */);
        if (x8 == 0) goto B61;
        if (x0 == 0) goto B61;
        Core.Live.CutinManager.Setup(/* … */);
        if (x0 == 0) goto B61;
        Live.MusicInfoView.Setup(/* … */);
        if (x0 == 0) goto B61;
        NoteShowRateView.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B61;
        ConsecutiveAutoLiveView.Setup(/* … */);
        if (x0 == 0) goto B61;
        _ = CameraSizeUpdater.OrthographicSize;
        if (x0 == 0) goto B61;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (x22 == 0) goto B61;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B61;
        _ = UnityEngine.Renderer.material;
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B61;
        UnityEngine.Renderer.set_material(/* … */);
        if (x0 == 0) goto B61;
        UnityEngine.Material.set_mainTexture(/* … */);
        if (x0 == 0) goto B61;
        UnityEngine.Material.set_color(/* … */);
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x21 == 0) goto B61;
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if (x0 == 0) goto B61;
        UnityEngine.Renderer.set_enabled(/* … */);
        if (x0 == 0) goto B34;
        UnityEngine.GameObject.SetActive(/* … */);

    B34:
        if (x9 == 0) goto B85;
        // cmp w12, w14
        if (ArmCondition.LO) goto B38;
        // cmp x14, x13
        if (ArmCondition.NE) goto B38;

    B38:
        // cmp w12, w13
        if (ArmCondition.LO) goto B85;
        // cmp x11, x10
        if (ArmCondition.NE) goto B85;

    B85:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B61;
        Live.NotesViewManager.Setup(/* … */);
        if (x0 == 0) goto B61;
        LaneView.Setup(/* … */);
        if (x0 == 0) goto B61;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B49;
        if (x22 == 0) goto B50;

    B46:
        if (w8 == 0) goto B88;

    B87:
        if (x23 != 0) goto B90;
        goto B54;

    B49:
        UnresolvedCall();
        if (x22 != 0) goto B46;

    B50:
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B87;

    B88:
        UnresolvedCall();
        if (x23 != 0) goto B90;

    B54:
        if (w9 != 0) goto B89;
        UnresolvedCall();

    B89:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B90:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        Live.LiveFrontView.UpdateSpriteAlpha(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B69;
        AnotherCutInUtility.IsCutInEnable(/* … */);
        if (x8 == 0) goto B61;
        // cmp w8, #1
        if (x9 == 0) goto B61;

    B68:
        return;

    B69:
        AnotherCutInUtility.IsCutInEnable(/* … */);
        if (x9 != 0) goto B68;

    B61:
        UnresolvedCall();
    }

    public override void SetupScore(LiveScore score)
    {
        if (x0 == 0) goto B3;
        Core.Live.CutinManager.SetupScore(/* … */);
        if (x0 == 0) goto B3;
        ScoreView.SetupScore(/* … */);
        return;

    B3:
        UnresolvedCall();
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
        if (x0 == 0) goto B3;
        Core.Live.CutinManager.PlayCombo(/* … */);
        if (x0 == 0) goto B3;
        ComboView.Excute(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    private void UpdateLaneMask()
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.SpriteRenderer.color;
        if (x0 == 0) goto B3;
        // cmp w8, #0
        TailCall(UnityEngine.SpriteRenderer.set_color);

    B3:
        UnresolvedCall();
    }

    public override void UpdateLife(int life)
    {
        if (x0 == 0) goto B2;
        LifeView.Excute(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public override void UpdateScore(ref LiveScore score, int addScore)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScoreView.UpdateScore);

    B5:
        UnresolvedCall();
    }

    public override void UpdateSkill(SkillData skillData, float time, LiveScore score, bool isEncore)
    {
        if (x23 == 0) goto B6;
        if (x1 == 0) goto B6;
        if (x8 == 0) goto B6;

    B16:
        // cmp x24, x9
        if (ArmCondition.GE) goto B18;
        CallConstructor<Core.Live.ActiveSkill>(/* … */);
        Live.SkillView.AddSkill(/* … */);
        if (x8 != 0) goto B16;

    B6:
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B6;
        Core.Live.CutinManager.PlaySkill(/* … */);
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

    public ConsecutiveAutoLiveView get_ConsecutiveAutoLiveView()
    {
        return Result();
    }

    public ScoreView get_ScoreView()
    {
        return Result();
    }

    // Generated implementations without a unique parent method: 1.
}
