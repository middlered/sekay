// Sekai.GachaItemExchangeConfirmDialog
namespace Sekai;

class GachaItemExchangeConfirmDialog
{
    public GachaItemExchangeConfirmDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public override void Close()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        System.Delegate.Remove(/* … */);
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UnresolvedCall();
        if (x0 == 0) goto B8;

    B6:
        UIPartsCardHorizontal.Unload(/* … */);
        TailCall(Sekai.DialogBase.Close);

    B7:
        UnresolvedCall();
        if (x0 != 0) goto B6;

    B8:
        UnresolvedCall();

    B9:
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

    private UniTask FixScrollToShowDialog()
    {
        // Async MoveNext: 1080 bytes, 67 blocks, 27 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.Behaviour.set_enabled x2
        // Generated implementations: 3, 1108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool InitializeDisplay()
    {
        // Generated implementations: 2, 124 bytes total.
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
        if (x8 == 0) goto B78;
        if (x9 == 0) goto B90;
        if (x9 == 0) goto B113;
        if (x8 == 0) goto B126;
        if (x0 == 0) goto B170;
        _ = UnityEngine.Component.gameObject;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B171;
        if (x8 == 0) goto B172;
        if (x0 == 0) goto B173;
        UserDataManager.GetCard(/* … */);
        if (x20 == 0) goto B174;
        // cmp x0, #0
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B175;
        if (x8 == 0) goto B176;
        if (w9 != 0) goto B15;
        if (w9 == 0) goto B146;

    B15:
        if (x0 == 0) goto B147;

    B16:
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x0 == 0) goto B177;
        UI.CardUnitInfo.Setup(/* … */);
        if (x8 == 0) goto B178;
        if (x8 == 0) goto B179;
        if (w8 != 0) goto B21;
        UnresolvedCall();

    B21:
        CardUtility.GetCardLvMax(/* … */);
        if (x8 == 0) goto B180;
        if (x0 == 0) goto B181;
        UI.TotalPowerInfoView.Setup(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B182;
        if (x8 == 0) goto B183;
        if (x0 == 0) goto B184;
        MasterDataManager.GetMasterGachaCeilItem(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B185;
        if (x0 == 0) goto B186;
        UserDataManager.GetGachaCeilItem(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B187;
        if (x8 == 0) goto B188;
        if (x9 == 0) goto B142;
        if (x0 == 0) goto B143;

    B32:
        // cmp w9, w8
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w8 != 0) goto B304;
        UnresolvedCall();

    B304:
        WordingManager.Get(/* … */);
        if (x22 == 0) goto B189;
        UIPartsShopExchangeConfirmCell.SetUp(/* … */);
        if (w8 != 0) goto B305;
        UnresolvedCall();

    B305:
        AssetBundleNames.GetGachaItemThumbnailName(/* … */);
        if (x8 == 0) goto B190;
        if (x22 == 0) goto B191;
        UIPartsShopExchangeConfirmCell.SetIconLoader(/* … */);
        if (x8 == 0) goto B192;
        if (w8 != 0) goto B307;
        UnresolvedCall();

    B307:
        CardUtility.CanDoSpecialTraining(/* … */);
        if (x22 == 0) goto B193;
        UnityEngine.Behaviour.set_enabled(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B194;
        if (x0 == 0) goto B195;
        UserDataManager.GetGachaCeilExchangeSubstituteCost(/* … */);
        if (x0 == 0) goto B144;
        if (x8 == 0) goto B145;

    B308:
        if (x22 == 0) goto B196;
        // cmp w9, #1
        if (ArmCondition.LT) goto B98;
        goto B51;

    B50:
        // cmp x9, x8
        if (ArmCondition.GE) goto B98;

    B51:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x8 == 0) goto B153;
        if (x8 == 0) goto B154;
        // cmp x9, x10
        if (ArmCondition.GE) goto B313;
        if (x26 == 0) goto B157;
        UnresolvedCall();
        if (x8 == 0) goto B312;
        System.String.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B314;

    B312:
        if (x24 == 0) goto B161;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B160;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B50;

    B313:
        if (x24 == 0) goto B156;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B158;
        UnityEngine.GameObject.SetActive(/* … */);
        goto B50;

    B314:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B169;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B317;
        if (x0 != 0) goto B318;
        goto B168;

    B317:
        if (x0 == 0) goto B168;

    B318:
        _ = MasterGachaCeilExchangeSubstituteCost.ResourceType;
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x24 == 0) goto B167;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B166;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w8 != 0) goto B72;
        UnresolvedCall();

    B72:
        WordingManager.Get(/* … */);
        System.String.Format(/* … */);
        UIPartsShopExchangeConfirmCell.SetUp(/* … */);
        if (w8 != 0) goto B319;
        UnresolvedCall();

    B319:
        AssetBundleNames.GetGachaItemThumbnailName(/* … */);
        if (x8 == 0) goto B165;
        UIPartsShopExchangeConfirmCell.SetIconLoader(/* … */);
        if (x8 == 0) goto B164;
        // cmp w8, #0x30
        UIPartsShopExchangeConfirmSliderCell.SetSliderCostIconAndNum(/* … */);
        if (x8 == 0) goto B163;
        UIPartsShopExchangeConfirmSliderCell.SetSlider(/* … */);
        goto B50;

    B78:
        UnresolvedCall();
        if (x8 == 0) goto B155;
        UnresolvedCall();
        if (x20 == 0) goto B155;
        if (x0 == 0) goto B82;
        UnresolvedCall();
        if (x0 == 0) goto B162;

    B82:
        if (w8 == 0) goto B159;
        UnresolvedCall();
        if (x8 == 0) goto B155;
        UnresolvedCall();
        if (x0 == 0) goto B86;
        UnresolvedCall();
        if (x0 == 0) goto B162;

    B86:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B159;
        UnresolvedCall();
        if (w8 != 0) goto B89;
        UnresolvedCall();

    B89:
        goto B139;

    B90:
        UnresolvedCall();
        if (x8 == 0) goto B155;
        UnresolvedCall();
        if (x20 == 0) goto B155;
        if (x0 == 0) goto B94;
        UnresolvedCall();
        if (x0 == 0) goto B162;

    B94:
        if (w8 == 0) goto B159;
        UnresolvedCall();
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        goto B139;

    B98:
        if (x0 == 0) goto B197;
        UI.CustomIndexToggleGroup.set_SelectedIndex(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B198;
        UnresolvedCall();
        if (x0 == 0) goto B199;
        _ = UI.CustomIndexToggleGroup.SelectedIndex;
        if (x20 == 0) goto B200;
        CallIndirect(x8);

    B103:
        if (x8 == 0) goto B148;
        // cmp w24, w8
        if (ArmCondition.GE) goto B110;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B151;
        UnresolvedCall();
        if (x8 == 0) goto B152;
        // cmp w24, w9
        if (ArmCondition.HS) goto B149;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B150;
        UnresolvedCall();
        goto B103;

    B110:
        if (x8 == 0) goto B201;
        if (x0 == 0) goto B202;
        CharaTicketExchangeBonusDetailPage.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        goto B141;

    B113:
        UnresolvedCall();
        if (x8 == 0) goto B155;
        UnresolvedCall();
        if (x20 == 0) goto B155;
        if (x0 == 0) goto B117;
        UnresolvedCall();
        if (x0 == 0) goto B162;

    B117:
        if (w8 == 0) goto B159;
        UnresolvedCall();
        if (x8 == 0) goto B155;
        if (x8 == 0) goto B155;
        UnresolvedCall();
        if (x0 == 0) goto B122;
        UnresolvedCall();
        if (x0 == 0) goto B162;

    B122:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B159;
        UnresolvedCall();
        if (w8 != 0) goto B125;
        UnresolvedCall();

    B125:
        goto B139;

    B126:
        UnresolvedCall();
        if (x8 == 0) goto B155;
        UnresolvedCall();
        if (x20 == 0) goto B155;
        if (x0 == 0) goto B130;
        UnresolvedCall();
        if (x0 == 0) goto B162;

    B130:
        if (w8 == 0) goto B159;
        UnresolvedCall();
        if (x8 == 0) goto B155;
        if (x8 == 0) goto B155;
        UnresolvedCall();
        if (x0 == 0) goto B135;
        UnresolvedCall();
        if (x0 == 0) goto B162;

    B135:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B159;
        UnresolvedCall();
        if (w8 != 0) goto B138;
        UnresolvedCall();

    B138:

    B139:
        CP.LogUtility.LogError(/* … */);

    B140:

    B141:
        return Result();

    B142:
        if (x0 != 0) goto B32;

    B143:
        UnresolvedCall();
        goto B300;

    B144:
        if (x8 != 0) goto B308;

    B145:
        UnresolvedCall();
        goto B300;

    B146:
        // cmp w8, #0
        if (x0 != 0) goto B16;

    B147:
        UnresolvedCall();
        goto B300;

    B148:
        UnresolvedCall();
        goto B300;

    B149:
        UnresolvedCall();
        goto B300;

    B150:
        UnresolvedCall();
        goto B300;

    B151:
        UnresolvedCall();
        goto B300;

    B152:
        UnresolvedCall();
        goto B300;

    B153:
        UnresolvedCall();
        goto B300;

    B154:
        UnresolvedCall();
        goto B300;

    B155:
        UnresolvedCall();

    B156:
        UnresolvedCall();
        goto B300;

    B157:
        UnresolvedCall();
        goto B300;

    B158:
        UnresolvedCall();
        goto B300;

    B159:
        UnresolvedCall();

    B160:
        UnresolvedCall();
        goto B300;

    B161:
        UnresolvedCall();
        goto B300;

    B162:
        UnresolvedCall();
        UnresolvedCall();

    B163:
        UnresolvedCall();
        goto B300;

    B164:
        UnresolvedCall();
        goto B300;

    B165:
        UnresolvedCall();
        goto B300;

    B166:
        UnresolvedCall();
        goto B300;

    B167:
        UnresolvedCall();
        goto B300;

    B168:
        UnresolvedCall();
        goto B300;

    B169:
        UnresolvedCall();
        goto B300;

    B170:
        UnresolvedCall();
        goto B300;

    B171:
        UnresolvedCall();
        goto B300;

    B172:
        UnresolvedCall();
        goto B300;

    B173:
        UnresolvedCall();
        goto B300;

    B174:
        UnresolvedCall();
        goto B300;

    B175:
        UnresolvedCall();
        goto B300;

    B176:
        UnresolvedCall();
        goto B300;

    B177:
        UnresolvedCall();
        goto B300;

    B178:
        UnresolvedCall();
        goto B300;

    B179:
        UnresolvedCall();
        goto B300;

    B180:
        UnresolvedCall();
        goto B300;

    B181:
        UnresolvedCall();
        goto B300;

    B182:
        UnresolvedCall();
        goto B300;

    B183:
        UnresolvedCall();
        goto B300;

    B184:
        UnresolvedCall();
        goto B300;

    B185:
        UnresolvedCall();
        goto B300;

    B186:
        UnresolvedCall();
        goto B300;

    B187:
        UnresolvedCall();
        goto B300;

    B188:
        UnresolvedCall();
        goto B300;

    B189:
        UnresolvedCall();
        goto B300;

    B190:
        UnresolvedCall();
        goto B300;

    B191:
        UnresolvedCall();
        goto B300;

    B192:
        UnresolvedCall();
        goto B300;

    B193:
        UnresolvedCall();
        goto B300;

    B194:
        UnresolvedCall();
        goto B300;

    B195:
        UnresolvedCall();
        goto B300;

    B196:
        UnresolvedCall();
        goto B300;

    B197:
        UnresolvedCall();
        goto B300;

    B198:
        UnresolvedCall();
        goto B300;

    B199:
        UnresolvedCall();
        goto B300;

    B200:
        UnresolvedCall();
        goto B300;

    B201:
        UnresolvedCall();
        goto B300;

    B202:
        UnresolvedCall();
        goto B300;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;
        goto B294;

    B294:
        // cmp w1, #1
        if (ArmCondition.NE) goto B301;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B299;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B298;
        UnresolvedCall();

    B298:
        CP.LogUtility.LogException(/* … */);
        goto B140;

    B299:
        UnresolvedCall();
        UnresolvedCall();

    B300:
        UnresolvedCall();

    B301:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void OnClickIllustChange()
    {
        if (x0 == 0) goto B3;
        UIPartsCardHorizontal.UpdateCard(/* … */);
        if (x8 == 0) goto B3;
        TailCall(Sekai.GachaItemExchangeConfirmDialog.UpdateSkillInfo);

    B3:
        UnresolvedCall();
    }

    private void OnSelectedIndexChanged(int index)
    {
        TailCall(Sekai.GachaItemExchangeConfirmDialog.UpdatePositiveButton);
    }

    private void OnTabSelected(int index)
    {
        if (x8 == 0) goto B7;
        // cmp w9, w10
        if (ArmCondition.HS) goto B8;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B7;
        // cmp w9, w19
        if (ArmCondition.LS) goto B8;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B7:
        UnresolvedCall();

    B8:
        UnresolvedCall();
    }

    public UniTask Setup(GachaItemExchangeCell.ViewData viewData)
    {
        // Async MoveNext: 1480 bytes, 92 blocks, 36 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.CardViewDataBase.get_CardTrainingType x1
        // Async call: Sekai.GachaItemExchangeConfirmDialog.CreateViewData x1
        // Async call: Sekai.GachaItemExchangeConfirmDialog.InitializeDisplay x1
        // Async call: Sekai.GachaItemExchangeConfirmDialog.SetupToggleGroup x1
        // Async call: Sekai.GachaItemExchangeConfirmDialog.UpdateSkillInfo x1
        // Async call: Sekai.UIPartsCardHorizontal.Setup x1
        // Generated implementations: 2, 1492 bytes total.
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

    private void SetupToggleGroup(GachaItemExchangeCell.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x20 == 0) goto B11;
        _ = GachaItemExchangeCell.ViewData.HasBonus;
        if (x21 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        _ = GachaItemExchangeCell.ViewData.HasBonus;
        if (w0 == 0) goto B9;
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        GachaItemExchangeConfirmDialog.OnTabSelected(/* … */);
        if (x0 == 0) goto B11;
        TailJumpIndirect(x2);

    B9:
        if (x0 == 0) goto B11;
        TailJumpIndirect(x2);

    B11:
        UnresolvedCall();
    }

    private void Unload()
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsCardHorizontal.Unload);

    B5:
        UnresolvedCall();
    }

    private void UpdatePositiveButton()
    {
        if (w9 == 0) goto B6;
        if (x8 == 0) goto B10;
        // cmp w9, w10
        if (ArmCondition.GE) goto B9;
        if (ArmCondition.HS) goto B11;
        if (x8 != 0) goto B7;
        goto B10;

    B6:
        if (x8 == 0) goto B10;

    B7:
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B9:
        return;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
    }

    private void UpdateSkillInfo()
    {
        if (x0 == 0) goto B8;
        _ = CardViewDataBase.IsShowDoubleSkill;
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (x20 == 0) goto B8;
        UIPartsBalloon.set_Enable(/* … */);
        if (x8 == 0) goto B8;
        if (x0 == 0) goto B8;
        TailCall(Sekai.CardSkillInfo.Setup);

    B8:
        UnresolvedCall();
    }

    public int get_SubstituteCostCount()
    {
        if (w9 == 0) goto B5;
        if (x8 == 0) goto B6;
        // cmp w9, w10
        if (ArmCondition.HS) goto B7;
        if (x0 == 0) goto B5;
        TailCall(Sekai.UIPartsShopExchangeConfirmSliderCell.get_SliderValue);

    B5:
        return Result();

    B6:
        UnresolvedCall();

    B7:
        UnresolvedCall();
    }

    public int get_SubstituteCostId()
    {
        if (w8 == 0) goto B7;
        if (x9 == 0) goto B8;
        if (x9 == 0) goto B8;
        // cmp w8, w10
        if (ArmCondition.GE) goto B7;
        if (ArmCondition.HS) goto B9;
        if (x8 == 0) goto B7;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
    }

}
