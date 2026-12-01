// Sekai.Core.Streaming.MobAvatarPenlightController
namespace Sekai.Core.Streaming;

class MobAvatarPenlightController
{
    public MobAvatarPenlightController(MobAvatarManager mobAvatarManager)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        System.Runtime.CompilerServices.RuntimeHelpers.InitializeArray(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        Core.Streaming.MobAvatarPenlightController.RebuildMcPenlightCts(/* … */);
        TailCall(Sekai.Core.Streaming.MobAvatarPenlightController.RebuildPenlightTalkCts);
    }

    private UniTaskVoid ApplyMcPenlightAsync(Color color, int applyMobCount, float applyInterval, CancellationToken ct)
    {
        // Async MoveNext: 1384 bytes, 93 blocks, 36 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.Core.Streaming.MobAvatar.ChangeMcPenlightColor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x2
        // Generated implementations: 2, 1396 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private UniTaskVoid ApplyPenlightTalkAggregationResultAsync(List<MobAvatarPenlightController.WeightPenlightColorData> colorMaps, float colorMapSum, int applyMobCount, float applyInterval, CancellationToken ct)
    {
        // Async MoveNext: 1416 bytes, 94 blocks, 36 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.ClientConfig.StreamingLive.get_PenlightTalkStampViewRate x1
        // Async call: Sekai.Core.Streaming.MobAvatarPenlightController.ApplyPenlightTalkAggregationResultForMob x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x2
        // Generated implementations: 2, 1428 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private void ApplyPenlightTalkAggregationResultForMob(List<MobAvatarPenlightController.WeightPenlightColorData> colorMaps, float colorMapSum, int showStampRate, float showStampMaxRadius, MobAvatar avatar)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        // fcmp s0, #0.0
        if (ArmCondition.LS) goto B11;
        if (x19 == 0) goto B12;
        Core.Streaming.MobAvatarPenlightController.CalcPenlightColorIndex(/* … */);
        if ((w0 & (1UL << 31)) != 0) goto B11;
        if (x20 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        Core.Streaming.MobAvatar.ChangePenlightColor(/* … */);
        if (x0 == 0) goto B12;
        _ = UnityEngine.Transform.position;
        UnityEngine.Random.Range(/* … */);
        // cmp w0, w22
        if (ArmCondition.GE) goto B11;
        // fcmp s0, s1
        if (ArmCondition.HI) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B12;
        Core.Streaming.MobAvatarManager.SpawnPenlightTalkStamp(/* … */);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void ApplyPenlightTalkAggregationResultImmediately(List<MobAvatarPenlightController.WeightPenlightColorData> colorMaps, float colorMapSum, int applyMobCount)
    {
        if (x8 == 0) goto B8;
        if (x23 == 0) goto B8;
        _ = ClientConfig.StreamingLive.PenlightTalkStampViewRate;
        // cmp w19, #1
        if (ArmCondition.LT) goto B12;

    B4:
        // cmp w8, w9
        if (ArmCondition.HS) goto B7;
        Core.Streaming.MobAvatarPenlightController.ApplyPenlightTalkAggregationResultForMob(/* … */);
        if (ArmCondition.NE) goto B4;

    B12:
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public void ApplyPenlightTalkAggregationResultsImmediately(List<PenlightTalkAggregationResult> results)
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
        if ((w0 & (1UL << 0)) != 0) goto B22;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;
        goto B22;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B7:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        // cmp w21, #1
        if (ArmCondition.LT) goto B22;
        if (x20 == 0) goto B26;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        UnresolvedCall();
        Core.Streaming.MobAvatarPenlightController.ConvertToColorMap(/* … */);
        if (x9 == 0) goto B24;
        // cmp w8, w10
        // cmp w8, #0
        // cmp w10, w11
        if (ArmCondition.HS) goto B23;
        // fcmp s0, s1
        // cmp w9, w21
        // cmp w9, #1
        Core.Streaming.MobAvatarPenlightController.ApplyPenlightTalkAggregationResultImmediately(/* … */);
        goto B12;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTaskVoid ApplyPenlightTalkResetting(float firstWaitDuration, float applyInterval, CancellationToken ct)
    {
        // Async MoveNext: 1992 bytes, 137 blocks, 55 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.Core.Streaming.MobAvatar.ResetToMcPenlightColor x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x2
        // Async call: System.TimeSpan.FromSeconds x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x2
        // Generated implementations: 2, 2004 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    private int CalcPenlightColorIndex(List<MobAvatarPenlightController.WeightPenlightColorData> maps, float mapSum, float rate01)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        // fcmp s9, #0.0
        if (ArmCondition.LS) goto B9;
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B7:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B9;
        // cmp w8, w9
        if (ArmCondition.LT) goto B7;

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private int CalcPenlightColorIndex(StreamingLiveData.PenlightColorMap[] maps, float mapSum, float rate01)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        // fcmp s9, #0.0
        if (ArmCondition.LS) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        if (x19 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B11:
        // fcmp s0, #0.0
        // ccmp x10, x8, #2, hi
        if (ArmCondition.LO) goto B11;

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    private void CancelDisposeMcPenlightCts()
    {
        if (x0 == 0) goto B2;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) == 0) goto B3;

    B2:
        return;

    B3:
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private void CancelDisposePenlightTalkCts()
    {
        if (x0 == 0) goto B2;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) == 0) goto B3;

    B2:
        return;

    B3:
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    public void ChangeLivePenlightColorById(int colorID)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterPenlightColor(/* … */);
        if (x0 == 0) goto B7;
        _ = MasterPenlightColor.Color;
        if (x20 == 0) goto B8;
        if (w8 == 0) goto B9;
        TailCall(Sekai.Core.Streaming.MobAvatarPenlightController.ChangeLivePenlightColorByMap);

    B7:
        return;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

    public void ChangeLivePenlightColorByMap(StreamingLiveData.PenlightColorMap[] colorMaps, float colorMapSum, bool cacheMaps = true)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.HI) goto B6;
        goto B30;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B30;

    B6:
        if ((w0 & (1UL << 0)) != 0) goto B30;
        if (x8 == 0) goto B35;
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B31;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x20 == 0) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B46:
        // fcmp s0, #0.0
        // ccmp x10, x9, #2, hi
        if (ArmCondition.LO) goto B46;
        // cmp w9, w10
        if (ArmCondition.HS) goto B33;
        Core.Streaming.MobAvatar.ChangePenlightColor(/* … */);
        goto B10;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        if ((w21 & (1UL << 0)) == 0) goto B30;
        UnresolvedCall();

    B30:
        return;

    B31:
        UnresolvedCall();
        goto B34;

    B32:
        UnresolvedCall();
        goto B34;

    B33:
        UnresolvedCall();

    B34:

    B35:
        UnresolvedCall();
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
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B28;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ChangeMcPenlightColorByColor(Color color)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B15;
        Core.Streaming.MobAvatar.ChangeMcPenlightColor(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        goto B19;
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B14;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ChangeMcPenlightColorByMap(StreamingLiveData.PenlightColorMap[] colorMaps, float colorMapSum)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.HI) goto B6;
        goto B28;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        // fcmp s8, #0.0
        if (ArmCondition.LS) goto B28;

    B6:
        if ((w0 & (1UL << 0)) != 0) goto B28;
        if (x8 == 0) goto B33;
        if (x0 == 0) goto B33;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B43;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B43:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B29;
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        if (x19 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B44:
        // fcmp s0, #0.0
        // ccmp x10, x9, #2, hi
        if (ArmCondition.LO) goto B44;
        // cmp w9, w10
        if (ArmCondition.HS) goto B31;
        Core.Streaming.MobAvatar.ChangeMcPenlightColor(/* … */);
        goto B10;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        return;

    B29:
        UnresolvedCall();
        goto B32;

    B30:
        UnresolvedCall();
        goto B32;

    B31:
        UnresolvedCall();

    B32:

    B33:
        UnresolvedCall();
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;
        goto B39;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B28;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ConvertToColorMap(PenlightTalkAggregationResult result, out List<MobAvatarPenlightController.WeightPenlightColorData> colorMaps, out float colorMapSum)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        goto B6;

    B5:
        // cmp x24, x8
        if (ArmCondition.GE) goto B10;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterPenlightColor(/* … */);
        if (x0 == 0) goto B5;
        _ = MasterPenlightColor.Color;
        if (x23 == 0) goto B11;
        UnresolvedCall();
        goto B5;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    public void Dispose()
    {
        Core.Streaming.MobAvatarPenlightController.ResetLivePenlightColor(/* … */);
        if (x0 == 0) goto B5;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B11;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B11;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B5:
        if (x0 == 0) goto B7;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B7:
        return;

    B8:
        if (x0 == 0) goto B11;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B11;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    public void PauseLivePenlightColor()
    {
        TailCall(Sekai.Core.Streaming.MobAvatarPenlightController.ResetLivePenlightColor);
    }

    private void RebuildMcPenlightCts()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B8;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B8;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    private void RebuildPenlightTalkCts()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        _ = System.Threading.CancellationTokenSource.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B8;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B8;
        System.Threading.CancellationTokenSource.Dispose(/* … */);
        UnresolvedCall();

    B7:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        TailCall(Unresolved);

    B8:
        UnresolvedCall();
    }

    public void ResetLivePenlightColor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B28:
        // cmp w8, #1
        if (ArmCondition.NE) goto B5;
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x8 == 0) goto B21;
        if (x0 == 0) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B10:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B29:
        if ((w9 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B20;
        Core.Streaming.MobAvatar.ChangeMcPenlightColor(/* … */);
        Core.Streaming.MobAvatar.ResetToMcPenlightColor(/* … */);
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
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ResumeLivePenlightColor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B1;
        if (x1 == 0) goto B1;
        TailCall(Sekai.Core.Streaming.MobAvatarPenlightController.ChangeLivePenlightColorByMap);

    B1:
        return;
    }

    public void StartApplyingMcPenlightColor(Color color, int groupShareUserCount)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;

    B6:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B18;
        // cmp w20, #1
        // cmp w9, w10
        // cmp w8, w20
        Core.Streaming.MobAvatarPenlightController.RebuildMcPenlightCts(/* … */);
        if (x0 == 0) goto B14;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);

    B18:
        return;

    B14:
        UnresolvedCall();
    }

    public void StartApplyingPenlightTalkAggregationResult(PenlightTalkAggregationResult result)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B22;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;

    B6:
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        // cmp w22, #1
        if (ArmCondition.LT) goto B22;
        _ = ClientConfig.StreamingLive.PenlightTalkResultAggregationInterval;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        System.Math.Max(/* … */);
        Core.Streaming.MobAvatarPenlightController.ConvertToColorMap(/* … */);
        if (x9 == 0) goto B18;
        // cmp w8, w10
        // cmp w8, #0
        // cmp w10, w11
        if (ArmCondition.HS) goto B19;
        // fcmp s0, s1
        // cmp w9, w22
        // cmp w9, #1
        Core.Streaming.MobAvatarPenlightController.RebuildPenlightTalkCts(/* … */);
        if (x0 == 0) goto B18;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);

