// Sekai.Mysekai.SiteLayoutEditor
namespace Sekai.Mysekai;

class SiteLayoutEditor
{
    public SiteLayoutEditor()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        TailCall(System.Object..ctor);
    }

    private void Cancel(CommonMultiButtonDialog dialog)
    {
        // Generated implementations: 1, 4 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B7;
        DialogBase.remove_OnClose(/* … */);
        CallIndirect(x9);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        UnresolvedCall();
    }

    public void ChangeLayoutType(MysekaiLayoutType type)
    {
        return;
    }

    private void ChangeSiteEnvironment(Nullable<int> phenomenaId)
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.SiteEnvironmentUtility.GetFixedHomesitePhenomenaId(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B6;
        goto B7;

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B7;

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.EQ) goto B14;
        if (w8 == 0) goto B23;
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B15;

    B11:
        if (x21 == 0) goto B16;

    B12:
        if (x20 == 0) goto B19;

    B13:
        UnresolvedCall();

    B14:
        return;

    B23:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B11;

    B15:
        UnresolvedCall();
        if (x21 != 0) goto B12;

    B16:
        if (w9 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B13;

    B19:
        UnresolvedCall();
    }

    public void ChangeState(EditTarget target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        FSM.StateMachine<__Il2CppFullySharedGenericType>.ChangeTo(/* … */);
        return;

    B4:
        UnresolvedCall();
    }

    public bool CheckErrorAnimationSpace(FixtureController fixture, MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B14;
        if (x0 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.SiteLayoutEditor.HasAnimationSpace(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B19;
        goto B13;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public MysekaiLayoutStatus CheckSaveLayout(bool shouldValidateCutsceneArea = true)
    {
        // Generated implementations: 2, 272 bytes total.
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
        if (w20 == 0) goto B4;
        Mysekai.SiteLayoutEditor.TryValidateCutsceneArea(/* … */);
        if (w0 == 0) goto B11;

    B4:
        if (x0 == 0) goto B138;
        UnresolvedCall();
        if (x20 == 0) goto B14;
        if (x9 == 0) goto B10;

    B8:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B8;

    B10:
        UnresolvedCall();
        goto B13;

    B11:
        goto B135;

    B12:

    B13:
        CallIndirect(x8);

    B14:
        if (x0 == 0) goto B138;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (w0 == 0) goto B38;

    B16:
        if (x8 == 0) goto B138;
        if (x0 == 0) goto B138;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B19:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B42;
        if ((w9 & (1UL << 0)) != 0) goto B178;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B24;
        goto B25;

    B178:
        if ((w9 & (1UL << 0)) != 0) goto B25;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;
        if (x21 == 0) goto B136;
        _ = Mysekai.FixtureController.UId;
        if (x20 == 0) goto B137;
        Mysekai.MysekaiSiteModel.GetPlacedLayoutType(/* … */);
        // cmp w0, #1
        if (ArmCondition.EQ) goto B46;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        Mysekai.SiteLayoutUtility.IsValidPutStatus(/* … */);
        if (w0 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = Mysekai.FixtureController.FixtureId;
        if (x19 == 0) goto B139;
        MasterDataManager.GetMasterFixture(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B99;
        if (x19 == 0) goto B140;
        if (x23 == 0) goto B101;
        UnresolvedCall();
        if (x0 != 0) goto B101;
        UnresolvedCall();
        UnresolvedCall();
        goto B150;

    B38:
        if (x8 == 0) goto B138;
        if (w8 == 0) goto B49;
        if (x21 != 0) goto B53;
        goto B50;

    B42:
        goto B126;

    B43:
        if (x8 == 0) goto B80;
        if ((w8 & (1UL << 0)) == 0) goto B81;
        goto B82;

    B46:
        if (x8 == 0) goto B89;
        if ((w8 & (1UL << 0)) == 0) goto B90;
        goto B91;

    B49:
        UnresolvedCall();
        if (x21 != 0) goto B53;

    B50:
        if (w9 != 0) goto B52;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B53:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B59;
        if (x8 == 0) goto B138;
        if (w8 == 0) goto B71;
        if (x21 == 0) goto B72;

    B57:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;
        goto B75;

    B59:
        if (x8 == 0) goto B64;
        if ((w8 & (1UL << 0)) != 0) goto B65;

    B61:
        UnresolvedCall();
        if (w8 != 0) goto B66;

    B62:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B67;
        goto B68;

    B64:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B61;

    B65:
        if (w8 == 0) goto B62;

    B66:
        if ((w8 & (1UL << 0)) != 0) goto B68;

    B67:
        UnresolvedCall();

    B68:
        if (w8 != 0) goto B70;
        UnresolvedCall();

    B70:
        goto B134;

    B71:
        UnresolvedCall();
        if (x21 != 0) goto B57;

    B72:
        if (w9 != 0) goto B74;
        UnresolvedCall();

    B74:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B16;

    B75:
        if (x8 == 0) goto B127;
        if ((w8 & (1UL << 0)) != 0) goto B128;

    B77:
        UnresolvedCall();
        if (w8 != 0) goto B129;

    B78:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B130;
        goto B131;

    B80:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B82;

    B81:
        UnresolvedCall();

    B82:
        if (w8 != 0) goto B84;
        UnresolvedCall();

    B84:
        if ((w8 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();

    B86:
        if (w8 != 0) goto B88;
        UnresolvedCall();

    B88:
        CP.LogUtility.LogError(/* … */);
        goto B98;

    B89:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B91;

    B90:
        UnresolvedCall();

    B91:
        if (w8 != 0) goto B93;
        UnresolvedCall();

    B93:
        if ((w8 & (1UL << 0)) != 0) goto B95;
        UnresolvedCall();

    B95:
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        CP.LogUtility.LogError(/* … */);

    B98:
        goto B126;

    B99:
        if (x19 == 0) goto B140;

    B101:
        if (w8 == 0) goto B141;
        UnresolvedCall();
        _ = Mysekai.FixtureController.FixtureId;
        UnresolvedCall();
        if (x0 == 0) goto B104;
        UnresolvedCall();
        if (x0 == 0) goto B146;

    B104:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B142;
        UnresolvedCall();
        _ = Mysekai.FixtureController.ColorId;
        UnresolvedCall();
        if (x0 == 0) goto B107;
        UnresolvedCall();
        if (x0 == 0) goto B147;

    B107:
        // cmp w8, #2
        if (ArmCondition.LS) goto B143;
        UnresolvedCall();
        _ = Mysekai.FixtureController.AssetBundleName;
        if (x0 == 0) goto B110;
        UnresolvedCall();
        if (x0 == 0) goto B148;

    B110:
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B144;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B113;
        UnresolvedCall();
        if (x0 == 0) goto B149;

    B113:
        // cmp w8, #4
        if (ArmCondition.LS) goto B145;
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B117;
        if ((w8 & (1UL << 0)) == 0) goto B118;
        goto B119;

    B117:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B119;

    B118:
        UnresolvedCall();

    B119:
        if (w8 != 0) goto B121;
        UnresolvedCall();

    B121:
        if ((w8 & (1UL << 0)) != 0) goto B123;
        UnresolvedCall();

    B123:
        if (w8 != 0) goto B125;
        UnresolvedCall();

    B125:
        CP.LogUtility.LogError(/* … */);

    B126:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        goto B135;

    B127:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B77;

    B128:
        if (w8 == 0) goto B78;

    B129:
        if ((w8 & (1UL << 0)) != 0) goto B131;

    B130:
        UnresolvedCall();

    B131:
        if (w8 != 0) goto B133;
        UnresolvedCall();

    B133:

    B134:
        CP.LogUtility.LogError(/* … */);

    B135:
        return Result();

    B136:
        UnresolvedCall();
        goto B150;

    B137:
        UnresolvedCall();
        goto B150;

    B138:
        UnresolvedCall();

    B139:
        UnresolvedCall();
        goto B150;

    B140:
        UnresolvedCall();
        goto B150;

    B141:
        UnresolvedCall();
        goto B150;

    B142:
        UnresolvedCall();
        goto B150;

    B143:
        UnresolvedCall();
        goto B150;

    B144:
        UnresolvedCall();
        goto B150;

    B145:
        UnresolvedCall();
        goto B150;

    B146:
        UnresolvedCall();
        UnresolvedCall();
        goto B150;

    B147:
        UnresolvedCall();
        UnresolvedCall();
        goto B150;

    B148:
        UnresolvedCall();
        UnresolvedCall();
        goto B150;

    B149:
        UnresolvedCall();
        UnresolvedCall();

    B150:
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;
        goto B173;

    B173:
        // cmp w1, #1
        if (ArmCondition.NE) goto B177;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B176;
        goto B135;

    B176:
        UnresolvedCall();

    B177:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void CleanUpLayout()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        CallIndirect(x9);
        CallIndirect(x9);
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    private List<InValidLayoutFixtureListDialogCell.InValidFixtureListDialogCellData> CreateInValidFixtureListDialogViewData(HashSet<FixtureController> inValidFixtureList)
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B23;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B19;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.ColorId;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B20;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.ColorId;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.ColorId;
        UnresolvedCall();
        CallConstructor<InValidLayoutFixtureListDialogCell.InValidFixtureListDialogCellData>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B14:
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.ColorId;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x0 == 0) goto B21;
        InValidLayoutFixtureListDialogCell.InValidFixtureListDialogCellData.AddQuantity(/* … */);
        goto B4;

    B16:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        if (x19 == 0) goto B23;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B19:
        UnresolvedCall();
        goto B22;

    B20:
        UnresolvedCall();
        goto B22;

    B21:
        UnresolvedCall();

    B22:

    B23:
        UnresolvedCall();
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask DiscardAsync(CommonMultiButtonDialog dialog)
    {
        // Async MoveNext: 1484 bytes, 89 blocks, 36 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.DialogBase.remove_OnClose x1
        // Async call: Sekai.Mysekai.GameStateManager.ChangeState x1
        // Async call: Sekai.Mysekai.TutorialGuideController.Dispose x1
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x3
        // Async call: System.Action..ctor x1
        // Generated implementations: 2, 1496 bytes total.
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

    private void DispatchRequestSaveLayoutEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.RequestSaveLayoutEventData>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.Mysekai.EventDispatcher.Publish);

    B4:
        UnresolvedCall();
    }

    public UniTask EditDiscardAsync()
    {
        // Async MoveNext: 1756 bytes, 118 blocks, 45 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.FixtureSiteLayoutedManager.SyncByUserData x1
        // Async call: Sekai.Mysekai.HUD.MysekaiGridController.SetFocus x1
        // Async call: Sekai.Mysekai.LayoutEditorStateBase.UnSelectFixture x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.ShowFixtureAll x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.Mysekai.SiteLayoutEditor.RevertSiteEnvironment x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.ReloadPlayerLayoutDataAsync x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.ReleaseNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.ShowNetworkIndicatorScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x8
        // Generated implementations: 2, 1768 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void FillHidedFixtureGrid(MysekaiLayoutType layoutType)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.HUD.MysekaiGridController.FillHidedFixtureGrid);

    B5:
        UnresolvedCall();
    }

    public void Finish()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;
        if (x0 == 0) goto B6;
        Mysekai.Edit.LayoutEditorStateMachine.OnExit(/* … */);

    B5:
        TailCall(Sekai.Mysekai.SiteLayoutEditor.RemoveEvent);

    B6:
        UnresolvedCall();
    }

    private bool HasAnimationSpace(FixtureController fixtureController, GridBound boundBox, MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w9, #1
        if (ArmCondition.LT) goto B32;
        // cmp w8, #1
        if (ArmCondition.LT) goto B32;
        goto B7;

    B5:

    B6:
        // cmp w23, w9
        if (ArmCondition.GE) goto B32;

    B7:
        // cmp w8, #1
        if (ArmCondition.LT) goto B6;
        goto B11;

    B36:
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if (w0 == 0) goto B34;

    B10:
        // cmp w27, w8
        if (ArmCondition.GE) goto B5;

    B11:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x0 == 0) goto B35;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B33;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        _ = Mysekai.TileData.UId;
        if (x21 == 0) goto B35;
        _ = Mysekai.FixtureController.UId;
        if (w8 == 0) goto B23;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;
        goto B24;

    B23:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B10;

    B24:
        if (w8 == 0) goto B27;
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B10;
        goto B28;

    B27:
        UnresolvedCall();
        _ = Mysekai.TileData.IsExists;
        if (w0 == 0) goto B10;

    B28:
        if (w8 != 0) goto B37;
        UnresolvedCall();

    B37:
        _ = Mysekai.TileData.FixtureId;
        if (w9 != 0) goto B36;
        UnresolvedCall();
        goto B36;

    B32:
        goto B34;

    B33:

    B34:
        return Result();

    B35:
        UnresolvedCall();
    }

    public bool HasBoundBoxListOtherFixture(FixtureController fixture, MysekaiLayoutType layoutType, List<GridBound> boundList)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B13;
        if (x23 == 0) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B21:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        Mysekai.SiteLayoutEditor.HasBoundBoxOtherFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();
        goto B16;
        goto B16;

    B16:
        // cmp w1, #1
        if (ArmCondition.NE) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B19;
        goto B13;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool HasBoundBoxOtherFixture(FixtureController fixtureController, GridBound boundBox, MysekaiLayoutType layoutType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w9, #1
        if (ArmCondition.LT) goto B5;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        goto B8;

    B5:
        goto B28;

    B6:

    B7:
        // cmp w23, w9
        if (ArmCondition.GE) goto B28;

    B8:
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        goto B12;

    B10:
        _ = Mysekai.TileData.IsExists;
        if ((w0 & (1UL << 0)) != 0) goto B27;

    B11:
        // cmp w27, w8
        if (ArmCondition.GE) goto B6;

    B12:
        CallConstructor<Mysekai.GridPosition>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.GridPosition.op_Addition(/* … */);
        if (x0 == 0) goto B29;
        Mysekai.MysekaiSiteModel.GetTileData(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = Mysekai.TileData.IsNull;
        if ((w0 & (1UL << 0)) != 0) goto B27;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        _ = Mysekai.TileData.UId;
        if (x21 == 0) goto B29;
        _ = Mysekai.FixtureController.UId;
        if (w8 == 0) goto B24;
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        goto B25;

    B24:
        UnresolvedCall();
        Mysekai.MysekaiUniqueID.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B25:
        if (w8 != 0) goto B10;
        UnresolvedCall();
        goto B10;

    B27:

    B28:
        return Result();

    B29:
        UnresolvedCall();
    }

    private bool InValidFixtureHasHouseOrGate(HashSet<FixtureController> inValidFixtures)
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
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        Mysekai.FixtureManager.GetHomeFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B25;
        Mysekai.FixtureManager.GetGateFixture(/* … */);
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B6:
        goto B23;

    B7:
        if (x19 == 0) goto B25;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B35;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B35:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B24;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        Mysekai.MysekaiFixtureUtility.IsHomeFixture(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B22;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        Mysekai.MysekaiFixtureUtility.IsGateFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B9;

    B22:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        return Result();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;
        goto B31;

    B31:
        // cmp w1, #1
        if (ArmCondition.NE) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B23;
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool IsCutsceneAreaFixturesOverridden()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B18;
        if (x0 == 0) goto B18;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B17;
        Mysekai.FixtureController.GetEnableCutSceneArea(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        _ = Mysekai.FixtureController.IsCutsceneAreaOverlap;
        if ((w0 & (1UL << 0)) != 0) goto B15;
        _ = Mysekai.FixtureController.IsCutsceneAreaWithinGrid;
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return Result();

    B17:
        UnresolvedCall();

    B18:
        UnresolvedCall();
        goto B23;
        goto B23;
        goto B23;
        goto B23;
        goto B23;

    B23:
        // cmp w1, #1
        if (ArmCondition.NE) goto B26;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnClickCancelButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    public void OnClickDecideButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    public UniTask OnClickFixtureSelectCell(MysekaiEventDataBase data, CancellationToken ct)
    {
        // Async MoveNext: 1164 bytes, 67 blocks, 31 conditional branches.
        // Generated implementations: 2, 1176 bytes total.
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

    private void OnCloseDialog()
    {
        // Generated implementations: 1, 176 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;

    B3:
        if (x20 == 0) goto B9;

    B4:
        if (x19 == 0) goto B12;

    B5:
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if (x20 != 0) goto B4;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B5;

    B12:
        UnresolvedCall();
    }

    private void OnPushLayoutCheckButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B7;

    B6:
        TailCall(Sekai.Mysekai.SiteLayoutEditor.OpenCheckBackScreenDialog);

    B7:
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.SiteLayoutEditor.OpenCheckBackScreenDialog);

    B8:
        UnresolvedCall();
    }

    private void OnReceiveGesture(MysekaiEventDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.OnReceiveGesture);

    B11:
        UnresolvedCall();
    }

    private void OnReceiveLayoutEditAction(MysekaiEventDataBase data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        // cmp w8, #0xf
        if (ArmCondition.NE) goto B8;
        TailCall(Sekai.Mysekai.SiteLayoutEditor.OnPushLayoutCheckButton);

    B8:
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        TailCall(Sekai.Mysekai.LayoutEditorStateBase.OnReceiveLayoutEditAction);

    B13:
        UnresolvedCall();
    }

    private void OnReceiveRequestSaveLayoutEvent(MysekaiEventDataBase eventData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        Mysekai.SiteLayoutEditor.SaveLayoutAsync(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OpenCheckBackScreenDialog()
    {
        // Generated implementations: 3, 268 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B25;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x23 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x22 == 0) goto B25;
        ScreenManager.ShowMultiButtonDialog<object>(/* … */);
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B25;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;
        goto B23;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B12:
        if (x21 == 0) goto B25;
        _ = Mysekai.ScreenLayerSiteEditMode.SaveButton;
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;
        goto B23;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B23;

    B17:
        if (x21 == 0) goto B25;
        _ = UnityEngine.Behaviour.enabled;
        if ((w0 & (1UL << 0)) != 0) goto B23;
        if (x0 == 0) goto B25;
        CommonMultiButtonDialog.GetButton(/* … */);
        if (x0 == 0) goto B23;
        if (x0 == 0) goto B25;
        UnityEngine.Behaviour.set_enabled(/* … */);

    B23:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B25;
        TailCall(Sekai.DialogBase.add_OnClose);

    B25:
        UnresolvedCall();
    }

    public void Refresh(int siteId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        if (x21 != 0) goto B6;
        goto B28;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiUtility.GetMysekaiRank(/* … */);
        if (x21 == 0) goto B28;

    B6:
        MasterDataManager.GetMasterMysekaiSiteLevel(/* … */);
        if (x0 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B28;
        MasterDataManager.GetMasterMysekaiSiteLayouts(/* … */);
        if (x0 == 0) goto B28;
        // cmp w8, #1
        if (ArmCondition.LT) goto B14;

    B11:
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        Mysekai.MysekaiSiteModel.RefreshGridData(/* … */);
        // cmp w21, w8
        if (ArmCondition.LT) goto B11;

    B14:
        if (w8 == 0) goto B19;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B20;

    B16:
        if (w8 == 0) goto B22;

    B17:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B23;

    B18:
        return;

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B16;

    B20:
        if (x0 == 0) goto B28;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        Mysekai.SiteLayoutEditor.TryCreateGrid(/* … */);
        if (w8 != 0) goto B17;

    B22:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B23:
        if (x0 == 0) goto B28;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B28;
        if (x0 == 0) goto B28;
        Mysekai.HUD.MysekaiGridController.ReAllocate(/* … */);
        if (x0 == 0) goto B28;
        Mysekai.HUD.MysekaiGridController.RefreshGridView(/* … */);
        return;

    B28:
        UnresolvedCall();
    }

    public void RemoveEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        Mysekai.EventDispatcher.Remove(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.Mysekai.EventDispatcher.Remove);

    B6:
        UnresolvedCall();
    }

    public void RemoveFixture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        UnresolvedCall();
        if (x0 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x10, x9
        if (ArmCondition.EQ) goto B7;

    B6:
        return;

    B7:
        TailJumpIndirect(x2);

    B8:
        UnresolvedCall();
    }

    public void RemoveFixtureAll()
    {
        if (x0 == 0) goto B3;
        Mysekai.MysekaiSiteView.RemoveFixtureAll(/* … */);
        if (x0 == 0) goto B3;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.RemoveTileDataAll);

    B3:
        UnresolvedCall();
    }

    private void RemoveInValidFixture(HashSet<FixtureController> inValidFixtures)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B39;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B24;
        if ((w9 & (1UL << 0)) != 0) goto B63;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B63:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B31;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.MysekaiFixtureUtility.IsJoint(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B34;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B35;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B33;
        Mysekai.GridSize.op_Implicit(/* … */);
        _ = Mysekai.FixtureController.UId;
        if (x24 == 0) goto B36;
        Mysekai.MysekaiSiteModel.RemoveJointData(/* … */);
        goto B22;

    B19:
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B32;
        _ = Mysekai.FixtureController.UId;
        if (x24 == 0) goto B37;
        Mysekai.MysekaiSiteModel.RemoveTileData(/* … */);

    B22:
        _ = Mysekai.FixtureController.UId;
        if (x24 == 0) goto B30;
        Mysekai.MysekaiSiteView.RemoveFixture(/* … */);
        Mysekai.FixtureController.Dispose(/* … */);
        goto B4;

    B24:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B25:
        if (x0 == 0) goto B39;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w9 != 0) goto B66;
        UnresolvedCall();

    B66:
        Mysekai.SiteLayoutUtility.UpdateConnectFence(/* … */);
        if (x0 == 0) goto B39;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        Mysekai.SiteLayoutUtility.UpdateConnectRoad(/* … */);
        return;

    B30:
        UnresolvedCall();
        goto B38;

    B31:
        UnresolvedCall();
        goto B38;

    B32:
        UnresolvedCall();
        goto B38;

    B33:
        UnresolvedCall();
        goto B38;

    B34:
        UnresolvedCall();
        goto B38;

    B35:
        UnresolvedCall();
        goto B38;

    B36:
        UnresolvedCall();
        goto B38;

    B37:
        UnresolvedCall();

    B38:

    B39:
        UnresolvedCall();
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;
        goto B67;

    B67:
        // cmp w1, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B25;
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ReplaceHouseAndGate()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        Mysekai.FixtureManager.GetHomeFixture(/* … */);
        if (x0 == 0) goto B15;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B15;
        _ = Mysekai.FixtureController.UId;
        if (x21 == 0) goto B15;
        Mysekai.MysekaiSiteModel.RemoveTileData(/* … */);
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B15;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.UId;
        _ = Mysekai.FixtureController.LayoutData;
        if (x21 == 0) goto B15;
        Mysekai.MysekaiSiteModel.AddTileData(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        Mysekai.FixtureManager.GetGateFixture(/* … */);
        if (x0 == 0) goto B15;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B15;
        _ = Mysekai.FixtureController.UId;
        if (x21 == 0) goto B15;
        Mysekai.MysekaiSiteModel.RemoveTileData(/* … */);
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B15;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.UId;
        _ = Mysekai.FixtureController.LayoutData;
        if (x19 == 0) goto B15;
        TailCall(Sekai.Mysekai.MysekaiSiteModel.AddTileData);

    B15:
        UnresolvedCall();
    }

    private void RevertSiteEnvironment()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        _ = Mysekai.MysekaiSiteModel.IsIndoor;
        if ((w0 & (1UL << 0)) != 0) goto B13;
        Mysekai.SiteEnvironmentUtility.GetFixedHomesitePhenomenaId(/* … */);
        if (w0 == 0) goto B7;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x0 != 0) goto B8;
        goto B14;

    B7:
        if (x0 == 0) goto B14;

    B8:
        _ = Mysekai.MysekaiSiteModel.SiteId;
        Mysekai.SiteEnvironmentUtility.GetSiteEnvironmentId(/* … */);
        if (x0 == 0) goto B14;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        if (x8 == 0) goto B14;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        CallConstructor<Mysekai.EnvironmentCrossFieldParam>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        Mysekai.SiteEnvironmentManager.CrossFade(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    private void Save(CommonMultiButtonDialog dialog)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B4;
        DialogBase.remove_OnClose(/* … */);
        CallIndirect(x9);
        TailCall(Sekai.Mysekai.SiteLayoutEditor.SaveLayoutWithValidation);

    B4:
        UnresolvedCall();
    }

    public UniTask<bool> SaveLayoutAsync(RequestSaveLayoutEventData eventData)
    {
        // Async MoveNext: 2068 bytes, 116 blocks, 35 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Common1ButtonDialog.SetMessageBodyText x1
        // Async call: Sekai.Mysekai.EventDispatcher.Publish x2
        // Async call: Sekai.Mysekai.MysekaiBGMManager.PlayBGMAsync x1
        // Async call: Sekai.Mysekai.MysekaiEventDataBase..ctor x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.GetPlacedFixtureUniqueIdList x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x4
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.OnHousingEditLayoutResponseEventData..ctor x1
        // Async call: Sekai.Mysekai.SiteEnvironmentUtility.GetSiteEnvironmentId x1
        // Async call: Sekai.Mysekai.SiteLayoutUtility.SaveLayoutAsync x1
        // Async call: Sekai.ScreenManager.BackUIScreen x1
        // Async call: Sekai.ScreenManager.Show1ButtonDialog<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x4
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x1
        // Generated implementations: 3, 2164 bytes total.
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
        return Result();
    }

    public void SaveLayoutWithValidation(bool shouldValidateCutsceneArea = true)
    {
        // Generated implementations: 2, 104 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B15;
        UnresolvedCall();
        Mysekai.SiteLayoutEditor.CheckSaveLayout(/* … */);
        // cmp w0, #3
        if (ArmCondition.EQ) goto B6;
        if (w0 != 0) goto B7;
        TailCall(Sekai.Mysekai.SiteLayoutEditor.DispatchRequestSaveLayoutEvent);

    B6:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Mysekai.SiteLayoutEditor.ShowCutsceneAreaConfirmDialog);

    B7:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B15;
        Mysekai.InValidLayoutFixtureListData.CreateInValidFixtureList(/* … */);
        if (x8 == 0) goto B15;
        Mysekai.SiteLayoutEditor.InValidFixtureHasHouseOrGate(/* … */);
        if (w0 == 0) goto B13;
        TailCall(Sekai.Mysekai.SiteLayoutEditor.ShowErrorGoToHomeDialog);

    B13:
        if (x8 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Mysekai.SiteLayoutEditor.ShowConfirmRemoveInValidFixtureDialog);

    B15:
        UnresolvedCall();
    }

    private void SetFloorFocus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B17;
        _ = FSM.StateMachine<__Il2CppFullySharedGenericType>.StateList;
        if (x0 == 0) goto B17;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B23;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B23:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.NE) goto B5;
        Mysekai.LayoutEditorStateBase.SetFocus(/* … */);

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        return;

    B17:
        UnresolvedCall();
        goto B19;
        goto B19;

    B19:
        // cmp w1, #1
        if (ArmCondition.NE) goto B22;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B16;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void SetSiteEnvironment(ChangeSiteEnvironmentEventData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #2
        if (ArmCondition.NE) goto B6;
        if (x20 == 0) goto B10;
        Mysekai.SiteLayoutEditor.ChangeSiteEnvironment(/* … */);
        goto B11;

    B6:
        if (x20 == 0) goto B10;

    B11:
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    public UniTask Setup(int level, MysekaiSiteView view, MysekaiSiteModel model)
    {
        // Async MoveNext: 1716 bytes, 116 blocks, 42 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSite x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSiteLayouts x1
        // Async call: Sekai.MasterDataManager.GetMasterMysekaiSiteLevel x1
        // Async call: Sekai.MasterDataManager.GetMysekaiPhenomena x1
        // Async call: Sekai.Mysekai.Edit.LayoutEditorStateMachine..ctor x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.CreateGridData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x2
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteType x1
        // Async call: Sekai.Mysekai.SiteEnvironmentUtility.GetFixedHomesitePhenomenaId x1
        // Async call: Sekai.Mysekai.SiteLayoutEditor.TryCreateGrid x1
        // Async call: Sekai.Mysekai.SiteLayoutLoader.LoadPlayerLayoutDataAsync x1
        // Async call: Sekai.Mysekai.TutorialGuideController..ctor x1
        // Async call: System.Nullable<__Il2CppFullySharedGenericStructType>..ctor x1
        // Generated implementations: 2, 1728 bytes total.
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

    public void SetupEvent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B7:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        Mysekai.EventDispatcher.Register(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        TailCall(Sekai.Mysekai.EventDispatcher.Register);

    B6:
        UnresolvedCall();
    }

    public void ShowAllFixture()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B23;
        Mysekai.HUD.MysekaiGridController.ResetFill(/* … */);
        if (x0 == 0) goto B23;
        Mysekai.HUD.MysekaiGridController.RefreshGridView(/* … */);
        if (x8 == 0) goto B23;
        if (x0 == 0) goto B23;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B33:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B20;
        _ = Mysekai.FixtureController.ViewObject;
        if (x0 == 0) goto B21;
        _ = UnityEngine.GameObject.activeSelf;
        if ((w0 & (1UL << 0)) != 0) goto B7;
        Mysekai.FixtureController.ShowFixture(/* … */);
        goto B7;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        Mysekai.MysekaiFenceDrawManager.Show(/* … */);
        return;

    B20:
        UnresolvedCall();
        goto B22;

    B21:
        UnresolvedCall();

    B22:

    B23:
        UnresolvedCall();
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;
        goto B29;

    B29:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ShowConfirmRemoveInValidFixtureDialog(HashSet<FixtureController> inValidFixtureList, Action onClickOk, Action onClickCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B8;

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
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B8;
        DialogBase.add_OnClose(/* … */);
        Mysekai.SiteLayoutEditor.CreateInValidFixtureListDialogViewData(/* … */);
        TailCall(Sekai.InValidLayoutFixtureListDialog.Setup);

    B8:
        UnresolvedCall();
    }

    public void ShowCutsceneAreaConfirmDialog(Action onClickOk, Action onCancel)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        return;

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
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    public void ShowErrorDialog(MysekaiLayoutStatus status)
    {
        // Generated implementations: 1, 88 bytes total.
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
        // cmp w20, #1
        if (ArmCondition.NE) goto B8;
        if (w8 == 0) goto B9;
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B10;

    B5:
        if (x21 == 0) goto B11;

    B6:
        if (x20 != 0) goto B14;
        goto B18;

    B8:
        return;

    B9:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B5;

    B10:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B11:
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B18;

    B14:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B18;
        Common2ButtonDialog.SetMessageBodyText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.DialogBase.add_OnClose);

    B18:
        UnresolvedCall();
    }

    public void ShowErrorGoToHomeDialog()
    {
        // Generated implementations: 1, 88 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        _ = ScreenManager.Instance;
        if (w8 == 0) goto B8;

    B3:
        if (x21 == 0) goto B9;

    B4:
        if (x20 != 0) goto B12;
        goto B16;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (w8 != 0) goto B3;

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B4;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B16;

    B12:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B16;
        Common2ButtonDialog.SetMessageBodyText(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.DialogBase.add_OnClose);

    B16:
        UnresolvedCall();
    }

    public void ToggleOffShowFixture(MysekaiFixtureHandleType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B49;
        Mysekai.MysekaiFenceDrawManager.Hide(/* … */);

    B5:
        if (x0 == 0) goto B49;
        Mysekai.MysekaiSiteView.GetFixturesWithoutByType(/* … */);
        if (x0 == 0) goto B44;
        if (x9 == 0) goto B60;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B60:
        UnresolvedCall();
        goto B61;

    B12:

    B61:
        CallIndirect(x9);

    B14:
        if (x20 == 0) goto B45;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x20 == 0) goto B46;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if (x0 == 0) goto B47;
        Mysekai.FixtureController.SetRendererActive(/* … */);
        goto B14;

    B31:
        if (x21 == 0) goto B39;

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);

    B39:
        if (x20 != 0) goto B50;
        // cmp w22, #6
        if (ArmCondition.EQ) goto B42;
        if (w22 != 0) goto B44;

    B42:
        if (x0 == 0) goto B49;
        Mysekai.HUD.MysekaiGridController.FillHidedFixtureGrid(/* … */);

    B44:
        return;

    B45:
        UnresolvedCall();
        goto B48;

    B46:
        UnresolvedCall();
        goto B48;

    B47:
        UnresolvedCall();

    B48:

    B49:
        UnresolvedCall();

    B50:
        UnresolvedCall();
        goto B62;
        goto B62;
        goto B62;
        goto B62;

    B62:
        // cmp w1, #1
        if (ArmCondition.NE) goto B64;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B32;
        goto B39;

    B64:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void ToggleOnShowFixture(MysekaiFixtureHandleType type)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Mysekai.SiteLayoutEditor.SetFloorFocus(/* … */);
        // cmp w19, #1
        if (ArmCondition.EQ) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B45;
        Mysekai.MysekaiFenceDrawManager.Show(/* … */);

    B5:
        if (x0 == 0) goto B45;
        Mysekai.MysekaiSiteView.GetFixturesWithoutByType(/* … */);
        if (x0 == 0) goto B40;
        if (x9 == 0) goto B56;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B12;
        if (ArmCondition.NE) goto B9;

    B56:
        UnresolvedCall();
        goto B57;

    B12:

    B57:
        CallIndirect(x9);

    B14:
        if (x19 == 0) goto B41;
        if (x9 == 0) goto B19;

    B17:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B17;

    B19:
        UnresolvedCall();
        goto B21;

    B20:

    B21:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if (x19 == 0) goto B42;
        if (x9 == 0) goto B27;

    B25:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B28;
        if (ArmCondition.NE) goto B25;

    B27:
        UnresolvedCall();
        goto B29;

    B28:

    B29:
        CallIndirect(x8);
        if (x0 == 0) goto B43;
        Mysekai.FixtureController.SetRendererActive(/* … */);
        goto B14;

    B31:
        if (x20 == 0) goto B39;

    B32:
        if (x9 == 0) goto B36;

    B34:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B37;
        if (ArmCondition.NE) goto B34;

    B36:
        UnresolvedCall();
        goto B38;

    B37:

    B38:
        CallIndirect(x8);

    B39:
        if (x19 != 0) goto B46;

    B40:
        return;

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        goto B58;
        goto B58;
        goto B58;
        goto B58;

    B58:
        // cmp w1, #1
        if (ArmCondition.NE) goto B60;
        UnresolvedCall();
        UnresolvedCall();
        if (x20 != 0) goto B32;
        goto B39;

    B60:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void TryCreateGrid(MysekaiSiteType siteType)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        if (x0 == 0) goto B29;
        Mysekai.MysekaiSiteModel.GetGridData(/* … */);
        if (x0 == 0) goto B13;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        UnityEngine.Object.op_Equality(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w22 == 0) goto B33;
        if (x0 == 0) goto B29;
        goto B24;

    B13:
        if (x8 == 0) goto B25;
        if ((w8 & (1UL << 0)) == 0) goto B26;

    B15:
        if (w8 == 0) goto B27;

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B18;

    B17:
        UnresolvedCall();

    B18:
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        TailCall(CP.LogUtility.LogError);

    B33:
        if (x0 == 0) goto B29;
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B29;

    B24:
        Mysekai.HUD.MysekaiGridManager.GetOrCreateController(/* … */);
        UnresolvedCall();
        return;

    B25:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B15;

    B26:
        UnresolvedCall();
        if (w8 != 0) goto B16;

    B27:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B17;
        goto B18;

    B29:
        UnresolvedCall();
    }

    public bool TryValidateCutsceneArea()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (x20 == 0) goto B7;
        Mysekai.FixtureManager.UpdateMotionAreaOverlapState(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        _ = Mysekai.MysekaiSiteModel.SiteType;
        if (x20 == 0) goto B7;
        Mysekai.FixtureManager.UpdateCutsceneAreaWithinGridAll(/* … */);
        Mysekai.SiteLayoutEditor.IsCutsceneAreaFixturesOverridden(/* … */);
        return Result();

    B7:
        UnresolvedCall();
    }

    public UniTask TutorialDeployFixture(GridPosition position, MysekaiLayoutType layoutType, int fixtureId, int colorId, Direction direction, CancellationToken ct)
    {
        // Async MoveNext: 1692 bytes, 93 blocks, 30 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType> x1
        // Async call: Sekai.Mysekai.FieldUtility.ConvertWallPositionToPosition x1
        // Async call: Sekai.Mysekai.FixtureController.ForceSetRotate x1
        // Async call: Sekai.Mysekai.FixtureController.SetGridPosition x2
        // Async call: Sekai.Mysekai.FixtureController.SetVisible x1
        // Async call: Sekai.Mysekai.FixtureController.get_FixtureId x1
        // Async call: Sekai.Mysekai.FixtureController.get_LayoutData x1
        // Async call: Sekai.Mysekai.FixtureController.get_UId x1
        // Async call: Sekai.Mysekai.FixtureManager.AddFixture x1
        // Async call: Sekai.Mysekai.FixtureManager.GetFixturesBy x1
        // Async call: Sekai.Mysekai.FixtureSiteLayoutedManager.AddSiteLayoutedData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.AddTileData x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.MysekaiSiteView.CreateFixture x1
        // Generated implementations: 2, 1704 bytes total.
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

    public void TutorialMoveFixture(int fixtureId, GridPosition position)
    {
        // Generated implementations: 1, 60 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B26;
        if (x8 == 0) goto B26;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B14;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B26;
        _ = Mysekai.FixtureController.UId;
        if (x22 == 0) goto B26;
        Mysekai.MysekaiSiteModel.RemoveTileData(/* … */);
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B26;
        Mysekai.BitUtility.HasAnyFlag<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B21;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B26;
        if (x0 == 0) goto B26;
        _ = Mysekai.MysekaiSiteModel.SiteId;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.FieldUtility.ConvertWallPositionToPosition(/* … */);
        goto B22;

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B26;
        if (x0 == 0) goto B17;
        UnresolvedCall();
        if (x0 == 0) goto B28;

    B17:
        if (w8 == 0) goto B27;
        UnresolvedCall();
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        CP.LogUtility.LogError(/* … */);
        goto B25;

    B21:

    B22:
        Mysekai.FixtureController.SetGridPosition(/* … */);
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B26;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.UId;
        _ = Mysekai.FixtureController.LayoutData;
        if (x19 == 0) goto B26;
        Mysekai.MysekaiSiteModel.AddTileData(/* … */);

    B25:
        return;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void TutorialRotationFixture(int fixtureId, Direction direction)
    {
        // Generated implementations: 1, 60 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B18;
        if (x8 == 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B10;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B18;
        _ = Mysekai.FixtureController.UId;
        if (x22 == 0) goto B18;
        Mysekai.MysekaiSiteModel.RemoveTileData(/* … */);
        Mysekai.FixtureController.ForceSetRotate(/* … */);
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B18;
        _ = Mysekai.FixtureController.FixtureId;
        _ = Mysekai.FixtureController.UId;
        _ = Mysekai.FixtureController.LayoutData;
        if (x19 == 0) goto B18;
        Mysekai.MysekaiSiteModel.AddTileData(/* … */);
        goto B17;

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B18;
        if (x0 == 0) goto B13;
        UnresolvedCall();
        if (x0 == 0) goto B20;

    B13:
        if (w8 == 0) goto B19;
        UnresolvedCall();
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        CP.LogUtility.LogError(/* … */);

    B17:
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
    }

    public EditTarget get_EditMode()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    public MysekaiGridController get_GridController()
    {
        return Result();
    }

    public MysekaiLayoutType get_LayoutType()
    {
        return Result();
    }

    public MysekaiSiteModel get_Model()
    {
        return Result();
    }

    public Nullable<int> get_PhenomenaId()
    {
        return Result();
    }

    public IReadOnlyList<MysekaiUniqueID> get_PrevEditFixtureUIds()
    {
        return Result();
    }

    public TutorialGuideController get_TutorialGuideController()
    {
        return Result();
    }

    public MysekaiSiteView get_View()
    {
        return Result();
    }

    private void set_Model(MysekaiSiteModel value)
    {
        TailCall(Unresolved);
    }

    private void set_TutorialGuideController(TutorialGuideController value)
    {
        TailCall(Unresolved);
    }

    private void set_View(MysekaiSiteView value)
    {
        TailCall(Unresolved);
    }

}
