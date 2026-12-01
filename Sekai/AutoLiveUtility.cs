// Sekai.AutoLiveUtility
namespace Sekai;

class AutoLiveUtility
{
    public static void CheckAndNextLive(Action onCheckOK, Action onAutoLiveFinished, bool isEventMaintenance = false)
    {
        // Generated implementations: 8, 628 bytes total.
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        if (x19 == 0) goto B212;
        UnresolvedCall();
        _ = EventUtility.CheckPlayableInSession;
        if ((w0 & (1UL << 0)) == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B212;
        if (x8 == 0) goto B212;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if ((w20 & (1UL << 0)) == 0) goto B11;
        if (x0 == 0) goto B212;
        _ = ApplicationLocalSettings.EventBoostConsumeCount;
        AutoLiveUtility.IsRunningConsecutiveAutoLive(/* … */);
        if (w0 != 0) goto B13;
        goto B207;

    B10:
        ApplicationLocalSettings.LoadFromStorage(/* … */);

    B11:
        if (x0 == 0) goto B212;
        AutoLiveUtility.IsRunningConsecutiveAutoLive(/* … */);
        if (w0 == 0) goto B207;

    B13:
        AutoLiveUtility.LoadConsecutiveAutoLiveData(/* … */);
        if (x0 == 0) goto B212;
        AutoLiveUtility.LoadConsecutiveAutoLiveData(/* … */);
        // cmp w21, #1
        if (ArmCondition.EQ) goto B230;
        if (w21 != 0) goto B232;
        AutoLiveUtility.GetAutoLiveRemainingCount(/* … */);
        if (w0 != 0) goto B232;
        goto B40;

    B230:
        AutoLiveUtility.GetCurrentConsecutiveAutoLiveRemainCount(/* … */);
        if (x21 == 0) goto B212;
        // cmp w0, #1
        if (ArmCondition.LT) goto B40;
        // cmp w9, w8
        if (ArmCondition.GE) goto B40;

    B232:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B212;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B212;
        _ = UserColorfulPassV2.HasColorfulPass;
        if ((w0 & (1UL << 0)) == 0) goto B53;

    B25:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B212;
        if (x8 == 0) goto B212;
        if (x8 == 0) goto B212;
        if (x8 == 0) goto B212;
        if (x23 == 0) goto B212;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B212;
        MasterDataManager.GetAllMasterLimitedTimeMusics(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B50;
        if (w8 == 0) goto B51;

    B33:
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x0, x21
        if (ArmCondition.LE) goto B52;

    B34:
        if ((w8 & (1UL << 0)) != 0) goto B233;
        UnresolvedCall();
        UnresolvedCall();

    B233:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B235;
        UnresolvedCall();

    B235:
        if (x0 == 0) goto B212;
        UserDataManager.RemoveTemporaryCache(/* … */);
        AutoLiveUtility.ShowConsecutiveAutoLiveEndedLimitedMusicDialog(/* … */);
        goto B207;

    B40:
        if ((w8 & (1UL << 0)) != 0) goto B237;
        UnresolvedCall();
        UnresolvedCall();

    B237:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B239;
        UnresolvedCall();

    B239:
        if (x0 == 0) goto B212;
        UserDataManager.RemoveTemporaryCache(/* … */);
        TailCall(Sekai.AutoLiveUtility.ShowConsecutiveAutoLiveCompleteDialog);

    B50:
        if (w8 != 0) goto B33;

    B51:
        UnresolvedCall();
        TimeUtility.GetCurrentTimestamp(/* … */);
        // cmp x0, x21
        if (ArmCondition.GT) goto B34;

    B52:
        if (w22 == 0) goto B59;
        if ((w8 & (1UL << 0)) != 0) goto B243;
        UnresolvedCall();
        UnresolvedCall();

    B243:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B245;
        UnresolvedCall();

    B245:
        if (x0 == 0) goto B212;
        UserDataManager.RemoveTemporaryCache(/* … */);
        AutoLiveUtility.RemoveConsecutiveAutoLiveFrontScreen(/* … */);
        goto B207;

    B53:
        if ((w8 & (1UL << 0)) != 0) goto B247;
        UnresolvedCall();
        UnresolvedCall();

    B247:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B249;
        UnresolvedCall();

    B249:
        if (x0 == 0) goto B212;
        UserDataManager.RemoveTemporaryCache(/* … */);
        TailCall(Sekai.AutoLiveUtility.ShowConsecutiveAutoLiveExpiredColorfulPassDialog);

    B59:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B212;
        // cmp w27, w8
        if (ArmCondition.LE) goto B79;
        if (x8 == 0) goto B212;
        if (w8 != 0) goto B64;
        // cmp w8, #1
        if (ArmCondition.NE) goto B115;

    B64:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B212;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B212;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x23 == 0) goto B81;

    B68:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B82;
        if ((w9 & (1UL << 0)) != 0) goto B252;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B73;
        goto B74;

    B252:
        if ((w9 & (1UL << 0)) != 0) goto B74;

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B167;
        MasterDataManager.GetMasterBoostItem(/* … */);
        UnresolvedCall();
        goto B68;

    B79:
        if (x8 == 0) goto B207;
        CallIndirect(x9);
        goto B207;

    B81:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B160;

    B82:
        UnresolvedCall();
        if (w8 != 0) goto B253;
        UnresolvedCall();

    B253:
        if (x1 != 0) goto B255;
        if (w9 != 0) goto B254;
        UnresolvedCall();

    B254:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B255:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B212;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B90:

    B91:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B109;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if ((w9 & (1UL << 0)) != 0) goto B256;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B96;
        goto B257;

    B256:
        if ((w9 & (1UL << 0)) != 0) goto B257;

    B96:
        UnresolvedCall();

    B257:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B150;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B151;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x24 == 0) goto B91;
        // cmp w8, #1
        if (ArmCondition.LT) goto B107;
        if (x22 == 0) goto B158;

    B103:
        if (x8 == 0) goto B159;
        UnresolvedCall();
        if (x8 == 0) goto B157;
        // cmp w27, w9
        if (ArmCondition.GE) goto B107;
        // cmp w25, w9
        if (ArmCondition.LT) goto B103;

    B107:
        // cmp w27, w8
        if (ArmCondition.LT) goto B90;
        goto B110;

    B109:

    B110:
        UnresolvedCall();
        // cmp w27, w23
        if (ArmCondition.GE) goto B117;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B212;
        // cmp w8, #1
        if (ArmCondition.NE) goto B115;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B212;
        _ = UserDataManager.CurrentTotalJewel;
        // cmp w0, w22
        if (ArmCondition.GE) goto B139;

    B115:
        AutoLiveUtility.RemoveConsecutiveAutoLiveData(/* … */);
        if (w8 == 0) goto B138;
        AutoLiveUtility.ShowConsecutiveAutoLiveNotEnoughDialog(/* … */);
        goto B207;

    B117:
        UnresolvedCall();
        CallConstructor<UserBoostItemRequest>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Distinct<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B212;
        UnresolvedCall();

    B119:
        if (x23 == 0) goto B152;
        if (x9 == 0) goto B124;

    B122:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B125;
        if (ArmCondition.NE) goto B122;

    B124:
        UnresolvedCall();
        goto B126;

    B125:

    B126:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B200;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x24 == 0) goto B155;
        if (x9 == 0) goto B132;

