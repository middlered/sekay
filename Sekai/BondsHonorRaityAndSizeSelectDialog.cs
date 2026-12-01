// Sekai.BondsHonorRaityAndSizeSelectDialog
namespace Sekai;

class BondsHonorRaityAndSizeSelectDialog
{
    public BondsHonorRaityAndSizeSelectDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    protected override void Awake()
    {
        // Generated implementations: 2, 128 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.Awake(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B11;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(UnityEngine.Events.UnityEvent<__Il2CppFullySharedGenericType>.AddListener);

    B11:
        UnresolvedCall();
    }

    public void ChangeDecideButtonSE(string seName)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UI.CustomButton.ChangeOtherSE);

    B5:
        UnresolvedCall();
    }

    private void ChangeToggle()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B30;

    B4:
        // cmp w20, w8
        if (ArmCondition.GE) goto B9;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B30;
        _ = UIPartsBondsHonorSettingCharacter.IsSelected;
        if (x8 == 0) goto B30;
        // cmp w8, #0
        UIPartsBondsHonorSettingCharacter.Setup(/* … */);
        UIPartsBondsHonorSettingCharacter.set_IsSelected(/* … */);
        if (x0 != 0) goto B4;
        goto B30;

    B9:
        if (x0 == 0) goto B30;
        goto B13;

    B11:
        _ = MasterBondsHonor.Rarity;

    B12:
        if (x0 == 0) goto B30;

    B13:
        // cmp w21, w8
        if (ArmCondition.GE) goto B19;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B30;
        _ = UIPartsHonorSettingFrame.IsSelected;
        _ = UIPartsHonorSettingFrame.IsLock;
        if (x8 == 0) goto B30;
        // cmp w8, #0
        UIPartsHonorSettingFrame.Setup(/* … */);
        UIPartsHonorSettingFrame.set_IsSelected(/* … */);
        _ = UIPartsHonorSettingFrame.IsSelected;
        if (w0 == 0) goto B12;
        if (x0 != 0) goto B11;
        goto B30;

    B19:
        if (x0 == 0) goto B30;
        _ = UnityEngine.Component.gameObject;
        if (x8 == 0) goto B30;
        if (x0 == 0) goto B30;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B30;
        // cmp w8, #1
        if (ArmCondition.NE) goto B36;
        if (x0 == 0) goto B30;

    B26:
        // cmp w21, w8
        if (ArmCondition.GE) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B30;
        _ = UIPartsHonorSettingWord.IsSelected;
        _ = UIPartsHonorSettingWord.IsLock;
        if (x8 == 0) goto B30;
        // cmp w8, #0
        UIPartsHonorSettingWord.Setup(/* … */);
        UIPartsHonorSettingWord.set_IsSelected(/* … */);
        if (x0 != 0) goto B26;

    B30:
        UnresolvedCall();

    B36:
        return;
    }

    private void OnClickBondsHonor(UIPartsHonorSettingFrame obj)
    {
        // Generated implementations: 2, 60 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x22 == 0) goto B7;

    B3:
        if (x21 != 0) goto B10;
        goto B36;

    B5:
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
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x22 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B36;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (x20 == 0) goto B36;
        UIPartsHonorSettingFrame.set_IsSelected(/* … */);
        if (w8 == 0) goto B14;
        if (x21 != 0) goto B18;
        goto B15;

    B14:
        UnresolvedCall();
        if (x21 != 0) goto B18;

    B15:
        if (w9 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B18:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B36;
        if (x0 == 0) goto B36;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B31;

    B22:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if ((w9 & (1UL << 0)) != 0) goto B53;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B27;
        goto B28;

    B53:
        if ((w9 & (1UL << 0)) != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        _ = MasterBondsHonor.Rarity;
        if (x20 == 0) goto B35;
        UIPartsHonorSettingWord.ChangeRarity(/* … */);
        goto B22;

    B30:
        goto B33;

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B38;

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B37;
        return;

    B35:
        UnresolvedCall();
        goto B43;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();

    B38:
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();

    B43:
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        goto B33;

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        // Generated implementations: 3, 84 bytes total.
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

    B2:
        Common2ButtonDialog.OnClickOK(/* … */);
        if (w8 == 0) goto B5;
        if (x21 != 0) goto B9;
        goto B6;

    B5:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B34;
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
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B34;
        if (w8 == 0) goto B21;
        if (x21 != 0) goto B25;
        goto B22;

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
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B34;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B34;
        if (x0 == 0) goto B34;
        UserDataManager.GetBondHonor(/* … */);
        if (x0 == 0) goto B34;
        if (x25 == 0) goto B34;
        if (x9 == 0) goto B34;
        if (x8 == 0) goto B33;
        // cmp w13, #2
        // cmp w24, #4
        // ccmp w24, #2, #4, ne
        CallIndirect(x9);

    B33:
        return;

    B34:
        UnresolvedCall();
    }

    private void OnClickSettingCharacter(UIPartsBondsHonorSettingCharacter obj)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 != 0) goto B10;
        goto B12;

    B5:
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
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B12;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (x19 == 0) goto B12;
        TailCall(Sekai.UIPartsBondsHonorSettingCharacter.set_IsSelected);

    B12:
        UnresolvedCall();
    }

    private void OnClickSettingWord(UIPartsHonorSettingWord obj)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        if (x20 != 0) goto B10;
        goto B12;

    B5:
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
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B12;

    B10:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ForEach(/* … */);
        if (x19 == 0) goto B12;
        TailCall(Sekai.UIPartsHonorSettingWord.set_IsSelected);

    B12:
        UnresolvedCall();
    }

    private void OnToggleValueChanged(CustomToggle toggle, bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B17;
        UnresolvedCall();

    B17:
        if (x21 == 0) goto B16;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 == 0) goto B8;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B9;

    B2:
        if (x22 == 0) goto B16;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 != 0) goto B13;
        goto B16;

    B8:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B2;

    B9:
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B15;

    B11:
        if (x0 == 0) goto B16;
        UnityEngine.UI.Toggle.set_isOn(/* … */);
        if (x0 == 0) goto B16;

    B13:
        TailCall(UnityEngine.Behaviour.set_enabled);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B11;

    B15:
        return;

    B16:
        UnresolvedCall();
    }

    public void Setup(int bondsGroupId, bool useSizeSelector, HonorViewType selectedHonorViewType = (HonorViewType)0, MasterBondsHonor selectedHonor, MasterBondsHonorWord selectedHonorWord)
    {
        // Generated implementations: 4, 1028 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x0 == 0) goto B139;
        UnityEngine.GameObject.SetActive(/* … */);
        BondsUtility.FindMasterBondsHonors(/* … */);
        if (x23 == 0) goto B140;
        UnresolvedCall();
        if (x0 == 0) goto B68;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B144;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B145;
        BondsUtility.FindMasterBondPair(/* … */);
        if (x0 == 0) goto B71;
        BondsUtility.FindMasterBondsHonorWords(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B13;
        if (x8 == 0) goto B148;
        if (w9 == 0) goto B149;
        if (x8 == 0) goto B150;
        // cmp w8, #0

    B13:
        if (x8 == 0) goto B141;
        if (w9 == 0) goto B142;
        if (x8 == 0) goto B143;
        if ((w8 & (1UL << 0)) == 0) goto B25;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x8 == 0) goto B137;
        if (x0 == 0) goto B137;
        // cmp w8, #0
        UIPartsBondsHonorSettingCharacter.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, w9
        if (ArmCondition.NE) goto B242;
        UIPartsBondsHonorSettingCharacter.set_IsSelected(/* … */);

    B242:
        if (x0 == 0) goto B138;
        UnresolvedCall();

    B25:
        if (x8 == 0) goto B141;
        if (w9 == 0) goto B142;
        if (x8 == 0) goto B143;
        // cmp w8, #1
        if (ArmCondition.NE) goto B37;
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x8 == 0) goto B137;
        if (x0 == 0) goto B137;
        // cmp w8, #0
        UIPartsBondsHonorSettingCharacter.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, w9
        if (ArmCondition.NE) goto B244;
        UIPartsBondsHonorSettingCharacter.set_IsSelected(/* … */);

    B244:
        if (x0 == 0) goto B138;
        UnresolvedCall();

    B37:
        if (w8 != 0) goto B39;
        UnresolvedCall();

    B39:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x8 == 0) goto B137;
        if (x0 == 0) goto B137;
        // cmp w8, #0
        UIPartsBondsHonorSettingCharacter.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, w9
        if (ArmCondition.NE) goto B245;
        UIPartsBondsHonorSettingCharacter.set_IsSelected(/* … */);

    B245:
        if (x0 == 0) goto B138;
        UnresolvedCall();
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x8 == 0) goto B137;
        if (x0 == 0) goto B137;
        // cmp w8, #0
        UIPartsBondsHonorSettingCharacter.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, w9
        if (ArmCondition.NE) goto B246;
        UIPartsBondsHonorSettingCharacter.set_IsSelected(/* … */);

    B246:
        if (x0 == 0) goto B138;
        UnresolvedCall();
        if (x8 != 0) goto B84;
        if (x28 == 0) goto B151;
        if (ArmCondition.MI) goto B127;
        goto B57;

    B56:
        if (ArmCondition.MI) goto B83;

    B57:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B136;
        if (x26 != 0) goto B60;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B60:
        ImprovedLinq.All<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B56;
        if (w8 == 0) goto B250;
        if (x25 != 0) goto B252;
        goto B65;

    B250:
        UnresolvedCall();
        if (x25 != 0) goto B252;

    B65:
        if (w9 != 0) goto B251;
        UnresolvedCall();

    B251:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B252:
        ImprovedLinq.Last<__Il2CppFullySharedGenericType>(/* … */);
        goto B56;

    B68:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B74;
        if ((w8 & (1UL << 0)) == 0) goto B75;
        goto B76;

    B71:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B117;
        if ((w8 & (1UL << 0)) == 0) goto B118;
        goto B119;

    B74:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B76;

    B75:
        UnresolvedCall();

    B76:
        if (w8 != 0) goto B78;
        UnresolvedCall();

    B78:
        if ((w8 & (1UL << 0)) != 0) goto B80;
        UnresolvedCall();

    B80:
        if (w8 != 0) goto B82;
        UnresolvedCall();

    B82:
        CP.LogUtility.LogError(/* … */);
        goto B126;

    B83:

    B84:
        if (x28 == 0) goto B147;
        // cmp w8, #1
        if (ArmCondition.LT) goto B98;

    B86:

    B253:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp x20, x8
        if (ArmCondition.HS) goto B129;
        if (x24 == 0) goto B131;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B132;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B92;
        UnresolvedCall();

    B92:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x8 == 0) goto B130;
        if (x0 == 0) goto B130;
        // cmp w8, #0
        UIPartsHonorSettingFrame.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp x8, x9
        if (ArmCondition.NE) goto B255;
        UIPartsHonorSettingFrame.set_IsSelected(/* … */);

    B255:
        if (x0 == 0) goto B133;
        UnresolvedCall();
        // cmp x20, x8
        if (ArmCondition.LT) goto B253;

    B98:
        if (x8 != 0) goto B257;
        ImprovedLinq.First<__Il2CppFullySharedGenericType>(/* … */);

    B257:
        if (x21 == 0) goto B146;
        if (x9 == 0) goto B114;
        // cmp w8, #1
        if (ArmCondition.LT) goto B126;

    B260:
        if (x24 == 0) goto B116;
        BondsUtility.HasHonorWord(/* … */);
        if (w8 != 0) goto B107;
        UnresolvedCall();

    B107:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x8 == 0) goto B155;
        // cmp w8, #0
        _ = MasterBondsHonor.Rarity;
        if (x23 == 0) goto B134;
        UIPartsHonorSettingWord.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp x8, x9
        if (ArmCondition.NE) goto B111;
        UIPartsHonorSettingWord.set_IsSelected(/* … */);

    B111:
        if (x0 == 0) goto B135;
        UnresolvedCall();
        // cmp w21, w8
        if (ArmCondition.LT) goto B260;
        goto B126;

    B114:
        // cmp w8, #1
        if (ArmCondition.LT) goto B126;
        if (x8 != 0) goto B152;

    B116:
        UnresolvedCall();
        goto B267;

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
        return;

    B127:
        // cmp w8, #1
        if (ArmCondition.GE) goto B86;
        goto B98;

    B129:
        UnresolvedCall();
        goto B267;

    B130:
        UnresolvedCall();
        goto B267;

    B131:
        UnresolvedCall();
        goto B267;

    B132:
        UnresolvedCall();
        goto B267;

    B133:
        UnresolvedCall();
        goto B267;

    B134:
        UnresolvedCall();
        goto B267;

    B135:
        UnresolvedCall();
        goto B267;

    B136:
        UnresolvedCall();
        goto B267;

    B137:
        UnresolvedCall();
        goto B267;

    B138:
        UnresolvedCall();
        goto B267;

    B139:
        UnresolvedCall();
        goto B267;

    B140:
        UnresolvedCall();
        goto B267;

    B141:
        UnresolvedCall();
        goto B267;

    B142:
        UnresolvedCall();
        goto B267;

    B143:
        UnresolvedCall();
        goto B267;

    B144:
        UnresolvedCall();
        goto B267;

    B145:
        UnresolvedCall();
        goto B267;

    B146:
        UnresolvedCall();
        goto B267;

    B147:
        UnresolvedCall();
        goto B267;

    B148:
        UnresolvedCall();
        goto B267;

    B149:
        UnresolvedCall();
        goto B267;

    B150:
        UnresolvedCall();
        goto B267;

    B151:
        UnresolvedCall();
        goto B267;

    B152:
        BondsUtility.HasHonorWord(/* … */);
        if (w8 != 0) goto B154;
        UnresolvedCall();

    B154:
        UnityEngine.Object.Instantiate<object>(/* … */);
        if (x8 != 0) goto B156;

    B155:
        UnresolvedCall();
        goto B267;

    B156:
        UnresolvedCall();
        goto B267;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;
        goto B264;

    B264:
        // cmp w1, #1
        if (ArmCondition.NE) goto B266;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B234;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B233;
        UnresolvedCall();

    B233:
        CP.LogUtility.LogException(/* … */);
        goto B126;

    B266:
        UnresolvedCall();

    B234:
        UnresolvedCall();
        UnresolvedCall();

    B267:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public Action<BondsUtility.BondsHonorStruct> get_OnSelected()
    {
        return Result();
    }

    public HonorSlot get_SelectSlotType()
    {
        if (x8 == 0) goto B5;
        // cmp w8, #0
        return Result();

    B5:
        UnresolvedCall();
    }

    public void set_OnSelected(Action<BondsUtility.BondsHonorStruct> value)
    {
        TailCall(Unresolved);
    }

}
