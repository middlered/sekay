// Sekai.ActionSetController
namespace Sekai;

class ActionSetController
{
    public ActionSetController()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void AddPlans(UserActionSet[] actionSets, int areaId, AreaTimeType areaTimeType)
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
        if (x21 == 0) goto B22;
        // cmp x8, #0
        // ccmp w8, #1, #8, ne
        if (ArmCondition.GE) goto B23;

    B22:
        return;

    B23:
        goto B9;

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 == 0) goto B19;

    B7:
        UnityEngine.Debug.LogError(/* … */);

    B8:
        // cmp w25, w8
        if (ArmCondition.GE) goto B22;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x24 == 0) goto B20;
        if (x0 == 0) goto B20;
        MasterDataManager.GetMasterActionSet(/* … */);
        if (x0 == 0) goto B6;
        AreaUtility.IsMatchAreaTimeType(/* … */);
        if (w0 == 0) goto B8;
        ActionSetController.ExistsActionSetPlan(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B20;
        UnresolvedCall();
        if (x8 == 0) goto B20;
        ActionSetController.RegisterArraivalEvent(/* … */);
        if (x0 == 0) goto B20;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Enqueue(/* … */);
        goto B8;

    B19:
        UnresolvedCall();
        goto B7;

    B20:
        UnresolvedCall();
    }

    public void AlreadyReadScenario(int actionSetId)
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
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B22;
        if (x0 == 0) goto B27;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B27;
        if (x8 == 0) goto B27;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B22;
        if (x0 == 0) goto B27;
        UnresolvedCall();
        if (x0 == 0) goto B27;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        if ((w9 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B16;
        goto B17;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B17;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B24;
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B23;
        AreaObjectCharacterView.SetupStatusIcon(/* … */);
        goto B11;

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B22:
        return;

    B23:
        UnresolvedCall();
        goto B26;

    B24:
        UnresolvedCall();
        goto B26;

    B25:
        UnresolvedCall();

    B26:

    B27:
        UnresolvedCall();
        goto B32;
        goto B32;
        goto B32;
        goto B32;
        goto B32;

    B32:
        // cmp w1, #1
        if (ArmCondition.NE) goto B35;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B22;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ArrivalActionSetPlanTime(int mapClockHour, int mapClockMinute)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B9;
        if (x0 == 0) goto B12;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B17;
        // cmp w25, #2
        if (ArmCondition.NE) goto B17;
        goto B18;

    B17:

    B18:
        if (x22 == 0) goto B12;
        AreaClock.RemoveTimeEvent(/* … */);

    B9:
        if (x8 == 0) goto B12;
        if (w9 != 0) goto B21;
        ActionSetController.PlayPlan(/* … */);

    B21:
        return;

    B12:
        UnresolvedCall();
    }

    public void CleanPlans()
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
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B15;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x28 == 0) goto B24;
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        UnityEngine.Resources.UnloadAsset(/* … */);
        goto B4;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B16:
        if (x20 == 0) goto B25;
        UnresolvedCall();
        if (w0 == 0) goto B20;
        // cmp w2, #1
        if (ArmCondition.LT) goto B21;
        System.Array.Clear(/* … */);
        goto B21;

    B20:

    B21:
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B25;
        System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        goto B30;
        goto B30;
        goto B30;
        goto B30;
        goto B30;

    B30:
        // cmp w1, #1
        if (ArmCondition.NE) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B16;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public static int ConvertTimeValue(int hourValue, int minuteValue)
    {
        return Result();
    }

    private bool CreatePlayer(ActionSetData data, UserActionSet userActionSet)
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
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B33;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B34;
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B10:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x23 == 0) goto B28;
        UnresolvedCall();
        if (x19 == 0) goto B29;
        if (x8 == 0) goto B27;
        if (x24 == 0) goto B30;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x24 == 0) goto B31;
        AreaObjectCharacter.AttachActionSetDetail(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B32;
        UnresolvedCall();
        goto B6;

    B20:

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B36;
        if (x19 == 0) goto B37;
        if (x0 == 0) goto B38;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B25:
        return Result();

    B26:
        UnresolvedCall();
        goto B73;

    B27:
        UnresolvedCall();
        goto B73;

    B28:
        UnresolvedCall();
        goto B73;

    B29:
        UnresolvedCall();
        goto B73;

    B30:
        UnresolvedCall();
        goto B73;

    B31:
        UnresolvedCall();
        goto B73;

    B32:
        UnresolvedCall();
        goto B73;

    B33:
        UnresolvedCall();
        goto B73;

    B34:
        UnresolvedCall();
        goto B73;

    B35:
        UnresolvedCall();
        goto B73;

    B36:
        UnresolvedCall();
        goto B73;

    B37:
        UnresolvedCall();
        goto B73;

    B38:
        UnresolvedCall();
        goto B73;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;
        goto B48;

    B48:
        goto B67;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;
        goto B63;

    B63:
        // cmp w22, #1
        if (ArmCondition.NE) goto B66;
        UnresolvedCall();
        UnresolvedCall();
        goto B21;

    B66:
        UnresolvedCall();

    B67:
        // cmp w22, #1
        if (ArmCondition.NE) goto B74;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B72;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B71;
        UnresolvedCall();

    B71:
        CP.LogUtility.LogException(/* … */);
        goto B25;

    B72:
        UnresolvedCall();
        UnresolvedCall();

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void DestroyCurrentPlayer()
    {
        // Generated implementations: 1, 132 bytes total.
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
        if (x0 == 0) goto B26;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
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
        if (x20 == 0) goto B22;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.All<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B5;
        if (x8 == 0) goto B24;
        UnityEngine.Resources.UnloadAsset(/* … */);
        goto B5;

    B19:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B20:
        if (x0 == 0) goto B26;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B22:
        UnresolvedCall();
        goto B25;

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnresolvedCall();

    B25:

    B26:
        UnresolvedCall();
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;
        goto B36;

    B36:
        // cmp w1, #1
        if (ArmCondition.NE) goto B39;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B20;
        UnresolvedCall();

    B39:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool ExistsActionSetPlan(int actionSetId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B8:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B14;
        // cmp w8, w19
        if (ArmCondition.NE) goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        return Result();

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        goto B17;
        goto B17;

    B17:
        // cmp w1, #1
        if (ArmCondition.NE) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B20;
        goto B13;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private bool ExistsPlayingActionSet(int actionSetId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public ActionSetPlayer GetPlayer(int actionSetId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        return Result();

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    public string GetReadScenarioStatus(int actionSetId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B9;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B9;
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public int GetSyncTargetPathNumber(int actionSetId, int areaCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w20 & (1UL << 31)) != 0) goto B30;
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B19;
        if (x0 == 0) goto B25;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B25;
        if (x0 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B9:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        if ((w9 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B13:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B22;
        if (x9 == 0) goto B23;
        // cmp w9, w19
        if (ArmCondition.NE) goto B9;
        goto B21;

    B19:
        ActionSetController.ExistsActionSetPlan(/* … */);
        return Result();

    B20:

    B21:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        return Result();

    B22:
        UnresolvedCall();
        goto B24;

    B23:
        UnresolvedCall();

    B24:

    B25:
        UnresolvedCall();
        goto B28;
        goto B28;
        goto B28;

    B28:
        // cmp w1, #1
        if (ArmCondition.NE) goto B32;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B31;

    B30:
        return Result();

    B31:
        UnresolvedCall();

    B32:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void Init(AreaController areaController, AreaClock areaClock, AreaController.InstantiateCharacterMethod instantiaceCharacter)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Queue<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public IEnumerator LoadActionSetAndCharacters(Action onError, Dictionary<string, CharacterCacheData> characterCacheMap, HashSet<string> destroyMobNames)
    {
        // Generated implementations: 8, 5116 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public IEnumerator LoadActionSetAndCharactersAsync(Action onError, Dictionary<string, CharacterCacheData> characterCacheMap, HashSet<string> destroyMobNames)
    {
        // Generated implementations: 10, 5524 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void OnFinishActionSetDetailPlayer(ActionSetDetailPlayer detailPlayer)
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

    B2:
        if (x19 == 0) goto B47;
        if (x0 == 0) goto B47;
        _ = AreaObjectCharacter.ActionSetDetailPlayerQueueCount;
        // cmp w0, #0
        if (ArmCondition.GT) goto B18;
        if (x8 == 0) goto B47;
        if (w8 != 0) goto B18;
        if (x9 == 0) goto B47;
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B18;
        if (x9 == 0) goto B47;
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        if (x0 == 0) goto B47;
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        UnityEngine.Object.Destroy(/* … */);

    B18:
        if (x0 == 0) goto B47;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B33;
        if (x0 == 0) goto B47;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B47;
        if (x0 == 0) goto B47;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B24:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        if ((w9 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B29;
        goto B30;

    B28:
        if ((w9 & (1UL << 0)) != 0) goto B30;

    B29:
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B46;
        if (w8 != 0) goto B24;
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B33:
        return;

    B34:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B35:
        if (x0 == 0) goto B47;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B47;
        if (w8 == 0) goto B40;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B41;
        goto B44;

    B40:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B44;

    B41:
        if (x0 == 0) goto B47;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B47;
        UnityEngine.Resources.UnloadAsset(/* … */);

    B44:
        if (x0 == 0) goto B47;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Remove(/* … */);
        UnresolvedCall();
        return;

    B46:
        UnresolvedCall();

    B47:
        UnresolvedCall();
        goto B49;
        goto B49;

    B49:
        // cmp w1, #1
        if (ArmCondition.NE) goto B52;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B35;
        UnresolvedCall();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public void PlayPlan(int areaId, int mapStartHour, int mapStartMinute, ActionSetController.ActionSetPlanPlayMode planPlayMode)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        if (x8 == 0) goto B416;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B416;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B385;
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
        if (x24 == 0) goto B410;
        // cmp w8, w22
        if (ArmCondition.NE) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B412;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B21;
        if (x20 == 0) goto B415;
        UnresolvedCall();
        goto B5;

    B19:
        if (x20 == 0) goto B413;
        UnresolvedCall();
        goto B5;

    B21:
        if (x8 == 0) goto B414;
        // cmp w9, w8
        if (ArmCondition.LT) goto B5;
        if (x20 == 0) goto B417;
        UnresolvedCall();
        if (w8 != 0) goto B26;
        UnresolvedCall();

    B26:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B34;
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B421;
        if (x0 == 0) goto B30;
        UnresolvedCall();
        if (x0 == 0) goto B423;

    B30:
        if (w8 == 0) goto B422;
        UnresolvedCall();
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        CP.LogUtility.LogError(/* … */);

    B34:
        if (x8 == 0) goto B420;
        if (x0 == 0) goto B418;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B37:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B55;
        if ((w9 & (1UL << 0)) != 0) goto B41;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B42;
        goto B43;

    B41:
        if ((w9 & (1UL << 0)) != 0) goto B43;

    B42:
        UnresolvedCall();

    B43:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B241;
        if (x21 == 0) goto B242;
        if (x0 == 0) goto B243;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if (x8 == 0) goto B244;
        if (x0 == 0) goto B245;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B37;

    B50:
        if (x8 == 0) goto B255;
        CallIndirect(x9);
        if (w8 != 0) goto B53;
        UnresolvedCall();

    B53:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        goto B56;

    B55:

    B56:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B419;
        // cmp w26, #0xa
        if (ArmCondition.EQ) goto B59;
        if (w26 != 0) goto B386;

    B59:
        if ((w21 & (1UL << 0)) != 0) goto B5;
        ActionSetController.CreatePlayer(/* … */);
        if (w0 == 0) goto B5;
        if (w8 == 0) goto B63;
        goto B187;

    B63:
        if (x8 == 0) goto B432;
        if (x0 == 0) goto B433;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B435;
        if (x0 == 0) goto B436;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B68:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B161;
        if ((w9 & (1UL << 0)) != 0) goto B72;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B73;
        goto B74;

    B72:
        if ((w9 & (1UL << 0)) != 0) goto B74;

    B73:
        UnresolvedCall();

    B74:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B251;
        if (x8 == 0) goto B252;
        if (w8 != 0) goto B68;
        if (x8 == 0) goto B264;
        if (x0 == 0) goto B96;
        // cmp w8, #1
        if (ArmCondition.LT) goto B96;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B271;
        if (x9 == 0) goto B272;
        if (x0 == 0) goto B273;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B274;
        // fcmp s12, s10
        if (ArmCondition.LT) goto B96;
        if (x8 == 0) goto B278;
        // cmp w9, #1
        if (ArmCondition.NE) goto B96;
        // fcmp s12, s10
        if (ArmCondition.NE) goto B95;
        if (x0 == 0) goto B286;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B287;
        if (x9 == 0) goto B288;
        if (x9 == 0) goto B289;
        if (x0 == 0) goto B290;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B291;
        // fcmp s13, s0
        if (ArmCondition.LE) goto B96;

    B95:

    B96:
        if (x8 == 0) goto B265;
        if (w9 == 0) goto B99;
        goto B117;

    B99:
        if (x0 == 0) goto B276;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B101:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B111;
        if ((w9 & (1UL << 0)) != 0) goto B105;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B106;
        goto B516;

    B105:
        if ((w9 & (1UL << 0)) != 0) goto B516;

    B106:
        UnresolvedCall();

    B516:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B152;
        if (x0 == 0) goto B153;
        AreaObjectCharacter.SetCellPosition(/* … */);
        // fcmp s12, s0
        if (ArmCondition.LT) goto B112;
        goto B101;

    B111:
        goto B113;

    B112:

    B113:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B275;
        // cmp w26, #0xc
        if (ArmCondition.EQ) goto B68;
        if (w26 != 0) goto B162;
        if (x8 == 0) goto B279;

    B117:
        // cmp w8, #1
        if (ArmCondition.NE) goto B68;
        goto B120;

    B119:
        if ((w25 & (1UL << 0)) != 0) goto B68;

    B120:
        if (x8 == 0) goto B257;
        if (x0 == 0) goto B258;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B123:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B134;
        if ((w9 & (1UL << 0)) != 0) goto B127;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B128;
        goto B519;

    B127:
        if ((w9 & (1UL << 0)) != 0) goto B519;

    B128:
        UnresolvedCall();

    B519:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B140;
        if (x0 == 0) goto B141;
        AreaObjectCharacter.SetCellPosition(/* … */);
        if (x0 == 0) goto B142;
        AreaObjectCharacter.UpdateDrawOrder(/* … */);
        // fcmp s12, s0
        if (ArmCondition.LT) goto B135;
        goto B123;

    B134:
        goto B136;

    B135:

    B136:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B256;
        // cmp w26, #0x14
        if (ArmCondition.EQ) goto B119;
        if (w26 == 0) goto B119;
        goto B162;

    B140:
        UnresolvedCall();
        goto B441;

    B141:
        UnresolvedCall();
        goto B441;

    B142:
        UnresolvedCall();
        goto B441;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;
        goto B150;

    B150:
        // cmp w25, #1
        if (ArmCondition.NE) goto B295;
        UnresolvedCall();
        UnresolvedCall();
        goto B136;

    B152:
        UnresolvedCall();
        goto B441;

    B153:
        UnresolvedCall();
        goto B441;
        goto B159;
        goto B159;
        goto B159;
        goto B159;

    B159:
        // cmp w25, #1
        if (ArmCondition.NE) goto B293;
        UnresolvedCall();
        UnresolvedCall();
        goto B113;

    B161:

    B162:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B437;
        // cmp w26, #0x19
        if (ArmCondition.EQ) goto B165;
        if (w26 != 0) goto B386;

    B165:
        if (x0 == 0) goto B438;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B439;
        if (x0 == 0) goto B440;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B169:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B183;
        if ((w9 & (1UL << 0)) != 0) goto B173;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B174;
        goto B175;

    B173:
        if ((w9 & (1UL << 0)) != 0) goto B175;

    B174:
        UnresolvedCall();

    B175:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B248;
        if (x9 == 0) goto B249;
        if (x9 == 0) goto B250;
        // cmp w10, w9
        if (ArmCondition.GE) goto B181;
        if (x0 == 0) goto B253;
        AreaObjectCharacter.PlayActionSet(/* … */);
        goto B169;

    B181:
        if (x0 == 0) goto B254;
        AreaObjectCharacter.CancelAttachedDetailPlayer(/* … */);
        goto B169;

    B183:

    B184:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B434;
        // cmp w26, #0x1d
        if (ArmCondition.EQ) goto B235;
        if (w26 != 0) goto B386;

    B187:
        // cmp w8, #1
        if (ArmCondition.NE) goto B235;
        if (x0 == 0) goto B429;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B430;
        if (x0 == 0) goto B431;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B192:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B231;
        if ((w9 & (1UL << 0)) != 0) goto B196;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B197;
        goto B198;

    B196:
        if ((w9 & (1UL << 0)) != 0) goto B198;

    B197:
        UnresolvedCall();

    B198:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B246;
        if (x8 == 0) goto B247;
        if (w8 != 0) goto B192;
        if (x8 == 0) goto B259;
        if (x0 == 0) goto B220;
        // cmp w8, #1
        if (ArmCondition.LT) goto B220;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B266;
        if (x9 == 0) goto B267;
        if (x0 == 0) goto B268;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B269;
        // fcmp s8, s10
        if (ArmCondition.LT) goto B220;
        if (x8 == 0) goto B277;
        // cmp w9, #1
        if (ArmCondition.NE) goto B220;
        // fcmp s8, s10
        if (ArmCondition.NE) goto B219;
        if (x0 == 0) goto B280;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B281;
        if (x9 == 0) goto B282;
        if (x9 == 0) goto B283;
        if (x0 == 0) goto B284;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B285;
        // fcmp s11, s0
        if (ArmCondition.LE) goto B220;

    B219:

    B220:
        if (x8 == 0) goto B260;
        if (x0 == 0) goto B261;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B262;
        if (x0 == 0) goto B263;
        if (w8 == 0) goto B228;
        // fcmp s0, s2
        if (ArmCondition.NE) goto B230;
        // fcmp s1, s0
        if (ArmCondition.NE) goto B230;
        AreaObjectCharacter.PlayActionSet(/* … */);
        goto B192;

    B228:
        AreaObjectCharacter.SetCellPosition(/* … */);
        if (x0 == 0) goto B270;
        AreaObjectCharacter.PlayActionSet(/* … */);
        goto B192;

    B230:
        AreaObjectCharacter.BlendActionSet(/* … */);
        goto B192;

    B231:

    B232:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B428;
        // cmp w26, #0x1d
        if (ArmCondition.EQ) goto B235;
        if (w26 != 0) goto B386;

    B235:
        if (x8 == 0) goto B424;
        System.String.op_Equality(/* … */);
        // cmp x8, #0
        if ((w8 & (1UL << 0)) == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B426;
        MasterDataManager.GetMasterActionSet(/* … */);
        if (x8 == 0) goto B427;
        if (x0 == 0) goto B425;
        AreaObjectCharacterView.SetupStatusIcon(/* … */);
        goto B5;

    B241:
        UnresolvedCall();
        goto B441;

    B242:
        UnresolvedCall();
        goto B441;

    B243:
        UnresolvedCall();
        goto B441;

    B244:
        UnresolvedCall();
        goto B441;

    B245:
        UnresolvedCall();
        goto B441;

    B246:
        UnresolvedCall();
        goto B441;

    B247:
        UnresolvedCall();
        goto B441;

    B248:
        UnresolvedCall();
        goto B441;

    B249:
        UnresolvedCall();
        goto B441;

    B250:
        UnresolvedCall();
        goto B441;

    B251:
        UnresolvedCall();
        goto B441;

    B252:
        UnresolvedCall();
        goto B441;

    B253:
        UnresolvedCall();
        goto B441;

    B254:
        UnresolvedCall();
        goto B441;

    B255:
        UnresolvedCall();
        goto B441;

    B256:
        UnresolvedCall();
        goto B441;

    B257:
        UnresolvedCall();
        goto B441;

    B258:
        UnresolvedCall();
        goto B441;

    B259:
        UnresolvedCall();
        goto B441;

    B260:
        UnresolvedCall();
        goto B441;

    B261:
        UnresolvedCall();
        goto B441;

    B262:
        UnresolvedCall();
        goto B441;

    B263:
        UnresolvedCall();
        goto B441;

    B264:
        UnresolvedCall();
        goto B441;

    B265:
        UnresolvedCall();
        goto B441;

    B266:
        UnresolvedCall();
        goto B441;

    B267:
        UnresolvedCall();
        goto B441;

    B268:
        UnresolvedCall();
        goto B441;

    B269:
        UnresolvedCall();
        goto B441;

    B270:
        UnresolvedCall();
        goto B441;

    B271:
        UnresolvedCall();
        goto B441;

    B272:
        UnresolvedCall();
        goto B441;

    B273:
        UnresolvedCall();
        goto B441;

    B274:
        UnresolvedCall();
        goto B441;

    B275:
        UnresolvedCall();
        goto B441;

    B276:
        UnresolvedCall();
        goto B441;

    B277:
        UnresolvedCall();
        goto B441;

    B278:
        UnresolvedCall();
        goto B441;

    B279:
        UnresolvedCall();
        goto B441;

    B280:
        UnresolvedCall();
        goto B441;

    B281:
        UnresolvedCall();
        goto B441;

    B282:
        UnresolvedCall();
        goto B441;

    B283:
        UnresolvedCall();
        goto B441;

    B284:
        UnresolvedCall();
        goto B441;

    B285:
        UnresolvedCall();
        goto B441;

    B286:
        UnresolvedCall();
        goto B441;

    B287:
        UnresolvedCall();
        goto B441;

    B288:
        UnresolvedCall();
        goto B441;

    B289:
        UnresolvedCall();
        goto B441;

    B290:
        UnresolvedCall();
        goto B441;

    B291:
        UnresolvedCall();
        goto B441;

    B293:
        UnresolvedCall();
        goto B367;

    B295:
        UnresolvedCall();
        goto B367;
        goto B366;
        goto B366;
        goto B366;
        goto B367;
        goto B366;
        goto B366;
        goto B366;
        goto B366;
        goto B371;
        goto B371;
        goto B371;
        goto B372;
        goto B371;
        goto B371;
        goto B371;
        goto B371;
        goto B366;
        goto B366;
        goto B371;
        goto B366;
        goto B366;
        goto B366;
        goto B366;
        goto B371;
        goto B371;
        goto B366;
        goto B366;
        goto B366;
        goto B366;
        goto B366;
        goto B366;
        goto B371;
        goto B371;
        goto B371;
        goto B371;
        goto B371;
        goto B371;
        goto B371;
        goto B371;
        goto B371;
        goto B366;
        goto B366;
        goto B371;
        goto B371;
        goto B371;
        goto B371;
        goto B371;
        goto B371;
        goto B366;
        goto B366;
        goto B366;
        goto B366;
        goto B366;
        goto B382;
        goto B383;
        goto B382;
        goto B369;
        goto B369;
        goto B369;
        goto B369;
        goto B366;
        goto B366;
        goto B366;
        goto B369;
        goto B369;
        goto B369;
        goto B369;
        goto B371;
        goto B371;
        goto B371;

    B366:

    B367:
        // cmp w25, #1
        if (ArmCondition.NE) goto B448;
        UnresolvedCall();
        UnresolvedCall();
        goto B162;

    B369:
        // cmp w25, #1
        if (ArmCondition.NE) goto B446;
        UnresolvedCall();
        UnresolvedCall();
        goto B184;

    B371:

    B372:
        // cmp w25, #1
        if (ArmCondition.NE) goto B444;
        UnresolvedCall();
        UnresolvedCall();
        goto B232;
        goto B382;
        goto B382;
        goto B382;
        goto B382;
        goto B382;
        goto B382;
        goto B382;
        goto B382;

    B382:

    B383:
        // cmp w25, #1
        if (ArmCondition.NE) goto B442;
        UnresolvedCall();
        UnresolvedCall();
        goto B56;

    B385:

    B386:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B511;

    B387:
        // cmp w26, #0x24
        if (ArmCondition.EQ) goto B389;
        if (w26 != 0) goto B409;

    B389:
        if (x20 == 0) goto B416;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B391:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B399;
        if ((w9 & (1UL << 0)) != 0) goto B395;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B396;
        goto B397;

    B395:
        if ((w9 & (1UL << 0)) != 0) goto B397;

    B396:
        UnresolvedCall();

    B397:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B411;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B391;

    B399:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B400:
        UnresolvedCall();
        if (w0 == 0) goto B405;
        // cmp w2, #1
        if (ArmCondition.LT) goto B403;
        System.Array.Clear(/* … */);

    B403:
        if ((w8 & (1UL << 0)) != 0) goto B406;
        goto B409;

    B405:
        if ((w8 & (1UL << 0)) == 0) goto B409;

    B406:
        if (x8 == 0) goto B416;
        if (x19 == 0) goto B416;
        if ((w8 & (1UL << 0)) == 0) goto B530;
        if (w8 == 0) goto B531;

    B528:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B409;

    B529:
        AreaDataController.AttachEvents(/* … */);

    B409:
        return;

    B530:
        UnresolvedCall();
        if (w8 != 0) goto B528;

    B531:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B529;
        goto B409;

    B410:
        UnresolvedCall();
        goto B441;

    B411:
        UnresolvedCall();
        goto B441;

    B412:
        UnresolvedCall();
        goto B441;

    B413:
        UnresolvedCall();
        goto B441;

    B414:
        UnresolvedCall();
        goto B441;

    B415:
        UnresolvedCall();
        goto B441;

    B416:
        UnresolvedCall();

    B417:
        UnresolvedCall();
        goto B441;

    B418:
        UnresolvedCall();
        goto B441;

    B419:
        UnresolvedCall();
        goto B441;

    B420:
        UnresolvedCall();
        goto B441;

    B421:
        UnresolvedCall();
        goto B441;

    B422:
        UnresolvedCall();
        goto B441;

    B423:
        UnresolvedCall();
        UnresolvedCall();
        goto B441;

    B424:
        UnresolvedCall();
        goto B441;

    B425:
        UnresolvedCall();
        goto B441;

    B426:
        UnresolvedCall();
        goto B441;

    B427:
        UnresolvedCall();
        goto B441;

    B428:
        UnresolvedCall();
        goto B441;

    B429:
        UnresolvedCall();
        goto B441;

    B430:
        UnresolvedCall();
        goto B441;

    B431:
        UnresolvedCall();
        goto B441;

    B432:
        UnresolvedCall();
        goto B441;

    B433:
        UnresolvedCall();
        goto B441;

    B434:
        UnresolvedCall();
        goto B441;

    B435:
        UnresolvedCall();
        goto B441;

    B436:
        UnresolvedCall();
        goto B441;

    B437:
        UnresolvedCall();
        goto B441;

    B438:
        UnresolvedCall();
        goto B441;

    B439:
        UnresolvedCall();
        goto B441;

    B440:
        UnresolvedCall();

    B441:

    B442:
        UnresolvedCall();
        goto B509;

    B444:
        UnresolvedCall();
        goto B509;

    B446:
        UnresolvedCall();
        goto B509;

    B448:
        UnresolvedCall();
        goto B509;
        UnresolvedCall();
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B509;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B508;
        goto B504;
        goto B504;
        goto B504;
        goto B508;
        goto B508;
        goto B508;

    B504:
        // cmp w1, #1
        if (ArmCondition.NE) goto B507;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B400;
        UnresolvedCall();

    B507:
        UnresolvedCall();
        goto B513;

    B508:

    B509:
        // cmp w25, #1
        if (ArmCondition.NE) goto B512;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 == 0) goto B387;

    B511:
        UnresolvedCall();

    B512:
        UnresolvedCall();

    B513:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void RegisterArraivalEvent(int arrivaiHour, int arrivaiMinute)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B21;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B13;
        // cmp w28, #2
        if (ArmCondition.NE) goto B13;
        goto B14;

    B13:

    B14:
        if (x22 == 0) goto B8;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B18;
        // cmp w21, #2
        if (ArmCondition.NE) goto B18;
        goto B19;

    B18:

    B19:
        if (x22 == 0) goto B8;
        AreaClock.AddTimeEvent(/* … */);

    B21:
        return;

    B8:
        UnresolvedCall();
    }

    public void RemovePlan(int actionSetId)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x1 == 0) goto B6;
        if (x0 == 0) goto B7;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public void UnloadAll()
    {
        ActionSetController.CleanPlans(/* … */);
        TailCall(Sekai.ActionSetController.DestroyCurrentPlayer);
    }

    public AreaClock get_AreaClock()
    {
        return Result();
    }

    public Dictionary<int, ActionSetPlayer> get_CurrentPlayers()
    {
        return Result();
    }

    public Queue<UseActionSetPlanData> get_LoadQueue()
    {
        return Result();
    }

    public List<UseActionSetPlanData> get_Plans()
    {
        return Result();
    }

    public AreaController get_RefMapController()
    {
        return Result();
    }

}