    B22:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
    }

    public void StartLivePenlightColor()
    {
        Core.Streaming.MobAvatarPenlightController.RebuildMcPenlightCts(/* … */);
        Core.Streaming.MobAvatarPenlightController.RebuildPenlightTalkCts(/* … */);
        UnresolvedCall();
        return;
    }

    public void StartPenlightTalk()
    {
        Core.Streaming.MobAvatarPenlightController.ResetLivePenlightColor(/* … */);
        UnresolvedCall();
        Core.Streaming.MobAvatarPenlightController.RebuildMcPenlightCts(/* … */);
        Core.Streaming.MobAvatarPenlightController.RebuildPenlightTalkCts(/* … */);
        return;
    }

    private void StopAllMcPenlightProcess()
    {
        TailCall(Sekai.Core.Streaming.MobAvatarPenlightController.RebuildMcPenlightCts);
    }

    private void StopAllPenlightTalkProcess()
    {
        TailCall(Sekai.Core.Streaming.MobAvatarPenlightController.RebuildPenlightTalkCts);
    }

    public void StopLivePenlightColor()
    {
        Core.Streaming.MobAvatarPenlightController.ResetLivePenlightColor(/* … */);
        UnresolvedCall();
        return;
    }

    public void StopPenlightTalk()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B16:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B6:
        if (x8 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w21, #1
        if (ArmCondition.LT) goto B16;
        _ = ClientConfig.StreamingLive.PenlightTalkStopWaitDuration;
        _ = ClientConfig.StreamingLive.PenlightTalkStopResetDuration;
        Core.Streaming.MobAvatarPenlightController.RebuildPenlightTalkCts(/* … */);
        if (x0 == 0) goto B14;
        _ = System.Threading.CancellationTokenSource.Token;
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

}
