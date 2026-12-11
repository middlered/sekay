// Sekai.Mysekai.MysekaiFixtureUtility
namespace Sekai.Mysekai;

class MysekaiFixtureUtility
{
    static MysekaiFixtureUtility()
    {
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

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B16;
        if (w8 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        if (w8 == 0) goto B15;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B15;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B15;
        UnresolvedCall();
        if (x19 == 0) goto B16;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        if (w8 == 0) goto B15;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B15;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B15;
        UnresolvedCall();
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public static void AdjustStackPosition(FixtureController stackFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B15;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B9;
        goto B15;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B8:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;

    B9:
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.HI) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        Mysekai.FixtureController.GetUnderFixtureUid(/* … */);
        if (x20 == 0) goto B15;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B14;
        _ = Mysekai.FixtureController.StackHeight;
        TailCall(Sekai.Mysekai.FixtureController.AdjustStackPosition);

    B14:
        return;

    B15:
        UnresolvedCall();
    }

    public static void AdjustStackPosition(MysekaiSiteType siteType, MysekaiLayoutType layoutType, FixtureController fixtureController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;

    B6:
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B15;
        // cmp w8, #1
        if (ArmCondition.HI) goto B15;
        if (w8 == 0) goto B14;
        Mysekai.MysekaiFixtureUtility.GetUnderFixture(/* … */);
        if (x0 == 0) goto B15;

    B10:
        _ = Mysekai.FixtureController.StackHeight;
        TailCall(Sekai.Mysekai.FixtureController.AdjustStackPosition);

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B12:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.GetUnderFixture(/* … */);
        if (x0 != 0) goto B10;

    B15:
        return;
    }

    public static bool CanCleanUp(int fixtureId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;

    B4:
        MasterDataManager.GetMasterFixture(/* … */);
        if (w8 == 0) goto B11;
        if (x20 != 0) goto B12;
        goto B14;

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B4;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        if (x20 == 0) goto B14;

    B12:
        // cmp w8, #5
        if (ArmCondition.NE) goto B14;
        return Result();

    B14:
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        return Result();
    }

    private static bool CanMoveDoorActionPoint()
    {
        if ((w8 & (1UL << 0)) == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B5;

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 != 0) goto B6;
        goto B28;

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B28;

    B6:
        if (w8 == 0) goto B17;
        // cmp w8, #3
        if (ArmCondition.HI) goto B21;
        _ = Mysekai.Site.SiteManager.Instance;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B28;
        if (x19 == 0) goto B28;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B28;
        if (x9 == 0) goto B32;

    B13:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B33;
        if (ArmCondition.NE) goto B13;

    B32:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B23;
        goto B28;

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        Mysekai.FixtureManager.GetHouseView(/* … */);
        if (x0 == 0) goto B28;
        if (x0 != 0) goto B25;
        goto B28;

    B21:
        return Result();

    B33:
        CallIndirect(x9);
        if (x0 == 0) goto B28;

    B23:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;

    B25:
        _ = UnityEngine.Transform.position;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        if (x0 == 0) goto B28;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        TailCall(Sekai.Mysekai.MoveUtility.CanNavmeshMoveTargetPosition);

    B28:
        UnresolvedCall();
    }

    private static bool CanShowAvatarDressUpButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    private static bool CanShowBGMSelectButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        if (w8 == 0) goto B4;

    B2:
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        return Result();

    B3:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B4:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        return Result();
    }

    private static bool CanShowBirthdayCutSceneButton(MysekaiUniqueID uniqueId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        Mysekai.GameStateManager.HasContext(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B11;
        _ = Mysekai.FixtureController.FixtureId;
        TailCall(Sekai.Mysekai.MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId);

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private static bool CanShowChestButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B9:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        return Result();
    }

    private static bool CanShowConvertButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B9:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        return Result();
    }

    private static bool CanShowCraftToolButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B19;

    B17:
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B18:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B10;
        goto B12;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B20:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;

    B10:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        // cmn w8, #4
        if (ArmCondition.HI) goto B15;

    B12:
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        return Result();

    B15:
        return Result();

