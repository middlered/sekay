// Sekai.ScreenLayerSkillPracticeItemSelect
namespace Sekai;

class ScreenLayerSkillPracticeItemSelect
{
    public ScreenLayerSkillPracticeItemSelect()
    {
        TailCall(Sekai.ScreenLayerPracticeItemSelectBase..ctor);
    }

    private void CreateCellData()
    {
        // Generated implementations: 5, 384 bytes total.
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
        if (ArmCondition.LT) goto B129;
        goto B182;

    B181:
        // cmp w27, w8
        if (ArmCondition.GE) goto B129;

    B182:
        if (x28 == 0) goto B145;
        // cmp w8, #1
        if (ArmCondition.LT) goto B181;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B145;
        MasterDataManager.GetMasterSkillPracticeTicket(/* … */);
        if (x0 == 0) goto B145;
        if (w8 == 0) goto B184;
        if (x9 == 0) goto B145;
        if (x9 == 0) goto B145;
        // cmp w8, w9
        if (ArmCondition.NE) goto B181;

    B184:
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
        goto B181;

    B129:
        if (w8 == 0) goto B185;
        if (x21 != 0) goto B26;
        goto B23;

    B185:
        UnresolvedCall();
        if (x21 != 0) goto B26;

    B23:
        if (w9 != 0) goto B186;
        UnresolvedCall();

    B186:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B188;
        UnresolvedCall();

    B188:
        if (x20 != 0) goto B191;
        if (w9 != 0) goto B190;
        UnresolvedCall();

    B190:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B191:
        System.Linq.Enumerable.ThenBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B34;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B145;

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
        if ((w9 & (1UL << 0)) != 0) goto B194;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B47;
        goto B195;

    B194:
        if ((w9 & (1UL << 0)) != 0) goto B195;

    B47:
        UnresolvedCall();

    B195:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B146;
        if (w8 == 0) goto B53;
        if (x9 == 0) goto B148;
        if (x9 == 0) goto B147;
        // cmp w8, w9
        if (ArmCondition.NE) goto B42;

    B53:
        if (w8 == 0) goto B196;
        if (x9 == 0) goto B154;
        if (x9 == 0) goto B153;
        // cmp w8, w9
        if (ArmCondition.NE) goto B42;

    B196:
        if (x21 == 0) goto B149;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B150;
        if (x23 != 0) goto B198;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B198:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B151;
        if (x9 == 0) goto B203;

    B201:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B204;
        if (ArmCondition.NE) goto B201;

    B203:
        UnresolvedCall();
        goto B205;

    B204:

    B205:
        CallIndirect(x9);

    B206:
        if (x21 == 0) goto B102;
        if (x9 == 0) goto B211;

    B209:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B212;
        if (ArmCondition.NE) goto B209;

    B211:
        UnresolvedCall();
        goto B76;

    B212:

    B76:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B216;
        if (x21 == 0) goto B104;
        if (x9 == 0) goto B66;

    B64:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B67;
        if (ArmCondition.NE) goto B64;

    B66:
        UnresolvedCall();
        goto B214;

    B67:

    B214:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B105;
        if (x0 == 0) goto B103;
        MasterDataManager.GetMasterMaterial(/* … */);
        if (x0 == 0) goto B107;
        UnresolvedCall();
        CallConstructor<PracticeSelectNumberItemCellViewData>(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x21 == 0) goto B106;
        UnresolvedCall();
        CallIndirect(x9);
        CallIndirect(x9);
        if (x0 == 0) goto B108;
        UnresolvedCall();
        goto B206;

    B216:
        if (x21 == 0) goto B217;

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

    B217:
        if (x20 != 0) goto B152;
        // cmp w22, #9
        if (ArmCondition.EQ) goto B42;
        if (w22 == 0) goto B42;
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
        goto B220;
        goto B220;
        goto B220;
        goto B220;
        goto B220;
        goto B220;
        goto B220;
        goto B220;
        goto B220;
        goto B220;
        goto B220;
        goto B220;
        goto B220;
        goto B220;

    B220:
        // cmp w20, #1
        if (ArmCondition.NE) goto B157;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B91;
        goto B217;

    B126:

    B127:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B156;
        // cmp w8, #0x10
        if (ArmCondition.NE) goto B144;
        if (w8 == 0) goto B224;
        if (x21 != 0) goto B226;
        goto B133;

    B224:
        UnresolvedCall();
        if (x21 != 0) goto B226;

    B133:
        if (w9 != 0) goto B225;
        UnresolvedCall();

    B225:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B226:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B228;
        if (x21 != 0) goto B230;
        goto B140;

    B228:
        UnresolvedCall();
        if (x21 != 0) goto B230;

    B140:
        if (w9 != 0) goto B229;
        UnresolvedCall();

    B229:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B230:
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
        goto B231;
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

    B231:
        // cmp w20, #1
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
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        if (x22 == 0) goto B8;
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
        // Generated implementations: 1, 24 bytes total.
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
        TailCall(Sekai.ScreenLayerPracticeItemSelectBase.OnBoot);
    }

