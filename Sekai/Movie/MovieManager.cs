// Sekai.Movie.MovieManager
namespace Sekai.Movie;

class MovieManager
{
    public MovieManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(CP.CRI.CriCore<object>..ctor);
    }

    private UniTask<MovieData> Copy(string key, MovieBundleBuildData buildData, AssetBundleLoader loader)
    {
        // Async MoveNext: 2008 bytes, 121 blocks, 43 conditional branches.
        // Async call: Sekai.Movie.MovieManager.Save x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.IO.Directory.CreateDirectory x1
        // Async call: System.IO.Directory.Exists x1
        // Async call: System.IO.Path.GetDirectoryName x2
        // Async call: System.Object..ctor x1
        // Async call: System.String.Concat x2
        // Async call: UnityEngine.Application.get_temporaryCachePath x1
        // Generated implementations: 2, 2100 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private MovieData CopyToMemory(MovieBundleBuildData buildData, AssetBundleLoader loader)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B27;
        if (x8 == 0) goto B26;
        if (w8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<Movie.MovieMemoryBuffer>(/* … */);
        if (x0 == 0) goto B17;
        if (x20 == 0) goto B18;
        if (x19 == 0) goto B29;

    B9:
        // cmp w24, w8
        if (ArmCondition.GE) goto B20;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B34;
        if (x25 == 0) goto B40;
        _ = UnityEngine.TextAsset.bytes;
        Movie.MovieMemoryBuffer.Write(/* … */);
        if (x23 == 0) goto B25;
        if (x0 != 0) goto B9;

    B17:
        UnresolvedCall();
        goto B70;

    B18:
        // cmp w8, #1
        if (ArmCondition.GE) goto B36;

    B20:
        if (x19 == 0) goto B35;
        // cmp x22, x8
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();

    B24:
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B25:
        UnresolvedCall();
        goto B70;

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.IO.InvalidDataException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.IO.InvalidDataException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B70;

    B29:
        // cmp w8, #1
        if (ArmCondition.LT) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B37;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B39;

    B34:
        UnresolvedCall();
        System.String.Concat(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.IO.InvalidDataException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B70;

    B35:
        UnresolvedCall();
        goto B70;

    B36:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 != 0) goto B38;

    B37:
        UnresolvedCall();
        goto B70;

    B38:
        UnresolvedCall();
        goto B70;

    B39:
        if (x20 != 0) goto B41;

    B40:
        UnresolvedCall();
        goto B70;

    B41:
        _ = UnityEngine.TextAsset.bytes;
        UnresolvedCall();
        goto B70;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;
        goto B66;

    B66:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B69;
        UnresolvedCall();
        UnresolvedCall();
        Movie.MovieMemoryBuffer.Free(/* … */);
        UnresolvedCall();

    B69:
        UnresolvedCall();
        UnresolvedCall();

    B70:
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
    }

    private IEnumerator DelayInitialize()
    {
        // Generated implementations: 6, 236 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        return Result();
    }

    private UniTask Dispose()
    {
        // Async MoveNext: 1328 bytes, 74 blocks, 26 conditional branches.
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Movie.Player.MoviePlayer.Dispose x1
        // Async call: Sekai.Movie.Player.MoviePlayer.Stop x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 1340 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask ForceFree(string key)
    {
        // Async MoveNext: 1380 bytes, 85 blocks, 34 conditional branches.
        // Async call: CP.Extensions.StringExtensions.IsNullOrEmpty x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetManager.Dispose x1
        // Async call: Sekai.Movie.MovieManager.Free x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1392 bytes total.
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

    public UniTask<bool> Free(string key, GameObject owner, MovieController expectedController)
    {
        // Async MoveNext: 1712 bytes, 104 blocks, 40 conditional branches.
        // Async call: CP.Extensions.StringExtensions.IsNullOrEmpty x1
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Movie.MovieManager.RetryPendingBufferReleases x1
        // Async call: Sekai.Movie.Player.MoviePlayer.Stop x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x2
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 1804 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B3:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void FreeAll()
    {
        // Async MoveNext: 1016 bytes, 48 blocks, 15 conditional branches.
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Movie.MovieManager.Free x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 1028 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public UniTask FreeAllExcept(HashSet<string> excludeKeys)
    {
        // Async MoveNext: 1208 bytes, 58 blocks, 23 conditional branches.
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Movie.MovieManager.Free x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x1
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x1
        // Generated implementations: 2, 1220 bytes total.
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

    public FrameInfo GetFrameInfo(string key)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B14:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B16:
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B6:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = Movie.Player.MoviePlayer.FrameInfo;
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public MovieInfo GetMovieInfo(string key)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B14:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B16:
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B6:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = Movie.Player.MoviePlayer.MovieInfo;
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private void Initialize()
    {
        return;
    }

    public bool IsMoviePreloaded(string key)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private bool IsSameController(string key, MovieController controller)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if (w0 == 0) goto B6;
        // cmp x8, x19

    B6:
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private UniTask<AssetBundleLoader> LoadReadyAssetBundle(string assetBundleName)
    {
        // Async MoveNext: 2676 bytes, 171 blocks, 66 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownloadWithDependencies x1
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Enum.ToString x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x1
        // Generated implementations: 4, 2908 bytes total.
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
        return Result();
    }

    public MoviePlayerState MoviePlayerState(string key)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B13:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B15:
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B6:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B11;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private UniTask<MovieLoadResult> NextPreLoad(string assetBundleName, GameObject gameObject, Shader shader, CancellationToken ct)
    {
        // Async MoveNext: 2548 bytes, 131 blocks, 39 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x7
        // Async call: Sekai.AssetManager.Dispose x7
        // Async call: Sekai.Movie.MovieController..ctor x1
        // Async call: Sekai.Movie.MovieManager.Copy x1
        // Async call: Sekai.Movie.MovieManager.LoadReadyAssetBundle x1
        // Async call: Sekai.Movie.MovieManager.WaitReusedPlayerReadyToLoadAsync x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Object.op_Equality x3
        // Generated implementations: 2, 2640 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask<MovieLoadResult> NextPreLoadFromBuildData(string assetBundleName, string exportKey, AssetBundleLoader loader, MovieBundleBuildData buildData, GameObject gameObject, Shader shader, CancellationToken ct, bool useMemoryPlayback = false)
    {
        // Async MoveNext: 1848 bytes, 92 blocks, 34 conditional branches.
        // Async call: Sekai.Movie.MovieController..ctor x1
        // Async call: Sekai.Movie.MovieManager.Copy x1
        // Async call: Sekai.Movie.MovieManager.CopyToMemory x1
        // Async call: Sekai.Movie.MovieManager.WaitReusedPlayerReadyToLoadAsync x1
        // Async call: Sekai.Movie.MovieMemoryBuffer.Free x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add x1
        // Async call: UnityEngine.Object.op_Equality x2
        // Generated implementations: 2, 1940 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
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
        return Result();
    }

    public void OnApplicationQuit()
    {
        // Async MoveNext: 808 bytes, 48 blocks, 19 conditional branches.
        // Async call: Sekai.Movie.MovieManager.Dispose x1
        // Generated implementations: 2, 820 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    protected override void OnInitialize()
    {
        // Async MoveNext: 832 bytes, 47 blocks, 19 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Movie.MovieManager.DelayInitialize x1
        // Async call: Sekai.Movie.MovieManager.Initialize x1
        // Generated implementations: 2, 844 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    public void Pause(string key)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B3;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        Movie.Player.MoviePlayer.Pause(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    public void Play(string key, bool isLoop = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B31:
        return;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B31;

    B6:
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B31;
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        Movie.Player.MoviePlayer.Play(/* … */);
        if (x0 == 0) goto B18;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B18;
        if (x8 == 0) goto B18;
        return;

    B18:
        UnresolvedCall();
    }

    public UniTask<MovieLoadResult> PreLoad(string key, GameObject gameObject, Shader shader, CancellationToken ct)
    {
        // Async MoveNext: 1716 bytes, 92 blocks, 33 conditional branches.
        // Async call: Sekai.Movie.MovieManager.Free x1
        // Async call: Sekai.Movie.MovieManager.IsMoviePreloaded x1
        // Async call: Sekai.Movie.MovieManager.NextPreLoad x1
        // Async call: Sekai.Movie.MovieManager.WaitUnloadingOrForceRemove x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Generated implementations: 2, 1808 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<MovieLoadResult> PreLoadFromBuildData(string key, string exportKey, AssetBundleLoader loader, MovieBundleBuildData buildData, GameObject gameObject, Shader shader, CancellationToken ct, bool useMemoryPlayback = false)
    {
        // Async MoveNext: 1744 bytes, 92 blocks, 33 conditional branches.
        // Async call: Sekai.Movie.MovieManager.Free x1
        // Async call: Sekai.Movie.MovieManager.IsMoviePreloaded x1
        // Async call: Sekai.Movie.MovieManager.NextPreLoadFromBuildData x1
        // Async call: Sekai.Movie.MovieManager.RetryPendingBufferReleases x1
        // Async call: Sekai.Movie.MovieManager.WaitUnloadingOrForceRemove x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Generated implementations: 2, 1836 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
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
        return Result();
    }

    public UniTask<bool> Prefetch(string assetBundleName)
    {
        // Async MoveNext: 980 bytes, 52 blocks, 16 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask<__Il2CppFullySharedGenericType>.Preserve x1
        // Async call: Sekai.Movie.MovieManager.IsMoviePreloaded x1
        // Async call: Sekai.Movie.MovieManager.PrefetchInternal x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains x1
        // Generated implementations: 2, 1072 bytes total.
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

    private UniTask<bool> PrefetchInternal(string assetBundleName)
    {
        // Async MoveNext: 2036 bytes, 108 blocks, 49 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.AssetManager.Dispose x4
        // Async call: Sekai.Movie.MovieManager.Copy x1
        // Async call: Sekai.Movie.MovieManager.LoadReadyAssetBundle x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 2128 bytes total.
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

    public UniTask<bool> Prepare(string key)
    {
        // Async MoveNext: 772 bytes, 38 blocks, 12 conditional branches.
        // Async call: Sekai.Movie.MovieManager.IsMoviePreloaded x1
        // Async call: Sekai.Movie.Player.MoviePlayer.Prepare x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Generated implementations: 2, 864 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask<bool> PrepareForRendering(string key)
    {
        // Async MoveNext: 772 bytes, 38 blocks, 12 conditional branches.
        // Async call: Sekai.Movie.MovieManager.IsMoviePreloaded x1
        // Async call: Sekai.Movie.Player.MoviePlayer.PrepareForRendering x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Generated implementations: 2, 864 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ReleaseMemoryBufferOrRetryLater(MoviePlayer player)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        Movie.Player.MoviePlayer.ReleaseMemoryBuffer(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        if (x0 == 0) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        return;

    B7:
        if (x0 == 0) goto B9;
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

    public void Resume(string key)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B3;
        if (x0 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B16;
        if (x0 == 0) goto B16;
        Movie.Player.MoviePlayer.Resume(/* … */);
        return;

    B16:
        UnresolvedCall();
    }

    private void RetryPendingBufferReleases()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        // cmp w20, #1
        if (ArmCondition.MI) goto B12;
        goto B7;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAt(/* … */);

    B6:
        // cmp w20, #0
        if (ArmCondition.LE) goto B12;

    B7:
        if (x0 == 0) goto B11;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B11;
        Movie.Player.MoviePlayer.ReleaseMemoryBuffer(/* … */);
        if (w0 == 0) goto B6;
        if (x0 != 0) goto B5;

    B11:
        UnresolvedCall();

    B12:
        return;
    }

    private UniTask Save(int index, long totalbyte, string usmFileName, string outputFilePath, AssetBundleLoader loader)
    {
        // Async MoveNext: 1516 bytes, 85 blocks, 33 conditional branches.
        // Async call: System.IO.File.Delete x1
        // Async call: System.IO.File.Exists x1
        // Async call: System.IO.FileInfo..ctor x1
        // Async call: System.IO.FileInfo.get_Length x1
        // Async call: System.IO.FileStream..ctor x1
        // Async call: System.IO.InvalidDataException..ctor x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.TextAsset.get_bytes x1
        // Generated implementations: 2, 1528 bytes total.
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

    public UniTask<bool> SeekAndPrepareForRendering(string key, int frameNumber)
    {
        // Async MoveNext: 780 bytes, 40 blocks, 13 conditional branches.
        // Async call: CP.Extensions.StringExtensions.IsNullOrEmpty x1
        // Async call: Sekai.Movie.Player.MoviePlayer.SeekAndPrepareForRendering x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x1
        // Generated implementations: 2, 872 bytes total.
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

    public void SetSeekPosition(string key, int frameNumber)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B3;
        if (x0 == 0) goto B14;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        Movie.Player.MoviePlayer.SetSeekPosition(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    public Player.Status Status(string key)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B6:
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B12;
        if (x0 == 0) goto B13;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B13;
        if (x0 == 0) goto B13;
        _ = Movie.Player.MoviePlayer.Status;
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public UniTask Stop(string key)
    {
        // Async MoveNext: 1012 bytes, 64 blocks, 23 conditional branches.
        // Async call: Sekai.Movie.MovieManager.IsMoviePreloaded x1
        // Async call: Sekai.Movie.Player.MoviePlayer.Stop x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x2
        // Generated implementations: 2, 1024 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask StopFree(string key)
    {
        // Async MoveNext: 1336 bytes, 74 blocks, 29 conditional branches.
        // Async call: Sekai.Movie.MovieManager.Free x1
        // Async call: Sekai.Movie.MovieManager.Stop x1
        // Generated implementations: 2, 1348 bytes total.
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

    public UniTask WaitEnd(string key)
    {
        // Async MoveNext: 1176 bytes, 70 blocks, 29 conditional branches.
        // Async call: Sekai.Movie.MovieManager.IsMoviePreloaded x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x1
        // Generated implementations: 2, 1188 bytes total.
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

    private static UniTask<MovieLoadResult> WaitReusedPlayerReadyToLoadAsync(GameObject renderTarget, string assetBundleName, string callerName, CancellationToken ct)
    {
        // Async MoveNext: 700 bytes, 27 blocks, 9 conditional branches.
        // Async call: Sekai.Movie.MovieManager.WaitReusedPlayerStopCompletionAsync x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 2, 792 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    private static UniTask<MovieLoadResult> WaitReusedPlayerStopCompletionAsync(GameObject renderTarget, string assetBundleName, CancellationToken ct)
    {
        // Async MoveNext: 1864 bytes, 118 blocks, 44 conditional branches.
        // Async call: CP.LogUtility.WriteLog x4
        // Async call: CriWare.CriMana.Player.get_status x2
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: System.String.Concat x4
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Behaviour.get_isActiveAndEnabled x1
        // Async call: UnityEngine.GameObject.GetComponent<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Object.op_Equality x3
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x2
        // Generated implementations: 2, 1956 bytes total.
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
        UnresolvedCall();
        return Result();
    }

    private UniTask WaitUnloadingOrForceRemove(string key)
    {
        // Async MoveNext: 1692 bytes, 117 blocks, 43 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitWhile x1
        // Async call: Sekai.AssetManager.Dispose x1
        // Async call: Sekai.Movie.MovieController.TryMarkAssetBundleRefReturned x1
        // Async call: Sekai.Movie.MovieManager.ReleaseMemoryBufferOrRetryLater x1
        // Async call: Sekai.Movie.MovieManager.<>c__DisplayClass17_0..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x2
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Time.get_realtimeSinceStartup x1
        // Generated implementations: 3, 1936 bytes total.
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

    private string get_movie_data_storage_path()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = UnityEngine.Application.temporaryCachePath;
        TailCall(System.String.Concat);
    }

}
