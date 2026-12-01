// Sekai.MusicScoreMaker.Common.MusicScoreDataDownloader
namespace Sekai.MusicScoreMaker.Common;

class MusicScoreDataDownloader
{
    public MusicScoreDataDownloader(MusicScoreDataDownloader.DownloadType downloadType, bool isOfficial, string path)
    {
        CallConstructor<System.Object>(/* … */);
        System.String.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B2;
        TailCall(Unresolved);

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private string BuildAccessUrl()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        if (w8 != 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        goto B8;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;

    B8:
        MasterDataManager.GetMasterConfigToString(/* … */);
        if (w8 == 0) goto B11;
        _ = EnvironmentConfig.SekaiGameAPIDomain;
        if (w9 == 0) goto B12;

    B10:
        TailCall(System.IO.Path.Combine);

    B11:
        UnresolvedCall();
        _ = EnvironmentConfig.SekaiGameAPIDomain;
        if (w9 != 0) goto B10;

    B12:
        UnresolvedCall();
        goto B10;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask<string> DownloadGZipCompressedBase64Async(CancellationToken token)
    {
        // Async MoveNext: 3604 bytes, 196 blocks, 74 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: CP.UnityWebRequestClient..ctor x1
        // Async call: CP.UnityWebRequestClient.SendRequest x1
        // Async call: CP.UnityWebRequestClient.SetUpRequest x1
        // Async call: CP.UnityWebRequestClient.WaitForResponse x1
        // Async call: CP.UnityWebRequestClient.get_ResponseText x1
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask x1
        // Async call: Sekai.AssetBundleNames.GetOfficialMusicScoreAssetBundleName x2
        // Async call: Sekai.AssetManager.DisposeImmediate x1
        // Async call: Sekai.AssetManager.DownloadAssetBundleAsync x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.MusicScoreMaker.Common.MusicScoreDataDownloader.BuildAccessUrl x1
        // Async call: System.ArgumentOutOfRangeException..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add x1
        // Async call: System.String.Format x2
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: UnityEngine.Networking.DownloadHandlerBuffer..ctor x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.TextAsset.get_text x1
        // Generated implementations: 2, 3696 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

    public UniTask<MusicScoreMakerData> ExecuteAsync(CancellationToken token)
    {
        // Async MoveNext: 1076 bytes, 47 blocks, 15 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.MusicScoreMaker.Common.GZipJsonHelper.DecompressStringToJson x1
        // Async call: Sekai.MusicScoreMaker.Common.MusicScoreDataDownloader.DownloadGZipCompressedBase64Async x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.InitializeIdCount x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Models.MusicScoreMakerData.MigrateToCurrentVersion x1
        // Async call: Sekai.MusicScoreMaker.Ingame.Utilities.DeepCopyHelper.FromJson<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 1168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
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

}
