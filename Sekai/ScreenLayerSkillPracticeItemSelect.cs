// Sekai.ScreenLayerSkillPracticeItemSelect
namespace Sekai;

class ScreenLayerSkillPracticeItemSelect
{
    public ScreenLayerSkillPracticeItemSelect()
    {
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void CreateCellData()
    {
        // Generated implementations: 5, 392 bytes total.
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
        if (x0 == 0) goto B145;
        if (x8 == 0) goto B145;
        if (x20 == 0) goto B145;
        // cmp w8, #1
        if (ArmCondition.LT) goto B19;
        goto B8;

    B7:
        // cmp w28, w8
        if (ArmCondition.GE) goto B19;

    B8:
        if (x27 == 0) goto B145;
        // cmp w8, #1
        if (ArmCondition.LT) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B145;
        MasterDataManager.GetMasterSkillPracticeTicket(/* … */);
        if (x0 == 0) goto B145;
        if (w8 == 0) goto B16;
        if (x9 == 0) goto B145;
        if (x9 == 0) goto B145;
        // cmp w8, w9
        if (ArmCondition.NE) goto B7;

    B16:
        UnresolvedCall();
        CallConstructor<PracticeSelectNumberItemCellViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x20 == 0) goto B145;
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        if (x0 == 0) goto B145;
        UnresolvedCall();
        goto B7;

    B19:
        if (w8 == 0) goto B22;
        if (x22 != 0) goto B26;
        goto B23;

    B22:
        UnresolvedCall();
        if (x22 != 0) goto B26;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B28;
        UnresolvedCall();

    B28:
        if (x22 != 0) goto B32;
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x21 != 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B145;

    B34:
        UnresolvedCall();
        if (w0 == 0) goto B37;
        // cmp w2, #1
        if (ArmCondition.LT) goto B38;
        System.Array.Clear(/* … */);
        goto B38;

    B37:

    B38:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B145;
        MasterDataManager.GetMasterCardSkillCostMap(/* … */);
        if (x0 == 0) goto B145;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B145;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B42:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B126;
        if ((w9 & (1UL << 0)) != 0) goto B46;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B47;
        goto B48;

    B46:
        if ((w9 & (1UL << 0)) != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ScreenLayerSkillPracticeItemSelect.<>c__DisplayClass14_0>(/* … */);
        if (x21 == 0) goto B146;
        if (w8 == 0) goto B53;
        if (x9 == 0) goto B148;
        if (x9 == 0) goto B147;
        // cmp w8, w9
        if (ArmCondition.NE) goto B42;

    B53:
        if (w8 == 0) goto B57;
        if (x9 == 0) goto B153;
        if (x9 == 0) goto B154;
        // cmp w8, w9
        if (ArmCondition.NE) goto B42;

    B57:
        if (x22 == 0) goto B149;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B150;
        if (x24 != 0) goto B61;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B61:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B151;
        if (x9 == 0) goto B66;

    B64:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B64;

    B66:
        UnresolvedCall();
        goto B68;

    B67:

    B68:
        CallIndirect(x8);

    B69:
        if (x22 == 0) goto B102;
        if (x9 == 0) goto B74;

    B72:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B75;
        if (ArmCondition.NE) goto B72;

    B74:
        UnresolvedCall();
        goto B76;

    B75:

    B76:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B90;
        if (x22 == 0) goto B103;
        if (x9 == 0) goto B82;

    B80:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B83;
        if (ArmCondition.NE) goto B80;

    B82:
        UnresolvedCall();
        goto B84;

    B83:

    B84:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B104;
        if (x0 == 0) goto B105;
        MasterDataManager.GetMasterMaterial(/* … */);
        if (x0 == 0) goto B106;
        UnresolvedCall();
        CallConstructor<PracticeSelectNumberItemCellViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x22 == 0) goto B107;
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        if (x0 == 0) goto B108;
        UnresolvedCall();
        goto B69;

    B90:
        if (x22 == 0) goto B98;

    B91:
        if (x9 == 0) goto B95;

    B93:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B96;
        if (ArmCondition.NE) goto B93;

    B95:
        UnresolvedCall();
        goto B97;

    B96:

    B97:
        CallIndirect(x8);

    B98:
        if (x21 != 0) goto B152;
        // cmp w23, #9
        if (ArmCondition.EQ) goto B42;
        if (w23 == 0) goto B42;
        goto B127;

    B102:
        UnresolvedCall();
        goto B155;

    B103:
        UnresolvedCall();
        goto B155;

    B104:
        UnresolvedCall();
        goto B155;

    B105:
        UnresolvedCall();
        goto B155;

    B106:
        UnresolvedCall();
        goto B155;

    B107:
        UnresolvedCall();
        goto B155;

    B108:
        UnresolvedCall();
        goto B155;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;
        goto B123;

    B123:
        // cmp w21, #1
        if (ArmCondition.NE) goto B157;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B91;
        goto B98;

    B126:

    B127:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B156;
        // cmp w8, #0x10
        if (ArmCondition.NE) goto B144;
        if (w8 == 0) goto B132;
        if (x21 != 0) goto B136;
        goto B133;

    B132:
        UnresolvedCall();
        if (x21 != 0) goto B136;

    B133:
        if (w9 != 0) goto B135;
        UnresolvedCall();

    B135:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B136:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B139;
        if (x21 != 0) goto B143;
        goto B140;

    B139:
        UnresolvedCall();
        if (x21 != 0) goto B143;

    B140:
        if (w9 != 0) goto B142;
        UnresolvedCall();

    B142:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B143:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B144:
        return;

    B145:
        UnresolvedCall();

    B146:
        UnresolvedCall();
        goto B155;

    B147:
        UnresolvedCall();
        goto B155;

    B148:
        UnresolvedCall();
        goto B155;

    B149:
        UnresolvedCall();
        goto B155;

    B150:
        UnresolvedCall();
        goto B155;

    B151:
        UnresolvedCall();
        goto B155;

    B152:
        UnresolvedCall();
        goto B155;

    B153:
        UnresolvedCall();
        goto B155;

    B154:
        UnresolvedCall();

    B155:

    B156:
        UnresolvedCall();

    B157:
        UnresolvedCall();
        goto B177;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B176;
        goto B176;

    B176:

    B177:
        // cmp w21, #1
        if (ArmCondition.NE) goto B180;
        UnresolvedCall();
        UnresolvedCall();
        goto B127;

    B180:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void CreateData()
    {
        ScreenLayerPracticeItemSelectBase.CreateData(/* … */);
        TailCall(Sekai.ScreenLayerSkillPracticeItemSelect.CreateCellData);
    }

    private void ExecuteDefaultImageAPI(Action onFinished)
    {
        // Generated implementations: 1, 40 bytes total.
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
        CallConstructor<ScreenLayerSkillPracticeItemSelect.<>c__DisplayClass40_0>(/* … */);
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<UserCardDefaultImageRequest>(/* … */);
        if (x8 == 0) goto B8;
        if (x21 == 0) goto B8;
        // cmp w8, #0
        UnresolvedCall();
        if (x8 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<PutUserCardDefaultImageAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B8;
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    protected override int GetMaxExpValue()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B27;
        if (x20 == 0) goto B10;
        if (x8 == 0) goto B18;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CardUtility.GetSkillLvMax(/* … */);
        CardUtility.GetNeedsSkillLvUpExp(/* … */);
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        return Result();

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B27;
        UnresolvedCall();
        if (x20 == 0) goto B27;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B14:
        if (w8 == 0) goto B28;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        goto B26;

    B18:
        UnresolvedCall();
        if (x8 == 0) goto B27;
        UnresolvedCall();
        if (x20 == 0) goto B27;
        if (x0 == 0) goto B22;
        UnresolvedCall();
        if (x0 == 0) goto B29;

    B22:
        if (w8 == 0) goto B28;
        UnresolvedCall();
        if (w8 != 0) goto B25;
        UnresolvedCall();

    B25:

    B26:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override int GetSelectedItemExpNum()
    {
        if (w8 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        TailCall(Sekai.ScreenLayerPracticeItemSelectBase.GetSelectedItemExpNum);

    B3:
        TailCall(Sekai.ScreenLayerSkillPracticeItemSelect.GetSelectedMaterialExpNum);

    B4:
        return Result();
    }

    protected override int GetSelectedItemExpValue()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B20;
        if (x0 == 0) goto B19;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        if (x0 != 0) goto B6;
        goto B19;

    B12:
        if (x0 == 0) goto B19;

    B14:
        // cmp w21, w8
        if (ArmCondition.GE) goto B21;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        if (x0 != 0) goto B14;

    B19:
        UnresolvedCall();

    B20:

    B21:
        return Result();
    }

    private int GetSelectedMaterialExpNum()
    {
        // Generated implementations: 1, 28 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(System.Linq.Enumerable.Sum<__Il2CppFullySharedGenericType>);
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        TailCall(Sekai.ScreenLayer.ScreenBootDone);
    }

    private void OnChangeSelectedItem()
    {
        TailJumpIndirect(x2);
    }

    protected override void OnClickAuto()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        ScreenLayerPracticeItemSelectBase.CalcAutoExp(/* … */);
        goto B6;

    B5:
        ScreenLayerPracticeItemSelectBase.CalcAutoExp(/* … */);

    B6:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B9;
        UI.ListView.OnExcuteAllCell(/* … */);

    B8:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    protected override void OnClickDecide()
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
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x20 == 0) goto B13;
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        // cmp w19, #0
        WordingManager.Get(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B13;
        if (x21 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B10:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (x20 == 0) goto B13;
        TailCall(Sekai.Common2ButtonDialog.SetWordingText);

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickIllustChange()
    {
        if (x1 == 0) goto B3;
        if (x0 == 0) goto B3;
        UIPartsCardSmallStill.Setup(/* … */);
        TailJumpIndirect(x2);

    B3:
        UnresolvedCall();
    }

    protected override void OnClickReset()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerPracticeItemSelectBase.OnClickReset(/* … */);
        if (x0 == 0) goto B10;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        if (x0 != 0) goto B4;
        goto B10;

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UI.ListView.OnExcuteAllCell(/* … */);
        CallIndirect(x9);
        return;

    B10:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w10, w9
        if (ArmCondition.LO) goto B8;
        // cmp x8, x1
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UIPartsSelectNumberItemCell.Setup(/* … */);
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    private void OnExecutePractice()
    {
        // Generated implementations: 2, 72 bytes total.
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
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B62;
        if (x8 == 0) goto B10;
        if (w8 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.NE) goto B62;
        UnresolvedCall();
        CallConstructor<UserCardSkillPracticeTicketRequest>(/* … */);
        if (w8 == 0) goto B22;
        if (x22 == 0) goto B23;

    B8:
        if (x21 != 0) goto B26;
        goto B62;

    B10:
        UnresolvedCall();
        if (x8 == 0) goto B62;
        UnresolvedCall();
        if (x20 == 0) goto B62;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B63;

    B14:
        if (w8 == 0) goto B51;
        UnresolvedCall();
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        CP.LogUtility.LogError(/* … */);
        goto B61;

    B18:
        UnresolvedCall();
        CallConstructor<UserCardSkillPracticeMaterialRequest>(/* … */);
        if (w8 == 0) goto B30;
        if (x22 == 0) goto B31;

    B20:
        if (x20 != 0) goto B34;
        goto B62;

    B22:
        UnresolvedCall();
        if (x22 != 0) goto B8;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B62;

    B26:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x0 == 0) goto B62;
        UnresolvedCall();
        if (x19 == 0) goto B62;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.GE) goto B37;
        goto B52;

    B30:
        UnresolvedCall();
        if (x22 != 0) goto B20;

    B31:
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B62;

    B34:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x0 == 0) goto B62;
        UnresolvedCall();
        if (x21 == 0) goto B62;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;

    B37:
        goto B40;

    B38:
        UnresolvedCall();

    B39:
        // cmp x23, x8
        if (ArmCondition.GE) goto B52;

    B40:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x19 == 0) goto B62;
        if (x24 == 0) goto B62;
        if (w8 == 0) goto B47;
        // cmp w8, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        if (x8 == 0) goto B62;
        if (x19 != 0) goto B49;
        goto B62;

    B47:
        UnresolvedCall();
        if (x21 == 0) goto B62;
        if (x19 == 0) goto B62;

    B49:
        UnresolvedCall();
        if (x0 == 0) goto B63;
        // cmp x23, x8
        if (ArmCondition.LO) goto B38;

    B51:
        UnresolvedCall();

    B52:
        if (w8 == 0) goto B57;
        // cmp w8, #1
        if (ArmCondition.NE) goto B61;
        if (x8 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<PostUserCardSkillPracticeTicketAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B62;
        goto B60;

    B57:
        if (x8 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<PostUserCardSkillPracticeMaterialAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B62;

    B60:
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B61:
        return;

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnExecutedPracticeMaterialAPICallBackResponce(APICore<UserCardSkillPracticeMaterialRequest, UserCardSkillPracticeMaterialResponse> param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp w9, #0x12
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;
        TailCall(Sekai.ScreenLayerSkillPracticeItemSelect.TransitionResult);

    B7:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 != 0) goto B11;

    B10:

    B11:
        System.String.op_Equality(/* … */);
        TailCall(Sekai.PracticeUtility.ShowErrorDialog);

    B12:
        UnresolvedCall();
    }

    private void OnExecutedPracticeTicketAPICallBackResponce(APICore<UserCardSkillPracticeTicketRequest, UserCardSkillPracticeTicketResponse> param)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B12;
        if (x8 == 0) goto B12;
        // cmp w9, #0x12
        if (ArmCondition.NE) goto B7;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B12;
        TailCall(Sekai.ScreenLayerSkillPracticeItemSelect.TransitionResult);

    B7:
        if (x8 == 0) goto B10;
        if (x8 == 0) goto B10;
        if (x0 != 0) goto B11;

    B10:

    B11:
        System.String.op_Equality(/* … */);
        TailCall(Sekai.PracticeUtility.ShowErrorDialog);

    B12:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        return;
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.UIPartsCardSmallStill.Unload);

    B2:
        UnresolvedCall();
    }

