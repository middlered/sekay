// Sekai.LivePerformance.CharacterMonitorTrack
namespace Sekai.LivePerformance;

class CharacterMonitorTrack
{
    public CharacterMonitorTrack()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B4;
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);

    B4:
        UnresolvedCall();
        TailCall(UnityEngine.Timeline.TrackAsset..ctor);
    }

    private CharacterMonitorTrack.MeshInfo CreateMeshInfo(CharacterMonitorTrack.TargetMeshData.MeshType meshType, int decorationIndex, string path, Transform stage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w22, #1
        if (ArmCondition.EQ) goto B5;
        if (w22 != 0) goto B9;
        System.String.Concat(/* … */);
        goto B16;

    B5:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B18;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B10;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        goto B14;

    B9:
        goto B17;

    B10:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B11:
        if (x22 == 0) goto B18;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B18;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B15;

    B14:
        LivePerformance.CharacterMonitorTrack.GetCurrentActiveDecorationIndex(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);

    B15:
        System.String.Concat(/* … */);

    B16:

    B17:
        LivePerformance.CharacterMonitorTrack.CreateMeshInfo(/* … */);
        return Result();

    B18:
        UnresolvedCall();
    }

    private CharacterMonitorTrack.MeshInfo CreateMeshInfo(string targetName, Transform stage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        UnityEngine.Transform.Find(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B16:
        System.String.Concat(/* … */);
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.Debug.LogWarning(/* … */);
        goto B14;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B16;

    B9:
        if (x20 == 0) goto B15;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x19 == 0) goto B15;
        _ = UnityEngine.Renderer.sharedMaterial;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnityEngine.Timeline.TrackAsset.CreateTrackMixer(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Playables.ScriptPlayable<object>.Create(/* … */);
        if (x20 == 0) goto B85;
        UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B9;
        goto B109;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B109;

    B9:
        UnityEngine.Shader.Find(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Material>(/* … */);
        UnresolvedCall();
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B109;
        if (x23 == 0) goto B85;
        UnityEngine.Playables.PlayableDirector.GetGenericBinding(/* … */);
        if (x0 == 0) goto B15;
        // cmp w11, w9
        if (ArmCondition.HS) goto B16;
        // cmp w11, w9
        if (ArmCondition.LO) goto B17;

    B14:
        // cmp x9, x8
        goto B18;

    B15:
        goto B18;

    B16:
        // cmp x10, x8
        // cmp w11, w9
        if (ArmCondition.HS) goto B14;

    B17:

    B18:
        UnresolvedCall();
        if (x8 == 0) goto B85;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Playables.ScriptPlayable<object>.GetBehaviour(/* … */);
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        LivePerformance.CharacterMonitorMixerBehaviour.Setup(/* … */);
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B101;

    B27:

    B101:
        CallIndirect(x8);

    B102:
        if (x22 == 0) goto B86;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if (x22 == 0) goto B87;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B44;

    B43:

    B44:
        CallIndirect(x8);
        if (x0 == 0) goto B88;
        if (x0 == 0) goto B112;
        // cmp w11, w10
        if (ArmCondition.LO) goto B112;
        // cmp x9, x8
        if (ArmCondition.NE) goto B112;
        LivePerformance.CharacterMonitorClip.Setup(/* … */);
        goto B102;

    B50:
        if (x23 == 0) goto B58;

    B51:
        if (x9 == 0) goto B55;

    B53:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B56;
        if (ArmCondition.NE) goto B53;

    B55:
        UnresolvedCall();
        goto B57;

    B56:

    B57:
        CallIndirect(x8);

    B58:
        if (x22 != 0) goto B90;
        // cmp w24, #6
        if (ArmCondition.EQ) goto B61;
        if (w24 != 0) goto B84;

    B61:
        if (w8 != 0) goto B63;
        UnresolvedCall();

    B63:
        if (x8 == 0) goto B85;
        if (x22 == 0) goto B85;
        UnityEngine.Material.SetTexture(/* … */);
        if (x0 == 0) goto B85;
        UnityEngine.Material.SetTexture(/* … */);
        if (x8 == 0) goto B85;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B85;
        // cmp w8, #1
        if (ArmCondition.LT) goto B109;
        goto B71;

    B70:
        // cmp w24, w8
        if (ArmCondition.GE) goto B109;

    B71:
        if (x28 == 0) goto B85;
        if (x25 == 0) goto B85;
        // cmp w8, #1
        if (ArmCondition.LT) goto B70;
        goto B76;

    B108:
        // cmp x26, x8
        if (ArmCondition.GE) goto B70;

    B76:
        LivePerformance.CharacterMonitorTrack.CreateMeshInfo(/* … */);
        if (x0 == 0) goto B108;
        if (x0 == 0) goto B85;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        if (x8 == 0) goto B85;
        if (x0 == 0) goto B85;
        UnresolvedCall();
        goto B108;

    B109:
        if (w9 != 0) goto B111;
        UnresolvedCall();

    B111:
        UnityEngine.Playables.ScriptPlayable<object>.op_Implicit(/* … */);

    B84:
        return Result();

    B85:
        UnresolvedCall();

    B112:
        UnresolvedCall();
        goto B89;

    B86:
        UnresolvedCall();
        goto B89;

    B87:
        UnresolvedCall();
        goto B89;

    B88:
        UnresolvedCall();

    B89:

    B90:
        UnresolvedCall();
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;

    B95:
        // cmp w1, #1
        if (ArmCondition.NE) goto B99;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 != 0) goto B51;
        goto B58;

    B99:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private int GetCurrentActiveDecorationIndex(Transform stage)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        _ = UnityEngine.Transform.childCount;
        // cmp w0, #1
        if (ArmCondition.LT) goto B14;
        goto B6;

    B5:
        _ = UnityEngine.Transform.childCount;
        // cmp w20, w0
        if (ArmCondition.GE) goto B14;

    B6:
        UnityEngine.Transform.GetChild(/* … */);
        if (x0 == 0) goto B15;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B15;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B5;
        _ = UnityEngine.Object.name;
        if (x0 == 0) goto B15;
        System.String.StartsWith(/* … */);
        if (w0 == 0) goto B5;
        _ = UnityEngine.Object.name;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        System.String.Substring(/* … */);
        TailCall(System.Int32.Parse);

    B14:
        return Result();

    B15:
        UnresolvedCall();
    }

    public void SetActiveTargetMesh(bool active)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B20;
        if (x0 == 0) goto B21;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B4;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        return;

    B19:
        UnresolvedCall();
        goto B24;

    B20:
        UnresolvedCall();
        goto B24;

    B21:
        UnresolvedCall();
        goto B24;

    B22:
        UnresolvedCall();
        goto B24;

    B23:
        UnresolvedCall();

    B24:

    B25:
        UnresolvedCall();
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;
        goto B40;

    B40:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetActiveTargetMesh(int[] activeMonitors)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        goto B5;

    B15:
        UnityEngine.GameObject.SetActive(/* … */);

    B4:
        if (x0 == 0) goto B14;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.activeSelf;
        // cmp w22, w0
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 != 0) goto B15;

    B14:
        UnresolvedCall();

    B13:
        return;
    }

}
