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
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B10;
        goto B19;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Extensions.CollectionExtensions.ForEach<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B19;

    B10:
        if (x21 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;

    B13:
        if (x20 == 0) goto B18;
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        UnityEngine.Playables.PlayableDirector.Play(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B13;

    B19:
        if (x19 == 0) goto B17;
        if (x8 == 0) goto B18;

    B22:
        // cmp x20, x9
        if (ArmCondition.GE) goto B17;
        if (x0 == 0) goto B18;
        Core.CharacterModel.PauseSpringBone(/* … */);
        if (x8 != 0) goto B22;

    B18:
        UnresolvedCall();

    B17:
        return;
    }

    public void OnLoad(RuntimeMusicVideoData runtimeMvData, MusicVideoData parentMvData)
    {
        // Generated implementations: 1, 92 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 == 0) goto B20;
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

    B8:
        // cmp w24, w8
        if (ArmCondition.GE) goto B15;

    B9:
        if (x22 == 0) goto B26;
        _ = UnityEngine.SkinnedMeshRenderer.sharedMesh;
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;
        goto B14;

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B14:
        UnityEngine.Renderer.set_shadowCastingMode(/* … */);
        UnityEngine.Renderer.set_receiveShadows(/* … */);
        UnityEngine.Renderer.set_motionVectorGenerationMode(/* … */);
        UnityEngine.SkinnedMeshRenderer.set_skinnedMotionVectors(/* … */);
        UnityEngine.Renderer.set_lightProbeUsage(/* … */);
        UnityEngine.Renderer.set_reflectionProbeUsage(/* … */);
        goto B8;

    B15:
        if (x0 == 0) goto B26;
        Live.TimelineNode.BindTimeline(/* … */);
        if (w8 == 0) goto B36;
        if (w9 == 0) goto B43;
        if (x9 == 0) goto B43;
        if (x10 == 0) goto B26;
        // cmp w9, #1
        if (ArmCondition.LT) goto B43;

    B33:
        if (x12 == 0) goto B26;
        if (ArmCondition.NE) goto B33;
        goto B43;

    B20:
        return;

    B36:
        if (w9 == 0) goto B43;
        if (x9 == 0) goto B43;
        if (x10 == 0) goto B26;
        // cmp w9, #1
        if (ArmCondition.LT) goto B43;

    B41:
        if (x11 == 0) goto B26;
        if (ArmCondition.NE) goto B41;

    B43:
        // cmp w8, #0
        TailCall(Sekai.Live.Background3DPlayer.SetNodeActive);

    B26:
        UnresolvedCall();
    }

    public void OnOffScreenSimulateUpdate(bool offscreenSimulate)
    {
        if (w8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.Live.CharacterNode.OnSuppressSpringBoneUpdate);

    B3:
        return;
    }

    public void OnUpdate(float time)
    {
        if (w8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailJumpIndirect(x2);

    B3:
        return;
    }

    public void Pause(float time)
    {
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B4:
        if (x20 == 0) goto B9;
        UnityEngine.Playables.PlayableDirector.Pause(/* … */);
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B4;

    B10:
        if (x19 == 0) goto B8;
        if (x8 == 0) goto B9;

    B13:
        // cmp x20, x9
        if (ArmCondition.GE) goto B8;
        if (x0 == 0) goto B9;
        Core.CharacterModel.PauseSpringBone(/* … */);
        if (x8 != 0) goto B13;

    B9:
        UnresolvedCall();

    B8:
        return;
    }

    public void Resume(float time)
    {
        if (x8 == 0) goto B10;
        if (x21 == 0) goto B9;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B4:
        if (x20 == 0) goto B9;
        UnityEngine.Playables.PlayableDirector.Resume(/* … */);
        UnityEngine.Playables.PlayableDirector.set_time(/* … */);
        // cmp x22, x8
        if (ArmCondition.LT) goto B4;

    B10:
        if (x19 == 0) goto B8;
        if (x8 == 0) goto B9;

    B13:
        // cmp x20, x9
        if (ArmCondition.GE) goto B8;
        if (x0 == 0) goto B9;
        Core.CharacterModel.PauseSpringBone(/* … */);
        if (x8 != 0) goto B13;

    B9:
        UnresolvedCall();

    B8:
        return;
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
        if (w8 == 0) goto B15;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B16;

    B14:
        return;

    B15:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B14;

    B16:
        if (x20 == 0) goto B24;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B24;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B24;
        if (w19 == 0) goto B23;
        if (w9 != 0) goto B23;

    B23:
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
        if (w21 == 0) goto B35;
        UnresolvedCall();
        if (w8 == 0) goto B36;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B5:

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<NodeBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B49;
        if (w8 == 0) goto B50;

    B43:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<NodeBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<NodeBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<NodeBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B48;
        UnresolvedCall();

    B48:
        UnresolvedCall();
        CallConstructor<NodeBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<NodeBase>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B40;
        if (x26 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B17:
        if (w8 == 0) goto B38;
        UnresolvedCall();
        if (x20 == 0) goto B20;
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B20:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B38;
        UnresolvedCall();
        if (x20 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B23:
        // cmp w8, #2
        if (ArmCondition.LS) goto B38;
        UnresolvedCall();
        if (x20 == 0) goto B26;
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B26:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B38;
        UnresolvedCall();
        if (x20 == 0) goto B29;
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B29:
        // cmp w8, #4
        if (ArmCondition.LS) goto B38;
        UnresolvedCall();
        if (x20 == 0) goto B32;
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
        if (x8 == 0) goto B40;
        _ = UnityEngine.Component.transform;
        TailCall(Sekai.Live.Background3DPlayer.CreateEffectRoot);

    B35:
        return;

    B49:
        UnresolvedCall();
        if (w8 != 0) goto B43;

    B50:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B36:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;
        goto B6;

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
        if (w8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B9:
        if (x11 == 0) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        TailCall(Sekai.Live.Background3DPlayer.SetNodeActive);

    B12:
        UnresolvedCall();
    }

    private void SetupMain()
    {
        if (w8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B9:
        if (x10 == 0) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        TailCall(Sekai.Live.Background3DPlayer.SetNodeActive);

    B12:
        UnresolvedCall();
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
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B16:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B21:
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
        if (w8 == 0) goto B11;
        if (x8 == 0) goto B11;
        if (x9 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.LT) goto B11;

    B9:
        if (x10 == 0) goto B12;
        if (ArmCondition.NE) goto B9;

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public double get_TimelineDuration()
    {
        return Result();
    }

}
