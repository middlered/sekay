// Sekai.Core.Live.CheerfulCarnivalLiveFrontView
namespace Sekai.Core.Live;

class CheerfulCarnivalLiveFrontView
{
    public CheerfulCarnivalLiveFrontView()
    {
        TailCall(Sekai.Core.Live.LiveViewBase..ctor);
    }

    private static Vector2 CalcSafeAreaOffset(float screenWidth, float screenHeight, Rect safeArea, float cameraSize)
    {
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s10, s11
        return Result();
    }

    private bool CheckPlayedHaptic()
    {
        return Result();
    }

    public override void CreateNotePool(Dictionary<ValueTuple<NoteCategory, NoteType>, int> notePoolCount)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Live.NotesViewManager.CreateNotePool);

    B2:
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

    public override void EndMultiLiveFeverMode()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Live.MultiFeverView.EndFeverMode);

    B2:
        UnresolvedCall();
    }

    private void FadeIn()
    {
        // Generated implementations: 10, 548 bytes total.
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
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOVirtual.Float(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOGetter<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.Core.DOSetter<__Il2CppFullySharedGenericType>>(/* … */);
        DG.Tweening.DOTween.To(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.TweenSettingsExtensions.OnComplete<object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 == 0) goto B14;
        SoundManager.PlayIngameSE(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        DG.Tweening.ShortcutExtensions.DOLocalMove(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B14:
        UnresolvedCall();
    }

    private void FadeOut()
    {
        // Generated implementations: 1, 76 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Renderer.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(DG.Tweening.DOVirtual.Float);

    B4:
        UnresolvedCall();
    }

    public override void Finish()
    {
        TailCall(Sekai.Core.Live.CheerfulCarnivalLiveFrontView.FadeOut);
    }

    public override void JudgmentNote(INote note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Core.Live.CheerfulCarnivalLiveFrontView.Effect(/* … */);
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
        if (w8 == 0) goto B3;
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
        // Generated implementations: 12, 2168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        DG.Tweening.DOVirtual.DelayedCall(/* … */);
        if (x0 == 0) goto B4;
        _ = Live.MusicInfoView.AnimationDurationSec;
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);

    B4:
        UnresolvedCall();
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
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x19 == 0) goto B8;
        TailCall(Sekai.SoundManager.PlayIngameVoiceOneShot);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public override void OnLoad()
    {
        Core.Live.CheerfulCarnivalLiveFrontView.SetupTapEffect(/* … */);
        Core.Live.CheerfulCarnivalLiveFrontView.UpdateSpriteAlpha(/* … */);
        if (x0 == 0) goto B11;
        Core.Live.MultiFeverView.Load(/* … */);
        if (x0 == 0) goto B11;
        Core.Live.MultiCutinManager.Load(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.Live.SkillView.Load);

    B11:
        UnresolvedCall();
    }

    public override void OnUnload()
    {
        if (x0 == 0) goto B3;
        TapEffectView.Dispose(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Core.Live.MultiCutinManager.DisposeComboVoice);

    B3:
        UnresolvedCall();
    }

    public override void OnUpdate(float time)
    {
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        Live.SkillView.OnUpdate(/* … */);
        if (x0 == 0) goto B11;
        Core.Live.MultiFeverView.OnUpdate(/* … */);
        if (x0 == 0) goto B11;
        Live.NotesViewManager.OnUpdate(/* … */);
        if (x0 == 0) goto B11;
        LongTapEffectView.Excute(/* … */);
        if (x0 == 0) goto B11;
        _ = UnityEngine.SpriteRenderer.color;
        if (x0 == 0) goto B11;
        // cmp w8, #0
        TailCall(UnityEngine.SpriteRenderer.set_color);

    B11:
        UnresolvedCall();
    }

    public override void Result(LiveResultAnimationType animationType)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Live.LiveResultView.Execute);

    B2:
        UnresolvedCall();
    }

    public override void RhythmGameStart()
    {
        TailCall(Sekai.Core.Live.CheerfulCarnivalLiveFrontView.FadeIn);
    }

    public override void Setup(BaseLiveController baseController)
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
        Core.Live.LiveViewBase.Setup(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B138;
        if (x28 == 0) goto B138;
        // cmp w11, w10
        if (ArmCondition.LO) goto B138;
        // cmp x9, x8
        if (ArmCondition.NE) goto B138;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x0 == 0) goto B138;
        LifeView.Setup(/* … */);
        if (x0 == 0) goto B138;
        Core.Live.MultiScoreView.Setup(/* … */);
        if (x0 == 0) goto B138;
        Live.SkillView.Setup(/* … */);
        if (x27 == 0) goto B138;
        if (x8 == 0) goto B138;
        if (x0 == 0) goto B138;
        ComboView.Setup(/* … */);
        if (x0 == 0) goto B138;
        Live.ScreenEffectView.Setup(/* … */);
        if (x0 == 0) goto B138;
        Core.Live.MultiFeverView.Setup(/* … */);
        if (x0 == 0) goto B138;
        Core.Live.MultiCutinManager.Setup(/* … */);
        if (x0 == 0) goto B138;
        NoteShowRateView.Setup(/* … */);
        if (x0 == 0) goto B138;
        Live.MusicInfoView.Setup(/* … */);
        if (x0 == 0) goto B138;
        _ = CameraSizeUpdater.OrthographicSize;
        if (x0 == 0) goto B138;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (x24 == 0) goto B138;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B138;
        _ = UnityEngine.Renderer.material;
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B138;
        UnityEngine.Renderer.set_material(/* … */);
        if (x0 == 0) goto B138;
        UnityEngine.Material.set_mainTexture(/* … */);
        if (x0 == 0) goto B138;
        UnityEngine.Material.set_color(/* … */);
        if (x0 == 0) goto B138;
        _ = CameraSizeUpdater.OrthographicSize;
        if (x21 == 0) goto B138;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        if (x24 == 0) goto B138;
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if (x0 == 0) goto B138;
        UnityEngine.Renderer.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<Live.NotesViewManager>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B138;
        Live.NotesViewManager.Setup(/* … */);
        if (x0 == 0) goto B138;
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        UnresolvedCall();
        if (x0 == 0) goto B138;
        // cmp w8, #1
        if (ArmCondition.LT) goto B41;

    B37:
        if (x8 == 0) goto B138;
        if (x8 == 0) goto B138;
        // cmp x25, x9
        if (ArmCondition.HS) goto B139;
        UnresolvedCall();
        UnresolvedCall();
        // cmp x25, x8
        if (ArmCondition.LT) goto B37;

    B41:
        if (x0 == 0) goto B138;
        Core.Live.MultiThumbnailViewGroup.Setup(/* … */);
        if (x0 == 0) goto B138;
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        UnresolvedCall();
        if (x0 == 0) goto B138;
        // cmp w8, #1
        if (ArmCondition.LT) goto B50;

    B46:
        if (x8 == 0) goto B138;
        if (x8 == 0) goto B138;
        // cmp x21, x9
        if (ArmCondition.HS) goto B139;
        UnresolvedCall();
        UnresolvedCall();
        // cmp x21, x8
        if (ArmCondition.LT) goto B46;

    B50:
        if (x0 == 0) goto B138;
        Core.Live.MultiThumbnailViewGroup.Setup(/* … */);
        EventUtility.TryGetCheerfulCarnivalOwnTeamInSession(/* … */);
        if (w0 == 0) goto B55;
        if (x8 == 0) goto B138;
        if (x0 == 0) goto B138;
        TeamInfoView.Refresh(/* … */);

    B55:
        EventUtility.TryGetCheerfulCarnivalOpponentTeamsInSession(/* … */);
        if (w0 == 0) goto B69;
        if (x0 == 0) goto B138;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x20 == 0) goto B138;
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        if (x0 == 0) goto B138;
        CallIndirect(x9);
        if (w0 == 0) goto B67;
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        if (x8 == 0) goto B138;
        if (x8 == 0) goto B138;

    B67:
        if (x0 == 0) goto B138;
        TeamInfoView.Refresh(/* … */);

    B69:
        if (x0 == 0) goto B138;
        LaneView.Setup(/* … */);
        if (x0 == 0) goto B138;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B138;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B95;
        goto B76;

    B74:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B149:
        // cmp w26, w8
        if (ArmCondition.GE) goto B95;

    B76:
        if (x0 == 0) goto B138;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B138;
        _ = UnityEngine.Transform.parent;
        if (w8 == 0) goto B81;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B150;
        goto B152;

    B81:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B152;

    B150:
        // cmp w26, w8
        if (ArmCondition.HS) goto B139;
        if (x0 == 0) goto B138;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B138;
        _ = UnityEngine.Transform.parent;
        if (x0 == 0) goto B138;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B149;
        // cmp w26, w8
        if (ArmCondition.HS) goto B139;
        if (x0 == 0) goto B138;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B138;
        _ = UnityEngine.Object.name;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B149;

    B152:
        // cmp w26, w8
        if (ArmCondition.HS) goto B139;
        if (x24 == 0) goto B138;
        _ = UnityEngine.SpriteRenderer.color;
        if (x25 != 0) goto B74;
        goto B138;

    B95:
        Core.Live.CheerfulCarnivalLiveFrontView.UpdateSpriteAlpha(/* … */);
        if (x20 == 0) goto B138;
        if (x8 == 0) goto B138;

    B155:
        // cmp x21, x9
        if (ArmCondition.GE) goto B102;
        if (x0 == 0) goto B138;
        Core.Live.MultiThumbnailView.SetAlphaToAllView(/* … */);
        if (x8 != 0) goto B155;
        goto B138;

    B102:
        if (x20 == 0) goto B138;
        if (x8 == 0) goto B138;

    B156:
        // cmp x21, x9
        if (ArmCondition.GE) goto B109;
        if (x0 == 0) goto B138;
        Core.Live.MultiThumbnailView.SetAlphaToAllView(/* … */);
        if (x8 != 0) goto B156;
        goto B138;

    B109:
        if (x0 == 0) goto B138;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOLocalMoveX(/* … */);
        if (x0 == 0) goto B138;
        _ = UnityEngine.Component.transform;
        DG.Tweening.ShortcutExtensions.DOLocalMoveX(/* … */);
        if (x0 == 0) goto B138;
        TeamInfoView.set_Alpha(/* … */);
        if (x0 == 0) goto B138;
        TeamInfoView.set_Alpha(/* … */);
        if (x20 == 0) goto B138;
        if (x8 == 0) goto B138;

    B157:
        // cmp x21, x9
        if (ArmCondition.GE) goto B120;
        if (x0 == 0) goto B138;
        Core.Live.MultiThumbnailView.SetAlphaToAllView(/* … */);
        if (x8 != 0) goto B157;
        goto B138;

    B120:
        if (x20 == 0) goto B138;
        if (x8 == 0) goto B138;

    B158:
        // cmp x21, x9
        if (ArmCondition.GE) goto B127;
        if (x0 == 0) goto B138;
        Core.Live.MultiThumbnailView.SetAlphaToAllView(/* … */);
        if (x8 != 0) goto B158;
        goto B138;

    B127:
        if (x20 == 0) goto B138;
        if (x8 == 0) goto B138;

    B159:
        // cmp x21, x9
        if (ArmCondition.GE) goto B135;
        if (x8 == 0) goto B138;
        if (x0 == 0) goto B138;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        if (x8 != 0) goto B159;
        goto B138;

    B135:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B138;
        if (x8 == 0) goto B138;
        AnotherCutInUtility.IsCutInEnable(/* … */);
        if (x8 == 0) goto B138;
        if (x9 == 0) goto B138;
        // cmp w8, #1
        return;

    B138:
        UnresolvedCall();

    B139:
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
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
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
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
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

    public override void StartMultiLiveFeverCharge()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Live.MultiFeverView.StartProgress);

    B2:
        UnresolvedCall();
    }

    public override void StartMultiLiveFeverMode(FeverMode mode)
    {
        if (x0 == 0) goto B14;
        Core.Live.MultiFeverView.StartFeverMode(/* … */);
        if (x20 == 0) goto B14;
        if (x8 == 0) goto B14;

    B4:
        // cmp x21, x9
        if (ArmCondition.GE) goto B8;
        if (x0 == 0) goto B14;
        Core.Live.MultiThumbnailView.StartMultiLiveFeverTime(/* … */);
        if (x8 != 0) goto B4;
        goto B14;

    B8:
        if (x19 == 0) goto B14;
        if (x8 == 0) goto B14;

    B11:
        // cmp x20, x9
        if (ArmCondition.GE) goto B15;
        if (x0 == 0) goto B14;
        Core.Live.MultiThumbnailView.StartMultiLiveFeverTime(/* … */);
        if (x8 != 0) goto B11;

    B14:
        UnresolvedCall();

    B15:
        return;
    }

    public override void Unpicked(int lane, ref LiveTouch touch)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.TapEffectView.Unpicked);

    B2:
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
        Core.Live.MultiCutinManager.PlayComboVoice(/* … */);
        if (x0 == 0) goto B2;
        ComboView.Excute(/* … */);
        return;

    B2:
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

    public override void UpdateMultiLiveFeverCharge(float progress, FeverMode mode)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Live.MultiFeverView.UpdateProgress);

    B2:
        UnresolvedCall();
    }

    public override void UpdateMultiLiveSkill(int index, SkillData skillData, float time, bool isEncore = false)
    {
        if (x0 == 0) goto B3;
        Core.Live.MultiCutinManager.PlaySkill(/* … */);
        if (x0 == 0) goto B3;
        Live.SkillView.UpdateSkill(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    public override void UpdateMultiTeamLivePraise(int index, int score, bool isOwnParty)
    {
        if (w3 == 0) goto B10;
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        // cmp w9, w1
        if (ArmCondition.LS) goto B22;
        if (x0 == 0) goto B21;
        Core.Live.MultiCutinManager.PlayOutstanding(/* … */);
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        // cmp w20, w9
        if (ArmCondition.GE) goto B31;
        if (ArmCondition.HS) goto B22;
        if (x0 == 0) goto B21;
        Core.Live.MultiThumbnailView.PlayPraiseAction(/* … */);
        goto B31;

    B10:
        if (x8 == 0) goto B21;
        if (x8 == 0) goto B21;
        // cmp w9, w1
        if (ArmCondition.LS) goto B22;
        if (x9 == 0) goto B21;
        if (x9 == 0) goto B21;
        // cmp w8, w10
        if (ArmCondition.GE) goto B31;
        // cmp w8, w10
        if (ArmCondition.HS) goto B22;
        if (x0 == 0) goto B21;
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        TailCall(Sekai.Core.Live.MultiThumbnailView.PlayPraiseAction);

    B31:
        // cmp x9, x8
        if (ArmCondition.NE) goto B33;
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();

    B33:
        UnresolvedCall();
    }

    public override void UpdateMultiTeamLiveScore(LiveScore[] ownScores, LiveScore[] opponentScores, ScoreRank rank, int addScore)
    {
        if (x25 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x1 == 0) goto B10;
        goto B6;

    B4:
        Core.Live.MultiThumbnailView.UpdateScore(/* … */);

    B5:
        if (x8 == 0) goto B24;

    B6:
        // cmp x26, x9
        if (ArmCondition.GE) goto B11;
        // cmp x26, x9
        if (ArmCondition.GE) goto B5;
        if (x0 != 0) goto B4;
        goto B24;

    B10:
        // cmp w8, #0
        if (ArmCondition.GT) goto B24;

    B11:
        if (x24 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (x22 == 0) goto B21;
        goto B17;

    B15:
        Core.Live.MultiThumbnailView.UpdateScore(/* … */);

    B16:
        if (x8 == 0) goto B24;

    B17:
        // cmp x25, x9
        if (ArmCondition.GE) goto B22;
        // cmp x25, x9
        if (ArmCondition.GE) goto B16;
        if (x0 != 0) goto B15;
        goto B24;

    B21:
        // cmp w8, #0
        if (ArmCondition.GT) goto B24;

    B22:
        if (x0 == 0) goto B24;
        Core.Live.MultiScoreView.UpdateScore(/* … */);
        return;

    B24:
        UnresolvedCall();
    }

    public override void UpdateScore(ref LiveScore score, int addScore)
    {
        UnresolvedCall();
        TailCall(Sekai.Core.Live.LiveViewBase.UpdateScore);
    }

    private void UpdateSpriteAlpha(float alpha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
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
        if (x0 == 0) goto B30;
        _ = UnityEngine.SpriteRenderer.color;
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
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B31;
        UnityEngine.SpriteRenderer.set_color(/* … */);
        goto B4;

    B28:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B29:
        return;

    B30:
        UnresolvedCall();
        goto B32;

    B31:
        UnresolvedCall();

    B32:

    B33:
        UnresolvedCall();
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;
        goto B41;

    B41:
        // cmp w1, #1
        if (ArmCondition.NE) goto B44;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B29;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