    private void OnChangeSelectedItem()
    {
        TailJumpIndirect(x2);
    }

    protected override void OnClickAuto()
    {
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        ScreenLayerPracticeItemSelectBase.OnClickAuto(/* … */);
        if (w8 == 0) goto B12;
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        ScreenLayerPracticeItemSelectBase.CalcAutoExp(/* … */);
        goto B6;

    B12:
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
        if ((w8 & (1UL << 0)) != 0) goto B16;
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

    B16:
        ScreenLayerPracticeItemSelectBase.OnClickDecide(/* … */);
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B13;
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
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B11:
        ScreenLayerPracticeItemSelectBase.OnClickReset(/* … */);
        if (x0 == 0) goto B10;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B10;
        if (x0 != 0) goto B4;

    B10:
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B10;
        UI.ListView.OnExcuteAllCell(/* … */);
        CallIndirect(x9);
        return;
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

    B8:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    private void OnExecutePractice()
    {
        // Generated implementations: 2, 64 bytes total.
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
        if (w8 == 0) goto B30;
        if (x22 == 0) goto B31;

    B8:
        if (x21 != 0) goto B34;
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
        if (w8 == 0) goto B22;
        if (x22 == 0) goto B23;

    B64:
        if (x21 != 0) goto B26;
        goto B62;

    B22:
        UnresolvedCall();
        if (x22 != 0) goto B64;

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
        if (x20 == 0) goto B62;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.GE) goto B69;
        goto B52;

    B30:
        UnresolvedCall();
        if (x22 != 0) goto B8;

    B31:
        if (w9 != 0) goto B66;
        UnresolvedCall();

    B66:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B62;

    B34:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.FindAll(/* … */);
        if (x0 == 0) goto B62;
        UnresolvedCall();
        if (x20 == 0) goto B62;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;

    B69:
        goto B71;

    B38:
        UnresolvedCall();

    B70:
        // cmp x20, x8
        if (ArmCondition.GE) goto B52;

    B71:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        if (x19 == 0) goto B62;
        if (x24 == 0) goto B62;
        if (w8 == 0) goto B73;
        // cmp w8, #1
        if (ArmCondition.NE) goto B70;
        UnresolvedCall();
        if (x22 == 0) goto B62;
        if (x19 != 0) goto B49;
        goto B62;

    B73:
        UnresolvedCall();
        if (x23 == 0) goto B62;
        if (x19 == 0) goto B62;

    B49:
        UnresolvedCall();
        if (x0 == 0) goto B63;
        // cmp x20, x8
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
        if (x22 == 0) goto B62;
        goto B79;

    B57:
        if (x8 == 0) goto B62;
        UnresolvedCall();
        CallConstructor<PostUserCardSkillPracticeMaterialAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B62;

    B79:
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
        TailCall(Sekai.ScreenLayerPracticeItemSelectBase.OnExitScene);
    }

