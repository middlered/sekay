// Sekai.Result.RankLiveResultTop
namespace Sekai.Result;

class RankLiveResultTop
{
    public RankLiveResultTop()
    {
        TailCall(Sekai.Result.ResultScreenBase..ctor);
    }

    public UniTask PlayEndAnimation(CancellationToken token)
    {
        // Async MoveNext: 580 bytes, 25 blocks, 9 conditional branches.
        // Async call: DG.Tweening.ShortcutExtensions46.DOFade x1
        // Async call: DG.Tweening.TweenCallback..ctor x1
        // Async call: DG.Tweening.TweenSettingsExtensions.OnComplete<object> x1
        // Async call: Sekai.Result.ResultScreenBase.SetActive x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Generated implementations: 3, 604 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask PlayStartAnimation(CancellationToken token)
    {
        // Async MoveNext: 988 bytes, 57 blocks, 24 conditional branches.
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Result.ResultScreenBase.SetActive x1
        // Generated implementations: 2, 1000 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetData(RankLiveResultTop.Data data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B9;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicUtility.GetJacketResourceInfo(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x19 == 0) goto B9;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B9:
        UnresolvedCall();
    }

}
