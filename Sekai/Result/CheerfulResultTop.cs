// Sekai.Result.CheerfulResultTop
namespace Sekai.Result;

class CheerfulResultTop
{
    public CheerfulResultTop()
    {
        TailCall(Sekai.Result.ResultScreenBase..ctor);
    }

    public void EndGaugeAnimation()
    {
        TailCall(DG.Tweening.TweenExtensions.Complete);
    }

    public void EndTotalScoreIncreaseAnimation()
    {
        TailCall(DG.Tweening.TweenExtensions.Complete);
    }

    public UniTask PlayResultAnimation(CancellationToken ctx)
    {
        // Async MoveNext: 1208 bytes, 69 blocks, 20 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x3
        // Async call: Sekai.CheerfulCarnival.CheerfulCarnivalGroupPointView.PlayAsync x1
        // Async call: Sekai.Extensions.AnimatorExtensions.PlayAsync x1
        // Async call: Sekai.Result.CheerfulResultTop.EndGaugeAnimation x1
        // Async call: Sekai.Result.CheerfulResultTop.EndTotalScoreIncreaseAnimation x1
        // Async call: Sekai.Result.CheerfulResultTop.PlayTeamInfoAsync x1
        // Async call: Sekai.Result.CheerfulResultTop.PlayTeamResultAnimation x1
        // Async call: Sekai.Result.ResultScreenBase.SetActive x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x4
        // Generated implementations: 2, 1220 bytes total.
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

    public UniTask PlayResultTopOutAnimation(CancellationToken ctx)
    {
        // Async MoveNext: 1300 bytes, 86 blocks, 32 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WhenAll x1
        // Async call: Cysharp.Threading.Tasks.UniTaskCancellationExtensions.GetCancellationTokenOnDestroy x1
        // Async call: Sekai.CheerfulCarnival.CheerfulCarnivalLiveResultGaugeView.PlayTeamResultGaugeOutAnimation x1
        // Async call: Sekai.CheerfulCarnival.CheerfulCarnivalResultTeamView.PlaySlideOutAnimation x1
        // Async call: Sekai.Result.ResultScreenBase.SetActive x1
        // Async call: System.Threading.CancellationTokenSource.CreateLinkedTokenSource x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Generated implementations: 2, 1312 bytes total.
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

    private UniTask PlayTeamInfoAsync(CancellationToken ctx)
    {
        // Async MoveNext: 988 bytes, 54 blocks, 19 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.CheerfulCarnival.CheerfulCarnivalResultTeamView.SkipSlideAnimation x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 3, 1028 bytes total.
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

    private UniTask PlayTeamResultAnimation(CancellationToken ctx)
    {
        // Async MoveNext: 1044 bytes, 69 blocks, 28 conditional branches.
        // Async call: Sekai.CheerfulCarnival.CheerfulCarnivalLiveResultGaugeView.PlayOneShotAsync x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1056 bytes total.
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

    public void SetData(CheerfulResultTop.Data data)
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
        if (x20 == 0) goto B12;
        UnresolvedCall();
        CallConstructor<CheerfulCarnival.CheerfulCarnivalResultTeamView.ViewData>(/* … */);
        if (x0 == 0) goto B12;
        CheerfulCarnival.CheerfulCarnivalResultTeamView.Initialize(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicAllModel>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        MusicUtility.GetJacketResourceInfo(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetMusicJacketThumbnailName(/* … */);
        if (x21 == 0) goto B12;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x19 == 0) goto B12;
        TailCall(UnityEngine.UI.RawImage.set_texture);

    B12:
        UnresolvedCall();
    }

}
