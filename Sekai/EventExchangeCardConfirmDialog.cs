// Sekai.EventExchangeCardConfirmDialog
namespace Sekai;

class EventExchangeCardConfirmDialog
{
    public EventExchangeCardConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        if (x0 == 0) goto B2;
        UIPartsCardHorizontal.Unload(/* … */);
        TailCall(Sekai.DialogBase.Close);

    B2:
        UnresolvedCall();
    }

    private void CreateViewData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterResourceBox(/* … */);
        if (x0 == 0) goto B10;
        MasterResourceBox.IsExistDetails(/* … */);
        if (w0 == 0) goto B10;
        if (x8 == 0) goto B11;
        if (w9 == 0) goto B12;
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UserResource>(/* … */);
        UnresolvedCall();
        CallConstructor<CardDetailViewDataBase>(/* … */);
        TailCall(Unresolved);

    B10:
        return;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
    }

    private bool InitializeDisplay()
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x9 == 0) goto B39;
        if (x8 == 0) goto B51;
        if (x10 == 0) goto B59;
        if (x9 == 0) goto B72;
        if (w9 != 0) goto B8;
        if (w9 == 0) goto B94;

    B8:
        if (x0 == 0) goto B95;

    B9:
        UnityEngine.Behaviour.set_enabled(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B99;
        UI.CardUnitInfo.Setup(/* … */);
        if (x8 == 0) goto B100;
        if (x8 == 0) goto B101;
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CardUtility.GetCardLvMax(/* … */);
        if (x8 == 0) goto B102;
        if (x0 == 0) goto B103;
        UI.TotalPowerInfoView.Setup(/* … */);
        if (x8 == 0) goto B104;
        if (x8 == 0) goto B105;
        CardUtility.GetSkillLvMax(/* … */);
        if (x8 == 0) goto B106;
        if (x8 == 0) goto B107;
        if (x0 == 0) goto B108;
        CallIndirect(x9);
        if (x8 == 0) goto B109;
        if (x0 == 0) goto B110;
        if (x8 == 0) goto B111;
        CardUtility.GetDisplaySkillDescription(/* … */);
        CP.Extensions.StringExtensions.ChangeNonBreakingSpace(/* … */);
        if (x21 == 0) goto B112;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B113;
        if (x0 == 0) goto B114;
        MasterDataManager.GetMasterEventExchangeSummary(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B115;
        if (x8 == 0) goto B116;
        if (x0 == 0) goto B117;
        MasterDataManager.GetMasterEventItemByEventIdAndCharacterId(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x21 == 0) goto B118;
        if (x0 == 0) goto B119;
        MasterDataManager.GetMasterEvent(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B120;
        UserDataManager.GetUserEventItem(/* … */);
        if (x8 == 0) goto B121;
        EventUtility.GetIconTextureLoader(/* … */);
        if (x8 == 0) goto B122;
        EventUtility.GetIconTextureLoader(/* … */);
        if (x8 == 0) goto B123;
        if (x8 == 0) goto B124;
        if (x21 == 0) goto B86;
        goto B87;

    B39:
        UnresolvedCall();
        if (x8 == 0) goto B96;
        UnresolvedCall();
        if (x20 == 0) goto B96;
        if (x0 == 0) goto B43;
        UnresolvedCall();
        if (x0 == 0) goto B98;

    B43:
        if (w8 == 0) goto B97;
        UnresolvedCall();
        if (x8 == 0) goto B96;
        UnresolvedCall();
        if (x0 == 0) goto B47;
        UnresolvedCall();
        if (x0 == 0) goto B98;

    B47:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B97;
        UnresolvedCall();
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        goto B85;

    B51:
        UnresolvedCall();
        if (x8 == 0) goto B96;
        UnresolvedCall();
        if (x20 == 0) goto B96;
        if (x0 == 0) goto B55;
        UnresolvedCall();
        if (x0 == 0) goto B98;

    B55:
        if (w8 == 0) goto B97;
        UnresolvedCall();
        if (w8 != 0) goto B58;
        UnresolvedCall();

    B58:
        goto B85;

    B59:
        UnresolvedCall();
        if (x8 == 0) goto B96;
        UnresolvedCall();
        if (x20 == 0) goto B96;
        if (x0 == 0) goto B63;
        UnresolvedCall();
        if (x0 == 0) goto B98;

    B63:
        if (w8 == 0) goto B97;
        UnresolvedCall();
        if (x8 == 0) goto B96;
        if (x8 == 0) goto B96;
        UnresolvedCall();
        if (x0 == 0) goto B68;
        UnresolvedCall();
        if (x0 == 0) goto B98;

    B68:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B97;
        UnresolvedCall();
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        goto B85;

    B72:
        UnresolvedCall();
        if (x8 == 0) goto B96;
        UnresolvedCall();
        if (x20 == 0) goto B96;
        if (x0 == 0) goto B76;
        UnresolvedCall();
        if (x0 == 0) goto B98;

    B76:
        if (w8 == 0) goto B97;
        UnresolvedCall();
        if (x8 == 0) goto B96;
        if (x8 == 0) goto B96;
        UnresolvedCall();
        if (x0 == 0) goto B81;
        UnresolvedCall();
        if (x0 == 0) goto B98;

    B81:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B97;
        UnresolvedCall();
        if (w8 != 0) goto B84;
        UnresolvedCall();

    B84:

    B85:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B86:

    B87:
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B125;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x20 == 0) goto B126;
        CallIndirect(x9);
        if (w8 != 0) goto B91;
        UnresolvedCall();

    B91:
        ColorUtility.GetExchangeTextColor(/* … */);
        if (x20 == 0) goto B127;
        CallIndirect(x9);
        if (x0 == 0) goto B128;
        // cmp w9, w8
        UnityEngine.Behaviour.set_enabled(/* … */);
        return Result();

    B94:
        // cmp w8, #0
        if (x0 != 0) goto B9;

    B95:
        UnresolvedCall();
        goto B182;

    B96:
        UnresolvedCall();

    B97:
        UnresolvedCall();

    B98:
        UnresolvedCall();
        UnresolvedCall();

    B99:
        UnresolvedCall();
        goto B182;

    B100:
        UnresolvedCall();
        goto B182;

    B101:
        UnresolvedCall();
        goto B182;

    B102:
        UnresolvedCall();
        goto B182;

    B103:
        UnresolvedCall();
        goto B182;

    B104:
        UnresolvedCall();
        goto B182;

    B105:
        UnresolvedCall();
        goto B182;

    B106:
        UnresolvedCall();
        goto B182;

    B107:
        UnresolvedCall();
        goto B182;

    B108:
        UnresolvedCall();
        goto B182;

    B109:
        UnresolvedCall();
        goto B182;

    B110:
        UnresolvedCall();
        goto B182;

    B111:
        UnresolvedCall();
        goto B182;

    B112:
        UnresolvedCall();
        goto B182;

    B113:
        UnresolvedCall();
        goto B182;

    B114:
        UnresolvedCall();
        goto B182;

    B115:
        UnresolvedCall();
        goto B182;

    B116:
        UnresolvedCall();
        goto B182;

    B117:
        UnresolvedCall();
        goto B182;

    B118:
        UnresolvedCall();
        goto B182;

    B119:
        UnresolvedCall();
        goto B182;

    B120:
        UnresolvedCall();
        goto B182;

    B121:
        UnresolvedCall();
        goto B182;

    B122:
        UnresolvedCall();
        goto B182;

    B123:
        UnresolvedCall();
        goto B182;

    B124:
        UnresolvedCall();
        goto B182;

    B125:
        UnresolvedCall();
        goto B182;

    B126:
        UnresolvedCall();
        goto B182;

    B127:
        UnresolvedCall();
        goto B182;

    B128:
        UnresolvedCall();
        goto B182;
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
        // cmp w1, #1
        if (ArmCondition.NE) goto B183;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B181;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B180;
        UnresolvedCall();

    B180:
        CP.LogUtility.LogException(/* … */);
        return Result();

    B181:
        UnresolvedCall();
        UnresolvedCall();

    B182:
        UnresolvedCall();

    B183:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void OnClickIllustChange()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardHorizontal.UpdateCard);

    B5:
        UnresolvedCall();
    }

    public UniTask Setup(EventExchange master)
    {
        // Async MoveNext: 1452 bytes, 97 blocks, 38 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.CardViewDataBase.get_CardTrainingType x1
        // Async call: Sekai.EventExchangeCardConfirmDialog.CreateViewData x1
        // Async call: Sekai.EventExchangeCardConfirmDialog.InitializeDisplay x1
        // Async call: Sekai.UIPartsCardHorizontal.Setup x1
        // Async call: Sekai.UserDataManager.GetCard x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1464 bytes total.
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

    private void Unload()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardHorizontal.Unload);

    B5:
        UnresolvedCall();
    }

}