    private void OnExitedPracticeResultCallBack()
    {
        TailJumpIndirect(x2);
    }

    private void OnFinishPutUserCardDefaultImageAPI(APICore<UserCardDefaultImageRequest, SuiteUserCommonResponse> param, Action onFinished)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B14;
        if (x8 == 0) goto B14;
        // cmp w9, #0x12
        if (ArmCondition.NE) goto B7;
        if (x8 == 0) goto B14;
        goto B8;

    B7:
        if (x8 == 0) goto B14;

    B8:
        if (w9 == 0) goto B11;
        if (x0 == 0) goto B14;
        goto B13;

    B11:
        if (x0 == 0) goto B14;

    B13:
        UnresolvedCall();
        TailCall(CP.SystemUtility.SafeCallback);

    B14:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        return;
    }

    private int OnGetItemSelectNumMax(UIPartsSelectNumberItemCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B19;
        if (x19 == 0) goto B14;
        goto B6;

    B5:
        if (x0 == 0) goto B19;

    B6:
        // cmp w21, w8
        if (ArmCondition.GE) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B5;
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B19;
        goto B5;

    B14:
        // cmp w8, #1
        if (ArmCondition.GE) goto B18;

    B16:
        CallIndirect(x9);
        if (x19 == 0) goto B19;
        // fcmp s1, s0
        // cmp w9, w8
        // cmp w9, #0
        // cmp w8, w9
        return Result();

    B18:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);

    B19:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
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
        ScreenLayerPracticeItemSelectBase.OnInitComponent(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.ListView.CreateViewItem(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        if (x20 == 0) goto B12;
        UI.ListView.SetContentPosition(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B12;
        UnresolvedCall();
        if (x0 == 0) goto B12;
        UI.UIPartsTabGroup.Setup(/* … */);
        TailCall(Sekai.ScreenLayerSkillPracticeItemSelect.SetItemPage);

    B12:
        UnresolvedCall();
    }

    private void OnInstantiate(ListViewItem item)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w10, w9
        if (ArmCondition.LO) goto B7;
        // cmp x8, x1
        if (ArmCondition.NE) goto B7;

    B5:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Unresolved);

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnTabSelectIndexChanged(int index)
    {
        if (w1 == 0) goto B3;
        // cmp w1, #1
        if (ArmCondition.NE) goto B4;
        goto B5;

    B3:
        goto B5;

    B4:

    B5:
        ScreenLayerSkillPracticeItemSelect.SetItemPage(/* … */);
        TailJumpIndirect(x2);
    }

    public override void OnWillExit()
    {
        // Generated implementations: 1, 12 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        // cmp w9, #0
        // cmp w8, #0
        // cmp w9, w8
        if (ArmCondition.EQ) goto B5;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenLayerSkillPracticeItemSelect.ExecuteDefaultImageAPI);

    B5:
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B6:
        UnresolvedCall();
    }

    protected override void SetButtonCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerPracticeItemSelectBase.SetButtonCallback(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    private void SetItemPage(ScreenLayerSkillPracticeItemSelect.ItemPage page)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        // cmp w20, #1
        if (ArmCondition.EQ) goto B10;
        if (w20 != 0) goto B15;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (x20 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B10:
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    private void TransitionResult(UpdateExpResult updateExpResult)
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
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        UnresolvedCall();
        CallConstructor<PracticeResultSubWindowDialog.DataShip>(/* … */);
        if (x20 == 0) goto B15;
        if (x9 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x0 == 0) goto B15;
        // cmp w8, #0
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (x9 == 0) goto B15;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B15;
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x0 == 0) goto B15;
        TailCall(Sekai.PracticeResultDialogBase<object>.Setup);

    B15:
        UnresolvedCall();
    }

    private void UpdateAutoButton(int lvAfter, int lvMax)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, w20
        if (ArmCondition.GE) goto B15;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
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
        if (x8 == 0) goto B33;
        // cmp w8, #1
        if (ArmCondition.LT) goto B5;
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B32;
        goto B36;

    B15:
        if (x0 != 0) goto B32;
        goto B36;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B20:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if ((w9 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B24:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B20;
        goto B30;

    B29:

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B31:
        // cmp w20, #0
        if (x0 == 0) goto B36;

    B32:
        UnityEngine.Behaviour.set_enabled(/* … */);
        return;

    B33:
        UnresolvedCall();
        goto B35;

    B34:
        UnresolvedCall();

    B35:

    B36:
        UnresolvedCall();
        goto B39;
        goto B39;
        goto B45;

    B39:
        // cmp w1, #1
        if (ArmCondition.NE) goto B43;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B31;
        goto B47;

    B43:
        UnresolvedCall();
        goto B49;
        goto B45;

    B45:
        // cmp w1, #1
        if (ArmCondition.NE) goto B48;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B18;

    B47:
        UnresolvedCall();

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void UpdateCardLvGauge(int lvNow, int lvMax, int expNow, int expNeedNowLv, int expNeedNextLv)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w24, w23
        if (ArmCondition.NE) goto B6;
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B6:
        if (x0 == 0) goto B13;
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B13;
        if (x0 == 0) goto B10;
        UnresolvedCall();
        if (x0 == 0) goto B15;

    B10:
        if (w8 == 0) goto B14;
        UnresolvedCall();
        if (x19 == 0) goto B13;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void UpdateDisplay()
    {
        // Generated implementations: 1, 84 bytes total.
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

    B2:
        CallIndirect(x9);
        if (x20 == 0) goto B75;
        // cmp w0, #0
        UnityEngine.Behaviour.set_enabled(/* … */);
        CallIndirect(x9);
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if (w8 == 0) goto B7;
        if (x21 != 0) goto B11;
        goto B8;

    B7:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        if (w9 != 0) goto B10;
        UnresolvedCall();

    B10:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B11:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B26;
        if (x0 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B76;
        _ = ClientConfig.Resource.SpecialSkillPracticeTicketId;
        // cmp w23, w0
        if (ArmCondition.EQ) goto B14;
        UIPartsSelectNumberItemCell.ViewData.ResetSelectNum(/* … */);
        goto B14;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B75;
        UI.ListView.OnExcuteAllCell(/* … */);

    B26:
        if (x8 == 0) goto B75;
        if (x9 == 0) goto B52;
        if (x20 == 0) goto B60;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        CardUtility.GetSkillLvMax(/* … */);
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        CallIndirect(x9);
        if (x8 == 0) goto B75;
        CardUtility.GetSkillLvFromExp(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Concat(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B75;
        if (w8 == 0) goto B77;
        UnresolvedCall();
        PaletteUtility.GetColorCode(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B77;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B77;
        UnresolvedCall();
        System.Int32.ToString(/* … */);
        // tst w8, #0xfffffffc
        if (ArmCondition.EQ) goto B77;
        UnresolvedCall();
        // cmp w8, #4
        if (ArmCondition.LS) goto B77;
        UnresolvedCall();
        System.String.Concat(/* … */);
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        UIPartsNumberChanger.SetUp(/* … */);
        if (x8 == 0) goto B75;
        CardUtility.GetNeedsSkillLvUpExp(/* … */);
        if (x8 == 0) goto B75;
        // cmp w9, w8
        // cmp w20, w9
        CardUtility.GetNeedsSkillLvUpExp(/* … */);
        ScreenLayerSkillPracticeItemSelect.UpdateCardLvGauge(/* … */);
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (x21 == 0) goto B75;
        UI.CustomButton.SetActive(/* … */);
        if (x8 == 0) goto B75;
        if (x0 == 0) goto B75;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (w0 == 0) goto B69;
        if (x8 == 0) goto B75;
        // cmp w8, #0
        goto B70;

    B52:
        UnresolvedCall();
        if (x8 == 0) goto B75;
        UnresolvedCall();
        if (x20 == 0) goto B75;
        if (x0 == 0) goto B56;
        UnresolvedCall();
        if (x0 == 0) goto B78;

    B56:
        if (w8 == 0) goto B77;
        UnresolvedCall();
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        goto B68;

    B60:
        UnresolvedCall();
        if (x8 == 0) goto B75;
        UnresolvedCall();
        if (x20 == 0) goto B75;
        if (x0 == 0) goto B64;
        UnresolvedCall();
        if (x0 == 0) goto B78;

    B64:
        if (w8 == 0) goto B77;
        UnresolvedCall();
        if (w8 != 0) goto B67;
        UnresolvedCall();

    B67:

    B68:
        CP.LogUtility.LogError(/* … */);
        goto B74;

    B69:

    B70:
        if (x21 == 0) goto B75;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B75;
        if (x8 == 0) goto B75;
        ScreenLayerSkillPracticeItemSelect.UpdateSkillEffectText(/* … */);
        ScreenLayerSkillPracticeItemSelect.UpdateAutoButton(/* … */);

    B74:
        return;

    B75:
        UnresolvedCall();

    B76:
        UnresolvedCall();

    B77:
        UnresolvedCall();

    B78:
        UnresolvedCall();
        UnresolvedCall();
        goto B82;
        goto B82;
        goto B82;
        goto B82;

    B82:
        // cmp w1, #1
        if (ArmCondition.NE) goto B85;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B85:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void UpdateExecutedAPIAfter()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ScreenLayerPracticeItemSelectBase.UpdateExecutedAPIAfter(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.ListView.CreateViewItem(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x19 == 0) goto B12;
        UI.ListView.SetContentPosition(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B12;
        TailCall(Sekai.ScreenLayerInsertNoti.Execute);

    B12:
        UnresolvedCall();
    }

    protected override void UpdateResetButton()
    {
        // Generated implementations: 2, 72 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B4:
        goto B18;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;

    B10:
        if (w8 == 0) goto B13;
        if (x21 != 0) goto B17;
        goto B14;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B17;

    B14:
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B17:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);

    B18:
        if (x0 == 0) goto B20;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B20:
        UnresolvedCall();
    }

    private void UpdateSkillEffectText(int targetSkillLv, int characterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        _ = CardViewDataBase.CurrentMasterSkill;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        CardUtility.GetDisplaySkillDescriptionFromTo(/* … */);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x21 == 0) goto B9;
        TailJumpIndirect(x3);

    B9:
        UnresolvedCall();
    }

}
