// Sekai.Live.Background3DView
namespace Sekai.Live;

class Background3DView
{
    public Background3DView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Core.Live.LiveViewBase..ctor);
    }

    public override void Finish3D()
    {
        TailCall(Sekai.Live.Background3DView.Unload);
    }

    public override void MusicStart(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B6;
        if (x0 == 0) goto B21;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        if (x0 == 0) goto B21;
        UnityEngine.Playables.PlayableDirector.Play(/* … */);

    B6:
        _ = Scripts.Live.CutIn.CutInTransition.Instance;
        if (x0 == 0) goto B21;
        Scripts.Live.CutIn.CutInTransition.Initialize(/* … */);
        if (x0 == 0) goto B21;
        Live.Background3DPlayer.MusicStart(/* … */);
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B20;
        Live.Background3DPlayer.MusicStart(/* … */);
        goto B10;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void OnFailure(float time)
    {
        TailJumpIndirect(x2);
    }

    public override void OnLoad()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Live.LiveViewBase.OnLoad(/* … */);
        if (x8 == 0) goto B27;
        if (w9 == 0) goto B5;
        Core.Setup3DUtility.SetupCameraUtility.CreateSubCameraRenderTexture(/* … */);

    B5:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        CP.GameObjectUtility.ChangeLayer(/* … */);
        if (x8 == 0) goto B27;
        AntiAliasingUtility.GetAntialiasingMode(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        Live.Background3DPlayer.OnLoad(/* … */);
        if (x8 == 0) goto B27;

    B14:
        // cmp x21, x8
        if (ArmCondition.GE) goto B28;
        if (x8 == 0) goto B27;
        AntiAliasingUtility.GetAntialiasingMode(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        // cmp x21, x9
        if (ArmCondition.HS) goto B31;
        if (x0 == 0) goto B27;
        if (x23 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B32;

    B23:
        if (w8 == 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B27;
        Live.Background3DPlayer.OnLoad(/* … */);
        if (x8 != 0) goto B14;

    B27:
        UnresolvedCall();

    B28:
        if (w8 == 0) goto B30;
        Live.Background3DView.SetupCutInController(/* … */);

    B30:
        return;

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void OnUpdate(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Live.LiveViewBase.OnUpdate(/* … */);
        if (x8 == 0) goto B21;
        if (w9 == 0) goto B6;
        if (x0 == 0) goto B6;
        CallIndirect(x9);

    B6:
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B12:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (w9 == 0) goto B8;
        if (x0 == 0) goto B8;
        CallIndirect(x9);
        goto B8;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        goto B24;
        goto B24;
        goto B24;

    B24:
        // cmp w1, #1
        if (ArmCondition.NE) goto B27;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B19;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Pause(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B6;
        if (x0 == 0) goto B20;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.Playables.PlayableDirector.Pause(/* … */);

    B6:
        if (x0 == 0) goto B20;
        Live.Background3DPlayer.Pause(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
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
        if (x0 == 0) goto B19;
        Live.Background3DPlayer.Pause(/* … */);
        goto B9;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Resume(float time)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B6;
        if (x0 == 0) goto B20;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.Playables.PlayableDirector.Resume(/* … */);

    B6:
        if (x0 == 0) goto B20;
        Live.Background3DPlayer.Resume(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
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
        if (x0 == 0) goto B19;
        Live.Background3DPlayer.Resume(/* … */);
        goto B9;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Retry()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Core.Live.LiveViewBase.Retry(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B5;
        Live.TimelineNode.OnRetry(/* … */);

    B5:
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B11:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B7;
        Live.TimelineNode.OnRetry(/* … */);
        goto B7;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        goto B21;
        goto B21;

    B21:
        // cmp w1, #1
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B17;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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

    B2:
        Live.Background3DView.SetupForClient(/* … */);
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        Core.LiveMonitorManager.Begin(/* … */);
        if (x20 == 0) goto B49;
        Core.Setup3DUtility.SetupCameraUtility.SetMainCameraRenderTexture(/* … */);
        if (x0 == 0) goto B49;
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B11;
        if (w8 == 0) goto B11;
        if (x8 == 0) goto B49;
        CutInControlUtility.CheckCutInSupported(/* … */);
        if (x8 != 0) goto B12;
        goto B49;

    B11:
        if (x8 == 0) goto B49;

    B12:
        if (x0 == 0) goto B53;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B53;
        if (w8 == 0) goto B53;
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B49;
        Live.Model.MusicVideoModel.CreateInstance(/* … */);
        if (w8 != 0) goto B54;
        goto B20;

    B53:
        Live.Model.MusicVideoModel.CreateInstance(/* … */);
        if (w8 != 0) goto B54;

    B20:
        UnresolvedCall();

    B54:
        if (x0 == 0) goto B49;
        Live.Model.MusicVideoModel.RegisterSetup3DType(/* … */);
        _ = UnityEngine.Component.transform;
        Live.MusicVideoPlayerFactory.CreateMain(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w23, #1
        if (ArmCondition.LT) goto B48;

    B29:
        if (x8 == 0) goto B49;
        if (x8 == 0) goto B49;
        // cmp x22, x9
        if (ArmCondition.HS) goto B50;
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        AssetBundleNames.GetMusicVideoDataBundleName(/* … */);
        if (x26 == 0) goto B49;
        // cmp x22, x8
        if (ArmCondition.HS) goto B50;
        UnresolvedCall();
        if (x8 == 0) goto B49;
        // cmp x22, x9
        if (ArmCondition.HS) goto B50;
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (x26 == 0) goto B49;
        if (x0 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B51;

    B43:
        // cmp x22, x8
        if (ArmCondition.HS) goto B50;
        UnresolvedCall();
        _ = UnityEngine.Component.transform;
        if (x8 == 0) goto B49;
        // cmp x22, x9
        if (ArmCondition.HS) goto B50;
        Live.MusicVideoPlayerFactory.CreateCutIn(/* … */);
        if (x0 == 0) goto B49;
        UnresolvedCall();
        // cmp x24, x22
        if (ArmCondition.NE) goto B29;

    B48:
        return;

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();

    B51:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupCutInController()
    {
        // Generated implementations: 1, 36 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B36;
        _ = UnityEngine.GameObject.transform;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B36;
        UnityEngine.Transform.set_parent(/* … */);
        UnityEngine.Object.set_hideFlags(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B36;
        UnityEngine.Playables.PlayableDirector.set_playOnAwake(/* … */);
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x23 != 0) goto B11;
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B36;
        UnresolvedCall();
        if (x8 == 0) goto B36;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        AssetBundleNames.GetLiveTimelinelName(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        if (w8 == 0) goto B27;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B28;

    B19:
        if (x8 == 0) goto B42;
        if ((w8 & (1UL << 0)) == 0) goto B43;

    B21:
        if (w8 == 0) goto B44;

    B22:
        if ((w8 & (1UL << 0)) != 0) goto B24;

    B23:
        UnresolvedCall();

    B24:
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        TailCall(CP.LogUtility.LogError);

    B27:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B19;

    B28:
        if (x22 == 0) goto B36;
        if (x8 == 0) goto B36;
        UnityEngine.Timeline.TimelineAsset.set_fixedDuration(/* … */);
        if (x0 == 0) goto B36;
        UnityEngine.Playables.PlayableDirector.set_playableAsset(/* … */);
        if (x0 == 0) goto B36;
        UnityEngine.Playables.PlayableDirector.Play(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B36;

    B34:
        // cmp w22, w8
        if (ArmCondition.GE) goto B37;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Core.Live.Component.CutInController.RegisterCutinTimeline(/* … */);
        if (x0 != 0) goto B34;

    B36:
        UnresolvedCall();

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        Live.Model.MusicVideoTimelineModel.RegisterCutInControlDirector(/* … */);
        return;

    B42:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B43:
        UnresolvedCall();
        if (w8 != 0) goto B22;

    B44:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B23;
        goto B24;
    }

    private void SetupForClient(BaseLiveController baseController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (x8 == 0) goto B13;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetMusicVideoDataBundleName(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B13;
        if (x9 == 0) goto B13;
        return;

    B13:
        UnresolvedCall();
    }

    private void Unload()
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

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Core.CharacterShadowController.ClearShadowMeshAndMaterial(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        Rendering.SekaiMusicItemSettings.ClearTransparentMusicItem(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        SekaiCharacterReflectionOffSettings.ClearMemberNum(/* … */);
        SekaiCharacterReflectionOffSettings.ClearCharacterReflection(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        Core.Setup3DUtility.SetupCameraUtility.ReleaseCameraRenderTextures(/* … */);
        _ = Rendering.Utility.System.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        Core.LiveMonitorManager.End(/* … */);
        _ = Live.Model.MusicVideoModel.IsExistInstance;
        if (w0 == 0) goto B72;
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        if (x0 == 0) goto B57;
        Live.Model.MusicVideoModel.OnDestroy(/* … */);

    B72:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        AssetManager.Dispose(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;
        if (x22 == 0) goto B57;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        AssetManager.Dispose(/* … */);
        // cmp x23, x8
        if (ArmCondition.LT) goto B22;

    B24:
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;

    B26:
        if (x0 != 0) goto B32;
        goto B49;

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B29:
        if (x0 == 0) goto B57;
        Live.Background3DPlayer.Unload(/* … */);
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Destroy(/* … */);
        if (x0 == 0) goto B49;

    B32:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        if ((w9 & (1UL << 0)) != 0) goto B37;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B38;
        goto B39;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B39;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B33;
        if (x20 == 0) goto B58;
        Live.Background3DPlayer.Unload(/* … */);
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Destroy(/* … */);
        goto B33;

    B44:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B45:
        if (x20 == 0) goto B57;
        UnresolvedCall();
        if (w0 == 0) goto B52;
        // cmp w2, #1
        if (ArmCondition.LT) goto B49;
        System.Array.Clear(/* … */);

    B49:
        if (w8 == 0) goto B53;

    B50:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B54;
        goto B56;

    B52:
        if (w8 != 0) goto B50;

    B53:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B56;

    B54:
        if (x0 == 0) goto B57;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Destroy(/* … */);
        UnresolvedCall();

    B56:
        return;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;
        goto B64;

    B64:
        // cmp w1, #1
        if (ArmCondition.NE) goto B67;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B45;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

}
