// Sekai.Core.Live.MultiCutinManager
namespace Sekai.Core.Live;

class MultiCutinManager
{
    public MultiCutinManager()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Clear()
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x20 == 0) goto B12;
        if (x0 == 0) goto B3;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B3:
        if (x0 == 0) goto B5;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B5:
        if (x0 == 0) goto B7;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B7:
        if (x0 == 0) goto B9;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B9:
        if (x0 == 0) goto B12;
        Core.Live.PraiseTextViewGroup.Clear(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.Core.Live.MultiSkillTextViewGroup.Clear);

    B12:
        UnresolvedCall();
    }

    public void DisposeComboVoice()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Live.CollaborationComboVoicePlayer.Dispose);

    B2:
        return;
    }

    public void Load()
    {
        if (w8 == 0) goto B3;
        if (x0 == 0) goto B8;
        Core.Live.CutinView.Load(/* … */);

    B3:
        if (w8 == 0) goto B5;
        return;

    B5:
        if (x0 == 0) goto B8;
        Core.Live.PraiseTextViewGroup.Load(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.Core.Live.MultiSkillTextViewGroup.Load);

    B8:
        UnresolvedCall();
    }

    private UniTaskVoid ObserveOutstandingCutInAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 2744 bytes, 232 blocks, 123 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x2
        // Async call: Sekai.Core.Live.CollaborationComboVoicePlayer.get_IsPlaying x1
        // Async call: Sekai.Core.Live.CutinView.Execute x1
        // Async call: Sekai.Core.Live.CutinView.CutinEffect.Clear x4
        // Async call: Sekai.Core.Live.MultiSkillTextViewGroup.Clear x1
        // Async call: Sekai.Core.Live.PraiseTextViewGroup.Clear x1
        // Async call: Sekai.Core.Live.PraiseTextViewGroup.Execute x1
        // Async call: System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x3
        // Generated implementations: 2, 2756 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public void PlayComboVoice(int comboCount)
    {
        if (x8 == 0) goto B12;
        if (x9 == 0) goto B3;
        if (w9 != 0) goto B9;

    B3:
        if (x9 == 0) goto B5;
        if (w9 != 0) goto B9;

    B5:
        if (x9 == 0) goto B7;
        if (w9 != 0) goto B9;

    B7:
        if (x8 == 0) goto B10;
        if (w8 == 0) goto B10;

    B9:
        return;

    B10:
        if (x0 == 0) goto B12;
        TailCall(Sekai.Core.Live.CollaborationComboVoicePlayer.PlayComboVoice);

    B12:
        UnresolvedCall();
    }

    public void PlayOutstanding(MultiLivePartyMember member)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B28;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B29;
        // cmp w8, #1
        if (ArmCondition.LT) goto B28;
        if (x0 == 0) goto B29;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B29;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue(/* … */);
        if (x0 == 0) goto B29;
        _ = Core.Live.CollaborationComboVoicePlayer.IsPlaying;
        if ((w0 & (1UL << 0)) != 0) goto B41;
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B35;
        if (w9 != 0) goto B41;

    B35:
        if (x9 == 0) goto B37;
        if (w9 != 0) goto B41;

    B37:
        if (x9 == 0) goto B39;
        if (w9 != 0) goto B41;

    B39:
        if (x8 == 0) goto B4;
        if (w8 == 0) goto B4;

    B41:
        Core.Live.MultiCutinManager.ReserveOutstandingCutin(/* … */);

    B28:
        return;

    B4:
        if (w8 != 0) goto B46;
        if (x0 == 0) goto B29;
        Core.Live.PraiseTextViewGroup.Clear(/* … */);
        if (x0 == 0) goto B29;
        Core.Live.MultiSkillTextViewGroup.Clear(/* … */);
        if (x0 == 0) goto B29;
        Core.Live.PraiseTextViewGroup.Execute(/* … */);

    B46:
        if (x20 == 0) goto B29;
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        if (w8 == 0) goto B28;
        if (x21 == 0) goto B29;
        if (x0 == 0) goto B20;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B20:
        if (x0 == 0) goto B22;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B22:
        if (x0 == 0) goto B24;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B24:
        if (x0 == 0) goto B26;
        Core.Live.CutinView.CutinEffect.Clear(/* … */);

    B26:
        if (x0 == 0) goto B29;
        Core.Live.CutinView.Execute(/* … */);
        return;

    B29:
        UnresolvedCall();
    }

    public void PlaySkill(SkillData skillData, LiveScore score, bool isEncore = false)
    {
        if (w8 == 0) goto B2;
        return;

    B2:
        if (x0 == 0) goto B7;
        Core.Live.PraiseTextViewGroup.Clear(/* … */);
        if (x0 == 0) goto B7;
        Core.Live.MultiSkillTextViewGroup.Clear(/* … */);
        if (x21 == 0) goto B7;
        if (x0 == 0) goto B7;
        Core.Live.MultiSkillTextViewGroup.Execute(/* … */);
        return;

    B7:
        UnresolvedCall();
    }

    private void ReserveOutstandingCutin(CutinData cutInData, MultiLivePartyMember member)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B15;
        if (x0 == 0) goto B15;
        CallIndirect(x9);
        if (w8 == 0) goto B14;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B15;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (w8 == 0) goto B9;
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B14;

    B9:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B14;

    B10:
        if (w8 != 0) goto B14;
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public void Setup(MultiLiveBootData bootData, BaseLiveController baseLiveController)
    {
        // Generated implementations: 6, 652 bytes total.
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
        if (x21 == 0) goto B67;
        if (x8 == 0) goto B67;
        if (x20 == 0) goto B67;
        if (x8 == 0) goto B67;
        // cmp w8, #1
        UnresolvedCall();
        CallConstructor<Core.Live.CollaborationComboVoicePlayer>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        _ = UnityEngine.Component.gameObject;
        Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B73;
        if (x0 == 0) goto B67;
        UnresolvedCall();

    B73:
        if (w8 == 0) goto B16;
        if (x0 == 0) goto B67;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B67;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B67;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B67;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B24;
        goto B67;

    B16:
        if (x8 == 0) goto B67;
        if (x9 == 0) goto B20;
        if (x0 != 0) goto B75;
        goto B67;

    B20:
        if (x0 == 0) goto B67;

    B75:
        Core.Live.MultiSkillTextViewGroup.Setup(/* … */);
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        Core.Live.PraiseTextViewGroup.Setup(/* … */);
        if (x8 == 0) goto B67;

    B24:
        if (w8 == 0) goto B27;
        if (x22 != 0) goto B31;
        goto B28;

    B27:
        UnresolvedCall();
        if (x22 != 0) goto B31;

    B28:
        if (w9 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B31:
        System.Linq.Enumerable.ToLookup<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B37;
        if (x22 == 0) goto B38;

    B33:
        if (w8 == 0) goto B41;

    B34:
        if (x23 == 0) goto B42;

    B35:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B45;
        goto B67;

    B37:
        UnresolvedCall();
        if (x22 != 0) goto B33;

    B38:
        if (w9 != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B34;

    B41:
        UnresolvedCall();
        if (x23 != 0) goto B35;

    B42:
        if (w9 != 0) goto B44;
        UnresolvedCall();

    B44:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B67;

    B45:
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B67;
        if (w8 == 0) goto B49;
        if (x21 != 0) goto B53;
        goto B50;

    B49:
        UnresolvedCall();
        if (x21 != 0) goto B53;

    B50:
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B53:
        System.Linq.Enumerable.ToLookup<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B58;
        if (x21 == 0) goto B59;

    B55:
        if (w8 == 0) goto B62;

    B56:
        if (x22 != 0) goto B66;
        goto B63;

    B58:
        UnresolvedCall();
        if (x21 != 0) goto B55;

    B59:
        if (w9 != 0) goto B61;
        UnresolvedCall();

    B61:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B56;

    B62:
        UnresolvedCall();
        if (x22 != 0) goto B66;

    B63:
        if (w9 != 0) goto B65;
        UnresolvedCall();

    B65:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B66:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B67:
        UnresolvedCall();
    }

    private void ShowPraiseViewGroup(MultiLivePartyMember member)
    {
        if (w8 == 0) goto B2;
        return;

    B2:
        if (x0 == 0) goto B6;
        Core.Live.PraiseTextViewGroup.Clear(/* … */);
        if (x0 == 0) goto B6;
        Core.Live.MultiSkillTextViewGroup.Clear(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.Core.Live.PraiseTextViewGroup.Execute);

    B6:
        UnresolvedCall();
    }

    public void Unload()
    {
        if (x0 == 0) goto B6;
        Core.Live.MultiSkillTextViewGroup.Dispose(/* … */);
        if (x0 == 0) goto B6;
        Core.Live.PraiseTextViewGroup.Dispose(/* … */);
        if (w8 == 0) goto B10;
        if (x0 == 0) goto B6;
        Core.Live.CutinView.Unload(/* … */);

    B10:
        if (x0 == 0) goto B5;
        TailCall(Sekai.Core.Live.CollaborationComboVoicePlayer.Dispose);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

}
