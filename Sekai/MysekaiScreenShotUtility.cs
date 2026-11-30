// Sekai.MysekaiScreenShotUtility
namespace Sekai;

class MysekaiScreenShotUtility
{
    public static void OnClickScreenShotButton(Camera camera, ScreenShotUxGenerator screenShotUx, CancellationToken token)
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenShotUtility.CheckPermission(/* … */);
        if (w0 == 0) goto B6;
        // cmp w0, #2
        if (ArmCondition.EQ) goto B7;
        // cmp w0, #1
        if (ArmCondition.NE) goto B10;
        TailCall(Sekai.MysekaiScreenShotUtility.TakeMysekaiScreenShotAsync);

    B6:
        TailCall(Sekai.ScreenShotUtility.ShowPermissionDeniedDialog);

    B7:
        if (w8 == 0) goto B18;
        if (x19 != 0) goto B22;
        goto B19;

    B10:
        if (x8 == 0) goto B23;
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B12:
        if (w8 == 0) goto B25;

    B13:
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        TailCall(CP.LogUtility.LogError);

    B18:
        UnresolvedCall();
        if (x19 != 0) goto B22;

    B19:
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();

    B22:
        TailCall(Sekai.ScreenShotUtility.ShowPermissionAskDialog);

    B23:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B13;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B14;
        goto B15;
    }

    private static void TakeMysekaiScreenShotAsync(Camera camera, ScreenShotUxGenerator screenShotUx, CancellationToken token)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        ScreenShotUxGenerator.PlayUx(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        SoundManager.PlaySEOneShot(/* … */);
        UnresolvedCall();
        CallConstructor<MysekaiScreenshotController>(/* … */);
        if (x21 == 0) goto B6;
        MysekaiScreenshotController.TakeMysekaiScreenshotAsync(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B6:
        UnresolvedCall();
    }

}
