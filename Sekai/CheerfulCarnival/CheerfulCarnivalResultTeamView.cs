// Sekai.CheerfulCarnival.CheerfulCarnivalResultTeamView
namespace Sekai.CheerfulCarnival;

class CheerfulCarnivalResultTeamView
{
    public CheerfulCarnivalResultTeamView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Finalize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B8;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B8;
        AssetManager.DisposeImmediate(/* … */);
        if (x8 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:
        return;
    }

    public void Initialize(CheerfulCarnivalResultTeamView.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        if (x21 == 0) goto B14;

    B7:
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        // cmp x24, w0, sxtw
        if (ArmCondition.GE) goto B15;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        // cmp x24, x9
        if (ArmCondition.HS) goto B37;
        CheerfulCarnival.CheerfulCarnivalResultTeamView.LoadCardImage(/* … */);
        // cmp x24, x8
        if (ArmCondition.HS) goto B37;
        UnresolvedCall();
        if (x0 != 0) goto B7;
        goto B26;

    B14:
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        // cmp w0, #1
        if (ArmCondition.GE) goto B30;

    B15:
        EventUtility.GetTeamFlagTexture(/* … */);
        if (x0 == 0) goto B26;
        CheerfulCarnival.CheerfulCarnivalResultTeamLabelView.Refresh(/* … */);
        if (x0 == 0) goto B26;
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        UnresolvedCall();
        if (x0 == 0) goto B26;
        if (x21 == 0) goto B27;

    B20:
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        // cmp x23, w0, sxtw
        if (ArmCondition.GE) goto B28;
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        // cmp x23, x9
        if (ArmCondition.HS) goto B37;
        CheerfulCarnival.CheerfulCarnivalResultTeamView.LoadCardImage(/* … */);
        // cmp x23, x8
        if (ArmCondition.HS) goto B37;
        UnresolvedCall();
        if (x0 != 0) goto B20;

    B26:
        UnresolvedCall();

    B27:
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        // cmp w0, #1
        if (ArmCondition.GE) goto B34;

    B28:
        EventUtility.GetTeamFlagTexture(/* … */);
        if (x0 == 0) goto B26;
        CheerfulCarnival.CheerfulCarnivalResultTeamLabelView.Refresh(/* … */);
        return;

    B30:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (w9 == 0) goto B37;
        CheerfulCarnival.CheerfulCarnivalResultTeamView.LoadCardImage(/* … */);
        UnresolvedCall();

    B34:
        if (x8 == 0) goto B26;
        if (x8 == 0) goto B26;
        if (w9 != 0) goto B38;

    B37:
        UnresolvedCall();

    B38:
        CheerfulCarnival.CheerfulCarnivalResultTeamView.LoadCardImage(/* … */);
        UnresolvedCall();
    }

    private Sprite LoadCardImage(MultiLivePartyMember info)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B12;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        AssetBundleNames.GetMemberCutOutName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        AssetManager.LoadAssetBundle(/* … */);
        System.String.op_Equality(/* … */);
        // cmp w0, #0
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetMemberCutoutFileName(/* … */);
        if (x22 == 0) goto B12;
        AssetBundleLoader.LoadResourceMultipleSprite(/* … */);
        if (x0 == 0) goto B12;
        UnresolvedCall();
        return Result();

    B12:
        UnresolvedCall();
    }

    public void PlayLoseFade(bool isTargetOwnPaty, float duration)
    {
        if (w1 == 0) goto B3;
        if (x8 != 0) goto B4;

    B2:
        UnresolvedCall();

    B3:
        if (x8 == 0) goto B2;

    B4:
        TailCall(DG.Tweening.ShortcutExtensions46.DOFade);
    }

    public UniTask PlaySlideOutAnimation(CancellationToken ctx)
    {
        // Async MoveNext: 1192 bytes, 67 blocks, 29 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.SoundManager.PlaySEOneShot x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Animator.Play x1
        // Generated implementations: 3, 1300 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SkipLoseFade()
    {
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (w0 == 0) goto B4;
        DG.Tweening.ShortcutExtensions.DOKill(/* … */);

    B4:
        if (x19 == 0) goto B9;
        if (x0 == 0) goto B9;
        CallIndirect(x9);
        if (w0 == 0) goto B8;
        TailCall(DG.Tweening.ShortcutExtensions.DOKill);

    B8:
        return;

    B9:
        UnresolvedCall();
    }

    public void SkipSlideAnimation()
    {
        if (x0 == 0) goto B3;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.fullPathHash;
        if (x19 == 0) goto B3;
        UnityEngine.Animator.Play(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    public bool get_IsPlayingInAnimation()
    {
        if (x0 == 0) goto B2;
        UnityEngine.Animator.GetCurrentAnimatorStateInfo(/* … */);
        _ = UnityEngine.AnimatorStateInfo.normalizedTime;
        // fcmp s0, s1
        return Result();

    B2:
        UnresolvedCall();
    }

}
