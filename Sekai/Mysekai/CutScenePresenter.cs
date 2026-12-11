// Sekai.Mysekai.CutScenePresenter
namespace Sekai.Mysekai;

class CutScenePresenter
{
    public CutScenePresenter()
    {
        TailCall(System.Object..ctor);
    }

    private void AddComponentCinemaChineBrain()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.AddComponent<object>);

    B5:
        UnresolvedCall();
    }

    private void BindCamera(Camera camera)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.CutSceneView.BindCameraObject);

    B6:
        UnresolvedCall();
    }

    private void BindCharacters(int[] characterUnitIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B57;
        // cmp w8, #1
        if (ArmCondition.LT) goto B56;

    B62:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B57;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B57;
        if (x23 == 0) goto B57;
        if (x9 == 0) goto B12;

    B10:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B14;
        if (ArmCondition.NE) goto B10;

    B12:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B64;
        goto B57;

    B14:
        CallIndirect(x8);
        if (x22 == 0) goto B57;

    B64:
        Mysekai.CutSceneView.BindAnimator(/* … */);
        if (x23 == 0) goto B57;
        if (x9 == 0) goto B20;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B22;
        if (ArmCondition.NE) goto B18;

    B20:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B63;
        goto B57;

    B22:
        CallIndirect(x8);
        if (x22 == 0) goto B57;

    B63:
        Mysekai.CutSceneView.BindCharacter<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B57;
        if (x9 == 0) goto B28;

    B26:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B26;

    B28:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B31;
        goto B57;

    B30:
        CallIndirect(x8);
        if (x22 == 0) goto B57;

    B31:
        Mysekai.CutSceneView.BindCharacter<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B57;
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B39;
        goto B57;

    B38:
        CallIndirect(x8);
        if (x22 == 0) goto B57;

    B39:
        Mysekai.CutSceneView.BindCharacter<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B57;
        if (x9 == 0) goto B44;

    B42:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B46;
        if (ArmCondition.NE) goto B42;

    B44:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B65;
        goto B57;

    B46:
        CallIndirect(x8);
        if (x22 == 0) goto B57;

    B65:
        Mysekai.CutSceneView.BindGameObject(/* … */);
        if (x22 == 0) goto B57;
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B66;
        goto B57;

    B54:
        CallIndirect(x8);
        if (x21 == 0) goto B57;

    B66:
        Mysekai.CutSceneView.BindIK(/* … */);
        // cmp x24, x8
        if (ArmCondition.LT) goto B62;

    B56:
        return;

    B57:
        UnresolvedCall();
    }

    private void BindCinemaChineBrain(FieldCamera instanceFieldCamera)
    {
        if (x1 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x19 == 0) goto B3;
        TailCall(Sekai.Mysekai.CutSceneView.BindCinemaChineBrain);

    B3:
        UnresolvedCall();
    }

    public void BindComopnents(Transform gameObject)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.CutScenePresenter.BindCharacters(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.CutSceneView.BindScreenLayer(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.CutSceneView.BindShaderToEffect(/* … */);
        Mysekai.CutScenePresenter.BindPlayer(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        if (x0 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x21 == 0) goto B18;
        Mysekai.CutSceneView.BindCinemaChineBrain(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.CutSceneView.BindCameraObject(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B17;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B17;

    B12:
        if (x20 == 0) goto B18;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B18;
        System.String.Contains(/* … */);
        if (w0 == 0) goto B17;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B18;
        Mysekai.CutSceneView.BindGateAnimator(/* … */);

    B17:
        Mysekai.CutScenePresenter.BindDoor(/* … */);
        return;

    B18:
        UnresolvedCall();
    }

    private void BindDoor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B17;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B17;
        if (x9 == 0) goto B20;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B21;
        if (ArmCondition.NE) goto B8;

    B20:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B14;
        goto B17;

    B12:
        return;

    B21:
        CallIndirect(x9);
        if (x0 == 0) goto B17;

    B14:
        if (x8 == 0) goto B17;
        if (x0 == 0) goto B17;
        TailCall(Sekai.Mysekai.CutSceneView.BindDoorAnimator);

    B17:
        UnresolvedCall();
    }

    private void BindGate(Animator animator)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.CutSceneView.BindGateAnimator);

    B6:
        UnresolvedCall();
    }

    private void BindPlayer(PlayerAvatarPresenter presenter)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B25;
        _ = Mysekai.PlayerAvatarPresenter.TimelinePlayerView;
        if (x0 == 0) goto B25;
        if (x9 == 0) goto B29;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B6;

    B29:
        UnresolvedCall();
        CallIndirect(x9);
        if (x21 != 0) goto B34;
        goto B25;

    B30:
        CallIndirect(x9);
        if (x21 == 0) goto B25;

    B34:
        Mysekai.CutSceneView.BindPlayerAnimator(/* … */);
        _ = Mysekai.PlayerAvatarPresenter.TimelinePlayerView;
        if (x21 == 0) goto B25;
        if (x0 == 0) goto B15;
        // cmp w11, w10
        if (ArmCondition.LO) goto B26;
        // cmp x9, x1
        if (ArmCondition.NE) goto B26;

    B15:
        Mysekai.CutSceneView.BindPlayerView<__Il2CppFullySharedGenericType>(/* … */);
        _ = Mysekai.PlayerAvatarPresenter.TimelinePlayerView;
        if (x0 == 0) goto B25;
        if (x9 == 0) goto B32;

    B18:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B18;

    B32:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B23;
        goto B25;

    B33:
        CallIndirect(x9);
        if (x0 == 0) goto B25;

    B23:
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B25;
        TailCall(Sekai.Mysekai.CutSceneView.BindPlayerGameObject<__Il2CppFullySharedGenericType>);

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
    }

    private void BindScreenLayer(IScreenLayerMysekaiCutScene screenLayerMysekaiCutScene)
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.CutSceneView.BindScreenLayer);

    B6:
        UnresolvedCall();
    }

    private void BindShaderToEffect()
    {
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.CutSceneView.BindShaderToEffect);

    B6:
        UnresolvedCall();
    }

    private void CacheCharacterBeforeParent(int[] characterUnitIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B15;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        if (x0 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B17;
        Mysekai.NPCAvatarPresenter.GetViewTransform(/* … */);
        if (x0 == 0) goto B18;
        _ = UnityEngine.Transform.parent;
        UnresolvedCall();

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B19;

    B18:
        UnresolvedCall();

    B19:
        goto B23;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ChangeParentCharacters(int[] characterUnitIds, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarPresenter.SetParent(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void CleanupCamera()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        Extensions.GameObjectExtensions.RemoveComponentIfExists<object>(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        Extensions.GameObjectExtensions.RemoveComponentIfExists<object>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        TailCall(Sekai.Extensions.GameObjectExtensions.RemoveComponentIfExists<object>);

    B8:
        UnresolvedCall();
    }

    private void DebugLoadVoice(string assetName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.SoundManager.LoadSoundBundle);

    B6:
        UnresolvedCall();
    }

    public UniTask<bool> DebugSetUpAsync(PlayerAvatarPresenter player, int[] characterUnitIds, GameObject cutScenePrefab, Transform parent, Transform startTransform, Camera camera, CancellationToken ct, bool showUI, string assetBundleName)
    {
        // Async MoveNext: 1968 bytes, 112 blocks, 37 conditional branches.
        // Async call: Sekai.Mysekai.CutSceneFactory.InstantiateAndSetUpViewAsync x1
        // Async call: Sekai.Mysekai.CutScenePresenter.BindComopnents x1
        // Async call: Sekai.Mysekai.CutScenePresenter.CacheCharacterBeforeParent x1
        // Async call: Sekai.Mysekai.CutScenePresenter.ChangeParentCharacters x1
        // Async call: Sekai.Mysekai.CutScenePresenter.DebugLoadVoice x1
        // Async call: Sekai.Mysekai.CutScenePresenter.ForceCancelSomeCharacterCommunications x1
        // Async call: Sekai.Mysekai.CutScenePresenter.SetupCamera x1
        // Async call: Sekai.ScreenLayerMysekaiMysekaiCutScene.HideUI x1
        // Async call: Sekai.ScreenLayerMysekaiMysekaiCutScene.ShowUI x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 2060 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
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
        return Result();
    }

    private void DisableIKCharacters(int[] characterUnitIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B42;
        Mysekai.AvatarDataStore.FindNPCs(/* … */);
        if (x0 == 0) goto B42;
        if (x9 == 0) goto B53;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B53:
        UnresolvedCall();
        goto B54;

    B9:

    B54:
        CallIndirect(x9);

    B11:
        if (x19 == 0) goto B38;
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
        if ((w0 & (1UL << 0)) == 0) goto B28;
        if (x19 == 0) goto B39;
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if (x0 == 0) goto B40;
        Mysekai.NPCAvatarPresenter.SetIKEnabled(/* … */);
        goto B11;

    B28:
        if (x20 == 0) goto B36;

    B29:
        if (x9 == 0) goto B33;

    B31:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B31;

    B33:
        UnresolvedCall();
        goto B35;

    B34:

    B35:
        CallIndirect(x8);

    B36:
        if (x19 != 0) goto B43;
        return;

    B38:
        UnresolvedCall();
        goto B41;

    B39:
        UnresolvedCall();
        goto B41;

    B40:
        UnresolvedCall();

    B41:

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        goto B55;
        goto B55;
        goto B55;
        goto B55;

    B55:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B29;
        goto B36;

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Dispose()
    {
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        SoundManager.UnloadSoundBundle(/* … */);

    B5:
        TailCall(Sekai.Mysekai.CutScenePresenter.DisposeBgms);

    B6:
        UnresolvedCall();
    }

    private void DisposeBgms()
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
        if (x0 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.LT) goto B41;
        // cmp w8, #1
        if (ArmCondition.NE) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B54:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        SoundManager.IsLoadedSoundBundle(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B29;
        SoundManager.UnloadSoundBundle(/* … */);
        goto B6;

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        if (x0 == 0) goto B41;
        // cmp w8, #1
        if (ArmCondition.LT) goto B41;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B55:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;
        AssetBundleManager.DeleteBundle(/* … */);
        goto B20;

    B28:
        UnresolvedCall();
        goto B31;

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:
        goto B38;
        goto B38;
        goto B38;
        goto B38;
        goto B48;
        goto B48;
        goto B48;

    B38:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();

    B40:
        UnresolvedCall();

    B41:
        return;

    B43:
        UnresolvedCall();
        goto B52;
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        // cmp w1, #1
        if (ArmCondition.NE) goto B51;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();

    B51:
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void DisposeVoice()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return;

    B4:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.SoundManager.UnloadSoundBundle);

    B6:
        UnresolvedCall();
    }

    public UniTask EndAsync(CancellationToken ct, bool restoreBgm = true)
    {
        // Async MoveNext: 3156 bytes, 206 blocks, 81 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x6
        // Async call: Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.CutScenePresenter.ChangeParentCharacters x1
        // Async call: Sekai.Mysekai.CutScenePresenter.ResetCameraState x1
        // Async call: Sekai.Mysekai.CutScenePresenter.RestoreStates x1
        // Async call: Sekai.Mysekai.CutScenePresenter.ShowAllFixtures x1
        // Async call: Sekai.Mysekai.CutSceneView.RestoreEffects x1
        // Async call: Sekai.Mysekai.GameStateManager.HasContext x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.Show x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.Show x1
        // Async call: Sekai.ScreenLayerMysekaiMysekaiCutScene.OnCutSceneEndAsync x1
        // Async call: Sekai.SoundManager.GetCurrentBGMName x1
        // Async call: Sekai.SoundManager.PlayBGM x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType> x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.String.op_Inequality x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Object.Destroy x1
        // Generated implementations: 3, 3196 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<bool> FadeAndSetUpAsync(int[] characterUnitIds, int cutSceneId, Transform parent, Transform startTransform, Camera camera, CancellationToken ct, bool showUI, bool useAlreadyExistCharacter, bool hidePlayer, Func<UniTask> onStartFadeInCallback, Func<UniTask> onEndFadeOutCallback)
    {
        // Async MoveNext: 2388 bytes, 121 blocks, 42 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiCutScene x1
        // Async call: Sekai.Mysekai.CutSceneFactory.LoadAssetAndSetUpAsync x1
        // Async call: Sekai.Mysekai.CutScenePresenter.SetupInternal x1
        // Async call: Sekai.Mysekai.Site.SiteObjectManager.SetIsNeedLowHeightDither x1
        // Async call: System.Int32.ToString x1
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 2480 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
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
        return Result();
    }

    public UniTask<bool> FadeAndSetUpForTutorialAsync(int[] characterUnitIds, int cutSceneId, Transform parent, Transform startTransform, Camera camera, CancellationToken ct, bool showUI, bool useAlreadyExistCharacter, bool hidePlayer, Func<UniTask> onStartFadeCallback, Func<UniTask> onEndFadeCallback)
    {
        // Async MoveNext: 2992 bytes, 166 blocks, 60 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiTutorialCutScene x1
        // Async call: Sekai.Mysekai.AvatarDataStore.FindNPC x1
        // Async call: Sekai.Mysekai.CutSceneFactory.LoadAssetAndSetUpAsync x1
        // Async call: Sekai.Mysekai.CutScenePresenter.SetupInternal x1
        // Async call: Sekai.Mysekai.NPCAvatarPresenter.ForceCancelFixtureAction x1
        // Async call: System.Int32.ToString x1
        // Async call: System.String.Concat x1
        // Generated implementations: 2, 3084 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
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
        return Result();
    }

    private UniTask FadeInAsync(Color fadeInColor, CancellationToken ct, float duration = 0.5)
    {
        // Async MoveNext: 1884 bytes, 120 blocks, 50 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.ScreenLayerMysekaiMysekaiCutScene.FadeIn x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.IsActiveScreen x1
        // Async call: Sekai.ScreenManager.PushUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 2028 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask FadeOutAsync(Color fadeColor, CancellationToken ct, float duration = 0.5)
    {
        // Async MoveNext: 1164 bytes, 76 blocks, 31 conditional branches.
        // Async call: Sekai.ScreenLayerMysekaiMysekaiCutScene.FadeOut x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.IsActiveScreen x1
        // Async call: Sekai.ScreenManager.PushUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Generated implementations: 2, 1176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static void ForceCancelSomeCharacterCommunications(int[] characterUnitIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;
        goto B6;

    B5:
        // cmp x21, x8
        if (ArmCondition.GE) goto B9;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B5;
        Mysekai.NPCAvatarPresenter.ForceCancelSomeCharacterCommunication(/* … */);
        goto B5;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    private void HideBlackListFixtures()
    {
        // Generated implementations: 1, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B58;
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

    B58:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w9 == 0) goto B60;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B43;

    B60:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        Mysekai.FixtureManager.GetAllFixture(/* … */);
        if (x8 == 0) goto B48;
        if (x20 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B48;
        if (x9 == 0) goto B62;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B62:
        UnresolvedCall();
        goto B63;

    B15:

    B63:
        CallIndirect(x9);

    B17:
        if (x19 == 0) goto B44;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x19 == 0) goto B45;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if (x0 == 0) goto B46;
        Mysekai.FixtureController.SetVisible(/* … */);
        goto B17;

    B34:
        if (x20 == 0) goto B42;

    B35:
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);

    B42:
        if (x19 != 0) goto B49;

    B43:
        return;

    B44:
        UnresolvedCall();
        goto B47;

    B45:
        UnresolvedCall();
        goto B47;

    B46:
        UnresolvedCall();

    B47:

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B53;
        goto B53;
        goto B53;
        goto B53;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B35;
        goto B42;

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void HideNearFixtures(int hideFixtureDistance)
    {
        // Generated implementations: 4, 460 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        Mysekai.FixtureManager.GetGateFixture(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        Mysekai.FixtureManager.GetHomeFixture(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        Mysekai.FixtureManager.GetAllFixture(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B16;
        if (x1 != 0) goto B19;
        goto B17;

    B16:
        UnresolvedCall();
        if (x1 != 0) goto B19;

    B17:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B14:
        UnresolvedCall();
    }

    private UniTask LoadBgms(CancellationToken ct)
    {
        // Async MoveNext: 2464 bytes, 145 blocks, 54 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownloadWithDependencies x1
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: Sekai.Mysekai.CutSceneView.CollectBgmBundle x1
        // Async call: Sekai.SoundManager.IsLoadedSoundBundle x1
        // Async call: Sekai.SoundManager.LoadSoundBundle x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 2832 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void LoadVoice(string assetName, bool isPlayVoice)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B26;
        TailCall(Unresolved);

    B26:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetMysekaiTutorialVoiceBundleName(/* … */);
        UnresolvedCall();
        if (w20 == 0) goto B16;
        goto B20;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        Mysekai.GameStateManager.HasContext(/* … */);
        if (w8 == 0) goto B17;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        AssetBundleNames.GetMysekaiBirthdayTalkVoiceBundleName(/* … */);
        UnresolvedCall();
        if (w20 != 0) goto B20;

    B16:
        return;

    B17:
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleNames.GetMysekaiTalkVoiceAssetBundleName(/* … */);
        UnresolvedCall();
        if (w20 == 0) goto B16;

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        AssetBundleManager.ExistsBundleFile(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        TailCall(Sekai.SoundManager.LoadSoundBundle);

    B24:
        TailCall(Unresolved);

    B25:
        UnresolvedCall();
    }

    private void OnSkip()
    {
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Playables.PlayableDirector.time;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        _ = UnityEngine.Playables.PlayableDirector.duration;
        // fcmp d8, d0
        if (ArmCondition.PL) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public UniTask PlayAsync(CancellationToken ct, Action onSkip)
    {
        // Async MoveNext: 1032 bytes, 63 blocks, 27 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.CutSceneView.PlayAsync x1
        // Async call: Sekai.SoundManager.GetCurrentBGMName x1
        // Generated implementations: 2, 1044 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void PlayPreprocess()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        SoundManager.GetCurrentBGMName(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private void RemoveComponentCinemaChineBrain()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = UnityEngine.Component.gameObject;
        TailCall(Sekai.Extensions.GameObjectExtensions.RemoveComponentIfExists<object>);

    B4:
        UnresolvedCall();
    }

    private void ResetCameraState()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        Mysekai.GameStateManager.ChangeState(/* … */);
        Mysekai.CutScenePresenter.CleanupCamera(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.FieldCameraManager.ResetAll);

    B5:
        UnresolvedCall();
    }

    public void ResetCharacterPositions()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B11;
        Mysekai.NPCAvatarPresenter.ForceSetPosition(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B5;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void ResetTime()
    {
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Playables.PlayableDirector.set_time);

    B11:
        UnresolvedCall();
    }

    private static void RestoreStates(int[] characterUnitIds)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B8;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B9;
        Mysekai.NPCAvatarPresenter.ChangeState(/* … */);
        // cmp x21, x8
        if (ArmCondition.LT) goto B5;

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    private void Setup(int[] characterUnitIds, bool useAlreadyExistCharacter, bool hidePlayer)
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B68;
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

    B68:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        Mysekai.GameStateManager.ChangeState(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B44;
        ScreenManager.EnableTapScreen(/* … */);
        if (x21 == 0) goto B44;
        // cmp w8, #1
        if (w22 == 0) goto B15;
        if (ArmCondition.LT) goto B19;
        goto B11;

    B55:
        // cmp x25, x8
        if (ArmCondition.GE) goto B19;

    B11:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        if (x0 == 0) goto B44;
        Mysekai.NPCAvatarPresenter.TryCancelCurrentObjective(/* … */);
        if (w0 == 0) goto B55;
        Mysekai.NPCAvatarPresenter.ForceUpdateCutSceneObjective(/* … */);
        goto B55;

    B15:
        if (ArmCondition.LT) goto B19;

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        Mysekai.AvatarDataStore.FindNPC(/* … */);
        Utility.AvatarUtility.CreateAndSetupNPCAvatarView(/* … */);
        Mysekai.AvatarFactory.CreateNPCAvatarForMulti(/* … */);
        // cmp x25, x8
        if (ArmCondition.LT) goto B17;

    B19:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        if (x0 == 0) goto B44;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B59;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B59:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B45;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        Mysekai.NPCAvatarPresenter.Hide(/* … */);
        goto B22;

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B32:
        if ((w20 & (1UL << 0)) == 0) goto B42;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B44;
        if (w8 == 0) goto B61;
        if (x1 != 0) goto B63;
        goto B38;

    B61:
        UnresolvedCall();
        if (x1 != 0) goto B63;

    B38:
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B63:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);

    B42:
        if (x8 == 0) goto B44;
        Mysekai.CutScenePresenter.HideNearFixtures(/* … */);
        Mysekai.CutScenePresenter.ShowWhiteListFixtures(/* … */);
        Mysekai.CutScenePresenter.HideBlackListFixtures(/* … */);
        return;

    B44:
        UnresolvedCall();

    B45:
        UnresolvedCall();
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
        if (x21 == 0) goto B32;
        UnresolvedCall();

    B67:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetupCamera(Camera camera)
    {
        if ((w8 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B20;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if (x0 == 0) goto B20;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 == 0) goto B26;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        return;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B10;

    B16:
        if (x0 == 0) goto B20;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B20;
        UnityEngine.GameObject.AddComponent<object>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B20:
        UnresolvedCall();
    }

    public void SetupFadeParam(float duration)
    {
        return;
    }

    private UniTask<bool> SetupInternal(CutSceneView view, int[] characterUnitIds, Camera camera, CancellationToken ct, bool showUI, bool useAlreadyExistCharacter, bool hidePlayer, string assetBundleName, Transform startTransform)
    {
        // Async MoveNext: 2364 bytes, 148 blocks, 53 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.CutScenePresenter.BindComopnents x1
        // Async call: Sekai.Mysekai.CutScenePresenter.CacheCharacterBeforeParent x1
        // Async call: Sekai.Mysekai.CutScenePresenter.ChangeParentCharacters x1
        // Async call: Sekai.Mysekai.CutScenePresenter.DisableIKCharacters x1
        // Async call: Sekai.Mysekai.CutScenePresenter.ForceCancelSomeCharacterCommunications x1
        // Async call: Sekai.Mysekai.CutScenePresenter.LoadVoice x1
        // Async call: Sekai.Mysekai.CutScenePresenter.Setup x1
        // Async call: Sekai.Mysekai.CutScenePresenter.SetupCamera x1
        // Async call: Sekai.Mysekai.CutSceneView.HideEffects x1
        // Async call: Sekai.Mysekai.MysekaiUtility.IsPlayVoice x1
        // Async call: Sekai.ScreenLayerMysekaiMysekaiCutScene.HideUI x1
        // Async call: Sekai.ScreenLayerMysekaiMysekaiCutScene.SetupSkipEvent x1
        // Async call: Sekai.ScreenLayerMysekaiMysekaiCutScene.ShowUI x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: System.Action..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.GameObject.get_transform x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 2456 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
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
        return Result();
    }

    private static void ShowAllFixtures()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        Mysekai.FixtureManager.GetAllFixture(/* … */);
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        TailCall(Sekai.Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>);

    B11:
        UnresolvedCall();
    }

    private void ShowWhiteListFixtures()
    {
        // Generated implementations: 1, 120 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B58;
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

    B58:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w9 == 0) goto B60;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B43;

    B60:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B48;
        Mysekai.FixtureManager.GetAllFixture(/* … */);
        if (x8 == 0) goto B48;
        if (x20 == 0) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B48;
        if (x9 == 0) goto B62;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B62:
        UnresolvedCall();
        goto B63;

    B15:

    B63:
        CallIndirect(x9);

    B17:
        if (x19 == 0) goto B44;
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if (x19 == 0) goto B45;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if (x0 == 0) goto B46;
        Mysekai.FixtureController.SetVisible(/* … */);
        goto B17;

    B34:
        if (x20 == 0) goto B42;

    B35:
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);

    B42:
        if (x19 != 0) goto B49;

    B43:
        return;

    B44:
        UnresolvedCall();
        goto B47;

    B45:
        UnresolvedCall();
        goto B47;

    B46:
        UnresolvedCall();

    B47:

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        goto B53;
        goto B53;
        goto B53;
        goto B53;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B57;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B35;
        goto B42;

    B57:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask Skip()
    {
        // Async MoveNext: 1064 bytes, 69 blocks, 29 conditional branches.
        // Async call: Sekai.ScreenLayerMysekaiMysekaiCutScene.FadeIn x1
        // Async call: UnityEngine.Playables.PlayableDirector.get_duration x1
        // Async call: UnityEngine.Playables.PlayableDirector.set_time x1
        // Generated implementations: 2, 1076 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
