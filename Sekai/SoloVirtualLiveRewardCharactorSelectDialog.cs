// Sekai.SoloVirtualLiveRewardCharactorSelectDialog
namespace Sekai;

class SoloVirtualLiveRewardCharactorSelectDialog
{
    public SoloVirtualLiveRewardCharactorSelectDialog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void ClearOtherUnitSelections(int selectedIndex)
    {
        if (x8 == 0) goto B8;
        goto B3;

    B2:
        if (x8 == 0) goto B8;

    B3:
        // cmp x20, x9
        if (ArmCondition.GE) goto B7;
        // cmp x21, x20
        if (ArmCondition.EQ) goto B2;
        if (x0 == 0) goto B8;
        Gacha.CharacterSelect.UIPartsCharacterIconSelectButtonUnit.ClearSelection(/* … */);
        goto B2;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private Dictionary<UnitType, List<int>> CreateCharacterIdsByUnitType(IReadOnlyList<MasterVirtualLive> lives)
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
        if (x0 == 0) goto B85;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x21 == 0) goto B74;
        if (x9 == 0) goto B8;

    B6:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B6;

    B8:
        UnresolvedCall();
        goto B10;

    B9:

    B10:
        CallIndirect(x8);
        if (x0 == 0) goto B75;
        goto B15;

    B12:
        if (w8 == 0) goto B52;

    B13:
        CP.LogUtility.LogError(/* … */);

    B14:
        if (x21 == 0) goto B75;

