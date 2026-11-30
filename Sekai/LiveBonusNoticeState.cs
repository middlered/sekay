// Sekai.LiveBonusNoticeState
namespace Sekai;

class LiveBonusNoticeState
{
    public LiveBonusNoticeState(ScreenLayerInsertNoti owner, float animationWaitTimeSec)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    public void AddNoticeData(List<ValueTuple<string, int>> data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        WordingManager.Get(/* … */);
        if (x19 != 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B11;

    B6:
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;

    B8:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x0 == 0) goto B11;
        _ = System.Threading.CancellationTokenSource.Token;
        LiveBonusNoticeState.AnimationAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B8;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private UniTask AnimationAsync(CancellationToken cancelToken, string message)
    {
        // Async MoveNext: 3980 bytes, 290 blocks, 125 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.InsertNoticeRoot.PlayInAnime x1
        // Async call: Sekai.InsertNoticeRoot.PlayOutAnime x1
        // Async call: Sekai.InsertNoticeRoot.Refresh x1
        // Async call: Sekai.LiveBonusNoticeCell.Refresh x1
        // Async call: Sekai.ScreenLayerInsertNoti.GotoNextState x1
        // Async call: Sekai.ScreenLayerInsertNoti.RegisterWaitTimeSecAsync x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.set_Item x2
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x6
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 3992 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public override void OnEnter()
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
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;
        if (x8 == 0) goto B20;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B20;

    B6:
        if (x0 == 0) goto B20;
        // cmp w21, w9
        if (ArmCondition.GE) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B20;
        UnresolvedCall();
        if (x8 != 0) goto B6;
        goto B20;

    B11:
        if (x22 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        LiveBonusNoticeState.AddNoticeData(/* … */);
        if (x8 == 0) goto B20;
        if (x19 == 0) goto B20;
        UnresolvedCall();
        if (w0 == 0) goto B18;
        // cmp w2, #1
        if (ArmCondition.LT) goto B19;
        System.Array.Clear(/* … */);
        goto B19;

    B18:

    B19:
        return;

    B20:
        UnresolvedCall();
    }

    public override void OnExit()
    {
        // Generated implementations: 1, 52 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B4:
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B23;
        if (w8 == 0) goto B13;
        if (x21 == 0) goto B14;

    B11:
        if (x20 != 0) goto B17;
        goto B23;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B23;

    B17:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (w0 == 0) goto B21;
        // cmp w2, #1
        if (ArmCondition.LT) goto B22;
        System.Array.Clear(/* … */);
        goto B22;

    B21:

    B22:
        UnresolvedCall();
        return;

    B23:
        UnresolvedCall();
    }

}
