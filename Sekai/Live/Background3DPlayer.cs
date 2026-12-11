// Sekai.Live.Background3DPlayer
namespace Sekai.Live;

class Background3DPlayer
{
    public Background3DPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CreateEffectRoot(out Transform effectRoot, Transform parent)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.GameObject>(/* … */);
        if (x21 == 0) goto B5;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Transform.SetParent);

    B5:
        UnresolvedCall();
    }

    public void MusicStart(float time)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B32;

    B30:
        if (x1 == 0) goto B7;

    B31:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B34;
        goto B27;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B30;

    B32:
        UnresolvedCall();
        if (x1 != 0) goto B31;

    B7:
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B27;

    B34:
        if (x21 == 0) goto B39;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;

    B37:
        if (x20 == 0) goto B39;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        UnityEngine.Playables.PlayableDirector.Play(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B37;

    B27:
        if (x0 == 0) goto B17;
        TailCall(Sekai.Live.CharacterNode.OnMusicStart);

    B17:
        return;

    B39:
        UnresolvedCall();
    }

    public void OnLoad(RuntimeMusicVideoData runtimeMvData, MusicVideoData parentMvData)
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B56:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B26;
        UnityEngine.GameObject.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B26;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;
        goto B9;

    B46:
        // cmp w23, w8
        if (ArmCondition.GE) goto B15;

    B9:
        if (x22 == 0) goto B26;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (w9 == 0) goto B49;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B46;
        goto B14;

    B49:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B46;

    B14:
        UnityEngine.Renderer.set_shadowCastingMode(/* … */);
        UnityEngine.Renderer.set_receiveShadows(/* … */);
        UnityEngine.Renderer.set_motionVectorGenerationMode(/* … */);
        UnityEngine.SkinnedMeshRenderer.set_skinnedMotionVectors(/* … */);
        UnityEngine.Renderer.set_lightProbeUsage(/* … */);
        UnityEngine.Renderer.set_reflectionProbeUsage(/* … */);
        goto B46;

    B20:
        return;

    B15:
        if (x0 == 0) goto B26;
        Live.TimelineNode.BindTimeline(/* … */);
        // cmp w20, #1
        if (ArmCondition.NE) goto B61;
        if (w8 == 0) goto B55;
        if (x0 == 0) goto B55;
        goto B64;

    B61:
        if (w8 == 0) goto B55;
        if (x0 == 0) goto B55;

    B64:
        Live.CharacterNode.OnUpdateCharacterState(/* … */);

    B55:
        TailCall(Sekai.Live.Background3DPlayer.SetNodeActive);

    B26:
        UnresolvedCall();
    }

    public void OnOffScreenSimulateUpdate(bool offscreenSimulate)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Live.CharacterNode.OnSuppressSpringBoneUpdate);

    B3:
        return;
    }

    public void OnUpdate(float time)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;
    }

    public void Pause(float time)
    {
        if (x8 == 0) goto B18;
        if (x21 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B25:
        if (x20 == 0) goto B29;
        UnityEngine.Playables.PlayableDirector.Pause(/* … */);
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B25;

    B18:
        if (x0 == 0) goto B28;
        TailCall(Sekai.Live.CharacterNode.OnPause);

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public void Resume(float time)
    {
        if (x8 == 0) goto B18;
        if (x21 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;

    B25:
        if (x20 == 0) goto B29;
        UnityEngine.Playables.PlayableDirector.Resume(/* … */);
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B25;

    B18:
        if (x0 == 0) goto B28;
        TailCall(Sekai.Live.CharacterNode.OnResume);

    B28:
        return;

    B29:
        UnresolvedCall();
    }

    public void Retry()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Live.TimelineNode.OnRetry);

    B2:
        return;
    }

    public void SetDebugShaderKeyword(bool enable)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w19 == 0) goto B4;
        TailCall(UnityEngine.Shader.EnableKeyword);

    B4:
        TailCall(UnityEngine.Shader.DisableKeyword);
    }

    public void SetNodeActive(bool active)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;
        goto B6;

    B5:
        // cmp w23, w8
        if (ArmCondition.GE) goto B11;

    B6:
        if (x21 == 0) goto B24;
        CallIndirect(x9);
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B5;

    B11:
        if (x8 == 0) goto B14;
        if (w8 == 0) goto B31;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B32;

    B14:
        return;

    B31:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B32:
        if (x20 == 0) goto B24;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B24;
        if (w19 == 0) goto B38;
        if ((w9 & (1UL << 0)) != 0) goto B38;

    B38:
        return;

    B24:
        UnresolvedCall();
    }

    public void Setup(bool isCreateNode, MusicVideoData mvData)
    {
        // Generated implementations: 1, 68 bytes total.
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
        if (w21 == 0) goto B63;
        UnresolvedCall();
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B75;

    B75:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B76;
        UnresolvedCall();

    B76:
        UnresolvedCall();
        CallConstructor<NodeBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live.CameraNode>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live.LightNode>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();

    B78:
        UnresolvedCall();
        CallConstructor<NodeBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live.CharacterNode>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Live.PenlightNode>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B40;
        if (x26 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B17:
        if (w8 == 0) goto B38;
        UnresolvedCall();
        if (x24 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B20:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B38;
        UnresolvedCall();
        if (x22 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B23:
        // cmp w8, #2
        if (ArmCondition.LS) goto B38;
        UnresolvedCall();
        if (x22 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B26:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B38;
        UnresolvedCall();
        if (x22 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B29:
        // cmp w8, #4
        if (ArmCondition.LS) goto B38;
        UnresolvedCall();
        if (x21 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B32:
        // cmp w8, #5
        if (ArmCondition.LS) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B40;
        _ = UnityEngine.Component.transform;
        TailCall(Sekai.Live.Background3DPlayer.CreateEffectRoot);

    B63:
        return;

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();

    B40:
        UnresolvedCall();
    }

    private void SetupCutIn()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (x8 == 0) goto B18;
        Live.CharacterNode.OnUpdateCharacterState(/* … */);

    B18:
        TailCall(Sekai.Live.Background3DPlayer.SetNodeActive);
    }

    private void SetupMain()
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (x8 == 0) goto B18;
        Live.CharacterNode.OnUpdateCharacterState(/* … */);

    B18:
        TailCall(Sekai.Live.Background3DPlayer.SetNodeActive);
    }

    public void Unload()
    {
        // Generated implementations: 1, 28 bytes total.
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

    B2:
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B4:
        if (w8 == 0) goto B28;

    B5:
        if (x20 != 0) goto B32;
        goto B29;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B4;

    B8:
        Core.StageFactory.UnloadStage(/* … */);
        if (x8 == 0) goto B33;
        Core.StageFactory.UnloadDecoration(/* … */);
        if (x0 == 0) goto B33;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B12;

    B11:
        UnityEngine.Object.Destroy(/* … */);

    B12:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();
        goto B11;

    B25:
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        if (x8 == 0) goto B33;
        Core.StageFactory.UnloadPenlight(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B28:
        UnresolvedCall();
        if (x20 != 0) goto B32;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B33:
        UnresolvedCall();
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B26;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateCharacterState(CharacterModel.ModelState state)
    {
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
        if (x0 == 0) goto B19;
        TailCall(Sekai.Live.CharacterNode.OnUpdateCharacterState);

    B19:
        return;
    }

    public double get_TimelineDuration()
    {
        return Result();
    }

}
