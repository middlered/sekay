// Sekai.Core.Live.MultiLiveFrontView
namespace Sekai.Core.Live;

class MultiLiveFrontView
{
    public MultiLiveFrontView()
    {
        TailCall(Sekai.Core.Live.LiveViewBase..ctor);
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
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(DG.Tweening.DOVirtual.Float);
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
        TailCall(Sekai.Core.Live.MultiLiveFrontView.FadeOut);
    }

    public override void JudgmentNote(INote note)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Core.Live.MultiLiveFrontView.Effect(/* … */);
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
        // Generated implementations: 1, 212 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.DOVirtual.DelayedCall);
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
        Core.Live.MultiLiveFrontView.SetupTapEffect(/* … */);
        Core.Live.MultiLiveFrontView.UpdateSpriteAlpha(/* … */);
        if (x0 == 0) goto B4;
        Core.Live.MultiFeverView.Load(/* … */);
        if (x0 == 0) goto B4;
        Core.Live.MultiCutinManager.Load(/* … */);
        if (x0 == 0) goto B4;
        TailCall(Sekai.Live.SkillView.Load);

    B4:
        UnresolvedCall();
    }

    public override void OnUnload()
    {
        if (x0 == 0) goto B2;
        TapEffectView.Dispose(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Live.MultiCutinManager.Unload);

    B2:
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
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(DG.Tweening.DOVirtual.Float);
    }

    public override void Setup(BaseLiveController baseController)
    {
        // Generated implementations: 2, 48 bytes total.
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
        Core.Live.LiveViewBase.Setup(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B63;
        if (x21 == 0) goto B63;
        // cmp w11, w10
        if (ArmCondition.LO) goto B63;
        // cmp x9, x8
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        if (w8 == 0) goto B10;
        if (w8 != 0) goto B11;

    B8:
        if (w8 != 0) goto B14;
        goto B19;

    B10:
        UnresolvedCall();
        if (w8 == 0) goto B8;

    B11:
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 == 0) goto B19;

    B14:
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B63;
        UnityEngine.Transform.set_localPosition(/* … */);
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B63;
        UnityEngine.GameObject.SetActive(/* … */);

    B19:
        if (x0 == 0) goto B63;
        LifeView.Setup(/* … */);
        if (x0 == 0) goto B63;
        Core.Live.MultiScoreView.Setup(/* … */);
        if (x0 == 0) goto B63;
        Live.SkillView.Setup(/* … */);
        if (x20 == 0) goto B63;
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B63;
        ComboView.Setup(/* … */);
        if (x0 == 0) goto B63;
        Live.ScreenEffectView.Setup(/* … */);
        if (x0 == 0) goto B63;
        Core.Live.MultiFeverView.Setup(/* … */);
        if (x0 == 0) goto B63;
        Core.Live.MultiCutinManager.Setup(/* … */);
        if (x0 == 0) goto B63;
        Live.MusicInfoView.Setup(/* … */);
        if (x0 == 0) goto B63;
        NoteShowRateView.Setup(/* … */);
        if (x0 == 0) goto B63;
        _ = CameraSizeUpdater.OrthographicSize;
        if (x0 == 0) goto B63;
        _ = UnityEngine.Component.transform;
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        if (x22 == 0) goto B63;
        UnityEngine.Transform.set_localScale(/* … */);
        if (x0 == 0) goto B63;
        _ = UnityEngine.Renderer.material;
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B63;
        UnityEngine.Renderer.set_material(/* … */);
        if (x0 == 0) goto B63;
        UnityEngine.Material.set_mainTexture(/* … */);
        if (x0 == 0) goto B63;
        UnityEngine.Material.set_color(/* … */);
        if (x0 == 0) goto B63;
        _ = CameraSizeUpdater.OrthographicSize;
        if (x22 == 0) goto B63;
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:
        if (x22 == 0) goto B63;
        UnityEngine.SpriteRenderer.set_size(/* … */);
        if (x0 == 0) goto B63;
        UnityEngine.Renderer.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<Live.NotesViewManager>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B63;
        Live.NotesViewManager.Setup(/* … */);
        if (x8 == 0) goto B63;
        if (x0 == 0) goto B63;
        Core.Live.MultiThumbnailViewGroup.Setup(/* … */);
        if (x0 == 0) goto B63;
        LaneView.Setup(/* … */);
        if (x0 == 0) goto B63;
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B74;
        if (x23 == 0) goto B59;

    B50:
        if (w8 == 0) goto B62;

    B70:
        if (x24 != 0) goto B55;
        if (w9 != 0) goto B54;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B55:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        Core.Live.MultiLiveFrontView.UpdateSpriteAlpha(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B63;
        if (x8 == 0) goto B63;
        AnotherCutInUtility.IsCutInEnable(/* … */);
        if (x8 == 0) goto B63;
        if (x9 == 0) goto B63;
        // cmp w8, #1
        return;

    B74:
        UnresolvedCall();
        if (x23 != 0) goto B50;

    B59:
        if (w9 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B70;

    B62:
        UnresolvedCall();
        goto B70;

    B63:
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
        if (x0 == 0) goto B3;
        Core.Live.MultiFeverView.StartFeverMode(/* … */);
        if (x19 == 0) goto B3;
        if (x8 == 0) goto B3;

    B7:
        // cmp x20, x9
        if (ArmCondition.GE) goto B10;
        if (x0 == 0) goto B3;
        Core.Live.MultiThumbnailView.StartMultiLiveFeverTime(/* … */);
        if (x8 != 0) goto B7;

    B3:
        UnresolvedCall();

    B10:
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

    public override void UpdateMultiLivePraise(int index, int score)
    {
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w9, w1
        if (ArmCondition.LS) goto B8;
        if (x0 == 0) goto B7;
        Core.Live.MultiCutinManager.PlayOutstanding(/* … */);
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B7;
        // cmp w20, w9
        if (ArmCondition.GE) goto B16;
        if (ArmCondition.HS) goto B8;
        if (x0 == 0) goto B7;
        Core.Live.MultiThumbnailView.PlayPraiseAction(/* … */);

    B16:
        // cmp x9, x8
        if (ArmCondition.NE) goto B9;
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public override void UpdateMultiLiveScore(LiveScore[] multiScores, ScoreRank rank, int addScore)
    {
        if (x24 == 0) goto B3;
        if (x8 == 0) goto B3;
        if (x1 == 0) goto B14;
        goto B10;

    B8:
        Core.Live.MultiThumbnailView.UpdateScore(/* … */);

    B9:
        if (x8 == 0) goto B3;

    B10:
        // cmp x25, x9
        if (ArmCondition.GE) goto B15;
        // cmp x25, x9
        if (ArmCondition.GE) goto B9;
        if (x0 != 0) goto B8;
        goto B3;

    B14:
        // cmp w8, #0
        if (ArmCondition.GT) goto B3;

    B15:
        if (x0 == 0) goto B3;
        Core.Live.MultiScoreView.UpdateScore(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    public override void UpdateMultiLiveSkill(int index, SkillData skillData, float time, bool isEncore = false)
    {
        if (x8 == 0) goto B5;
        if (x8 == 0) goto B5;
        if (x0 == 0) goto B5;
        Core.Live.MultiCutinManager.PlaySkill(/* … */);
        if (x0 == 0) goto B5;
        Live.SkillView.UpdateSkill(/* … */);
        return;

    B5:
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
