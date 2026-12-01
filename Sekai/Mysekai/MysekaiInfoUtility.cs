// Sekai.Mysekai.MysekaiInfoUtility
namespace Sekai.Mysekai;

class MysekaiInfoUtility
{
    public MysekaiInfoUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static UniTask<bool> ExecuteReleaseAPIAsync()
    {
        // Async MoveNext: 1096 bytes, 59 blocks, 22 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.Service.MysekaiPhotoSetToMysekaiInfoAPIService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiPhotoSetToMysekaiInfoAPIService.ExecuteReleaseAsync x1
        // Generated implementations: 2, 1188 bytes total.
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
        return Result();
    }

    public static UniTask<bool> ExecuteSettingAPIAsync(int userMysekaiPhotoSeq)
    {
        // Async MoveNext: 1104 bytes, 60 blocks, 22 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: Sekai.Mysekai.Service.MysekaiPhotoSetToMysekaiInfoAPIService..ctor x1
        // Async call: Sekai.Mysekai.Service.MysekaiPhotoSetToMysekaiInfoAPIService.ExecuteSettingAsync x1
        // Generated implementations: 2, 1196 bytes total.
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
        return Result();
    }

    public static int GetSettingPhotoSeq()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        if (x8 == 0) goto B5;
        return Result();

    B5:
        UnresolvedCall();
    }

    private static void MoveScreenLayerMysekaiPhotoSelect()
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

    public static bool TryMoveScreenLayerMysekaiInfo()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B12;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.IsActiveScreen(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiRankModel>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiRankGaugeViewDataModel>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiInfoRankPageViewDataModel>(/* … */);
        UnresolvedCall();
        CallConstructor<ScreenLayerMysekaiInfoBootData>(/* … */);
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

}
