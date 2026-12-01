// Sekai.HonorSettingEntrance
namespace Sekai;

class HonorSettingEntrance
{
    public HonorSettingEntrance()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClickMain()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        HonorSettingEntrance.TransitionSettingScreen(/* … */);
        return;
    }

    private void OnClickSub1()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        HonorSettingEntrance.TransitionSettingScreen(/* … */);
        return;
    }

    private void OnClickSub2()
    {
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        HonorSettingEntrance.TransitionSettingScreen(/* … */);
        return;
    }

    private void OnLongPressHonor(IUIPartsHonor honor)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B49;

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
        if (x0 == 0) goto B49;

    B6:
        ScreenManager.ShowSubWindowDialog<object>(/* … */);
        if (x19 == 0) goto B49;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B20;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.EQ) goto B21;

    B12:
        // cmp w0, #1
        if (ArmCondition.NE) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B28;
        goto B49;

    B19:
        return;

    B20:
        CallIndirect(x8);
        // cmp w0, #2
        if (ArmCondition.NE) goto B12;

    B21:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x9 == 0) goto B25;

    B23:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B34;
        if (ArmCondition.NE) goto B23;

    B25:
        UnresolvedCall();
        CallIndirect(x8);
        if (x21 != 0) goto B35;
        goto B49;

    B27:
        CallIndirect(x8);
        if (x21 == 0) goto B49;

    B28:
        UserDataManager.GetHonor(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x9 == 0) goto B32;

    B30:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B41;
        if (ArmCondition.NE) goto B30;

    B32:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B42;
        goto B49;

    B34:
        CallIndirect(x8);
        if (x21 == 0) goto B49;

    B35:
        UserDataManager.GetBondHonor(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B45;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        CallIndirect(x8);
        if (x22 != 0) goto B46;
        goto B49;

    B41:
        CallIndirect(x8);
        if (x22 == 0) goto B49;

    B42:
        MasterDataManager.GetMasterHonor(/* … */);
        if (x21 == 0) goto B49;
        if (x20 == 0) goto B49;
        TailCall(Sekai.HonorReleaseInfoSubWindowDialog.Setup);

    B45:
        CallIndirect(x8);
        if (x22 == 0) goto B49;

    B46:
        MasterDataManager.GetMasterBondsHonor(/* … */);
        if (x21 == 0) goto B49;
        if (x20 == 0) goto B49;
        TailCall(Sekai.HonorReleaseInfoSubWindowDialog.Setup);

    B49:
        UnresolvedCall();
    }

    public void Setup(List<UserProfileHonor> profileHonors, UserHonorMission[] userHonorMissions)
    {
        // Generated implementations: 3, 108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B189;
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

    B189:
        if (x0 == 0) goto B15;

    B190:
        // cmp w20, w8
        if (ArmCondition.GE) goto B14;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x22 == 0) goto B85;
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
        if (x0 != 0) goto B190;
        UnresolvedCall();
        goto B226;

    B14:
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B90;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B91;
        if (x0 == 0) goto B92;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B93;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B94;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B95;
        if (x0 == 0) goto B96;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B97;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x0 == 0) goto B98;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (x27 == 0) goto B99;
        if (x0 == 0) goto B100;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B101;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (w8 == 0) goto B198;
        if (x20 != 0) goto B199;
        goto B31;

    B198:
        UnresolvedCall();
        if (x20 != 0) goto B199;

    B31:
        if (w9 != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        CallConstructor<System.Comparison<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B199:
        if (x19 == 0) goto B102;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Sort(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B103;
        if (w8 == 0) goto B104;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B105;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B106;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B107;
        if (w8 == 0) goto B108;
        UnresolvedCall();
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B109;
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.LS) goto B110;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B111;
        UnresolvedCall();
        if (x0 == 0) goto B112;
        if (w8 == 0) goto B113;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B114;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B115;
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B116;
        // cmp w8, #2
        if (ArmCondition.LS) goto B117;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B218;

    B209:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B78;
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B79;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (w8 != 0) goto B211;
        UnresolvedCall();

    B211:
        HonorUtility.TryFindUserHonorMissionProgress(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w23, w8
        if (ArmCondition.HS) goto B76;
        HonorUtility.Instantiate(/* … */);
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.HS) goto B75;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x26 == 0) goto B77;
        UnresolvedCall();
        // cmp w23, w8
        if (ArmCondition.HS) goto B81;
        if (x8 == 0) goto B82;
        // cmp w23, w8
        if (ArmCondition.HS) goto B80;
        if (x0 == 0) goto B84;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B83;
        UnresolvedCall();
        // cmp w20, w8
        if (ArmCondition.LT) goto B209;

    B218:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B118;
        // cmp w8, #1
        if (ArmCondition.LT) goto B185;
        goto B69;

    B221:
        // cmp w8, w9
        if (ArmCondition.GE) goto B185;

    B69:
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x8 != 0) goto B221;
        // cmp w8, w9
        if (ArmCondition.HS) goto B89;
        if (x0 == 0) goto B87;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, w9
        if (ArmCondition.HS) goto B88;
        if (x8 == 0) goto B86;
        UnresolvedCall();
        goto B221;

    B75:
        UnresolvedCall();
        goto B226;

    B76:
        UnresolvedCall();
        goto B226;

    B77:
        UnresolvedCall();
        goto B226;

    B78:
        UnresolvedCall();
        goto B226;

    B79:
        UnresolvedCall();
        goto B226;

    B80:
        UnresolvedCall();
        goto B226;

    B81:
        UnresolvedCall();
        goto B226;

    B82:
        UnresolvedCall();
        goto B226;

    B83:
        UnresolvedCall();
        goto B226;

    B84:
        UnresolvedCall();
        goto B226;

    B85:
        UnresolvedCall();
        goto B226;

    B86:
        UnresolvedCall();
        goto B226;

    B87:
        UnresolvedCall();
        goto B226;

    B88:
        UnresolvedCall();
        goto B226;

    B89:
        UnresolvedCall();
        goto B226;

    B90:
        UnresolvedCall();
        goto B226;

    B91:
        UnresolvedCall();
        goto B226;

    B92:
        UnresolvedCall();
        goto B226;

    B93:
        UnresolvedCall();
        goto B226;

    B94:
        UnresolvedCall();
        goto B226;

    B95:
        UnresolvedCall();
        goto B226;

    B96:
        UnresolvedCall();
        goto B226;

    B97:
        UnresolvedCall();
        goto B226;

    B98:
        UnresolvedCall();
        goto B226;

    B99:
        UnresolvedCall();
        goto B226;

    B100:
        UnresolvedCall();
        goto B226;

    B101:
        UnresolvedCall();
        goto B226;

    B102:
        UnresolvedCall();
        goto B226;

    B103:
        UnresolvedCall();
        goto B226;

    B104:
        UnresolvedCall();
        goto B226;

    B105:
        UnresolvedCall();
        goto B226;

    B106:
        UnresolvedCall();
        goto B226;

    B107:
        UnresolvedCall();
        goto B226;

    B108:
        UnresolvedCall();
        goto B226;

    B109:
        UnresolvedCall();
        goto B226;

    B110:
        UnresolvedCall();
        goto B226;

    B111:
        UnresolvedCall();
        goto B226;

    B112:
        UnresolvedCall();
        UnresolvedCall();
        goto B226;

    B113:
        UnresolvedCall();
        goto B226;

    B114:
        UnresolvedCall();
        UnresolvedCall();
        goto B226;

    B115:
        UnresolvedCall();
        goto B226;

    B116:
        UnresolvedCall();
        UnresolvedCall();
        goto B226;

    B117:
        UnresolvedCall();
        goto B226;

    B118:
        UnresolvedCall();
        goto B226;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;
        goto B223;

    B223:
        // cmp w1, #1
        if (ArmCondition.NE) goto B225;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B186;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B184;
        UnresolvedCall();

    B184:
        CP.LogUtility.LogException(/* … */);

    B185:
        return;

    B225:
        UnresolvedCall();

    B186:
        UnresolvedCall();
        UnresolvedCall();

    B226:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void TransitionSettingScreen(HonorSlot slot)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.PushUIScreen(/* … */);
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B9;
        return;

    B9:
        UnresolvedCall();
    }

    public void Unload()
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B19;
        goto B22;

    B21:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B19;

    B22:
        // cmp w20, w8
        if (ArmCondition.GE) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B19;
        if (x9 == 0) goto B21;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B24;
        if (ArmCondition.NE) goto B9;
        goto B21;

    B24:
        CallIndirect(x8);
        if (x0 != 0) goto B22;

    B19:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        if (w0 == 0) goto B18;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        System.Array.Clear(/* … */);

    B17:
        return;

    B18:
        return;
    }

    public Action<HonorSlot> get_OnClickHonor()
    {
        return Result();
    }

    public void set_OnClickHonor(Action<HonorSlot> value)
    {
        TailCall(Unresolved);
    }

}
