// Sekai.Mysekai.MysekaiPhotoShotUtility
namespace Sekai.Mysekai;

class MysekaiPhotoShotUtility
{
    static MysekaiPhotoShotUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        return Result();
    }

    public static UIPartsPhotoFrameThumbnail.ViewData CreatePhotoFrameThumbnailViewData(UserMysekaiPhotoDecoration userMysekaiPhotoDecorations, int selectedPhotoFrameId, Action<int> onSelected)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterMysekaiPhotoFilm(/* … */);
        if (x0 == 0) goto B11;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        AssetBundleNames.GetMysekaiPhotoFrameThumbnail(/* … */);
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B12;
        UnresolvedCall();
        // cmp w23, w20
        CallConstructor<UIPartsPhotoFrameThumbnail.ViewData>(/* … */);
        return Result();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        goto B13;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        goto B13;

    B12:
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.ArgumentNullException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UIPartsPhotoFrameThumbnail.ViewData[] CreatePhotoFrameThumbnailViewDataList(UserMysekaiPhotoDecoration[] userMysekaiPhotoDecorations, int selectedPhotoFrameId, Action<int> onSelected)
    {
        // Generated implementations: 1, 116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B5;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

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

    public static Texture2D DecodePhotoTexture(string base64RawData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<UnityEngine.Texture2D>(/* … */);
        CP.Base64Utility.Decode(/* … */);
        UnityEngine.ImageConversion.LoadImage(/* … */);
        return Result();
    }

    public static string EncodePhotoTexture(Texture2D texture)
    {
        UnityEngine.ImageConversion.EncodeToJPG(/* … */);
        TailCall(CP.Base64Utility.Encode);
    }

    public static UniTask<bool> ExecuteMysekaiPhotoAPIAsync(int photoFilmId, string encodePhotoTexture)
    {
        // Async MoveNext: 1164 bytes, 64 blocks, 23 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.MysekaiPhotoShotUtility.GetPhotoAPIRequestSeq x1
        // Async call: Sekai.Mysekai.Service.MysekaiPhotoAPIService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiPhotoAPIService.ExecuteAsync x1
        // Generated implementations: 2, 1256 bytes total.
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
        return Result();
    }

    public static UserMysekaiPhotoDecoration[] GetMysekaiPhotoDecorationsInPossession()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        if (x19 == 0) goto B11;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x20 != 0) goto B10;
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    public static int GetMysekaiPhotoFilmCount()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiItemModel>(/* … */);
        if (x19 == 0) goto B7;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static int GetPhotoAPIRequestSeq()
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;
        if (w8 == 0) goto B9;
        return Result();

    B6:
        if (w8 == 0) goto B10;
        if (x20 != 0) goto B14;
        goto B11;

    B9:
        UnresolvedCall();
        return Result();

    B10:
        UnresolvedCall();
        if (x20 != 0) goto B14;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B14:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        TailCall(System.Math.Max);

    B19:
        UnresolvedCall();
    }

    public static Vector3 GetStartPosInTripodMode(FieldCamera fieldCamera)
    {
        TailCall(Sekai.Mysekai.MysekaiPhotoShotTripodModeModel.GetStartPlayerPos);
    }

    public static Vector3 GetTargetPosInTripodMode(FieldCamera fieldCamera, Vector3 startPos)
    {
        TailCall(Sekai.Mysekai.MysekaiPhotoShotTripodModeModel.GetTargetPlayerPos);
    }

    public static UserMysekaiPhoto[] GetUserMysekaiPhoto()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        if (w0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        return Result();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool IsAllowedToPhotoShot()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        if (w8 == 0) goto B7;
        Mysekai.MysekaiPhotoShotUtility.GetMysekaiPhotoFilmCount(/* … */);
        // cmp w0, #0
        return Result();

    B7:
        UnresolvedCall();
        Mysekai.MysekaiPhotoShotUtility.GetMysekaiPhotoFilmCount(/* … */);
        // cmp w0, #0
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool IsAllowedToPhotoShotInCurrentSite()
    {
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B2;
        // cmp w8, #4
        return Result();

    B2:
        UnresolvedCall();
    }

    public static bool IsValidToTripodMode()
    {
        TailCall(Sekai.Mysekai.MysekaiPhotoShotTripodModeModel.IsValidToChangeMode);
    }

    public static bool NeedsResetGameState()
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
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0x278
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w0, #0x282
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private static void OnButtonClose()
    {
        return;
    }

    public static void PublishSetCameraCaptureDof(float value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.SetCameraCaptureDepthOfFieldEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

    public static void PublishSetCameraCaptureFilter(int photoEffectId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.SetCameraCaptureFilterEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        Mysekai.EventDispatcher.Publish(/* … */);
        return;

    B4:
        UnresolvedCall();
        goto B13;
        goto B7;
        goto B7;

    B7:
        // cmp w1, #1
        if (ArmCondition.NE) goto B14;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        TailCall(CP.LogUtility.LogException);

    B12:
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void ResetCameraCapture()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        Mysekai.MysekaiPhotoShotUtility.ResetCameraCaptureFilter(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        if (w8 == 0) goto B8;

    B4:
        TailCall(Sekai.Mysekai.MysekaiPhotoShotUtility.PublishSetCameraCaptureDof);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        Mysekai.MysekaiPhotoShotUtility.ResetCameraCaptureFilter(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiPhotoShotUtility.PublishSetCameraCaptureDof);
    }

    public static void ResetCameraCaptureDof()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        TailCall(Sekai.Mysekai.MysekaiPhotoShotUtility.PublishSetCameraCaptureDof);

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiPhotoShotUtility.PublishSetCameraCaptureDof);
    }

    public static void ResetCameraCaptureFilter()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        _ = MasterDataManager.MasterMysekaiPhotoEffectAll;
        if (w8 == 0) goto B6;
        if (x20 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B14;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.MysekaiPhotoShotUtility.PublishSetCameraCaptureFilter(/* … */);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public static void ResetGameStateIfNeeded()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        Mysekai.MysekaiPhotoShotUtility.NeedsResetGameState(/* … */);
        if (w0 == 0) goto B7;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        TailCall(Sekai.Mysekai.GameStateManager.ChangeState);

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        Mysekai.MysekaiPhotoShotUtility.NeedsResetGameState(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    public static void ShowInvalidToTripodModeDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
    }

    public static void ShowMysekaiPhotoFilmEmptyDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        WordingManager.Get(/* … */);
        if (x19 == 0) goto B8;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
    }

    private static void ToConvert()
    {
        TailCall(Sekai.Mysekai.MysekaiConvertUtility.MoveScreenLayerMysekaiConvert);
    }

    private static void ToCrystalShop()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

}
