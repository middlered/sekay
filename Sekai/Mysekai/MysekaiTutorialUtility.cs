// Sekai.Mysekai.MysekaiTutorialUtility
namespace Sekai.Mysekai;

class MysekaiTutorialUtility
{
    public static bool CanUseTutorialMissionPanel()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (w8 != 0) goto B6;
        goto B37;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (w8 == 0) goto B37;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B38;
        // cmp w9, #0x17
        if (ArmCondition.HI) goto B37;
        TailJumpIndirect(x11);
        // cmn w8, #3
        if (ArmCondition.LO) goto B37;
        return Result();
        // cmn w8, #4
        if (ArmCondition.LS) goto B37;
        return Result();
        // cmn w8, #3
        if (ArmCondition.LO) goto B37;
        return Result();
        // cmp w8, #1
        if (ArmCondition.NE) goto B37;
        return Result();
        // tst w8, #0xfffffffd
        return Result();
        // cmn w8, #2
        if (ArmCondition.LO) goto B37;
        return Result();
        // cmn w8, #3
        if (ArmCondition.LO) goto B37;
        return Result();
        // cmp w8, #1
        if (ArmCondition.NE) goto B37;
        return Result();
        // cmn w8, #2
        if (ArmCondition.LO) goto B37;
        return Result();
        // cmn w8, #3
        if (ArmCondition.LO) goto B37;
        return Result();
        // cmp w8, #1
        if (ArmCondition.NE) goto B37;
        return Result();
        // cmp w8, #1
        if (ArmCondition.NE) goto B37;
        return Result();
        // cmp w8, #1
        if (ArmCondition.NE) goto B37;
        return Result();
        // cmp w8, #1
        if (ArmCondition.NE) goto B37;
        return Result();

    B37:
        return Result();

    B38:
        UnresolvedCall();
    }

    public static bool CanUseTutorialSiteEditButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (w8 != 0) goto B6;
        goto B18;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (w8 == 0) goto B18;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B21;
        // cmp w19, #0xb
        if (ArmCondition.LE) goto B13;
        // cmp w19, #0xf
        if (ArmCondition.EQ) goto B18;
        // cmp w19, #0x13
        if (ArmCondition.EQ) goto B17;
        // cmp w19, #0x17
        // ccmp w8, #1, #0, eq
        if (ArmCondition.NE) goto B16;
        goto B18;

    B13:
        // cmp w19, #5
        if (ArmCondition.EQ) goto B19;
        // cmp w19, #7
        if (ArmCondition.EQ) goto B17;
        // cmp w19, #0xb
        // ccmp w8, #1, #0, eq
        if (ArmCondition.EQ) goto B18;

    B16:
        return Result();

    B17:
        // cmp w8, #1
        if (ArmCondition.NE) goto B16;

    B18:
        return Result();

    B19:
        // cmn w8, #3
        if (ArmCondition.HS) goto B18;
        goto B16;

    B21:
        UnresolvedCall();
    }

    public static bool CanUseTutorialSiteMapButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        if (w8 == 0) goto B11;

    B2:
        if (w8 == 0) goto B12;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B26;
        // cmp w19, #0xb
        if (ArmCondition.LE) goto B13;
        // cmp w19, #0xf
        if (ArmCondition.EQ) goto B17;
        // cmp w19, #0x13
        if (ArmCondition.EQ) goto B19;
        // cmp w19, #0x17
        // ccmp w8, #1, #0, eq
        if (ArmCondition.NE) goto B25;
        return Result();

    B10:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B12:
        return Result();

    B13:
        // cmp w19, #2
        if (ArmCondition.EQ) goto B21;
        // cmp w19, #3
        if (ArmCondition.EQ) goto B23;
        // cmp w19, #0xb
        // ccmp w8, #1, #0, eq
        if (ArmCondition.NE) goto B25;
        return Result();

    B17:
        // cmn w8, #4
        if (ArmCondition.LO) goto B25;
        return Result();

    B19:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        return Result();

    B21:
        // cmn w8, #2
        if (ArmCondition.LO) goto B25;
        return Result();

    B23:
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        return Result();

    B25:
        return Result();

    B26:
        UnresolvedCall();
    }

    public static void FileterNavigateIcon(MysekaiSiteType siteType)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x20 == 0) goto B12;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.FilterTutorialNavigateIconBy);

    B12:
        UnresolvedCall();
    }

    public static void HideAllEditNavigation()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x19 == 0) goto B12;
        TailCall(Sekai.ScreenLayerMysekaiEditTutorialNavigate.StopAllNavigate);

    B12:
        UnresolvedCall();
    }

    public static void HideFingerNavigation()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x19 == 0) goto B12;
        TailCall(Sekai.ScreenLayerMysekaiEditTutorialNavigate.StopSwipeNavigate);

    B12:
        UnresolvedCall();
    }

    public static void HideNavigationIcon()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x19 == 0) goto B12;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.InvisibleAllNavigateIcon);

    B12:
        UnresolvedCall();
    }

    public static void NavigationIconReset()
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (x19 == 0) goto B12;
        TailCall(Sekai.Mysekai.ScreenLayerMysekaiHUD.VisibleAllNavigateIcon);

    B12:
        UnresolvedCall();
    }

    public static void ResetTutorialEditActionSelector()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.TutorialSetupEditSelectorEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

    public static UniTask SetupTutorialEditActionSelector()
    {
        // Async MoveNext: 1468 bytes, 82 blocks, 34 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x1
        // Async call: Sekai.Mysekai.TutorialSetupEditSelectorEventData..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Generated implementations: 3, 1704 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public static void ShowFingerSwipeNavigation(MysekaiSiteType siteType, GridPosition gridFrom, GridPosition gridTo, Vector3 swipeFrom, Vector3 swipeTo)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B25;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B24;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B24;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        if (x8 == 0) goto B25;
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToFieldPosition(/* … */);
        Mysekai.FieldPosition.ToVector3(/* … */);
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B25;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B25;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B21;
        goto B25;

    B20:
        CallIndirect(x8);
        if (x0 == 0) goto B25;

    B21:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B25;
        _ = UnityEngine.Transform.position;
        if (x19 == 0) goto B25;
        ScreenLayerMysekaiEditTutorialNavigate.SwipeNavigate(/* … */);

    B24:
        return;

    B25:
        UnresolvedCall();
    }

    public static void ShowFingerTapNavigation(MysekaiSiteType siteType, Vector3 pos)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B24;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B9;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        if (x8 == 0) goto B24;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B24;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B24;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 != 0) goto B21;
        goto B24;

    B20:
        CallIndirect(x8);
        if (x0 == 0) goto B24;

    B21:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B24;
        _ = UnityEngine.Transform.position;
        if (x19 == 0) goto B24;
        TailCall(Sekai.ScreenLayerMysekaiEditTutorialNavigate.TapNavigate);

    B24:
        UnresolvedCall();
    }

    public static bool get_RequireTutorial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        // cmp w8, #0
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

}