    protected override void OnExitStart()
    {
        TailCall(Sekai.ScreenLayerPracticeItemSelectBase.OnExitStart);
    }

    protected override void OnExited()
    {
        TailCall(Sekai.ScreenLayerPracticeItemSelectBase.OnExited);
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
        goto B15;

    B7:
        if (x8 == 0) goto B14;

    B15:
        // cmp w9, #1
        if (ArmCondition.NE) goto B11;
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
        TailCall(Sekai.ScreenLayerPracticeItemSelectBase.OnFinishStartAnimation);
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

    B20:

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
        if (x8 != 0) goto B20;

    B19:
        UnresolvedCall();

    B14:
        // cmp w8, #1
        if (ArmCondition.GE) goto B22;

    B16:
        CallIndirect(x9);
        if (x19 == 0) goto B19;
        // fcmp s1, s0
        // cmp w9, w8
        // cmp w9, #0
        // cmp w8, w9
        return Result();

    B22:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        if ((w8 & (1UL << 0)) != 0) goto B16;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B16:
        ScreenLayerPracticeItemSelectBase.OnInitComponent(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B19;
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
        if ((w8 & (1UL << 0)) != 0) goto B8;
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

    B19:
        return;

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
        TailCall(Sekai.ScreenLayerPracticeItemSelectBase.OnScreenStart);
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
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        UnresolvedCall();

    B10:
        if ((w8 & (1UL << 0)) == 0) goto B12;
        if (x8 == 0) goto B6;
        // cmp w9, w8
        if (ArmCondition.NE) goto B13;
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);

    B12:
        TailCall(Sekai.ScreenLayerPracticeItemSelectBase.OnWillExit);

    B13:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.ScreenLayerSkillPracticeItemSelect.ExecuteDefaultImageAPI);

    B6:
        UnresolvedCall();
    }

    protected override void SetButtonCallback()
    {
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();

    B3:
        ScreenLayerPracticeItemSelectBase.SetButtonCallback(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    protected override void SetDataFromBootArgs(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B6;

    B5:
        return;

    B6:
        CallConstructor<ScreenLayerPracticeItemSelectBase.DataShip>(/* … */);
        return;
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
        if (w8 != 0) goto B16;
        UnresolvedCall();

    B16:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x22 == 0) goto B15;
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
        if (ArmCondition.GE) goto B28;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if ((w9 & (1UL << 0)) != 0) goto B50;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B50:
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
        goto B54;

    B28:
        goto B54;

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B18:
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B52:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B25;
        goto B26;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B26;

    B25:
        UnresolvedCall();

    B26:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B34;
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B54:
        if (x0 == 0) goto B36;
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
        if (x20 == 0) goto B54;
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
        if ((w8 & (1UL << 0)) != 0) goto B86;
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

    B86:
        ScreenLayerPracticeItemSelectBase.UpdateDisplay(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B26;
        if (w8 == 0) goto B89;
        if (x21 == 0) goto B8;

    B88:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 != 0) goto B12;
        goto B26;

    B89:
        UnresolvedCall();
        if (x21 != 0) goto B88;

    B8:
        if (w9 != 0) goto B90;
        UnresolvedCall();

    B90:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B26;

    B12:
        if (x0 == 0) goto B75;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B91;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B91:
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
        if (x0 == 0) goto B60;
        if (w9 != 0) goto B95;
        UnresolvedCall();

    B95:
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
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        ScreenLayerPracticeItemSelectBase.UpdateExecutedAPIAfter(/* … */);
        if (x8 == 0) goto B12;
        if (x0 == 0) goto B12;
        UI.ListView.CreateViewItem(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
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
        // Generated implementations: 2, 64 bytes total.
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
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        CardUtility.GetDisplaySkillDescriptionFromTo(/* … */);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x21 == 0) goto B9;
        TailJumpIndirect(x3);

    B9:
        UnresolvedCall();
    }

}
