// Sekai.Result.MultiLiveMusicInfo
namespace Sekai.Result;

class MultiLiveMusicInfo
{
    public MultiLiveMusicInfo()
    {
        TailCall(Sekai.Result.ResultScreenBase..ctor);
    }

    public void PlayEndAnimation()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B4;
        // cmp x9, x8

    B4:
        DG.Tweening.ShortcutExtensions46.DOAnchorPosY(/* … */);
        UnresolvedCall();
        CallConstructor<DG.Tweening.TweenCallback>(/* … */);
        TailCall(DG.Tweening.TweenSettingsExtensions.OnComplete<object>);
    }

    public UniTask PlayStartAnimation(CancellationToken token)
    {
        // Async MoveNext: 820 bytes, 44 blocks, 14 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOAnchorPosY x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.Component.get_transform x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Async call: UnityEngine.RectTransform.get_anchoredPosition3D x3
        // Async call: UnityEngine.RectTransform.set_anchoredPosition3D x1
        // Generated implementations: 2, 832 bytes total.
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

    public void SetData(MultiLiveMusicInfo.Data data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<Result.UIPartsMusicInfo.ViewData>(/* … */);
        if (x0 == 0) goto B5;
        Result.UIPartsMusicInfo.Setup(/* … */);
        TailCall(Sekai.Result.MultiLiveMusicInfo.SetupScoreGauge);

    B5:
        UnresolvedCall();
    }

    private void SetupScoreGauge(MultiLiveMusicInfo.Data data)
    {
        // Generated implementations: 2, 120 bytes total.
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
        if (x20 == 0) goto B24;
        if (x8 == 0) goto B24;
        if (w8 == 0) goto B7;
        if (x22 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x22 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        _ = Multiplay.MultiLivePartyInfo.MemberCount;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MultiLiveScoreData>(/* … */);
        if (x8 == 0) goto B24;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x22 != 0) goto B20;
        if (w9 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B20:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B24;
        if (x21 == 0) goto B24;
        Result.MultiLiveResultScoreGauge.Setup(/* … */);
        if (x0 == 0) goto B24;
        TailCall(Sekai.Result.MultiLiveResultScoreGauge.SetMemberScore);

    B24:
        UnresolvedCall();
    }

    public void UpdateScoreGauge(int[] memberScores)
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Result.MultiLiveResultScoreGauge.SetMemberScore);

    B2:
        UnresolvedCall();
    }

}