    B16:
        UnresolvedCall();
    }

    private static bool CanShowFixtureActionButton(MysekaiUniqueID uniqueID)
    {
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
        if (x0 == 0) goto B35;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B6;
        _ = Mysekai.FixtureController.ActionPoints;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 == 0) goto B48;
        if ((w8 & (1UL << 0)) == 0) goto B49;

    B43:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B50;
        goto B35;

    B6:
        System.String.Format(/* … */);
        if (x8 == 0) goto B47;
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B24:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B47:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;

    B8:
        if (w8 == 0) goto B25;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        goto B34;

    B48:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B43;

    B49:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;

    B50:
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B52;
        // cmp w8, #2
        if (ArmCondition.NE) goto B52;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        _ = Mysekai.FixtureController.UId;
        Mysekai.FixtureController.GetNearestPlayerLocatorIndex(/* … */);
        _ = Mysekai.FixtureController.ActionPoints;
        if (x0 == 0) goto B35;
        if (x9 == 0) goto B37;

    B19:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B38;
        if (ArmCondition.NE) goto B19;

    B37:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B28;
        goto B35;

    B52:

    B34:
        return Result();

    B38:
        CallIndirect(x9);
        if (x0 == 0) goto B35;

    B28:
        if (x0 == 0) goto B35;
        _ = UnityEngine.GameObject.transform;
        if (x0 == 0) goto B35;
        _ = UnityEngine.Transform.position;
        UnityEngine.AI.NavMesh.SamplePosition(/* … */);
        if (w0 == 0) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B35;
        if (x0 == 0) goto B35;
        _ = Mysekai.PlayerAvatarPresenter.Position;
        _ = UnityEngine.AI.NavMeshHit.position;
        Mysekai.MoveUtility.CanNavmeshMoveTargetPosition(/* … */);
        goto B34;

    B35:
        UnresolvedCall();
    }

    private static bool CanShowGateEditButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiFixtureUtility.CanShowTutorialGateEditButton(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.CanShowTutorialGateEditButton(/* … */);
        if (w0 == 0) goto B3;

    B6:
        if (w8 == 0) goto B8;
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        return Result();

    B8:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        return Result();
    }

    private static bool CanShowGateInvitationButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B3:
        if (w8 == 0) goto B9;

    B4:
        Mysekai.MysekaiFixtureUtility.CanShowTutorialGateEditButton(/* … */);
        if (w0 != 0) goto B10;
        goto B17;

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B8:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B9:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.CanShowTutorialGateEditButton(/* … */);
        if (w0 == 0) goto B17;

    B10:
        if (w8 == 0) goto B13;
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        goto B17;

    B13:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B17;

    B25:
        if ((w8 & (1UL << 0)) == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B27:
        if ((w8 & (1UL << 0)) == 0) goto B30;

    B17:
        return Result();

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B27;

    B29:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B30:
        if (w8 == 0) goto B32;
        TailCall(Sekai.Mysekai.MysekaiUtility.HasMysekaiColorfulPass);

    B32:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiUtility.HasMysekaiColorfulPass);
    }

    private static bool CanShowHouseEntryButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiFixtureUtility.CanShowTutorialHouseEntryButton(/* … */);
        if (w0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.CanShowTutorialHouseEntryButton(/* … */);
        if (w0 == 0) goto B10;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #1
        if (ArmCondition.NE) goto B10;
        if (w8 == 0) goto B11;
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.CanMoveDoorActionPoint);

    B10:
        return Result();

    B11:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.CanMoveDoorActionPoint);

    B12:
        UnresolvedCall();
    }

    private static bool CanShowLeaveMysekaiButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B13;

    B11:
        if ((w8 & (1UL << 0)) == 0) goto B14;

    B12:
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B4:
        return Result();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B13:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B4;

    B8:
        if (w8 == 0) goto B10;
        TailCall(Sekai.Mysekai.MysekaiMultiplayController.IsVisiting);

    B10:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiMultiplayController.IsVisiting);
    }

    private static bool CanShowMysekaiInfoButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B9:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        return Result();
    }

    private static bool CanShowSelectShopButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B9:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B10:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        return Result();
    }

    private static bool CanShowTalkActionButton(MysekaiUniqueID uniqueID)
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B9;
        UnresolvedCall();
        if (w8 == 0) goto B6;
        Mysekai.MysekaiFixtureUtility.CanShowTutorialTalkButton(/* … */);
        if (w0 != 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.CanShowTutorialTalkButton(/* … */);
        if (w0 == 0) goto B5;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x8, #0
        return Result();

    B9:
        UnresolvedCall();
    }

    private static bool CanShowTutorialCraftToolButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B10:
        // cmp w8, #1
        if (ArmCondition.NE) goto B7;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        // cmn w8, #3
        return Result();

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B12:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private static bool CanShowTutorialGateEditButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B17;
        if ((w8 & (1UL << 0)) == 0) goto B18;

    B16:
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        // cmp w8, #0x18
        if (ArmCondition.NE) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B20;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        // cmp w8, #0x18
        if (ArmCondition.HI) goto B20;
        return Result();

    B17:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B18:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.EQ) goto B3;

    B19:
        return Result();

    B20:
        return Result();

    B14:
        UnresolvedCall();
    }

    private static bool CanShowTutorialHouseEntryButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B30;
        if ((w8 & (1UL << 0)) == 0) goto B31;

    B29:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        goto B12;

    B30:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B29;

    B31:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        // cmp w8, #4
        if (ArmCondition.GT) goto B35;
        // cmp w9, #2
        if (ArmCondition.HS) goto B38;
        return Result();

    B35:
        // cmp w8, #5
        if (ArmCondition.EQ) goto B13;
        // cmp w8, #0xa
        if (ArmCondition.NE) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        // cmp w8, #2
        if (ArmCondition.NE) goto B12;
        return Result();

    B38:
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        // cmp w8, #2
        if (ArmCondition.NE) goto B20;
        return Result();

    B12:
        return Result();

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        // cmp w8, #2
        if (ArmCondition.NE) goto B16;
        return Result();

    B16:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        // cmp w8, #3
        return Result();

    B20:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        // cmp w8, #3
        if (ArmCondition.NE) goto B23;
        return Result();

    B23:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B27;
        // cmp w8, #4
        return Result();

    B27:
        UnresolvedCall();
    }

    private static bool CanShowTutorialLeaveMysekaiButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        return Result();
    }

    private static bool CanShowTutorialTalkButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B14:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B6;
        goto B11;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B16:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        // cmp w8, #4
        if (ArmCondition.NE) goto B11;
        return Result();

    B11:
        return Result();

    B12:
        UnresolvedCall();
    }

    private static Task CheckAndDownloadFixtureReactionData(CancellationToken token)
    {
        // Async MoveNext: 1244 bytes, 65 blocks, 25 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: Sekai.AssetBundleManager.CheckNeedsDownloadWithDependencies x1
        // Async call: Sekai.AssetManager.DownloadAssetBundle x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 4, 1372 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        _ = System.Runtime.CompilerServices.AsyncTaskMethodBuilder.Task;
        return Result();
    }

    private static bool CheckTargetSite(MysekaiUniqueID uniqueId)
    {
        // Generated implementations: 1, 164 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B13;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B7;
        _ = Mysekai.FixtureController.LocatedSiteType;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B13;
        // cmp w20, w8
        if (ArmCondition.NE) goto B12;

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B11;
        _ = Mysekai.NPCAvatarPresenter.CurrentSiteType;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B13;
        // cmp w19, w8
        if (ArmCondition.NE) goto B12;

    B11:
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    private static bool ContainsCharacter(MasterMysekaiFixture masterMysekaiFixture, MysekaiFixtureFilteredData fixtureFilteredData)
    {
        // Generated implementations: 2, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B23;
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

    B23:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B21;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        return Result();

    B5:
        if (x21 == 0) goto B21;
        if (w8 == 0) goto B10;
        Mysekai.MysekaiFixtureUtility.GetFixtureReactionData(/* … */);
        if (x0 == 0) goto B11;

    B8:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;

    B9:
        return Result();

    B10:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.GetFixtureReactionData(/* … */);
        if (x0 != 0) goto B8;

    B11:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B12:
        if (w8 == 0) goto B15;
        if (x22 != 0) goto B19;
        goto B16;

    B15:
        UnresolvedCall();
        if (x22 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        CharacterUtility.UncheckedCharacterUnitIdsToCheckedCharacterUnitIds(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B21:
        UnresolvedCall();
    }

    public static bool ContainsTag(MasterMysekaiFixture masterMysekaiFixture, int[] tagIds)
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B10;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B5:
        return Result();

    B6:
        if (x0 == 0) goto B5;
        _ = ApiData.MasterMysekaiFixture.FixtureTagIds;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;
        return Result();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B10:
        UnresolvedCall();
    }

    public static bool ContainsWord(MasterMysekaiFixture masterMysekaiFixture, string word)
    {
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;
        if (x20 == 0) goto B5;
        CP.Extensions.StringExtensions.RemoveSpace(/* … */);
        Extensions.StringExtensions.ContainsOptions(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;

    B3:
        return Result();

    B4:
        CP.Extensions.StringExtensions.RemoveSpace(/* … */);
        TailCall(Sekai.Extensions.StringExtensions.ContainsOptions);

    B5:
        UnresolvedCall();
    }

    public static int DirectionToRotation(Direction direction)
    {
        return Result();
    }

    public static CanvasSizeType GetCanvasTextureType(string assetbundleName)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        System.Text.RegularExpressions.Regex.IsMatch(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        System.Text.RegularExpressions.Regex.IsMatch(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B13:
        if (w8 == 0) goto B15;
        System.Text.RegularExpressions.Regex.IsMatch(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B9:
        return Result();

    B15:
        UnresolvedCall();
        System.Text.RegularExpressions.Regex.IsMatch(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        System.Text.RegularExpressions.Regex.IsMatch(/* … */);
        return Result();
    }

    private static Vector3 GetCenter(FixtureController[] fixtures)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;

    B5:
        if (x0 == 0) goto B8;
        _ = Mysekai.FixtureController.GlobalPosition;
        // cmp w20, w8
        if (ArmCondition.LT) goto B5;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private static RoadEditPlanningDirection GetDirection(RoadEditPlanningDirection prevDirection, FixtureController prevFixture, FixtureController currentFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B23;
        _ = Mysekai.FixtureController.Center;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B24;
        _ = Mysekai.FixtureController.Center;
        _ = Mysekai.FixtureController.Center;
        _ = Mysekai.FixtureController.Center;
        // cmp w22, w23, uxtb
        if (ArmCondition.EQ) goto B27;
        if (w8 == 0) goto B27;
        // cmp w19, #3
        if (ArmCondition.HS) goto B11;
        return Result();

    B27:
        // cmp w8, #0
        // cmp w22, w23, uxtb
        return Result();

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B17;

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B18;

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B13;

    B17:
        if (w8 == 0) goto B14;

    B18:
        if ((w8 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        CP.LogUtility.LogError(/* … */);

    B23:
        return Result();

    B24:
        UnresolvedCall();
    }

    public static MysekaiFixturePlaceableFlags GetFixturePlaceableFlags(MasterMysekaiFixture masterMysekaiFixture)
    {
        if (x0 == 0) goto B2;
        // tst w8, #0xfffffffb
        // cmp w8, #5
        // cmp w11, #2
        // cmp w8, #0
        // cmp w11, #2

    B2:
        return Result();
    }

    public static MysekaiFixturePlaceableFlags GetFixturePlaceableFlags(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterFixture(/* … */);
        if (w8 == 0) goto B6;
        if (x19 == 0) goto B7;

    B9:
        // tst w8, #0xfffffffb
        // cmp w8, #5
        // cmp w11, #2
        // cmp w8, #0
        // cmp w11, #2
        return Result();

    B6:
        UnresolvedCall();
        if (x19 != 0) goto B9;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static FixtureReactionData GetFixtureReactionData(int fixtureId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B67;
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

    B67:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B59;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B37;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B38;
        // cmp w8, #3
        if (ArmCondition.NE) goto B9;
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B15:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B39;
        AssetManager.DisposeWaitOfFrame(/* … */);
        if (x21 == 0) goto B40;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B65;
        UnresolvedCall();

    B65:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B34;
        UnresolvedCall();

    B34:
        if (w8 != 0) goto B66;
        UnresolvedCall();

    B66:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B37:
        UnresolvedCall();
        goto B61;

    B38:
        UnresolvedCall();
        goto B61;

    B39:
        UnresolvedCall();
        goto B61;

    B40:
        UnresolvedCall();
        goto B61;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;
        goto B53;

    B53:
        // cmp w1, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B59;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B59:
        UnresolvedCall();

    B60:
        UnresolvedCall();
        UnresolvedCall();

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static UniTask<FixtureReactionData> GetFixtureReactionDataAsync(int fixtureId, CancellationToken token)
    {
        // Async MoveNext: 1868 bytes, 96 blocks, 32 conditional branches.
        // Async call: CP.LogUtility.LogError x3
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.AssetManager.DisposeWaitOfFrame x1
        // Async call: Sekai.AssetManager.LoadAssetBundle x1
        // Async call: Sekai.Mysekai.MysekaiFixtureUtility.CheckAndDownloadFixtureReactionData x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x1
        // Async call: UnityEngine.Object.op_Equality x1
        // Generated implementations: 3, 1996 bytes total.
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
        return Result();
    }

    public static string GetFixtureThumbnailAssetBundleName(MasterMysekaiFixture fixture, int textureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B17;
        if (w8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;

    B6:
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B11;
        // cmp w8, #4
        if (ArmCondition.NE) goto B11;
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.AssetBundleNames.GetMysekaiSurfaceAppearanceThumbnail);

    B11:
        // cmp w8, #2
        if (ArmCondition.NE) goto B21;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        TailCall(Sekai.AssetBundleNames.GetMysekaiFixturePlantThumbnail);

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B16:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;

    B17:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w9 != 0) goto B23;
        UnresolvedCall();

    B23:
        AssetBundleNames.GetMysekaiFixtureThumbnail(/* … */);
        return Result();
    }

    public static string GetFixtureThumbnailFileName(MasterMysekaiFixture fixture, int textureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B23;
        if (w8 == 0) goto B7;
        if ((w8 & (1UL << 0)) == 0) goto B8;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B9;
        goto B23;

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B8:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;

    B9:
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B12;
        // cmp w8, #5
        if (ArmCondition.NE) goto B12;
        UnresolvedCall();
        goto B18;

    B12:
        if (w8 == 0) goto B21;
        if ((w8 & (1UL << 0)) == 0) goto B22;

    B14:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;

    B15:
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B19;
        // cmp w8, #4
        if (ArmCondition.NE) goto B19;
        UnresolvedCall();

    B18:
        goto B25;

    B19:
        // cmp w8, #2
        if (ArmCondition.NE) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        return Result();

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B14;

    B22:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B15;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        System.String.Format(/* … */);
        return Result();
    }

    public static string GetGridSizeText(MasterMysekaiFixture masterMysekaiFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B37;
        // cmp w10, #3
        if (ArmCondition.HS) goto B19;
        UnresolvedCall();
        if (x25 == 0) goto B37;
        UnresolvedCall();
        if (x20 == 0) goto B37;
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B8:
        if (w8 == 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B11:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B38;
        UnresolvedCall();
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        WordingManager.GetFormat(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B47;
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        Mysekai.MysekaiFixtureUtility.IsCustomFixtureGridSizeVariable(/* … */);
        if (w8 != 0) goto B46;
        goto B47;

    B19:
        if (w9 != 0) goto B35;
        UnresolvedCall();
        if (x25 == 0) goto B37;
        UnresolvedCall();
        if (x20 == 0) goto B37;
        if (x0 == 0) goto B24;
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B24:
        if (w8 == 0) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B39;

    B27:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B38;
        UnresolvedCall();
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        WordingManager.GetFormat(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B47;
        if (w8 != 0) goto B45;
        UnresolvedCall();

    B45:
        Mysekai.MysekaiFixtureUtility.IsCustomFixtureGridSizeVariable(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B47;

    B46:
        System.String.Concat(/* … */);
        goto B47;

    B35:

    B47:
        return Result();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetLayoutCostText(MasterMysekaiFixture masterFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        if (w8 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.GetLayoutCostText);

    B5:
        return Result();

    B6:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.GetLayoutCostText);
    }

    public static string GetLayoutCostText(int firstPutCost, int secondPutCost)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #0
        if (ArmCondition.GT) goto B5;
        // cmp w19, #0
        if (ArmCondition.GT) goto B5;
        return Result();

    B5:
        // cmp w19, #0
        if (ArmCondition.LE) goto B16;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B25;
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B26;

    B11:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B26;

    B14:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B24;
        UnresolvedCall();
        goto B23;

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        WordingManager.Get(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B25;
        if (x0 == 0) goto B21;
        UnresolvedCall();
        if (x0 == 0) goto B26;

    B21:
        if (w8 == 0) goto B24;
        UnresolvedCall();

    B23:
        CP.TextUtility.FormatText(/* … */);
        return Result();

    B24:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();

    B25:
        UnresolvedCall();
    }

    public static int GetMysekaiGateFixtureId()
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        MasterDataManager.GetMasterFixtures(/* … */);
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
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B12;
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public static MysekaiLayoutType GetPutLayoutType(int fixtureId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B7;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B8;
        goto B30;

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;

    B8:
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B30;
        // cmp w8, #4
        if (ArmCondition.NE) goto B11;
        return Result();

    B11:
        if (w8 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B17;
        goto B30;

    B15:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B16:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;

    B17:
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B19;
        if (w8 == 0) goto B31;

    B19:
        if (w8 == 0) goto B28;
        if ((w8 & (1UL << 0)) == 0) goto B29;

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B30;

    B22:
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B25;
        // cmp w8, #2
        if (ArmCondition.NE) goto B25;
        return Result();

    B25:
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        // cmp w0, #0
        return Result();

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B21;

    B29:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B22;

    B30:
        UnresolvedCall();

    B31:
        return Result();
    }

    public static int GetReactionCharacterCount(int fixtureId)
    {
        // Generated implementations: 1, 24 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiFixtureUtility.GetFixtureReactionData(/* … */);
        if (x0 != 0) goto B6;
        goto B7;

    B4:
        UnresolvedCall();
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
        Mysekai.MysekaiFixtureUtility.GetFixtureReactionData(/* … */);
        if (x0 == 0) goto B7;

    B6:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;

    B7:
        return Result();

    B8:
        if (w8 == 0) goto B11;
        if (x20 != 0) goto B15;
        goto B12;

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B15;

    B12:
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B15:
        System.Linq.Enumerable.SelectMany<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.Count<__Il2CppFullySharedGenericType>);
    }

    public static MasterMysekaiCustomFixture GetSampleCustomFixture(int fixtureId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterCustomFixtures(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B5:
        UnresolvedCall();

    B6:
        UnresolvedCall();
        goto B14;
        goto B10;
        goto B10;
        goto B10;

    B10:
        // cmp w1, #1
        if (ArmCondition.NE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B13;
        UnresolvedCall();
        return Result();

    B13:
        UnresolvedCall();
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static string GetSurfaceAppearanceAssetBundleName(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        return Result();

    B5:
        TailCall(Sekai.ClientConfig.Mysekai.get_DefaultMyRoomAssetBundleName);

    B6:
        UnresolvedCall();
    }

    public static FixtureController GetUnderFixture(MysekaiSiteType siteType, MysekaiLayoutType layoutType, FixtureController fixtureController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B47;
        Mysekai.Site.SiteManager.GetSite(/* … */);
        if (x0 == 0) goto B45;
        if (x9 == 0) goto B49;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B50;
        if (ArmCondition.NE) goto B6;

    B49:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B11;
        goto B47;

    B50:
        CallIndirect(x9);
        if (x0 == 0) goto B47;

    B11:
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B45;
        if (x26 == 0) goto B47;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B47;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B47;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B19;

    B18:

    B19:
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        // cmp w21, w8
        if (ArmCondition.GT) goto B46;
        if (w8 == 0) goto B24;
        goto B26;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        // cmp w24, w19
        if (ArmCondition.GT) goto B18;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        Mysekai.GridData.GetTileData(/* … */);
        if (w8 == 0) goto B34;
        _ = Mysekai.TileData.IsNullOrEmpty;
        if ((w0 & (1UL << 0)) != 0) goto B25;
        goto B35;

    B34:
        UnresolvedCall();
        _ = Mysekai.TileData.IsNullOrEmpty;
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B35:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        _ = Mysekai.TileData.UId;
        _ = Mysekai.FixtureController.UId;
        if (w8 == 0) goto B40;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;
        goto B41;

    B40:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B25;

    B41:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B43;
        UnresolvedCall();

    B43:
        _ = Mysekai.TileData.UId;
        if (x25 == 0) goto B47;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B25;

    B45:
        return Result();

    B46:
        goto B45;

    B47:
        UnresolvedCall();
    }

    public static bool HasDefaultDataFixture(int genreId)
    {
        // cmp w0, #0xb
        // ccmp w8, #2, #0, ne
        return Result();
    }

    public static bool HasFixtureBonus(int fixtureId)
    {
        // Generated implementations: 1, 376 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMysekaiFixtureGameCharacterGroupPerformanceBonuses(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        if (x21 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool IsActionButtonTypeAvailable(PlayerActionButtonType actionButtonType, MysekaiUniqueID uniqueId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B80:
        Mysekai.MysekaiFixtureUtility.CheckTargetSite(/* … */);
        if (w0 == 0) goto B104;
        goto B6;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B80;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.CheckTargetSite(/* … */);
        if (w0 == 0) goto B104;

    B6:
        // cmp w19, #0x17
        if (ArmCondition.HI) goto B79;
        TailJumpIndirect(x11);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.CanShowFixtureActionButton);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.CanShowHouseEntryButton);
        if (w8 == 0) goto B57;
        if ((w8 & (1UL << 0)) == 0) goto B58;
        goto B71;
        goto B73;
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.CanShowBirthdayCutSceneButton);
        if (w8 != 0) goto B105;
        UnresolvedCall();
        goto B105;
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.CanShowLeaveMysekaiButton);
        if (w8 == 0) goto B76;
        if ((w8 & (1UL << 0)) == 0) goto B98;

    B92:
        if (w8 == 0) goto B99;

    B93:
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B104;
        goto B100;
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.CanShowTalkActionButton);
        if (w8 == 0) goto B60;
        if ((w8 & (1UL << 0)) == 0) goto B61;

    B22:
        if (w8 == 0) goto B62;

    B23:
        Mysekai.MysekaiFixtureUtility.CanShowTutorialGateEditButton(/* … */);
        if (w0 == 0) goto B104;
        goto B63;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.CanShowCraftToolButton);
        if (w8 == 0) goto B67;
        if ((w8 & (1UL << 0)) != 0) goto B71;
        goto B68;
        if (w8 != 0) goto B56;
        UnresolvedCall();

    B56:
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.CanShowGateInvitationButton);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        if ((w8 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        goto B63;
        if (w8 == 0) goto B70;
        if ((w8 & (1UL << 0)) != 0) goto B71;
        goto B74;

    B57:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B71;

    B58:
        UnresolvedCall();
        if (w8 != 0) goto B72;

    B97:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B104;
        goto B105;

    B76:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B92;

    B98:
        UnresolvedCall();
        if (w8 != 0) goto B93;

    B99:
        UnresolvedCall();
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B104;

    B100:
        if ((w8 & (1UL << 0)) != 0) goto B102;
        UnresolvedCall();

    B102:
        goto B108;

    B60:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B61:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B62:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.CanShowTutorialGateEditButton(/* … */);
        if (w0 == 0) goto B104;

    B63:
        if (w8 != 0) goto B103;
        UnresolvedCall();

    B103:
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        goto B73;

    B67:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B71;

    B68:
        UnresolvedCall();
        if (w8 != 0) goto B72;
        goto B97;

    B70:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B74;

    B71:
        if (w8 == 0) goto B97;

    B72:
        Mysekai.MysekaiMultiplayController.IsVisiting(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B105;

    B104:

    B73:
        return Result();

    B105:
        if ((w8 & (1UL << 0)) != 0) goto B107;
        UnresolvedCall();

    B107:

    B108:
        goto B73;

    B74:
        UnresolvedCall();
        if (w8 != 0) goto B72;
        goto B97;

    B79:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CP.LogUtility.LogError(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.ArgumentOutOfRangeException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool IsAppearance(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #4

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsAvatarDressUpFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterSystemFixture(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #7

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool IsBirthDayCutSceneFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterSystemFixtureByFixtureId(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, #8
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterBirthdayParty(/* … */);
        if (x0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterMysekaiBirthdayCutSceneByExternalId(/* … */);
        // cmp x0, #0

    B9:
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public static bool IsBirthDayFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterSystemFixtureByFixtureId(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #8

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsBlock(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B9;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public static bool IsCanvasFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #7

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsChest(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterSystemFixture(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #1

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool IsCollectionFixture(MysekaiCustomFixtureType fixtureType)
    {
        // cmp w0, #3
        return Result();
    }

    public static bool IsConvertFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterSystemFixture(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #4

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool IsCraftTool(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterSystemFixture(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #0

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool IsCurrentFixtureMysekaiSettableSiteType(MasterMysekaiFixture masterMysekaiFixture, MysekaiSiteType mysekaiSiteType)
    {
        if (x0 == 0) goto B2;
        // cmp w10, #2
        // cmp w1, #1
        // cmp w1, #0
        // cmp w8, #0
        // cmp w8, #1
        // cmp w8, #2

    B2:
        return Result();
    }

    public static bool IsCustomFixture(MasterMysekaiBlueprint masterMysekaiBlueprint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        ApiData.MasterMysekaiBlueprint.IsFixtureType(/* … */);
        if (w0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #1

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool IsCustomFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #1

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsCustomFixtureBondsHonor(int customFixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #4

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsCustomFixtureCollection(int customFixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #0

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private static bool IsCustomFixtureGridSizeVariable(MasterMysekaiFixture masterMysekaiFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B7;
        if (x0 == 0) goto B7;
        MasterDataManager.GetMasterCustomFixtureList(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B6;
        // cmp w8, #3
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public static bool IsCustomFixtureHonor(int customFixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #3

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsCustomFixturePenlight(int customFixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #2

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsCustomFixturePhoto(int customFixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #1

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsCustomFixtureRecordJacket(int customFixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterCustomFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #5

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsFence(int fixtureId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;

    B4:
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B6;
        // cmp w8, #1

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B4;

    B10:
        UnresolvedCall();
    }

    public static bool IsFiltered(MasterMysekaiFixture masterMysekaiFixture, MysekaiFixtureFilteredData fixtureFilteredData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B12;
        if (w8 == 0) goto B6;
        Mysekai.MysekaiFixtureUtility.IsNotCreated(/* … */);
        if (w0 != 0) goto B7;
        goto B12;

    B6:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsNotCreated(/* … */);
        if (w0 == 0) goto B12;

    B7:
        if (w8 == 0) goto B11;
        Mysekai.MysekaiFixtureUtility.ContainsTag(/* … */);
        if (w0 == 0) goto B12;

    B9:
        if (w8 == 0) goto B13;
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.ContainsCharacter);

    B11:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.ContainsTag(/* … */);
        if (w0 != 0) goto B9;

    B12:
        return Result();

    B13:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.ContainsCharacter);
    }

    public static bool IsFloorAppearance(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #5

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsFloorAppearanceFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #5
        // ccmp w9, #4, #0, eq

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsFloorSettableType(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #1

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsGateFixture(MasterMysekaiFixture masterFixture)
    {
        if (x0 == 0) goto B2;
        // cmp w8, #5

    B2:
        return Result();
    }

    public static bool IsGateFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterFixture(/* … */);
        if (w8 == 0) goto B6;
        if (x19 == 0) goto B7;

    B5:
        // cmp w8, #5
        return Result();

    B6:
        UnresolvedCall();
        if (x19 != 0) goto B5;

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool IsGimmickFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #1

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsHomeFixture(MasterMysekaiFixture masterFixture)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterSystemFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #2

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsHomeFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B9;
        if (w8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B6:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;

    B7:
        MasterDataManager.GetMasterSystemFixture(/* … */);
        if (x0 == 0) goto B9;
        // cmp w8, #2

    B9:
        return Result();

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B6;

    B11:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    public static bool IsJoint(int fixtureId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsRoad(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B8;
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.IsFence);

    B8:
        UnresolvedCall();
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.IsFence);
    }

    public static bool IsListUncountedFixtures(int mysekaiFixtureId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiFixtureUtility.IsBlock(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsBlock(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B9;
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B8:
        return Result();

    B9:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;

    B10:
        if (w8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B12:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;

    B13:
        MasterDataManager.GetMasterFixture(/* … */);
        if (w8 == 0) goto B19;
        if (x19 == 0) goto B20;

    B15:
        // cmp w8, #5
        return Result();

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B12;

    B17:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B13;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();
        if (x19 != 0) goto B15;

    B20:
        return Result();
    }

    public static bool IsLoopGimmickFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #1

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsMusicPlay(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterSystemFixture(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #6

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool IsMysekaiInfo(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterSystemFixture(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, #5

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    private static bool IsNotCreated(MasterMysekaiFixture masterMysekaiFixture, MysekaiFixtureFilteredData fixtureFilteredData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        // cmp w8, #1
        if (ArmCondition.NE) goto B12;
        if (x19 == 0) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        // cmp w20, #7
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B13;
        UserDataManager.GetUserMysekaiCanvas(/* … */);
        if (x0 == 0) goto B12;
        return Result();

    B9:
        if (x0 == 0) goto B13;
        UserDataManager.GetUserMysekaiFixture(/* … */);
        if (x0 == 0) goto B12;
        return Result();

    B12:
        return Result();

    B13:
        UnresolvedCall();
    }

    public static bool IsNotPlaceFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #4
        return Result();

    B5:
        UnresolvedCall();
    }

    public static bool IsOnOtherFixture(FixtureController targetController)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B13;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;

    B6:
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B8;
        if (w8 == 0) goto B14;

    B8:
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        // cmp w8, #0
        return Result();

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B5;

    B12:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B6;

    B13:
        UnresolvedCall();

    B14:
        return Result();
    }

    public static bool IsOneShotGimmickFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #3

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsPlant(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #2

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsPutBase(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // tst w8, #0xfffffffd

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsPutTarget(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #2

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsRoad(int fixtureId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;

    B4:
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B6;
        // cmp w8, #2

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B4;

    B10:
        UnresolvedCall();
    }

    public static bool IsRug(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #2

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsRugSettableType(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #2

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsSecretShopFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterSystemFixtureByFixtureId(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #3

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsSelectMysekaiFixtureHandleType(MysekaiFixtureHandleType selectType, int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, w19

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsSelectMysekaiFixtureHandleType(MysekaiFixtureHandleType[] selectTypes, int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        System.Linq.Enumerable.Contains<__Il2CppFullySharedGenericType>(/* … */);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsSelectableFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return Result();

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (w8 == 0) goto B10;
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B12;
        goto B14;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B11:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;

    B12:
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B14;
        // cmp w8, #4
        return Result();

    B14:
        UnresolvedCall();
    }

    public static bool IsSystemFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMasterSystemFixtureByFixtureId(/* … */);
        // cmp x0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public static bool IsSystemFixture(int fixtureId, MysekaiSystemFixtureType systemFixtureType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterSystemFixture(/* … */);
        if (x0 == 0) goto B7;
        // cmp w8, w19

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static bool IsTimeLineFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #2

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsTransparentBlock(int fixtureId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B9;

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;

    B4:
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B6;
        // cmp w8, #6

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B3;

    B9:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B4;

    B10:
        UnresolvedCall();
    }

    public static bool IsWallAppearance(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #4

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsWallAppearanceFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #4
        // ccmp w9, #4, #0, eq

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsWallSettableType(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B5;
        // cmp w8, #0

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static bool IsWarpPointFixture(int fixtureId)
    {
        return Result();
    }

    public static bool IsYoungPlant(int fixtureId)
    {
        // Generated implementations: 1, 36 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMasterFixture(/* … */);
        if (x0 == 0) goto B8;
        // cmp w8, #2
        if (ArmCondition.NE) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        MasterDataManager.GetMysekaiFixturePlants(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static Dictionary<AdditionalTextureConstants.AdditionalTextureType, List<Texture2D>> LoadAdditionalTextures(AssetBundleLoader fixtureLoader, string baseTextureName, int textureId)
    {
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiFixtureUtility.LoadEmissionColorVariationTexture(/* … */);
        if (x23 == 0) goto B20;
        UnresolvedCall();
        if (x19 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x26 == 0) goto B20;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B11;

    B10:
        // cmp x27, x8
        if (ArmCondition.GE) goto B19;

    B11:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.MysekaiFixtureUtility.LoadTexture(/* … */);
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;
        goto B17;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B10;

    B17:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B20;
        UnresolvedCall();
        goto B10;

    B19:
        return Result();

    B20:
        UnresolvedCall();
    }

    public static Texture2D LoadEmissionColorVariationTexture(AssetBundleLoader fixtureLoader, string baseTextureName, int textureId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x0 != 0) goto B6;
        goto B17;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x0 == 0) goto B17;

    B6:
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B17;
        // cmp w8, #1
        if (ArmCondition.LT) goto B15;

    B9:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        Mysekai.MysekaiFixtureUtility.LoadTexture(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        // cmp x25, x8
        if (ArmCondition.LT) goto B9;

    B15:

    B16:
        return Result();

    B17:
        UnresolvedCall();
    }

    public static Texture2D LoadTexture(AssetBundleLoader fixtureLoader, string baseTextureName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        UnityEngine.Object.op_Equality(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

    public static Texture2D LoadTexture(AssetBundleLoader fixtureLoader, string baseTextureName, int textureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        Mysekai.MysekaiFixtureUtility.LoadTexture(/* … */);
        return Result();
    }

    public static int RotationCountToRotation(int count)
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B11:
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 == 0) goto B15;

    B12:
        System.Enum.GetValues(/* … */);
        if (x0 == 0) goto B3;

    B7:
        _ = System.Array.Length;
        return Result();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        System.Type.GetTypeFromHandle(/* … */);
        if (w9 != 0) goto B12;

    B15:
        UnresolvedCall();
        System.Enum.GetValues(/* … */);
        if (x0 != 0) goto B7;

    B3:
        UnresolvedCall();
    }

    public static Direction RotationToDirection(Vector3 rotation)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B10;

    B9:
        if ((w8 & (1UL << 0)) == 0) goto B11;

    B2:
        if (w8 == 0) goto B8;

    B4:
        // fcmp s8, #0.0
        // fcmp s1, s0
        return Result();

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B10:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B11:
        UnresolvedCall();
        if (w8 != 0) goto B4;

    B8:
        UnresolvedCall();
        goto B4;
    }

    public static Direction RotationToDirection(float yaw)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();

    B7:
        if (w8 != 0) goto B2;
        UnresolvedCall();

    B2:
        // fcmp s8, #0.0
        // fcmp s1, s0
        return Result();
    }

    public static void SetFloorTextureAndMaterial(AssetBundleLoader loader, string assetBundleName, FloorView floorView)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Text.RegularExpressions.Regex>(/* … */);
        if (x21 == 0) goto B20;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B5:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B16;
        if ((w8 & (1UL << 0)) == 0) goto B17;

    B7:
        if (w8 == 0) goto B18;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B14:
        if (x20 == 0) goto B20;
        TailCall(Sekai.Mysekai.FloorView.ChangeFloorAppearance);

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B17:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B18:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B20:
        UnresolvedCall();
    }

    public static void SetWallTextureAndMaterial(AssetBundleLoader loader, string assetBundleName, List<WallView> wallViews)
    {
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
        UnresolvedCall();
        CallConstructor<System.Text.RegularExpressions.Regex>(/* … */);
        if (x20 == 0) goto B31;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 == 0) goto B13;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B14;

    B5:
        System.String.Concat(/* … */);
        if (x8 == 0) goto B26;
        if ((w8 & (1UL << 0)) == 0) goto B27;

    B7:
        if (w8 == 0) goto B28;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        TailCall(CP.LogUtility.LogError);

    B13:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B5;

    B14:
        if (x21 == 0) goto B31;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B38;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B38:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B30;
        Mysekai.WallView.ChangeWallAppearance(/* … */);
        goto B16;

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B7;

    B27:
        UnresolvedCall();
        if (w8 != 0) goto B8;

    B28:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        goto B34;
        goto B34;
        goto B34;

    B34:
        // cmp w1, #1
        if (ArmCondition.NE) goto B37;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B25;
        UnresolvedCall();

    B37:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static void ShowDifferentDirectionEffect(FixtureController[] fixtureControllers, int index, Vector3Int size, bool clone)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        System.Index.op_Implicit(/* … */);
        System.Range.EndAt(/* … */);
        System.Runtime.CompilerServices.RuntimeHelpers.GetSubArray<__Il2CppFullySharedGenericType>(/* … */);
        if (w9 != 0) goto B7;
        UnresolvedCall();

    B7:
        Mysekai.MysekaiFixtureUtility.ShowFieldPutCenterEffect(/* … */);
        System.Index.op_Implicit(/* … */);
        System.Range.StartAt(/* … */);
        System.Runtime.CompilerServices.RuntimeHelpers.GetSubArray<__Il2CppFullySharedGenericType>(/* … */);
        TailCall(Sekai.Mysekai.MysekaiFixtureUtility.ShowFieldPlacementEffect);
    }

    public static void ShowFieldPlacementEffect(FixtureController[] fixtureControllers, bool clone = false)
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
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B59;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 == 0) goto B60;
        // cmp w8, #1
        if (ArmCondition.LT) goto B91;
        goto B10;

    B64:
        CP.LogUtility.LogError(/* … */);

    B9:
        // cmp x22, x8
        if (ArmCondition.GE) goto B91;

    B10:
        if (w8 == 0) goto B13;
        Mysekai.MysekaiFixtureUtility.GetDirection(/* … */);
        if (x27 != 0) goto B14;
        goto B65;

    B13:
        UnresolvedCall();
        Mysekai.MysekaiFixtureUtility.GetDirection(/* … */);
        if (x27 == 0) goto B65;

    B14:
        if (w26 == 0) goto B65;
        // cmp w26, w0
        if (ArmCondition.NE) goto B92;

    B65:
        // cmp w0, #1
        if (ArmCondition.GT) goto B75;
        if (w0 == 0) goto B84;
        // cmp w0, #1
        if (ArmCondition.NE) goto B87;
        if (x27 == 0) goto B34;
        if (x25 == 0) goto B60;
        _ = Mysekai.FixtureController.Center;
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        _ = Mysekai.FixtureController.Center;
        if ((w8 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();

    B73:
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        // cmp w8, #0
        goto B9;

    B75:
        // cmp w0, #2
        if (ArmCondition.NE) goto B86;
        if (x27 == 0) goto B28;
        if (x25 == 0) goto B60;
        _ = Mysekai.FixtureController.Center;
        if (w8 != 0) goto B80;
        UnresolvedCall();

    B80:
        _ = Mysekai.FixtureController.Center;
        if ((w8 & (1UL << 0)) != 0) goto B82;
        UnresolvedCall();

    B82:
        if (w8 != 0) goto B38;
        UnresolvedCall();

    B38:
        // cmp w8, #0
        goto B9;

    B84:
        if (x25 == 0) goto B60;
        _ = Mysekai.FixtureController.CurrentGridSize;
        goto B9;

    B86:
        // cmp w0, #3
        if (ArmCondition.EQ) goto B95;

    B87:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B39;
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B22:
        if (w8 == 0) goto B41;

    B23:
        if ((w8 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        if (w8 != 0) goto B64;
        UnresolvedCall();
        goto B64;

    B28:
        if (x25 == 0) goto B60;
        _ = Mysekai.FixtureController.CurrentGridSize;
        goto B9;

    B34:
        if (x25 == 0) goto B60;
        _ = Mysekai.FixtureController.CurrentGridSize;
        goto B9;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B22;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B23;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B91:
        if (w8 != 0) goto B55;
        UnresolvedCall();

    B55:
        Mysekai.MysekaiFixtureUtility.ShowFieldPutCenterEffect(/* … */);
        goto B59;

    B92:
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:

    B94:
        Mysekai.MysekaiFixtureUtility.ShowDifferentDirectionEffect(/* … */);

    B59:
        return;

    B95:
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        goto B94;

    B60:
        UnresolvedCall();
    }

    private static void ShowFieldPutCenterEffect(FixtureController[] fixtureControllers, Vector3Int size, bool clone = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();

    B7:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B11;
        if ((w8 & (1UL << 0)) == 0) goto B12;

    B9:
        if (x23 != 0) goto B13;
        goto B3;

    B11:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;

    B12:
        UnresolvedCall();
        if (x23 == 0) goto B3;

    B13:
        // cmp w8, #1
        if (ArmCondition.LT) goto B17;

    B15:
        if (x0 == 0) goto B3;
        _ = Mysekai.FixtureController.GlobalPosition;
        // cmp x24, w8, sxtw
        if (ArmCondition.LT) goto B15;

    B17:
        if (x22 == 0) goto B3;
        _ = Mysekai.FixtureController.PutSoundId;
        Mysekai.MysekaiFixtureUtility.ShowFieldPutEffect(/* … */);
        return;

    B3:
        UnresolvedCall();
    }

    public static void ShowFieldPutEffect(Vector3Int gridSize, Vector3 position, int putSoundId, bool clone = false)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B4:
        if (w8 == 0) goto B13;

    B5:
        if (x0 == 0) goto B14;

    B6:
        Mysekai.Site.FixturePutEffect.ShowFieldPutEffect(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B10:
        Mysekai.Site.FixturePutEffect.Create(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        if (x0 != 0) goto B6;

    B14:
        UnresolvedCall();
    }

    public static void ShowWallPutEffect(Vector3Int currentGridSize, Vector3 globalPosition, Direction layoutDataDirection, int modelPutSoundId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        if (w8 == 0) goto B9;

    B3:
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B4:
        if (w8 == 0) goto B13;

    B5:
        if (x0 == 0) goto B14;

    B6:
        Mysekai.Site.FixturePutEffect.ShowWallPutEffect(/* … */);
        TailCall(Cysharp.Threading.Tasks.UniTaskExtensions.Forget);

    B7:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B4;

    B10:
        Mysekai.Site.FixturePutEffect.Create(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        if (w8 != 0) goto B5;

    B13:
        UnresolvedCall();
        if (x0 != 0) goto B6;

    B14:
        UnresolvedCall();
    }

}