    B130:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B133;
        if (ArmCondition.NE) goto B130;

    B132:
        UnresolvedCall();
        goto B134;

    B133:

    B134:
        CallIndirect(x8);
        if (x23 == 0) goto B156;
        UnresolvedCall();
        CallConstructor<UserBoostItemRequest.Cost>(/* … */);
        if (x24 == 0) goto B153;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B154;
        UnresolvedCall();
        goto B119;

    B138:
        AutoLiveUtility.ShowConsecutiveAutoLiveCompleteDialog(/* … */);
        goto B207;

    B139:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B212;
        MasterDataManager.GetMasterJewelBehavior(/* … */);
        if (x0 == 0) goto B212;
        UnresolvedCall();
        CallConstructor<PostUserJewelBehaviorAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B145;
        if (x19 == 0) goto B146;

    B143:
        if (x21 != 0) goto B149;
        goto B212;

    B145:
        UnresolvedCall();
        if (x19 != 0) goto B143;

    B146:
        if (w9 != 0) goto B148;
        UnresolvedCall();

    B148:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x21 == 0) goto B212;

    B149:
        goto B206;

    B150:
        UnresolvedCall();
        goto B169;

    B151:
        UnresolvedCall();
        goto B169;

    B152:
        UnresolvedCall();
        goto B169;

    B153:
        UnresolvedCall();
        goto B169;

    B154:
        UnresolvedCall();
        goto B169;

    B155:
        UnresolvedCall();
        goto B169;

    B156:
        UnresolvedCall();
        goto B169;

    B157:
        UnresolvedCall();
        goto B169;

    B158:
        if (x8 != 0) goto B162;

    B159:
        UnresolvedCall();
        goto B169;

    B160:
        if ((w9 & (1UL << 0)) != 0) goto B163;
        UnresolvedCall();
        goto B164;

    B162:
        UnresolvedCall();
        goto B169;

    B163:

    B164:
        if ((w9 & (1UL << 0)) != 0) goto B166;
        UnresolvedCall();

    B166:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 != 0) goto B168;

    B167:
        UnresolvedCall();
        goto B169;

    B168:
        MasterDataManager.GetMasterBoostItem(/* … */);
        UnresolvedCall();

    B169:
        goto B216;
        goto B216;
        goto B216;
        goto B216;
        goto B224;
        goto B216;
        goto B220;
        goto B220;
        goto B220;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B216;
        goto B216;
        goto B216;
        goto B198;
        goto B198;
        goto B220;
        goto B220;
        goto B220;
        goto B223;
        goto B220;
        goto B198;
        goto B198;

    B198:
        // cmp w1, #1
        if (ArmCondition.NE) goto B213;
        UnresolvedCall();
        UnresolvedCall();

    B200:
        UnresolvedCall();
        if (x21 == 0) goto B212;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B212;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<PostUserBoostItemAPI>(/* … */);
        _ = APIExecutor.Instance;
        UnresolvedCall();
        CallConstructor<APICore.OnAPIEventHandler<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B208;
        if (x19 == 0) goto B209;

    B204:
        if (x20 == 0) goto B212;

    B205:

    B206:
        APIExecutor.Execute<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);

    B207:
        return;

    B208:
        UnresolvedCall();
        if (x19 != 0) goto B204;

    B209:
        if (w9 != 0) goto B211;
        UnresolvedCall();

    B211:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x20 != 0) goto B205;

    B212:
        UnresolvedCall();

    B213:
        UnresolvedCall();
        goto B228;
        goto B223;
        goto B216;

    B216:
        // cmp w1, #1
        if (ArmCondition.NE) goto B219;
        UnresolvedCall();
        UnresolvedCall();
        goto B82;

    B219:
        UnresolvedCall();
        goto B228;

    B220:
        goto B224;
        goto B223;
        goto B223;

    B223:

    B224:
        // cmp w1, #1
        if (ArmCondition.NE) goto B227;
        UnresolvedCall();
        UnresolvedCall();
        goto B110;

    B227:
        UnresolvedCall();

    B228:
        UnresolvedCall();
        UnresolvedCall();
    }

    public static bool CheckConsecutiveAutoLiveEnd(ConsecutiveAutoLiveData.RunMode runMode)
    {
        AutoLiveUtility.LoadConsecutiveAutoLiveData(/* … */);
        // cmp w19, #1
        if (ArmCondition.EQ) goto B3;
        if (w19 != 0) goto B5;
        AutoLiveUtility.GetAutoLiveRemainingCount(/* … */);
        // cmp w0, #0
        return Result();

    B3:
        AutoLiveUtility.GetCurrentConsecutiveAutoLiveRemainCount(/* … */);
        if (x19 == 0) goto B6;
        // cmp w0, #1
        // ccmp w9, w8, #0, ge
        return Result();

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public static void ExecuteOrWaitForResume(Action callEvent)
    {
        AutoLiveUtility.IsRunningConsecutiveAutoLive(/* … */);
        if (w0 == 0) goto B3;
        if (x19 == 0) goto B4;
        TailJumpIndirect(x2);

    B3:
        TailCall(Sekai.AutoLiveUtility.SetResumeCallback);

    B4:
        return;
    }

    public static void FinishConsecutiveAutoLive()
    {
        AutoLiveUtility.LoadConsecutiveAutoLiveData(/* … */);
        if (x0 == 0) goto B2;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B13;

    B10:
        if (x0 == 0) goto B8;

    B11:
        TailCall(Sekai.UserDataManager.AddTemporaryCache);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B10;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        UnresolvedCall();
    }

    public static int GetAutoLiveCurrentCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B7;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        if (x8 == 0) goto B8;
        return Result();

    B7:
        return Result();

    B8:
        UnresolvedCall();
    }

    public static int GetAutoLiveDailyLimitCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.UserDataManager.GetAutoLiveDailyLimitCount);

    B4:
        UnresolvedCall();
    }

    public static ScreenLayerAutoLiveFront GetAutoLiveFrontScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.GetLayerComponent<object>);

    B4:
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

    public static int GetAutoLiveRemainingCount()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        UserDataManager.GetAutoLiveDailyLimitCount(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if (x8 == 0) goto B11;

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public static int[] GetAvailableBoostItemIds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B5;
        MasterDataManager.GetMasterConfigToString(/* … */);
        if (x0 == 0) goto B5;
        System.String.Split(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        TailCall(System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
    }

    public static int GetCurrentConsecutiveAutoLiveRemainCount()
    {
        AutoLiveUtility.LoadConsecutiveAutoLiveData(/* … */);
        if (x0 == 0) goto B9;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public static bool IsCreatedConsecutiveAutoLiveData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B12;

    B9:
        if (x0 == 0) goto B3;

    B10:
        UserDataManager.TryGetTemporaryCache<__Il2CppFullySharedGenericType>(/* … */);
        // cmp x8, #0
        return Result();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B9;

    B12:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B3:
        UnresolvedCall();
    }

    public static bool IsExistAutoLiveFrontScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B10;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;

    B6:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        TailCall(UnityEngine.GameObject.get_activeInHierarchy);

    B9:
        return Result();

    B10:
        UnresolvedCall();
    }

    public static bool IsRequiredLowBatteryModeAutoLive()
    {
        AutoLiveUtility.LoadConsecutiveAutoLiveData(/* … */);
        if (x0 == 0) goto B3;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        // cmp w8, #1

    B3:
        return Result();

    B4:
        return Result();
    }

    public static bool IsRunningConsecutiveAutoLive()
    {
        if ((w8 & (1UL << 0)) == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B15;

    B11:
        if (x0 == 0) goto B3;

    B12:
        UserDataManager.TryGetTemporaryCache<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B7;

    B7:
        return Result();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B11;

    B15:
        UnresolvedCall();
        if (x20 != 0) goto B12;

    B3:
        UnresolvedCall();
    }

    public static bool IsWaitingAutoLive()
    {
        AutoLiveUtility.IsRunningConsecutiveAutoLive(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B2;
        return Result();

    B2:
        TailCall(Sekai.AutoLiveUtility.IsExistAutoLiveFrontScreen);
    }

    public static ConsecutiveAutoLiveData LoadConsecutiveAutoLiveData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B11;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B12;

    B9:
        if (x0 == 0) goto B3;

    B10:
        UserDataManager.TryGetTemporaryCache<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B9;

    B12:
        UnresolvedCall();
        if (x20 != 0) goto B10;

    B3:
        UnresolvedCall();
    }

    public static void RemoveConsecutiveAutoLiveData()
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B11;

    B8:
        if (x0 == 0) goto B6;

    B9:
        TailCall(Sekai.UserDataManager.RemoveTemporaryCache);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B8;

    B11:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        UnresolvedCall();
    }

    public static void RemoveConsecutiveAutoLiveFrontScreen()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B16;
        goto B14;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B16:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w9 == 0) goto B19;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B20;

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;
        TailCall(Sekai.ScreenManager.RemoveScreen);

    B19:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B8;

    B20:
        return;

    B14:
        UnresolvedCall();
    }

    public static void ResumeConsecutiveAutoLive()
    {
        AutoLiveUtility.LoadConsecutiveAutoLiveData(/* … */);
        if (x0 == 0) goto B2;

    B2:
        if ((w8 & (1UL << 0)) == 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B13;

    B10:
        if (x0 == 0) goto B8;

    B11:
        TailCall(Sekai.UserDataManager.AddTemporaryCache);

    B12:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B10;

    B13:
        UnresolvedCall();
        if (x21 != 0) goto B11;

    B8:
        UnresolvedCall();
    }

    public static void SaveConsecutiveAutoLiveData(ConsecutiveAutoLiveData data)
    {
        if ((w8 & (1UL << 0)) == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 == 0) goto B11;

    B8:
        if (x0 == 0) goto B6;

    B9:
        TailCall(Sekai.UserDataManager.AddTemporaryCache);

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B8;

    B11:
        UnresolvedCall();
        if (x21 != 0) goto B9;

    B6:
        UnresolvedCall();
    }

    public static void SetResumeCallback(Action callEvent)
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if ((w8 & (1UL << 0)) == 0) goto B6;

    B2:
        if (w8 == 0) goto B7;

    B3:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;
        goto B14;

    B5:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B2;

    B6:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B3;

    B7:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B14;

    B8:
        ScreenManager.GetLayerComponent<object>(/* … */);
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 == 0) goto B13;

    B10:
        if (x20 == 0) goto B14;
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Implicit(/* … */);
        if (w0 != 0) goto B10;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public static SubWindowDialog ShowConsecutiveAutoLiveCompleteDialog(Action onAutoLiveFinished)
    {
        // Generated implementations: 1, 232 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        UnresolvedCall();
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        _ = ScreenManager.Instance;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B7;
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B7:
        UnresolvedCall();
    }

    public static SubWindowDialog ShowConsecutiveAutoLiveEndedLimitedMusicDialog()
    {
        // Generated implementations: 1, 204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (w8 == 0) goto B8;
        if (x21 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    public static void ShowConsecutiveAutoLiveEventMaintenanceDialog()
    {
        // Generated implementations: 1, 200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (w8 == 0) goto B8;
        if (x21 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    public static SubWindowDialog ShowConsecutiveAutoLiveExpiredColorfulPassDialog()
    {
        // Generated implementations: 1, 204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (w8 == 0) goto B8;
        if (x21 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    public static SubWindowDialog ShowConsecutiveAutoLiveNotEnoughDialog()
    {
        // Generated implementations: 1, 204 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        if (w8 == 0) goto B8;
        if (x21 == 0) goto B9;

    B6:
        if (x19 == 0) goto B12;

    B7:
        TailCall(Sekai.ScreenManager.ShowSubWindowDialog<object>);

    B8:
        UnresolvedCall();
        if (x21 != 0) goto B6;

    B9:
        if (w9 != 0) goto B11;
        UnresolvedCall();

    B11:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (x19 != 0) goto B7;

    B12:
        UnresolvedCall();
    }

    public static ConsecutiveAutoLivePauseDialog ShowConsecutiveAutoLivePauseDialog(Action onClickResume, Action onClickCancel)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        ConsecutiveAutoLivePauseDialog.Setup(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

    public static ConsecutiveAutoLiveSettingDialog ShowConsecutiveAutoLiveSettingDialog(Action onClickOK, Action onClickCancel)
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
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B8;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x0 == 0) goto B8;
        ConsecutiveAutoLiveSettingDialog.Setup(/* … */);
        return Result();

    B8:
        UnresolvedCall();
    }

}
