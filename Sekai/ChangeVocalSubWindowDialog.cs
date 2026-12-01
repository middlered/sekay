// Sekai.ChangeVocalSubWindowDialog
namespace Sekai;

class ChangeVocalSubWindowDialog
{
    public ChangeVocalSubWindowDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.SubWindowDialog..ctor);
    }

    private IEnumerator AdjustScrollsPosition()
    {
        // Generated implementations: 6, 304 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        return Result();
    }

    protected override void CloseProcess()
    {
        CallIndirect(x9);
        if (x8 == 0) goto B2;
        TailJumpIndirect(x2);

    B2:
        return;
    }

    private MasterMusicVocalCharacter[] CreateDummyCharacters(int vocalId)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnityEngine.Random.Range(/* … */);
        // cmp w0, #1
        if (ArmCondition.LT) goto B9;
        if (x21 == 0) goto B13;

    B5:
        UnresolvedCall();
        CallConstructor<MasterMusicVocalCharacter>(/* … */);
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x23 == 0) goto B16;
        UnityEngine.Random.Range(/* … */);
        UnresolvedCall();
        if (ArmCondition.NE) goto B5;

    B9:
        if (x21 == 0) goto B16;
        System.Int32.ToString(/* … */);
        if (w9 != 0) goto B21;
        UnresolvedCall();

    B21:
        UnityEngine.Debug.Log(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B13:
        UnresolvedCall();
        CallConstructor<MasterMusicVocalCharacter>(/* … */);
        if (x8 == 0) goto B16;
        if (x8 == 0) goto B16;
        if (x21 != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnityEngine.Random.Range(/* … */);
        UnresolvedCall();
    }

    private int FindFirstOwnedVocalIndex()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B8;
        if (x8 != 0) goto B10;
        if (x0 != 0) goto B4;

    B8:
        UnresolvedCall();

    B9:

    B10:
        return Result();
    }

    private void OnCellCharacterUpdate(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.LO) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        TailCall(Sekai.ChangeVocalCell.UpdateCharacterIconPage);

    B6:
        UnresolvedCall();
    }

    private void OnCellSelectedOff(ListViewItem item, int listIndex)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        // cmp w11, w10
        if (ArmCondition.LO) goto B7;
        // cmp x9, x8
        if (ArmCondition.NE) goto B7;
        if (x0 == 0) goto B7;
        TailCall(UnityEngine.UI.Toggle.set_isOn);

    B7:
        UnresolvedCall();
    }

    private void OnClickCell(ChangeVocalCell cell)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B6;
        UI.ListView.OnExcuteAllCell(/* … */);
        if (x0 == 0) goto B6;
        TailCall(UnityEngine.UI.Toggle.set_isOn);

    B6:
        UnresolvedCall();
    }

    private void OnCreateCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B6;
        // cmp w11, w10
        if (ArmCondition.HS) goto B5;
        goto B6;

    B5:
        // cmp x9, x8

    B6:
        if (x0 == 0) goto B10;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B10;
        ChangeVocalCell.Setup(/* … */);
        if (x0 == 0) goto B10;
        // cmp w8, w19
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    protected override void OnFinishOpenAnimation()
    {
        DialogBase.OnFinishOpenAnimation(/* … */);
        CP.SystemUtility.StopCoroutine(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B4;
        TailCall(Sekai.UI.ListView.SetContentPosition);

    B4:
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
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;
        goto B12;

    B8:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;

    B10:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B14;
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B16;

    B12:
        return;

    B16:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B14:
        UnresolvedCall();
    }

    private void OnTransition(int musicVocalId)
    {
        if (x8 == 0) goto B4;
        if (x8 == 0) goto B4;
        Utility.ScreenUtility.ToAnotherVocalShop(/* … */);
        TailJumpIndirect(x2);

    B4:
        UnresolvedCall();
    }

    public override void Open()
    {
        DialogBase.Open(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour.StartCoroutine);
    }

    public void Setup(int musicId, int vocalId, bool isSelectOnly = false, Action onApplyVocal, Func<MasterMusicVocalModel, bool> vocalFilter)
    {
        // Generated implementations: 4, 260 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B145;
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B145:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B174;
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B174;
        MasterDataManager.GetMasterMusicAll(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B174;
        if (x8 == 0) goto B174;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B174;
        UserDataManager.GetUserMusicVocals(/* … */);
        if (x8 == 0) goto B151;
        if (x8 == 0) goto B174;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B151;
        UnresolvedCall();

    B151:
        if (w8 == 0) goto B11;
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 == 0) goto B12;

    B9:
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        if (x8 != 0) goto B13;
        goto B174;

    B11:
        UnresolvedCall();
        SpecialSeasonUtility.GetCurrentSpecialSeason(/* … */);
        if (x0 != 0) goto B9;

    B12:
        if (x8 == 0) goto B174;

    B13:
        if (w8 == 0) goto B153;
        if (x24 == 0) goto B18;

    B15:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 != 0) goto B133;
        goto B174;

    B153:
        UnresolvedCall();
        if (x24 != 0) goto B15;

    B18:
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B174;

    B133:
        if (x9 == 0) goto B134;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B136;
        if (ArmCondition.NE) goto B23;

    B134:
        UnresolvedCall();
        CallIndirect(x9);
        if (x0 != 0) goto B154;
        goto B96;

    B136:
        CallIndirect(x9);
        if (x0 == 0) goto B96;

    B154:
        goto B30;

    B155:
        if (x23 == 0) goto B96;

    B30:
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B70;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B97;
        if (x9 == 0) goto B42;

    B40:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B43;
        if (ArmCondition.NE) goto B40;

    B42:
        UnresolvedCall();
        goto B157;

    B43:

    B157:
        CallIndirect(x8);
        if (x25 == 0) goto B98;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicVocalModel>(/* … */);
        if (x23 == 0) goto B99;
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B160;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();

    B160:
        if (x8 == 0) goto B48;
        CallIndirect(x9);
        if ((w8 & (1UL << 0)) == 0) goto B155;

    B48:
        if (x0 == 0) goto B100;
        _ = MasterMusicVocal.MusicVocalType;
        // cmp w0, #6
        if (ArmCondition.NE) goto B51;
        if (x8 == 0) goto B155;

    B51:
        if (x8 == 0) goto B101;
        // cmp w8, #1
        if (ArmCondition.LT) goto B60;
        if ((w8 & (1UL << 0)) != 0) goto B137;
        UnresolvedCall();

    B137:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B155;
        if (x8 == 0) goto B103;
        if ((w9 & (1UL << 0)) != 0) goto B138;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B63;
        goto B64;

    B60:
        if (x0 == 0) goto B102;
        UnresolvedCall();
        goto B155;

    B138:
        if ((w9 & (1UL << 0)) != 0) goto B64;

    B63:
        UnresolvedCall();

    B64:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B162;
        UnresolvedCall();

    B162:
        UnresolvedCall();
        // cmp w24, w25
        if (ArmCondition.NE) goto B155;
        if ((w8 & (1UL << 0)) == 0) goto B155;
        if (x0 == 0) goto B104;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Insert(/* … */);
        goto B155;

    B70:
        if (x21 == 0) goto B78;

    B71:
        if (x9 == 0) goto B75;

    B73:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B76;
        if (ArmCondition.NE) goto B73;

    B75:
        UnresolvedCall();
        goto B77;

    B76:

    B77:
        CallIndirect(x8);

    B78:
        if (x20 != 0) goto B106;
        // cmp w22, #0xc
        if (ArmCondition.EQ) goto B81;
        if (w22 != 0) goto B94;

    B81:
        if (x0 == 0) goto B174;
        goto B84;

    B83:
        if (x0 == 0) goto B174;

    B84:
        // cmp w20, w8
        if (ArmCondition.GE) goto B166;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B174;
        if (x0 == 0) goto B174;
        _ = MasterMusicVocalModel.Id;
        // cmp w0, w8
        if (ArmCondition.NE) goto B83;
        goto B83;

    B166:
        if ((w26 & (1UL << 0)) != 0) goto B89;
        if ((w8 & (1UL << 0)) != 0) goto B169;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B174;

    B169:

    B170:
        // cmp w20, w8
        if (ArmCondition.GE) goto B175;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B174;
        if (x8 != 0) goto B176;
        if (x0 != 0) goto B170;

    B174:
        UnresolvedCall();

    B175:

    B176:

    B89:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B174;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B174;
        UnresolvedCall();
        if (x8 == 0) goto B174;
        if (x0 == 0) goto B174;
        UI.ListView.CreateViewItem(/* … */);

    B94:
        return;

    B96:
        UnresolvedCall();
        goto B105;

    B97:
        UnresolvedCall();
        goto B105;

    B98:
        UnresolvedCall();
        goto B105;

    B99:
        UnresolvedCall();
        goto B105;

    B100:
        UnresolvedCall();
        goto B105;

    B101:
        UnresolvedCall();
        goto B105;

    B102:
        UnresolvedCall();
        goto B105;

    B103:
        UnresolvedCall();
        goto B105;

    B104:
        UnresolvedCall();

    B105:

    B106:
        UnresolvedCall();
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;

    B140:
        // cmp w1, #1
        if (ArmCondition.NE) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B71;
        goto B78;

    B142:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Update()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = UnityEngine.Time.deltaTime;
        // fcmp s0, s1
        if (ArmCondition.GE) goto B4;
        return;

    B4:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Sekai.UI.ListView.OnExcuteAllCell);

    B6:
        UnresolvedCall();
    }

    public int get_SelectVocalId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B6;
        if (x0 == 0) goto B6;
        _ = MasterMusicVocalModel.Id;
        return Result();

    B6:
        UnresolvedCall();
    }

}
