// Sekai.Core.Streaming.MobAvatar
namespace Sekai.Core.Streaming;

class MobAvatar
{
    public MobAvatar()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.Streaming.MobAvatar.TextureClipInfo>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.Streaming.MobAvatar.TextureClipInfo>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.Streaming.MobAvatar.TextureClipInfo>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Core.Streaming.MobAvatar.TextureClipInfo>(/* … */);
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private float CalcAlphaFromDitherAlphaDistanceTargets()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        if (w8 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B16;
        Core.Streaming.MobAvatarDitherAlphaDistanceTarget.CalculateDitherAlphaFormDistance(/* … */);
        // fcmp s8, s0
        goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B15;

    B14:

    B15:
        return Result();

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        goto B20;
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B15;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ChangeAlpha(float alpha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B8;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public void ChangeDirection(Vector3 target)
    {
        TailCall(Sekai.Core.Streaming.MobAvatar.ChangeState);
    }

    private void ChangeMaterial()
    {
        // cmp w9, #1
        if (ArmCondition.NE) goto B4;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B7;
        if (x8 == 0) goto B11;
        goto B9;

    B4:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Renderer.set_sharedMaterial);

    B7:
        if (x8 == 0) goto B11;

    B9:
        if (x0 == 0) goto B11;
        TailCall(UnityEngine.Renderer.set_sharedMaterial);

    B11:
        UnresolvedCall();
    }

    public void ChangeMcPenlightColor(Color color)
    {
        // Generated implementations: 1, 224 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B23;
        System.Threading.Monitor.Enter(/* … */);
        if (x0 == 0) goto B25;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;

    B5:
        System.Threading.Monitor.Exit(/* … */);

    B22:
        if (x20 != 0) goto B11;

    B23:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B26;
        _ = System.Threading.CancellationTokenSource.Token;
        Core.Streaming.MobAvatar.DelayChangePenlightColor(/* … */);

    B24:
        return;

    B11:
        UnresolvedCall();

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        goto B14;

    B14:
        // cmp w1, #1
        if (ArmCondition.NE) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        goto B22;

    B18:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ChangeModel(bool useDefault)
    {
        if ((w1 & (1UL << 0)) == 0) goto B3;
        if (x8 == 0) goto B7;
        goto B5;

    B3:
        if (x8 == 0) goto B7;

    B5:
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.MeshFilter.set_sharedMesh);

    B7:
        UnresolvedCall();
    }

    public void ChangePenlightColor(Color color)
    {
        // Generated implementations: 1, 224 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B7;
        System.Threading.Monitor.Enter(/* … */);
        if (x0 == 0) goto B11;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;

    B5:
        System.Threading.Monitor.Exit(/* … */);

    B20:
        if (x20 != 0) goto B10;

    B7:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B9;
        _ = System.Threading.CancellationTokenSource.Token;
        Core.Streaming.MobAvatar.DelayChangePenlightColor(/* … */);
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        goto B12;

    B12:
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        goto B20;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ChangeSpeed(float speed)
    {
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if ((w8 & (1UL << 0)) != 0) goto B7;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B8;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void ChangeState(IMobState nextState, MobStateType stateType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x23 == 0) goto B10;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B10:
        UnresolvedCall();
        if (x20 == 0) goto B16;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B17;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B18;

    B16:
        return;

    B17:

    B18:
        TailJumpIndirect(x3);
    }

    public void ChangeState(MobStateType nextStateType, bool forceChange = false)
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

    B2:
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B26;
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if ((w21 & (1UL << 0)) != 0) goto B7;
        // cmp x8, x9
        if (ArmCondition.EQ) goto B9;

    B7:
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        Core.Streaming.MobAvatar.ChangeState(/* … */);

    B9:
        return;

    B26:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B31;
        // cmp w19, #1
        if (ArmCondition.EQ) goto B30;
        if (w19 != 0) goto B13;
        UnresolvedCall();
        CallConstructor<Core.Streaming.MobHideState>(/* … */);
        goto B32;

    B30:
        UnresolvedCall();
        CallConstructor<Core.Streaming.MobWaitState>(/* … */);
        goto B32;

    B31:
        UnresolvedCall();
        CallConstructor<Core.Streaming.MobWatchState>(/* … */);

    B32:
        Core.Streaming.MobAvatar.ChangeState(/* … */);
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        return;

    B13:
        System.Enum.ToString(/* … */);
        System.String.Concat(/* … */);
        if (x8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B15:
        if (w8 == 0) goto B23;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);
        return;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B22:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B25:
        UnresolvedCall();
    }

    private UniTask DelayChangePenlightColor(Color color, float delayRangeSeconds, Action onChanged, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1216 bytes, 73 blocks, 29 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: System.Threading.CancellationToken.ThrowIfCancellationRequested x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: System.TimeSpan.get_Milliseconds x1
        // Async call: UnityEngine.MaterialPropertyBlock.SetColor x1
        // Async call: UnityEngine.Random.Range x1
        // Generated implementations: 2, 1228 bytes total.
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

    public void Destroy()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        if (w9 == 0) goto B9;
        TailCall(UnityEngine.Object.Destroy);

    B9:
        UnresolvedCall();
        TailCall(UnityEngine.Object.Destroy);

    B6:
        UnresolvedCall();
    }

    public bool ForcePlay(string clipName, float fadeTime = 0, float offset = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B98;
        // cmp w8, #1
        if (ArmCondition.NE) goto B18;
        if (x8 == 0) goto B82;
        if (x9 == 0) goto B31;
        if (w9 != 0) goto B11;
        UnresolvedCall();
        if (x8 == 0) goto B82;

    B11:
        if (x8 == 0) goto B82;
        if (x21 == 0) goto B82;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B82;
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 != 0) goto B29;
        goto B82;

    B18:
        if (x8 == 0) goto B82;
        if (x9 == 0) goto B31;
        if (w9 != 0) goto B23;
        UnresolvedCall();
        if (x8 == 0) goto B82;

    B23:
        if (x8 == 0) goto B82;
        if (x21 == 0) goto B82;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B82;
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B82;

    B29:
        if (x0 == 0) goto B82;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);

