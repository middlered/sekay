// Sekai.Mysekai.SketchUtility
namespace Sekai.Mysekai;

class SketchUtility
{
    public static UniTask ExecutePostUserMysekaiSketchApi(int fixtureID, Action<int> onSuccess, Action onCancel)
    {
        // Async MoveNext: 3468 bytes, 194 blocks, 76 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.DialogUtility.ShowCommonSubWindowDialog x3
        // Async call: Sekai.Mysekai.MysekaiHousingCompetition.MysekaiHousingCompetitionUtility.IsVisiting x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetitionMysekaiOwnerSketchService..ctor x1
        // Async call: Sekai.Mysekai.MysekaiHousingCompetitionMysekaiOwnerSketchService.ExecuteAsync x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayController.GetMysekaiHousingCompetitionSubmitData x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayController.IsExhibitionMode x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayController.get_MysekaiHousingExhibitionId x1
        // Async call: Sekai.Mysekai.MysekaiSketchService..ctor x2
        // Async call: Sekai.Mysekai.MysekaiSketchService.SendExhibitionSketchApi x1
        // Async call: Sekai.Mysekai.MysekaiSketchService.SendSketchApi x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.WordingManager.Get x3
        // Async call: System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        // Async call: System.String.Format x1
        // Generated implementations: 4, 3520 bytes total.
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

    public static List<FixtureController> GetCollideFixtureControllers()
    {
        // Generated implementations: 3, 708 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B76;
        Mysekai.ObjectCollisionManager.GetCollideObjectList(/* … */);
        if (w8 == 0) goto B7;
        if (x22 == 0) goto B8;

    B5:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B11;
        goto B76;

    B7:
        UnresolvedCall();
        if (x22 != 0) goto B5;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B76;

    B11:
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
        if (x0 == 0) goto B68;
        goto B20;

    B19:
        if (x22 == 0) goto B68;

    B20:
        if (x9 == 0) goto B24;

    B22:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B25;
        if (ArmCondition.NE) goto B22;

    B24:
        UnresolvedCall();
        goto B26;

    B25:

    B26:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if (x22 == 0) goto B70;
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
        if (x0 == 0) goto B37;
        // cmp w10, w9
        if (ArmCondition.LO) goto B67;
        // cmp x8, x1
        if (ArmCondition.NE) goto B67;

    B37:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B69;
        if (x0 == 0) goto B71;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B19;
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B72;
        _ = Mysekai.FixtureController.LocatedSiteType;
        // cmp w23, w0
        if (ArmCondition.NE) goto B19;
        _ = Mysekai.FixtureController.FixtureId;
        if ((w8 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();

    B44:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B73;
        MasterDataManager.GetMysekaiBlueprintByFixtureId(/* … */);
        if (x0 == 0) goto B19;
        if (x19 == 0) goto B74;
        UnresolvedCall();
        goto B19;

    B48:
        if (x22 == 0) goto B56;

    B49:
        if (x9 == 0) goto B53;

    B51:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B54;
        if (ArmCondition.NE) goto B51;

    B53:
        UnresolvedCall();
        goto B55;

    B54:

    B55:
        CallIndirect(x8);

    B56:
        if (x21 != 0) goto B77;
        // cmp w20, #5
        if (ArmCondition.EQ) goto B59;
        if (w20 != 0) goto B66;

    B59:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B76;
        if (x8 == 0) goto B76;
        if (x0 == 0) goto B76;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B76;
        _ = UnityEngine.Transform.position;
        if (x26 == 0) goto B76;
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B76;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.RemoveAll(/* … */);

    B66:
        return Result();

    B67:
        UnresolvedCall();
        goto B75;

    B68:
        UnresolvedCall();
        goto B75;

    B69:
        UnresolvedCall();
        goto B75;

    B70:
        UnresolvedCall();
        goto B75;

    B71:
        UnresolvedCall();
        goto B75;

    B72:
        UnresolvedCall();
        goto B75;

    B73:
        UnresolvedCall();
        goto B75;

    B74:
        UnresolvedCall();

    B75:

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;
        goto B93;

    B93:
        // cmp w1, #1
        if (ArmCondition.NE) goto B97;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B49;
        goto B56;

    B97:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private static bool HasSketchAbleFixture(UserMysekaiSiteHousingLayout housingLayout)
    {
        // Generated implementations: 1, 28 bytes total.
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
        if (x19 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B9:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B22;
        if (w8 == 0) goto B15;
        if (x21 != 0) goto B19;
        goto B16;

    B15:
        UnresolvedCall();
        if (x21 != 0) goto B19;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B19:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B21:
        return Result();

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B21;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool HasSketchAbleFixtureAtCurrentSite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B17;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B17;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B16;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B17;

    B9:
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w8 == 0) goto B12;
        Mysekai.SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(/* … */);
        if (x0 != 0) goto B13;
        goto B15;

    B12:
        UnresolvedCall();
        Mysekai.SiteLayoutUtility.GetUserMysekaiSiteHousingLayout(/* … */);
        if (x0 == 0) goto B15;

    B13:
        ApiData.UserMysekaiSiteHousingLayout.HasAnyFixtures(/* … */);
        if (w0 == 0) goto B15;
        TailCall(Sekai.Mysekai.SketchUtility.HasSketchAbleFixture);

    B15:
        return Result();

    B16:
        CallIndirect(x8);
        if (x0 != 0) goto B9;

    B17:
        UnresolvedCall();
    }

    public static bool HasTargetBluePrint(int bluePrintID)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        if (x19 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x8, #0
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    private static bool IsAbleToSketchFixture(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMysekaiBlueprintByFixtureId(/* … */);
        UnresolvedCall();
        if (x19 == 0) goto B7;
        if (w8 == 0) goto B7;
        if (x8 == 0) goto B8;
        goto B9;

    B7:
        return Result();

    B8:

    B9:
        Mysekai.SketchUtility.HasTargetBluePrint(/* … */);
        return Result();

    B10:
        UnresolvedCall();
    }

    public static bool IsFixtureCanSketch(int fixtureId, out MasterMysekaiBlueprint outBlueprint)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        MasterDataManager.GetMysekaiBlueprintByFixtureId(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B5;
        // cmp w8, #0
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    private static bool IsFixtureHasBluePrint(int fixtureId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        MasterDataManager.GetMysekaiBlueprintByFixtureId(/* … */);
        // cmp x0, #0
        return Result();

    B4:
        UnresolvedCall();
    }

    public static bool IsSketchAvailable()
    {
        // Generated implementations: 2, 416 bytes total.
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        if (x0 == 0) goto B32;
        _ = Mysekai.PlayerAvatarPresenter.UserId;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        _ = Mysekai.Multi.MysekaiMultiplayRoomController.Room;
        if (x0 == 0) goto B32;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B12;

    B11:

    B12:
        CallIndirect(x8);
        System.String.op_Inequality(/* … */);
        if (w0 == 0) goto B30;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        _ = Mysekai.MysekaiMultiplayController.UserMysekaiSiteHousingLayouts;
        if (x0 == 0) goto B30;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        MasterDataManager.GetMysekaiItems(/* … */);
        if (x0 == 0) goto B20;
        if (w8 == 0) goto B21;
        if (x21 != 0) goto B25;
        goto B22;

    B20:
        goto B26;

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
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);

    B26:
        if (x19 == 0) goto B32;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B31;
        // cmp w8, #0

    B30:
        return Result();

    B31:
        return Result();

    B32:
        UnresolvedCall();
    }

    private static void SendResult(APIState currentState, int mysekaiBlueprintId, Action<int> onSucsessApi)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        // cmp w21, #0x12
        if (ArmCondition.NE) goto B6;

    B2:
        if (x19 == 0) goto B4;
        CallIndirect(x8);

    B4:
        return;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        // cmp w21, #0x12
        if (ArmCondition.EQ) goto B2;

    B6:
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(CP.LogUtility.LogError);

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        goto B9;
    }

    public static void ShowBluePrintEmptyDialogIfNeed()
    {
        // Generated implementations: 2, 320 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiItemModel>(/* … */);
        if (x19 == 0) goto B15;
        // cmp w8, #0
        if (ArmCondition.LE) goto B5;
        return;

    B5:
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x19 == 0) goto B15;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B15;
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if (w8 == 0) goto B14;

    B11:
        Mysekai.MysekaiUtility.IsAllowedToOpenCrystalShop(/* … */);
        if (x19 == 0) goto B15;

    B12:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B13:
        UnresolvedCall();
        if (w8 != 0) goto B11;

    B14:
        UnresolvedCall();
        Mysekai.MysekaiUtility.IsAllowedToOpenCrystalShop(/* … */);
        if (x19 != 0) goto B12;

    B15:
        UnresolvedCall();
    }

    public static UniTask ShowSketchResultDialog(int mysekaiBlueprintId, Action onClose)
    {
        // Async MoveNext: 1352 bytes, 75 blocks, 32 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiGetResourceSubWindowDialog.Setup x1
        // Async call: Sekai.ScreenManager.ShowSubWindowDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.UserResource..ctor x1
        // Async call: System.Action..ctor x1
        // Async call: System.Delegate.Combine x1
        // Generated implementations: 2, 1364 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
