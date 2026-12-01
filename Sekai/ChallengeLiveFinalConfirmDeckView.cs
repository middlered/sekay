// Sekai.ChallengeLiveFinalConfirmDeckView
namespace Sekai;

class ChallengeLiveFinalConfirmDeckView
{
    public ChallengeLiveFinalConfirmDeckView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void OnClickLockedCharacterThumbnail(int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        MasterDataManager.GetMasterChallengeLiveDecks(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x22 == 0) goto B12;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B12;
        if (x21 == 0) goto B12;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x8 == 0) goto B12;
        // cmp w9, w19
        if (ArmCondition.LS) goto B13;
        if (x0 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        UI.UIPartsCommonBalloon.Setup(/* … */);
        return;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public void OnClickTotalPowerInfo()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        ChallengeLiveFinalConfirmDeckView.DeckData.ToDeckViewData(/* … */);
        if (x0 == 0) goto B10;
        DeckView.DeckData.GetTotalPower(/* … */);
        DeckView.DeckData.GetAreaItemPower(/* … */);
        DeckView.DeckData.GetCharacterRankBonusPower(/* … */);
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        HonorUtility.GetTotalPowerBuff(/* … */);
        DeckView.DeckData.GetGateBonusPower(/* … */);
        DeckView.DeckData.GetFixtureBonusPower(/* … */);
        if (x0 == 0) goto B11;
        TotalPowerDataModel.UpdateTotalPower(/* … */);
        UnresolvedCall();
        CallConstructor<TotalPowerDetailDialog.ViewData>(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B12;
        ScreenManager.Show1ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B35;
        TotalPowerDetailDialog.Initialize(/* … */);
        return;

    B10:
        UnresolvedCall();
        goto B31;

    B11:
        UnresolvedCall();
        goto B31;

    B12:
        UnresolvedCall();
        goto B31;

    B35:
        UnresolvedCall();
        goto B31;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;
        goto B25;

    B25:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        TailCall(CP.LogUtility.LogException);

    B30:
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Setup(ChallengeLiveFinalConfirmDeckView.DeckData deckData, TotalPowerDataModel totalPowerData)
    {
        // Generated implementations: 8, 648 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B369;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B369:
        UnresolvedCall();
        CallConstructor<ChallengeLiveFinalConfirmDeckView.<>c__DisplayClass9_0>(/* … */);
        if (x24 == 0) goto B206;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        EventUtility.CreateCurrentEventTotalPowerDataModel(/* … */);
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B456;
        if (x8 == 0) goto B457;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B372;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B211;
        if (x8 == 0) goto B212;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Array.FindAll<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B35;

    B372:
        if ((w8 & (1UL << 0)) != 0) goto B374;
        UnresolvedCall();

    B374:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B208;
        if (x0 == 0) goto B209;
        CallIndirect(x9);
        if (x0 == 0) goto B210;
        DeckCardViewBase.set_VisibleLock(/* … */);
        if (x8 == 0) goto B453;
        goto B88;

    B13:
        if (x8 == 0) goto B453;

    B88:
        // cmp x23, x8
        if (ArmCondition.GE) goto B388;
        if ((w8 & (1UL << 0)) != 0) goto B380;
        UnresolvedCall();

    B380:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B158;
        if (x8 == 0) goto B161;
        // cmp x23, x9
        if (ArmCondition.HS) goto B454;
        if (x0 == 0) goto B160;
        CallIndirect(x9);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B156;
        MasterDataManager.GetMasterChallengeLiveDecks(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x25 == 0) goto B455;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B157;
        if (x24 == 0) goto B159;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B162;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B163;
        UserDataManager.GetCharacter(/* … */);
        if (x0 == 0) goto B164;
        // cmp w24, w9
        if (ArmCondition.LE) goto B30;
        if (x8 == 0) goto B165;
        // cmp x23, x9
        if (ArmCondition.HS) goto B170;
        if (x0 == 0) goto B166;
        DeckCardViewBase.set_VisibleLock(/* … */);
        goto B13;

    B30:
        if (x8 == 0) goto B167;
        // cmp x23, x9
        if (ArmCondition.HS) goto B168;
        if (x0 == 0) goto B169;
        DeckCardViewBase.set_VisibleLock(/* … */);
        goto B13;

    B388:
        if (x0 == 0) goto B149;

    B389:
        TotalPowerDataModel.UpdateTotalPower(/* … */);
        if (x0 == 0) goto B458;
        TotalPowerDataModel.CreateTotalPowerViewData(/* … */);
        if (x19 == 0) goto B207;
        DeckTotalPowerView.Setup(/* … */);

    B155:
        return;

    B35:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B393;
        if (x25 != 0) goto B394;
        goto B39;

    B393:
        UnresolvedCall();
        if (x25 != 0) goto B394;

    B39:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B394:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x25 == 0) goto B213;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        ChallengeLiveFinalConfirmDeckView.DeckData.ToDeckViewData(/* … */);
        if (x0 == 0) goto B214;
        DeckView.DeckData.IsEmptyDeck(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B406;
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        if (x24 != 0) goto B51;
        if (w9 != 0) goto B396;
        UnresolvedCall();

    B396:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B51:
        System.Linq.Enumerable.OrderByDescending<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 != 0) goto B398;
        UnresolvedCall();

    B398:
        if (x25 != 0) goto B57;
        if (w9 != 0) goto B56;
        UnresolvedCall();

    B56:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B57:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B218;
        System.Linq.Enumerable.Take<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x23 == 0) goto B67;
        if (x0 == 0) goto B71;

    B402:
        // cmp x25, w8, sxtw
        if (ArmCondition.GE) goto B72;
        // cmp x25, x9
        if (ArmCondition.GE) goto B64;
        CallConstructor<System.Nullable<__Il2CppFullySharedGenericStructType>>(/* … */);
        goto B404;

    B64:

    B404:
        // cmp x25, x8
        if (ArmCondition.HS) goto B194;
        if (x23 != 0) goto B402;

    B67:
        UnresolvedCall();
        goto B366;

    B406:
        if (x23 != 0) goto B72;
        UnresolvedCall();
        goto B366;

    B71:
        // cmp w8, #0
        if (ArmCondition.GT) goto B226;

    B72:
        if (w8 == 0) goto B215;
        if ((w8 & (1UL << 0)) != 0) goto B407;
        UnresolvedCall();

    B407:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B409;
        UnresolvedCall();
        CallConstructor<ChallengeLiveFinalConfirmDeckView.<>c__DisplayClass9_1>(/* … */);
        if (x8 == 0) goto B219;
        if (w9 == 0) goto B221;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x25 == 0) goto B223;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x1 == 0) goto B224;
        if (x0 == 0) goto B225;
        CallIndirect(x9);
        goto B84;

    B409:
        if ((w8 & (1UL << 0)) != 0) goto B411;
        UnresolvedCall();

    B411:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x25 == 0) goto B220;
        if (x0 == 0) goto B222;
        CallIndirect(x9);

    B84:
        if (x0 == 0) goto B216;
        DeckCardViewBase.set_VisibleLock(/* … */);
        if (x8 == 0) goto B171;
        goto B414;

    B87:
        if (x8 == 0) goto B171;

    B414:
        // cmp x25, x8
        if (ArmCondition.GE) goto B127;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B175;
        MasterDataManager.GetMasterChallengeLiveDecks(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x27 == 0) goto B178;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B177;
        if (x26 == 0) goto B173;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        if (x0 == 0) goto B172;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B174;
        UserDataManager.GetCharacter(/* … */);
        if (x0 == 0) goto B176;
        // cmp w24, w8
        if (ArmCondition.LE) goto B425;
        if ((w8 & (1UL << 0)) != 0) goto B420;
        UnresolvedCall();

    B420:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B183;
        if (x8 == 0) goto B184;
        // cmp x25, x9
        if (ArmCondition.HS) goto B189;
        if (x0 == 0) goto B187;
        CallIndirect(x9);
        if (x8 == 0) goto B181;
        // cmp x25, x9
        if (ArmCondition.HS) goto B190;
        if (x0 == 0) goto B186;
        DeckCardViewBase.set_VisibleLock(/* … */);
        if (x8 == 0) goto B180;
        // cmp w24, w9
        if (ArmCondition.HS) goto B188;
        goto B87;

    B425:
        if (x26 == 0) goto B182;
        // cmp w24, w8
        if (ArmCondition.HS) goto B192;
        if ((w8 & (1UL << 0)) != 0) goto B426;
        UnresolvedCall();

    B426:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B431;
        UnresolvedCall();
        CallConstructor<ChallengeLiveFinalConfirmDeckView.<>c__DisplayClass9_2>(/* … */);
        if (x8 == 0) goto B195;
        // cmp w24, w9
        if (ArmCondition.HS) goto B201;
        _ = System.Nullable<__Il2CppFullySharedGenericStructType>.Value;
        if (x26 == 0) goto B202;
        UnresolvedCall();
        CallConstructor<System.Predicate<__Il2CppFullySharedGenericType>>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Find(/* … */);
        if (x1 == 0) goto B197;
        if (x8 == 0) goto B196;
        // cmp x25, x9
        if (ArmCondition.HS) goto B204;
        if (x0 == 0) goto B199;
        CallIndirect(x9);
        goto B123;

    B431:
        if ((w8 & (1UL << 0)) != 0) goto B433;
        UnresolvedCall();

    B433:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x26 == 0) goto B200;
        if (x8 == 0) goto B205;
        // cmp x25, x9
        if (ArmCondition.HS) goto B198;
        if (x0 == 0) goto B203;
        CallIndirect(x9);

    B123:
        if (x8 == 0) goto B185;
        // cmp x25, x9
        if (ArmCondition.HS) goto B191;
        if (x0 == 0) goto B179;
        DeckCardViewBase.set_VisibleLock(/* … */);
        goto B87;

    B127:
        if (w8 == 0) goto B439;
        if (x22 != 0) goto B134;
        goto B131;

    B439:
        UnresolvedCall();
        if (x22 != 0) goto B134;

    B131:
        if (w9 != 0) goto B440;
        UnresolvedCall();

    B440:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B134:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B442;
        if (x22 != 0) goto B141;
        goto B138;

    B442:
        UnresolvedCall();
        if (x22 != 0) goto B141;

    B138:
        if (w9 != 0) goto B140;
        UnresolvedCall();

    B140:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B141:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B217;
        // cmp w8, #1
        if (ArmCondition.LT) goto B449;
        goto B444;

    B61:
        // cmp x24, w8, sxtw
        if (ArmCondition.GE) goto B450;

    B444:
        if (x22 == 0) goto B61;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B193;
        UserDataManager.GetCard(/* … */);
        if (w8 != 0) goto B448;
        UnresolvedCall();

    B448:
        CardUtility.GetTotalPowerIncludeBuff(/* … */);
        goto B61;

    B449:

    B450:
        if (w8 != 0) goto B452;
        UnresolvedCall();

    B452:
        HonorUtility.GetTotalPowerBuff(/* … */);
        if (x0 != 0) goto B389;

    B149:
        UnresolvedCall();
        goto B366;

    B453:
        UnresolvedCall();
        goto B366;

    B454:
        UnresolvedCall();
        goto B366;

    B455:
        UnresolvedCall();
        goto B366;

    B156:
        UnresolvedCall();
        goto B366;

    B157:
        UnresolvedCall();
        goto B366;

    B158:
        UnresolvedCall();
        goto B366;

    B159:
        UnresolvedCall();
        goto B366;

    B160:
        UnresolvedCall();
        goto B366;

    B161:
        UnresolvedCall();
        goto B366;

    B162:
        UnresolvedCall();
        goto B366;

    B163:
        UnresolvedCall();
        goto B366;

    B164:
        UnresolvedCall();
        goto B366;

    B165:
        UnresolvedCall();
        goto B366;

    B166:
        UnresolvedCall();
        goto B366;

    B167:
        UnresolvedCall();
        goto B366;

    B168:
        UnresolvedCall();
        goto B366;

    B169:
        UnresolvedCall();
        goto B366;

    B170:
        UnresolvedCall();
        goto B366;

    B171:
        UnresolvedCall();
        goto B366;

    B172:
        UnresolvedCall();
        goto B366;

    B173:
        UnresolvedCall();
        goto B366;

    B174:
        UnresolvedCall();
        goto B366;

    B175:
        UnresolvedCall();
        goto B366;

    B176:
        UnresolvedCall();
        goto B366;

    B177:
        UnresolvedCall();
        goto B366;

    B178:
        UnresolvedCall();
        goto B366;

    B179:
        UnresolvedCall();
        goto B366;

    B180:
        UnresolvedCall();
        goto B366;

    B181:
        UnresolvedCall();
        goto B366;

    B182:
        UnresolvedCall();
        goto B366;

    B183:
        UnresolvedCall();
        goto B366;

    B184:
        UnresolvedCall();
        goto B366;

    B185:
        UnresolvedCall();
        goto B366;

    B186:
        UnresolvedCall();
        goto B366;

    B187:
        UnresolvedCall();
        goto B366;

    B188:
        UnresolvedCall();
        goto B366;

    B189:
        UnresolvedCall();
        goto B366;

    B190:
        UnresolvedCall();
        goto B366;

    B191:
        UnresolvedCall();
        goto B366;

    B192:
        UnresolvedCall();
        goto B366;

    B193:
        UnresolvedCall();
        goto B366;

    B194:
        UnresolvedCall();
        goto B366;

    B195:
        UnresolvedCall();
        goto B366;

    B196:
        UnresolvedCall();
        goto B366;

    B197:
        UnresolvedCall();
        goto B366;

    B198:
        UnresolvedCall();
        goto B366;

    B199:
        UnresolvedCall();
        goto B366;

    B200:
        UnresolvedCall();
        goto B366;

    B201:
        UnresolvedCall();
        goto B366;

    B202:
        UnresolvedCall();
        goto B366;

    B203:
        UnresolvedCall();
        goto B366;

    B204:
        UnresolvedCall();
        goto B366;

    B205:
        UnresolvedCall();
        goto B366;

    B206:
        UnresolvedCall();

    B456:
        UnresolvedCall();
        goto B366;

    B457:
        UnresolvedCall();
        goto B366;

    B458:
        UnresolvedCall();
        goto B366;

    B207:
        UnresolvedCall();
        goto B366;

    B208:
        UnresolvedCall();
        goto B366;

    B209:
        UnresolvedCall();
        goto B366;

    B210:
        UnresolvedCall();
        goto B366;

    B211:
        UnresolvedCall();
        goto B366;

    B212:
        UnresolvedCall();
        goto B366;

    B213:
        UnresolvedCall();
        goto B366;

    B214:
        UnresolvedCall();
        goto B366;

    B215:
        UnresolvedCall();
        goto B366;

    B216:
        UnresolvedCall();
        goto B366;

    B217:
        UnresolvedCall();
        goto B366;

    B218:
        UnresolvedCall();
        goto B366;

    B219:
        UnresolvedCall();
        goto B366;

    B220:
        UnresolvedCall();
        goto B366;

    B221:
        UnresolvedCall();
        goto B366;

    B222:
        UnresolvedCall();
        goto B366;

    B223:
        UnresolvedCall();
        goto B366;

    B224:
        UnresolvedCall();
        goto B366;

    B225:
        UnresolvedCall();
        goto B366;

    B226:
        UnresolvedCall();
        goto B366;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;
        goto B360;

    B360:
        // cmp w1, #1
        if (ArmCondition.NE) goto B367;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B365;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B364;
        UnresolvedCall();

    B364:
        CP.LogUtility.LogException(/* … */);
        goto B155;

    B365:
        UnresolvedCall();
        UnresolvedCall();

    B366:
        UnresolvedCall();

    B367:
        UnresolvedCall();
        UnresolvedCall();
    }

}
