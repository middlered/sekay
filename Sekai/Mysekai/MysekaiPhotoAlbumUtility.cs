// Sekai.Mysekai.MysekaiPhotoAlbumUtility
namespace Sekai.Mysekai;

class MysekaiPhotoAlbumUtility
{
    static MysekaiPhotoAlbumUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    private static string BuildPhotoThumbnailAccessUrl(string imagePath)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterConfigToString(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        _ = EnvironmentConfig.SekaiGameAPIDomain;
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(System.IO.Path.Combine);

    B8:
        UnresolvedCall();
    }

    private static UniTask<Texture2D> CachePhotoThumbnailToStorageAsync(Texture2D texture, string filePath, CancellationToken token)
    {
        // Async MoveNext: 2128 bytes, 124 blocks, 46 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x3
        // Async call: System.IO.File.WriteAllBytesAsync x1
        // Async call: UnityEngine.ImageConversion.EncodeToPNG x1
        // Async call: UnityEngine.Object.DestroyImmediate x1
        // Async call: UnityEngine.Texture2D..ctor x1
        // Async call: UnityEngine.Texture2D.Apply x1
        // Async call: UnityEngine.Texture2D.GetPixels32 x1
        // Async call: UnityEngine.Texture2D.SetPixels32 x1
        // Generated implementations: 2, 2220 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static IEnumerable<IEnumerable<UIPartsPhotoAlbumThumbnail.ViewData>> CreateChunkedPhotoAlbumThumbnailViewDataList(int chunkCount, SortOrderBy sortOrder, Action<int> onSelected)
    {
        // Generated implementations: 3, 320 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B26;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B11;
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B7:
        if (w8 == 0) goto B16;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        return Result();

    B11:
        if (w20 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.Chunk<__Il2CppFullySharedGenericType>(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B21;
        if (x21 != 0) goto B25;
        goto B22;

    B21:
        UnresolvedCall();
        if (x21 != 0) goto B25;

    B22:
        if (w9 != 0) goto B24;
        UnresolvedCall();

    B24:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B25:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.Chunk<__Il2CppFullySharedGenericType>(/* … */);
        goto B13;

    B26:
        UnresolvedCall();
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;
        goto B37;

    B37:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B42;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);

    B42:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
    }

    private static UIPartsPhotoAlbumThumbnail.ViewData CreatePhotoAlbumThumbnailViewData(UserMysekaiPhoto userMysekaiPhoto, Action<int> onSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterMysekaiPhotoFilm(/* … */);
        if (x0 == 0) goto B11;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        AssetBundleNames.GetMysekaiPhotoFramePreview(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B12;
        UnresolvedCall();
        CallConstructor<UIPartsPhotoAlbumThumbnail.ViewData>(/* … */);
        return Result();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        goto B13;

    B12:
        UnresolvedCall();
        System.String.Concat(/* … */);

    B13:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    private static UniTask<Texture2D> DownloadPhotoThumbnailTextureAsync(string imagePath, CancellationToken token)
    {
        // Async MoveNext: 2164 bytes, 125 blocks, 49 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: CP.UnityWebRequestClient..ctor x1
        // Async call: CP.UnityWebRequestClient.SendRequest x1
        // Async call: CP.UnityWebRequestClient.SetUpRequest x1
        // Async call: CP.UnityWebRequestClient.WaitForResponse x1
        // Async call: CP.UnityWebRequestClient.get_ResponseTexture x1
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.ToUniTask x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumUtility.BuildPhotoThumbnailAccessUrl x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add x1
        // Async call: System.String.Format x1
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: UnityEngine.Networking.DownloadHandlerTexture..ctor x1
        // Generated implementations: 2, 2256 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<Texture2D> GetCacheOrDownloadPhotoThumbnailTexture(string imagePath, CancellationToken token)
    {
        // Async MoveNext: 2104 bytes, 103 blocks, 34 conditional branches.
        // Async call: CP.Extensions.StringExtensions.IsNullOrEmpty x1
        // Async call: CP.LogUtility.LogError x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumUtility.CachePhotoThumbnailToStorageAsync x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumUtility.DownloadPhotoThumbnailTextureAsync x1
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumUtility.GetCachePhotoThumbnailTextureAsync x1
        // Async call: System.IO.Directory.CreateDirectory x1
        // Async call: System.IO.Directory.Exists x1
        // Async call: System.IO.Path.GetDirectoryName x1
        // Async call: System.String.Concat x2
        // Async call: UnityEngine.Application.get_temporaryCachePath x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Async call: UnityEngine.Object.op_Inequality x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static UniTask<Texture2D> GetCacheOrDownloadPhotoThumbnailTexture(string imagePath, int width, int height, CancellationToken token)
    {
        // Async MoveNext: 884 bytes, 37 blocks, 11 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiPhotoAlbumUtility.GetCacheOrDownloadPhotoThumbnailTexture x1
        // Async call: Sekai.TextureScaler..ctor x1
        // Async call: Sekai.TextureScaler.Execute x1
        // Async call: UnityEngine.Object.op_Equality x1
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private static UniTask<Texture2D> GetCachePhotoThumbnailTextureAsync(string filePath, CancellationToken token)
    {
        // Async MoveNext: 1244 bytes, 57 blocks, 21 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UnityAsyncExtensions.WithCancellation x1
        // Async call: System.IO.File.Exists x1
        // Async call: System.String.Concat x1
        // Async call: UnityEngine.Networking.DownloadHandlerTexture.GetContent x1
        // Async call: UnityEngine.Networking.UnityWebRequest.SendWebRequest x1
        // Async call: UnityEngine.Networking.UnityWebRequestTexture.GetTexture x1
        // Generated implementations: 2, 1336 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static int GetDefaultSelectedPhotoSeq()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        if (x0 == 0) goto B9;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);

    B6:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B7:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B9:
        if ((w9 & (1UL << 0)) == 0) goto B7;

    B14:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
    }

    public static bool HasUserMysekaiPhoto()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public static AssetBundleLoader LoadPhotoAlbumAssetBundle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B6;
        return Result();

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ShowPhotoAlbumPreviewScreen(int photoSeq)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ScreenLayerMysekaiPhotoAlbumPreview.BootArg>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B6:
        UnresolvedCall();
    }

    public static IEnumerable<IEnumerable<UIPartsPhotoAlbumThumbnail.ViewData>> SortChunkedPhotoAlbumThumbnailViewDataList(IEnumerable<IEnumerable<UIPartsPhotoAlbumThumbnail.ViewData>> list, SortOrderBy sort)
    {
        // Generated implementations: 2, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B71;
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

    B71:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B60;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        goto B9;

    B8:

    B9:
        CallIndirect(x8);

    B10:
        if (x21 == 0) goto B56;
        if (x9 == 0) goto B15;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B13;

    B15:
        UnresolvedCall();
        goto B17;

    B16:

    B17:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if (x21 == 0) goto B57;
        if (x9 == 0) goto B23;

    B21:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B21;

    B23:
        UnresolvedCall();
        goto B25;

    B24:

    B25:
        CallIndirect(x8);
        if (x19 == 0) goto B58;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B10;

    B27:
        if (x22 == 0) goto B35;

    B28:
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        goto B34;

    B33:

    B34:
        CallIndirect(x8);

    B35:
        if (x21 != 0) goto B61;
        if (w20 == 0) goto B40;
        if (w8 == 0) goto B43;
        if (x20 != 0) goto B72;
        goto B44;

    B40:
        if (w8 == 0) goto B50;
        if (x20 != 0) goto B75;
        goto B51;

    B43:
        UnresolvedCall();
        if (x20 != 0) goto B72;

    B44:
        if (w9 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B72:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B74;

    B73:
        UnresolvedCall();

    B74:
        Extensions.CollectionExtensions.Chunk<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B50:
        UnresolvedCall();
        if (x20 != 0) goto B75;

    B51:
        if (w9 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B75:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B74;
        goto B73;

    B56:
        UnresolvedCall();
        goto B59;

    B57:
        UnresolvedCall();
        goto B59;

    B58:
        UnresolvedCall();

    B59:

    B60:
        UnresolvedCall();

    B61:
        UnresolvedCall();
        goto B76;
        goto B76;
        goto B76;
        goto B76;
        goto B76;

    B76:
        // cmp w1, #1
        if (ArmCondition.NE) goto B78;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B28;
        goto B35;

    B78:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool TryShowPhotoAlbumScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.PushUIScreen(/* … */);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private static string get_PhotoImageCacheDirectoryPath()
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

    // Generated implementations without a unique parent method: 4.
}
