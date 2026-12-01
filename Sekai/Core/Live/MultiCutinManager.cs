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
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x0 == 0) goto B8;
        Core.Live.CutinView.Load(/* … */);

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B5;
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
        // Async MoveNext: 2648 bytes, 226 blocks, 117 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x2
        // Async call: Sekai.Core.Live.CollaborationComboVoicePlayer.get_IsPlaying x1
        // Async call: Sekai.Core.Live.CutinView.Execute x1
        // Async call: Sekai.Core.Live.CutinView.CutinEffect.Clear x4
        // Async call: Sekai.Core.Live.MultiSkillTextViewGroup.Clear x1
        // Async call: Sekai.Core.Live.PraiseTextViewGroup.Clear x1
        // Async call: Sekai.Core.Live.PraiseTextViewGroup.Execute x1
        // Async call: System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Dequeue x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x3
        // Generated implementations: 2, 2660 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B3:
        if (x9 == 0) goto B5;
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B5:
        if (x9 == 0) goto B7;
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B7:
        if (x8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B10;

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
        if ((w0 & (1UL << 0)) != 0) goto B60;
        if (x8 == 0) goto B29;
        if (x9 == 0) goto B35;
        if ((w9 & (1UL << 0)) != 0) goto B60;

    B35:
        if (x9 == 0) goto B37;
        if ((w9 & (1UL << 0)) != 0) goto B60;

    B37:
        if (x9 == 0) goto B39;
        if ((w9 & (1UL << 0)) != 0) goto B60;

    B39:
        if (x8 == 0) goto B52;
        // cmp w8, #1
        if (ArmCondition.NE) goto B52;

    B60:
        Core.Live.MultiCutinManager.ReserveOutstandingCutin(/* … */);

    B28:
        return;

    B52:
        if ((w8 & (1UL << 0)) != 0) goto B56;
        if (x0 == 0) goto B29;
        Core.Live.PraiseTextViewGroup.Clear(/* … */);
        if (x0 == 0) goto B29;
        Core.Live.MultiSkillTextViewGroup.Clear(/* … */);
        if (x0 == 0) goto B29;
        Core.Live.PraiseTextViewGroup.Execute(/* … */);

    B56:
        if (x21 == 0) goto B29;
        if (x0 == 0) goto B29;
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B28;
        if (x20 == 0) goto B29;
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
        if ((w8 & (1UL << 0)) != 0) goto B1;
        if (x0 == 0) goto B7;
        Core.Live.PraiseTextViewGroup.Clear(/* … */);
        if (x0 == 0) goto B7;
        Core.Live.MultiSkillTextViewGroup.Clear(/* … */);
        if (x20 == 0) goto B7;
        if (x0 == 0) goto B7;
        Core.Live.MultiSkillTextViewGroup.Execute(/* … */);

    B1:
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B15;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        if (w8 == 0) goto B9;
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if ((w0 & (1UL << 0)) == 0) goto B21;

    B20:
        return;

    B9:
        UnresolvedCall();
        _ = System.Threading.CancellationToken.IsCancellationRequested;
        if ((w0 & (1UL << 0)) != 0) goto B20;

    B21:
        if ((w8 & (1UL << 0)) != 0) goto B20;
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.CompilerServices.AsyncUniTaskVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        Cysharp.Threading.Tasks.UniTaskVoid.Forget(/* … */);
        return;

    B15:
        UnresolvedCall();
    }

    public void Setup(MultiLiveBootData bootData, BaseLiveController baseLiveController)
    {
        // Generated implementations: 6, 668 bytes total.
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B78;
        if (x0 == 0) goto B67;
        UnresolvedCall();

    B78:
        if ((w8 & (1UL << 0)) == 0) goto B16;
        if (x0 == 0) goto B67;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B67;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B67;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B67;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B82;

    B16:
        if (x8 == 0) goto B67;
        if (x9 == 0) goto B20;
        if (x0 != 0) goto B80;
        goto B67;

    B20:
        if (x0 == 0) goto B67;

    B80:
        Core.Live.MultiSkillTextViewGroup.Setup(/* … */);
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B67;
        Core.Live.PraiseTextViewGroup.Setup(/* … */);

    B82:
        if (x8 == 0) goto B67;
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
        if (w8 == 0) goto B84;
        if (x1 != 0) goto B86;
        goto B50;

    B84:
        UnresolvedCall();
        if (x1 != 0) goto B86;

    B50:
        if (w9 != 0) goto B85;
        UnresolvedCall();

    B85:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B86:
        System.Linq.Enumerable.ToLookup<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B58;
        if (x21 == 0) goto B59;

    B55:
        if (w8 == 0) goto B88;

    B87:
        if (x2 != 0) goto B90;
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
        if (w8 != 0) goto B87;

    B88:
        UnresolvedCall();
        if (x2 != 0) goto B90;

    B63:
        if (w9 != 0) goto B89;
        UnresolvedCall();

    B89:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B90:
        System.Linq.Enumerable.ToDictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(Unresolved);

    B67:
        UnresolvedCall();
    }

    private void ShowPraiseViewGroup(MultiLivePartyMember member)
    {
        if ((w8 & (1UL << 0)) == 0) goto B2;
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B10;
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
