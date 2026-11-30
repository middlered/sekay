// Sekai.GachaPrizeRewardSubWindowDialog
namespace Sekai;

class GachaPrizeRewardSubWindowDialog
{
    public GachaPrizeRewardSubWindowDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    public override void Close()
    {
        SubWindowDialog.Close(/* … */);
        if (x0 == 0) goto B2;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B2:
        TailCall(Unresolved);
    }

    private GachaRewardBox CreateLiveResultRewardBox(UserResource resource, GachaRewardBox.Rarity rarity)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B5;
        GachaRewardBox.Setup(/* … */);
        return Result();

    B5:
        UnresolvedCall();
    }

    private void DisableText()
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B2:
        UnresolvedCall();
    }

    protected override void OnHardwareBackKeyProcess()
    {
        if (x0 == 0) goto B4;
        _ = UnityEngine.Behaviour.isActiveAndEnabled;
        if (w0 == 0) goto B3;
        TailCall(Sekai.SubWindowDialog.OnHardwareBackKeyProcess);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    private void OnSkipAnimation()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B18;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B5;
        System.Threading.CancellationTokenSource.Cancel(/* … */);

    B5:
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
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
        if (x0 == 0) goto B17;
        GachaRewardBox.Play(/* … */);
        goto B7;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B20;
        goto B20;

    B20:
        // cmp w1, #1
        if (ArmCondition.NE) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnStartAnimation()
    {
        // Async MoveNext: 960 bytes, 49 blocks, 16 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.UI.CustomButton.SetActive x4
        // Async call: UnityEngine.CanvasGroup.set_alpha x1
        // Generated implementations: 2, 972 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void Review()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        if (x0 == 0) goto B19;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B19;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B19;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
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
        if (x0 == 0) goto B18;
        GachaRewardBox.Review(/* … */);
        goto B8;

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

    public void Setup(UserGachaFreebie[] freebies, DialogBase.OpenSE se = (DialogBase.OpenSE)0)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (x20 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B5:
        if (x8 == 0) goto B19;
        if (x9 == 0) goto B19;
        if (w10 == 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B19;
        GachaRewardBox.Setup(/* … */);
        if (x22 == 0) goto B19;
        UnresolvedCall();
        // cmp w26, w8
        if (ArmCondition.LT) goto B5;

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x0 == 0) goto B19;
        UI.CustomButton.SetActive(/* … */);
        if (x0 == 0) goto B19;
        UI.CustomButton.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
    }

    private UniTask StartAnimation()
    {
        // Async MoveNext: 2344 bytes, 137 blocks, 47 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x3
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x3
        // Async call: Sekai.GachaRewardBox.Play x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x3
        // Async call: System.TimeSpan.FromSeconds x3
        // Generated implementations: 2, 2356 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