    B31:
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B82;
        UnityEngine.Random.Range(/* … */);
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B82;
        // cmp w21, w9
        if (ArmCondition.HS) goto B83;
        if (x22 == 0) goto B82;
        UnresolvedCall();
        if (x0 == 0) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B82;
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B82;
        // cmp w21, w9
        if (ArmCondition.HS) goto B83;
        if (x22 == 0) goto B82;
        UnresolvedCall();
        if (x0 == 0) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B82;
        // cmp w10, #1
        if (ArmCondition.NE) goto B65;
        if (w9 != 0) goto B51;
        UnresolvedCall();

    B51:
        if (x8 == 0) goto B82;
        if (x8 == 0) goto B82;
        if (x20 == 0) goto B82;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B82;
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B82;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B82;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B82;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B82;
        if (x0 != 0) goto B97;
        goto B82;

    B65:
        if (w9 != 0) goto B68;
        UnresolvedCall();
        if (x8 == 0) goto B82;

    B68:
        if (x8 == 0) goto B82;
        if (x20 == 0) goto B82;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B82;
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B82;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B82;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B82;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;
        UnresolvedCall();
        if (x8 == 0) goto B82;
        if (x0 == 0) goto B82;

    B97:
        UnresolvedCall();

    B98:
        return Result();

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
    }

    public bool ForcePlayForProject3D(string clipName, float fadeTime = 0, float time = 0, float offset = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B44;
        if (x8 == 0) goto B45;
        if (x9 == 0) goto B18;
        if (w9 != 0) goto B10;
        UnresolvedCall();
        if (x8 == 0) goto B45;

    B10:
        if (x8 == 0) goto B45;
        if (x22 == 0) goto B45;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);

    B18:
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B45;
        UnityEngine.Random.Range(/* … */);
        if (x23 == 0) goto B45;
        // cmp w0, w8
        if (ArmCondition.HS) goto B46;
        if (x22 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B45;
        UnresolvedCall();
        if (x8 == 0) goto B45;
        if (w9 != 0) goto B31;
        UnresolvedCall();
        if (x8 == 0) goto B45;

    B31:
        if (x8 == 0) goto B45;
        if (x21 == 0) goto B45;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B45;
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B45;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B45;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B45;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        UnresolvedCall();
        if (x8 == 0) goto B45;
        if (x0 == 0) goto B45;
        UnresolvedCall();

    B44:
        return Result();

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
    }

    public void OnUpdate(float currentTime, float alpha, bool show, bool useDefault)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x22 == 0) goto B35;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B10;
        goto B35;

    B9:
        CallIndirect(x8);
        if (x0 == 0) goto B35;

    B10:
        _ = UnityEngine.Renderer.enabled;
        // cmp w0, w21
        if (ArmCondition.EQ) goto B13;
        if (x0 == 0) goto B35;
        UnityEngine.Renderer.set_enabled(/* … */);

    B13:
        if (w21 == 0) goto B30;
        Core.Streaming.MobAvatar.UpdateAnimation(/* … */);
        if ((w9 & (1UL << 0)) == 0) goto B17;
        if (x8 == 0) goto B35;
        goto B19;

    B17:
        if (x8 == 0) goto B35;

    B19:
        if (x0 == 0) goto B35;
        UnityEngine.MeshFilter.set_sharedMesh(/* … */);
        Core.Streaming.MobAvatar.CalcAlphaFromDitherAlphaDistanceTargets(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();

    B39:
        if ((w8 & (1UL << 0)) != 0) goto B42;
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x20 == 0) goto B35;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);

    B42:
        // cmp w8, #1
        if (ArmCondition.NE) goto B46;
        // fcmp s0, s1
        if (ArmCondition.PL) goto B50;
        if (x8 == 0) goto B35;
        goto B52;

    B46:
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B28;

    B30:
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B55;

    B31:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B55;
        if (x8 == 0) goto B55;
        TailJumpIndirect(x3);

    B50:
        if (x8 == 0) goto B35;

    B52:
        if (x0 == 0) goto B35;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B30;

    B28:
        if (x0 == 0) goto B35;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.GT) goto B31;

    B55:
        return;

    B35:
        UnresolvedCall();
    }

    public void OnUpdateForProject3D(float currentTime, float alpha)
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        Core.Streaming.MobAvatar.UpdateAnimation(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();

    B29:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        if (x20 == 0) goto B26;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);

    B9:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.MaterialPropertyBlock.SetVector(/* … */);
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.MaterialPropertyBlock.SetVector(/* … */);
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B26;
        if (x0 == 0) goto B26;
        UnityEngine.MaterialPropertyBlock.SetInt(/* … */);
        if (x0 == 0) goto B26;
        UnityEngine.Renderer.SetPropertyBlock(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.LE) goto B33;
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, #0.0
        if (ArmCondition.HI) goto B33;
        if (x8 == 0) goto B33;
        TailJumpIndirect(x3);

    B33:
        return;

    B26:
        UnresolvedCall();
    }

    public bool Play(string clipName, float fadeTime = 0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B92;
        // cmp w8, #1
        if (ArmCondition.NE) goto B21;
        if (x8 == 0) goto B93;
        if (x9 == 0) goto B9;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B9:
        if (x8 == 0) goto B93;
        if (x9 == 0) goto B38;
        if (w9 != 0) goto B14;
        UnresolvedCall();
        if (x8 == 0) goto B93;

    B14:
        if (x8 == 0) goto B93;
        if (x21 == 0) goto B93;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 != 0) goto B36;
        goto B93;

    B21:
        if (x8 == 0) goto B93;
        if (x9 == 0) goto B25;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;

    B24:
        goto B92;

    B25:
        if (x8 == 0) goto B93;
        if (x9 == 0) goto B38;
        if (w9 != 0) goto B30;
        UnresolvedCall();
        if (x8 == 0) goto B93;

    B30:
        if (x8 == 0) goto B93;
        if (x21 == 0) goto B93;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B93;

    B36:
        if (x0 == 0) goto B93;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);

    B38:
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B93;
        UnityEngine.Random.Range(/* … */);
        if (x22 == 0) goto B93;
        // cmp w0, w8
        if (ArmCondition.HS) goto B94;
        if (x21 == 0) goto B93;
        UnresolvedCall();
        if (x0 == 0) goto B93;
        UnresolvedCall();
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x21 == 0) goto B93;
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B93;
        UnityEngine.Random.Range(/* … */);
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B93;
        // cmp w21, w9
        if (ArmCondition.HS) goto B94;
        if (x22 == 0) goto B93;
        UnresolvedCall();
        if (x0 == 0) goto B93;
        UnresolvedCall();
        if (x8 == 0) goto B93;
        // cmp w10, #1
        if (ArmCondition.NE) goto B76;
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x20 == 0) goto B93;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x20 == 0) goto B93;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B93;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B93;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x0 != 0) goto B91;
        goto B93;

    B76:
        if (w9 != 0) goto B79;
        UnresolvedCall();
        if (x8 == 0) goto B93;

    B79:
        if (x8 == 0) goto B93;
        if (x20 == 0) goto B93;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B93;
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        _ = UnityEngine.Time.realtimeSinceStartup;
        if (x20 == 0) goto B93;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B93;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x0 == 0) goto B93;
        UnityEngine.MaterialPropertyBlock.SetFloat(/* … */);
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;
        UnresolvedCall();
        if (x8 == 0) goto B93;
        if (x0 == 0) goto B93;

    B91:
        UnresolvedCall();

    B92:
        return Result();

    B93:
        UnresolvedCall();

    B94:
        UnresolvedCall();
    }

    public void ResetToMcPenlightColor()
    {
        // Generated implementations: 1, 224 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B7;
        System.Threading.Monitor.Enter(/* … */);
        if (x0 == 0) goto B11;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;

    B5:
        System.Threading.Monitor.Exit(/* … */);

    B20:
        if (x20 != 0) goto B10;

    B7:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x0 == 0) goto B9;
        _ = System.Threading.CancellationTokenSource.Token;
        Core.Streaming.MobAvatar.DelayChangePenlightColor(/* … */);
        return;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        goto B12;

    B12:
        // cmp w1, #1
        if (ArmCondition.NE) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B5;
        goto B20;

    B16:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetEnableRenderer(bool enable)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Renderer.enabled;
        // cmp w0, w19
        if (ArmCondition.EQ) goto B4;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Renderer.set_enabled);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void SetHideBackState(MobStateType hideBackStateType)
    {
        if (w1 == 0) goto B2;

    B2:
        return;
    }

    public void SetStampSpawnCallback(float delay, Action<MobAvatar> callback)
    {
        TailCall(Unresolved);
    }

    public void Setup(MobAvatar.ResourceGroup resource, Transform transform, Vector3 position, Vector3 target, Vector3[] movePositions)
    {
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B30;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B30;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (x0 == 0) goto B30;
        UnityEngine.Transform.SetParent(/* … */);
        if (x21 == 0) goto B30;
        // cmp x1, #1
        if (ArmCondition.NE) goto B10;
        goto B11;

    B10:
        UnityEngine.Random.Range(/* … */);

    B11:
        // cmp w25, w1
        if (ArmCondition.HS) goto B31;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        if ((w9 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();

    B16:
        // fcmp s1, s3
        if (ArmCondition.LE) goto B37;
        UnityEngine.Quaternion.LookRotation(/* … */);
        goto B21;

    B37:
        if ((w8 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();

    B38:

    B21:
        if (x23 == 0) goto B30;
        UnityEngine.Transform.set_rotation(/* … */);
        // cmp w25, w8
        if (ArmCondition.HS) goto B31;
        if (x0 == 0) goto B30;
        UnityEngine.Transform.set_position(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B30;
        UnityEngine.Renderer.set_enabled(/* … */);
        if (x0 == 0) goto B30;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x0 == 0) goto B30;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        Core.Streaming.MobAvatar.Play(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        Core.Streaming.MobAvatar.ChangeState(/* … */);
        UnityEngine.Random.Range(/* … */);
        UnityEngine.Random.Range(/* … */);
        Core.Streaming.MobAvatar.ChangeMcPenlightColor(/* … */);
        Core.Streaming.MobAvatar.ResetToMcPenlightColor(/* … */);
        return;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
    }

    private void SetupAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        TailCall(Sekai.Core.Streaming.MobAvatar.Play);

    B4:
        UnresolvedCall();
    }

    public void SetupForProject3D(MobAvatar.ResourceGroup resource, Transform transform, Vector3 position, Vector3 target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x20 == 0) goto B16;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.GameObject.transform;
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnityEngine.Transform.SetParent(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Transform.set_position(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Transform.position;
        if (x0 == 0) goto B16;
        UnityEngine.Transform.LookAt(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.MaterialPropertyBlock>(/* … */);
        UnresolvedCall();
        UnityEngine.GameObject.GetComponentInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UnityEngine.Renderer.set_sharedMaterial(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();

    B14:
        if (x0 == 0) goto B16;
        UnityEngine.Renderer.GetPropertyBlock(/* … */);
        Core.Streaming.MobAvatar.Play(/* … */);
        Core.Streaming.MobAvatar.ChangePenlightColor(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public void UpdateAnimation(float currentTime)
    {
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B1:
        return;

    B19:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        if (x9 == 0) goto B17;
        if (x10 == 0) goto B1;
        if ((w11 & (1UL << 0)) != 0) goto B1;
        if (x11 == 0) goto B17;
        if (x11 != 0) goto B14;
        goto B17;

    B25:
        if (x9 == 0) goto B17;
        if (x10 == 0) goto B1;
        if ((w11 & (1UL << 0)) != 0) goto B1;
        if (x11 == 0) goto B17;
        if (x11 == 0) goto B17;

    B14:
        // fcmp s0, s1
        if (ArmCondition.LT) goto B1;
        UnresolvedCall();
        if (x8 == 0) goto B1;
        TailJumpIndirect(x2);

    B17:
        UnresolvedCall();
    }

    public float get_ActionTime()
    {
        return Result();
    }

    public float get_CheerVolume()
    {
        return Result();
    }

    public float get_ColorRandom()
    {
        return Result();
    }

    public string get_CurrentClipName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (x9 == 0) goto B5;
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public MobStateType get_CurrentStateType()
    {
        return Result();
    }

    public Color get_DefaultColor()
    {
        return Result();
    }

    public Vector3 get_DefaultTarget()
    {
        return Result();
    }

    public List<MobAvatarDitherAlphaDistanceTarget> get_DitherAlphaDistanceTargetList()
    {
        return Result();
    }

    public float get_GayaVolume()
    {
        return Result();
    }

    public MobStateType get_HideBackStateType()
    {
        return Result();
    }

    public bool get_IsMcPenlightColorMode()
    {
        return Result();
    }

    public bool get_IsShow()
    {
        return Result();
    }

    public bool get_IsSpawn()
    {
        return Result();
    }

    public bool get_IsTimeline()
    {
        return Result();
    }

    public Color get_McPenlightColor()
    {
        return Result();
    }

    public Vector3[] get_MovePositions()
    {
        return Result();
    }

    public Vector3 get_Position()
    {
        return Result();
    }

    public float get_Random()
    {
        return Result();
    }

    public MobAvatarStampType get_StampType()
    {
        return Result();
    }

    public Vector3 get_Target()
    {
        return Result();
    }

    public Transform get_Transform()
    {
        return Result();
    }

    public void set_ActionTime(float value)
    {
        return;
    }

    public void set_CheerVolume(float value)
    {
        return;
    }

    public void set_ColorRandom(float value)
    {
        return;
    }

    private void set_CurrentStateType(MobStateType value)
    {
        return;
    }

    public void set_DefaultColor(Color value)
    {
        return;
    }

    private void set_DefaultTarget(Vector3 value)
    {
        return;
    }

    public void set_GayaVolume(float value)
    {
        return;
    }

    private void set_HideBackStateType(MobStateType value)
    {
        return;
    }

    private void set_IsMcPenlightColorMode(bool value)
    {
        return;
    }

    public void set_IsShow(bool value)
    {
        return;
    }

    public void set_IsSpawn(bool value)
    {
        return;
    }

    public void set_IsTimeline(bool value)
    {
        return;
    }

    public void set_McPenlightColor(Color value)
    {
        return;
    }

    private void set_MovePositions(Vector3[] value)
    {
        TailCall(Unresolved);
    }

    private void set_Position(Vector3 value)
    {
        return;
    }

    public void set_Random(float value)
    {
        return;
    }

    public void set_StampType(MobAvatarStampType value)
    {
        return;
    }

    private void set_Target(Vector3 value)
    {
        return;
    }

    private void set_Transform(Transform value)
    {
        TailCall(Unresolved);
    }

}