    B15:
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
        if ((w0 & (1UL << 0)) == 0) goto B65;
        if (x21 == 0) goto B77;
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
        if (x0 == 0) goto B76;
        if (x0 == 0) goto B43;
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x21 == 0) goto B43;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B79;
        MasterDataManager.GameCharacterUnitId2GameCharacterId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B78;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B53;
        if (x0 == 0) goto B80;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B14;
        if (x0 == 0) goto B81;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B83;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B41:
        if (x0 == 0) goto B82;
        UnresolvedCall();
        goto B14;

    B43:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B46;
        if ((w8 & (1UL << 0)) == 0) goto B47;
        goto B48;

    B46:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B48;

    B47:
        UnresolvedCall();

    B48:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();
        goto B12;

    B52:
        UnresolvedCall();
        goto B13;

    B53:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B56;
        if ((w8 & (1UL << 0)) == 0) goto B57;
        goto B58;

    B56:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B58;

    B57:
        UnresolvedCall();

    B58:
        if (w8 != 0) goto B60;
        UnresolvedCall();

    B60:
        if ((w8 & (1UL << 0)) != 0) goto B62;
        UnresolvedCall();

    B62:
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:
        CP.LogUtility.LogError(/* … */);
        goto B14;

    B65:
        if (x21 == 0) goto B73;

    B66:
        if (x9 == 0) goto B70;

    B68:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B71;
        if (ArmCondition.NE) goto B68;

    B70:
        UnresolvedCall();
        goto B72;

    B71:

    B72:
        CallIndirect(x8);

    B73:
        if (x20 != 0) goto B86;

    B74:
        return Result();

    B75:
        UnresolvedCall();
        goto B84;

    B76:
        UnresolvedCall();
        goto B84;

    B77:
        UnresolvedCall();
        goto B84;

    B78:
        UnresolvedCall();
        goto B84;

    B79:
        UnresolvedCall();
        goto B84;

    B80:
        UnresolvedCall();
        goto B84;

    B81:
        UnresolvedCall();
        goto B84;

    B82:
        UnresolvedCall();
        goto B84;

    B83:
        UnresolvedCall();

    B84:

    B85:
        UnresolvedCall();

    B86:
        UnresolvedCall();
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;
        goto B113;

    B113:
        // cmp w1, #1
        if (ArmCondition.NE) goto B116;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B66;
        goto B73;

    B116:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnCharacterIconTapped(int index, int gameCharacterId)
    {
        if (x8 == 0) goto B8;
        goto B3;

    B2:
        if (x8 == 0) goto B8;

    B3:
        // cmp x21, x9
        if (ArmCondition.GE) goto B7;
        // cmp x22, x21
        if (ArmCondition.EQ) goto B2;
        if (x0 == 0) goto B8;
        Gacha.CharacterSelect.UIPartsCharacterIconSelectButtonUnit.ClearSelection(/* … */);
        goto B2;

    B7:
        TailCall(Sekai.SoloVirtualLiveRewardCharactorSelectDialog.UpdateDecideButtonState);

    B8:
        UnresolvedCall();
    }

    private void SelectCharacter(int gameCharacterId)
    {
        // cmn w1, #1
        if (ArmCondition.EQ) goto B13;
        if (x8 == 0) goto B13;
        goto B4;

    B3:
        if (x8 == 0) goto B14;

    B4:
        // cmp w21, w9
        if (ArmCondition.GE) goto B13;
        if (x0 == 0) goto B14;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B14;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B3;
        if (x8 == 0) goto B14;
        // cmp w21, w9
        if (ArmCondition.HS) goto B15;
        if (x0 == 0) goto B14;
        Gacha.CharacterSelect.UIPartsCharacterIconSelectButtonUnit.TrySelectCharacter(/* … */);
        if (w0 == 0) goto B3;
        goto B3;

    B13:
        return;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
    }

    public void Setup(IReadOnlyList<MasterVirtualLive> lives, int currentSettingCharacterId, Action<MasterVirtualLive> onDecide)
    {
        // Generated implementations: 1, 156 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B4;
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.Component.GetComponentsInChildren<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        SoloVirtualLiveRewardCharactorSelectDialog.CreateCharacterIdsByUnitType(/* … */);
        SoloVirtualLiveRewardCharactorSelectDialog.SetupUnits(/* … */);
        SoloVirtualLiveRewardCharactorSelectDialog.SelectCharacter(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.SoloVirtualLiveRewardCharactorSelectDialog.UpdateDecideButtonState);

    B4:
        UnresolvedCall();
    }

    private void SetupUnits(Dictionary<UnitType, List<int>> characterIdsByUnitType)
    {
        // Generated implementations: 1, 132 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        if (x20 == 0) goto B22;
        goto B6;

    B5:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        Gacha.CharacterSelect.UIPartsCharacterIconSelectButtonUnit.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B17;

    B6:
        // cmp w24, w9
        if (ArmCondition.GE) goto B18;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B17;
        // cmp w24, w9
        if (ArmCondition.HS) goto B27;
        if (x22 == 0) goto B17;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue(/* … */);
        _ = UnityEngine.Component.gameObject;
        if ((w23 & (1UL << 0)) == 0) goto B15;
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        Gacha.CharacterSelect.UIPartsCharacterIconSelectButtonUnit.SetDotLineVisible(/* … */);
        if (x0 != 0) goto B5;
        goto B17;

    B15:
        if (x0 == 0) goto B17;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 != 0) goto B6;

    B17:
        UnresolvedCall();

    B18:
        if ((w28 & (1UL << 31)) != 0) goto B23;
        // cmp w28, w9
        if (ArmCondition.HS) goto B27;
        if (x0 == 0) goto B17;
        Gacha.CharacterSelect.UIPartsCharacterIconSelectButtonUnit.SetDotLineVisible(/* … */);
        goto B23;

    B22:
        // cmp w8, #1
        if (ArmCondition.GE) goto B24;

    B23:
        return;

    B24:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();
        if (x8 == 0) goto B17;
        if (w9 != 0) goto B28;

    B27:
        UnresolvedCall();

    B28:
        UnresolvedCall();
    }

    private void UpdateDecideButtonState()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        // cmn w20, #1
        if (ArmCondition.EQ) goto B11;
        if (x0 == 0) goto B15;
        // cmp w20, w21
        UnityEngine.UI.Selectable.set_interactable(/* … */);
        // cmp w20, w21
        if (ArmCondition.EQ) goto B13;
        if (x0 == 0) goto B15;
        TailCall(Sekai.UI.CustomButton.HideCover);

    B11:
        if (x0 == 0) goto B15;
        UnityEngine.UI.Selectable.set_interactable(/* … */);

    B13:
        if (x0 == 0) goto B15;
        TailCall(Sekai.UI.CustomButton.ShowCover);

    B15:
        UnresolvedCall();
    }

}
