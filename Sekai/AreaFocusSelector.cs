// Sekai.AreaFocusSelector
namespace Sekai;

class AreaFocusSelector
{
    public AreaFocusSelector()
    {
        TailCall(System.Object..ctor);
    }

    public int ChooseActionSetAreaRandom(Dictionary<int, UserArea> userAreaMap, bool existsScenarioOnly = true)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B32;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B32;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B21;

    B6:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        if ((w9 & (1UL << 0)) != 0) goto B44;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B11;
        goto B12;

    B44:
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B11:
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        AreaFocusSelector.ExitsActionSet(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        if (x21 == 0) goto B29;
        UnresolvedCall();
        goto B6;

    B15:
        if ((w9 & (1UL << 0)) != 0) goto B45;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B45:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        AreaFocusSelector.ExitsActionSet(/* … */);
        if (w0 != 0) goto B28;

    B21:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B15;

    B22:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B23:
        if (x19 == 0) goto B32;
        // cmp w1, #0
        if (ArmCondition.LE) goto B26;
        UnityEngine.Random.Range(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B27;

    B26:

    B27:
        return Result();

    B28:
        if (x21 != 0) goto B30;

    B29:
        UnresolvedCall();
        goto B31;

    B30:
        UnresolvedCall();

    B31:

    B32:
        UnresolvedCall();
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;
        goto B46;

    B46:
        // cmp w1, #1
        if (ArmCondition.NE) goto B49;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B23;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool ExitsActionSet(Dictionary<int, UserArea> userAreaMap, int areaId, bool existsScenarioOnly)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B6;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if (w0 == 0) goto B5;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        AreaFocusSelector.ExitsActionSet(/* … */);

    B5:
        return Result();

    B6:
        return Result();
    }

    public bool ExitsActionSet(UserArea userArea, bool existsScenarioOnly)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B13;
        if (x20 == 0) goto B13;
        if (w19 == 0) goto B14;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;
        goto B8;

    B7:
        // cmp w19, w8
        if (ArmCondition.GE) goto B13;

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x23 == 0) goto B15;
        if (x0 == 0) goto B15;
        MasterDataManager.GetMasterActionSet(/* … */);
        if (x0 == 0) goto B7;
        _ = MasterActionSet.ExistsScenario;
        if ((w0 & (1UL << 0)) == 0) goto B7;
        return Result();

    B13:
        return Result();

    B14:
        // cmp x8, #0
        return Result();

    B15:
        UnresolvedCall();
    }

    public UniTask<int> GetBootArea(Dictionary<int, UserArea> userAreaMap, AreaTimeType areaTimeType)
    {
        // Async MoveNext: 5344 bytes, 373 blocks, 115 conditional branches.
        // Async call: CP.LogUtility.LogException x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x13
        // Async call: Sekai.AdRewardManager.IsExistsAdReward x1
        // Async call: Sekai.AreaUtility.IsExistsUnreadHistory x1
        // Async call: Sekai.AreaUtility.IsLimitedArea x1
        // Async call: Sekai.AreaUtility.IsMatchAreaTimeType x1
        // Async call: Sekai.MasterDataManager.GetMasterActionSet x1
        // Async call: Sekai.MasterDataManager.GetMasterArea x1
        // Async call: Sekai.MasterDataManager.GetMasterCharacter2D x4
        // Async call: Sekai.MasterDataManager.GetMasterMusicShopIds x1
        // Async call: Sekai.MasterDataManager.GetMasterShop x1
        // Async call: Sekai.MasterDataManager.GetMasterSpecialStoryByCurrentTime x1
        // Async call: Sekai.MasterDataManager.GetMasterSpecialStoryEpisodeBySpecialStory x1
        // Async call: Sekai.MasterSpecialStoryEpisode.get_SpecialStoryEpisodeType x1
        // Async call: Sekai.TimeUtility.IsDateChange x1
        // Async call: Sekai.TimeUtility.IsWithinCurrentTime x1
        // Async call: Sekai.TutorialManager.get_IsTutorial x1
        // Async call: Sekai.UserDataManager.GetSpecialEpisodeStatus x1
        // Async call: Sekai.UserDeckModel..ctor x1
        // Async call: Sekai.UserDeckModel.IsContainsCharacter x2
        // Async call: Sekai.UserEpisodeStatus.get_Status x1
        // Async call: System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Values x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>..ctor x5
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add x5
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Contains x1
        // Async call: System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Remove x5
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item x7
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x4
        // Async call: System.Linq.Enumerable.Any<__Il2CppFullySharedGenericType> x2
        // Async call: System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType> x7
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x4
        // Async call: System.String.IsNullOrEmpty x1
        // Async call: System.String.op_Equality x3
        // Async call: UnityEngine.Random.Range x7
        // Generated implementations: 2, 5436 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public List<Transform> GetForcusCandidate(ActionSetController actionSetController, AreaTimeType areaTimeType)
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

    B2:
        if (w8 != 0) goto B211;
        UnresolvedCall();

    B211:
        DeckUtility.GetMainDeckCharacterIds(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x25 == 0) goto B151;
        if (x0 == 0) goto B152;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B153;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B9;

    B8:
        UnityEngine.Debug.LogError(/* … */);

    B9:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B216;
        if ((w9 & (1UL << 0)) != 0) goto B213;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B14;
        goto B15;

    B213:
        if ((w9 & (1UL << 0)) != 0) goto B15;

    B14:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x19 == 0) goto B143;
        if (x8 == 0) goto B140;
        if (x0 == 0) goto B142;
        MasterDataManager.GetMasterActionSet(/* … */);
        if (x0 == 0) goto B141;
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B9;
        if (w8 != 0) goto B20;
        UnresolvedCall();

    B20:
        AreaUtility.IsMatchAreaTimeType(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if (x8 == 0) goto B146;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x0 == 0) goto B149;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x24 == 0) goto B42;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if ((w9 & (1UL << 0)) != 0) goto B214;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B30;
        goto B31;

    B214:
        if ((w9 & (1UL << 0)) != 0) goto B31;

    B30:
        UnresolvedCall();

    B31:
        UnresolvedCall();
        UnresolvedCall();
        if (x25 == 0) goto B87;
        if (x8 == 0) goto B91;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if (x0 == 0) goto B72;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B73;
        UnresolvedCall();

    B37:
        if (x0 == 0) goto B69;
        _ = UnityEngine.Component.transform;
        if (x21 == 0) goto B68;
        UnresolvedCall();
        goto B25;

    B40:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (w8 != 0) goto B8;
        UnresolvedCall();
        goto B8;

    B42:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B76;

    B43:

    B44:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B150;
        if (w25 == 0) goto B9;

    B46:
        if (x0 == 0) goto B148;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x24 == 0) goto B63;

    B48:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B64;
        if ((w9 & (1UL << 0)) != 0) goto B215;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B53;
        goto B54;

    B215:
        if ((w9 & (1UL << 0)) != 0) goto B54;

    B53:
        UnresolvedCall();

    B54:
        UnresolvedCall();
        UnresolvedCall();
        if (x19 == 0) goto B82;
        if (x8 == 0) goto B89;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B60;
        if (x0 == 0) goto B70;
        _ = UnityEngine.Component.transform;
        if (x20 == 0) goto B71;
        UnresolvedCall();

    B60:
        if (x0 == 0) goto B66;
        _ = UnityEngine.Component.transform;
        if (x22 == 0) goto B67;
        UnresolvedCall();
        goto B48;

    B63:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B74;

    B64:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 == 0) goto B9;
        goto B147;

    B66:
        UnresolvedCall();
        goto B209;

    B67:
        UnresolvedCall();
        goto B209;

    B68:
        UnresolvedCall();
        goto B209;

    B69:
        UnresolvedCall();
        goto B209;

    B70:
        UnresolvedCall();
        goto B209;

    B71:
        UnresolvedCall();
        goto B209;

    B72:
        UnresolvedCall();
        goto B209;

    B73:
        UnresolvedCall();
        goto B209;

    B74:
        if ((w9 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();
        goto B79;

    B76:
        if ((w9 & (1UL << 0)) != 0) goto B83;
        UnresolvedCall();
        goto B84;

    B78:

    B79:
        if ((w9 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();

    B81:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B88;

    B82:
        UnresolvedCall();
        goto B209;

    B83:

    B84:
        if ((w9 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B90;

    B87:
        UnresolvedCall();
        goto B209;

    B88:
        if (x8 != 0) goto B92;

    B89:
        UnresolvedCall();
        goto B209;

    B90:
        if (x8 != 0) goto B93;

    B91:
        UnresolvedCall();
        goto B209;

    B92:
        UnresolvedCall();
        goto B209;

    B93:
        UnresolvedCall();
        goto B209;
        goto B119;
        goto B122;
        goto B119;
        goto B119;
        goto B122;
        goto B122;
        goto B119;
        goto B119;
        goto B122;
        goto B122;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B119;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B122;
        goto B119;

    B119:
        // cmp w1, #1
        if (ArmCondition.NE) goto B144;
        UnresolvedCall();
        UnresolvedCall();
        goto B44;
        goto B122;

    B122:
        // cmp w1, #1
        if (ArmCondition.NE) goto B138;
        UnresolvedCall();
        UnresolvedCall();
        goto B64;

    B216:

    B125:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x0 != 0) goto B154;
        // cmp w19, #0xc
        if (ArmCondition.EQ) goto B217;
        if (w19 != 0) goto B137;

    B217:
        if (x23 == 0) goto B155;
        // cmp w8, #1
        if (ArmCondition.GE) goto B137;
        if (x21 == 0) goto B156;
        // cmp w8, #1
        if (ArmCondition.GE) goto B137;
        if (x20 == 0) goto B157;
        // cmp w8, #1
        if (ArmCondition.GE) goto B137;
        if (x22 == 0) goto B158;
        // cmp w8, #0
        if (ArmCondition.GT) goto B137;

    B136:

    B137:
        return Result();

    B138:

    B139:
        UnresolvedCall();
        goto B218;

    B140:
        UnresolvedCall();
        goto B209;

    B141:
        UnresolvedCall();
        goto B209;

    B142:
        UnresolvedCall();
        goto B209;

    B143:
        UnresolvedCall();
        goto B209;

    B144:

    B145:
        UnresolvedCall();
        goto B218;

    B146:
        UnresolvedCall();
        goto B209;

    B147:
        UnresolvedCall();
        goto B209;

    B148:
        UnresolvedCall();
        goto B209;

    B149:
        UnresolvedCall();
        goto B209;

    B150:
        UnresolvedCall();
        goto B209;

    B151:
        UnresolvedCall();
        goto B209;

    B152:
        UnresolvedCall();
        goto B209;

    B153:
        UnresolvedCall();
        goto B209;

    B154:
        UnresolvedCall();
        goto B209;

    B155:
        UnresolvedCall();
        goto B209;

    B156:
        UnresolvedCall();
        goto B209;

    B157:
        UnresolvedCall();
        goto B209;

    B158:
        UnresolvedCall();
        goto B209;
        goto B139;
        goto B145;
        goto B175;
        goto B175;
        goto B175;
        goto B175;
        goto B175;
        goto B175;
        goto B175;
        goto B175;
        goto B175;
        goto B175;
        goto B175;
        goto B175;
        goto B175;
        goto B175;

    B175:
        goto B203;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;
        goto B198;

    B198:

    B218:
        // cmp w19, #1
        if (ArmCondition.NE) goto B202;
        UnresolvedCall();
        UnresolvedCall();
        goto B125;

    B202:
        UnresolvedCall();

    B203:
        // cmp w19, #1
        if (ArmCondition.NE) goto B210;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B208;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B207;
        UnresolvedCall();

    B207:
        CP.LogUtility.LogException(/* … */);
        goto B136;

    B208:
        UnresolvedCall();
        UnresolvedCall();

    B209:
        UnresolvedCall();

    B210:
        UnresolvedCall();
        UnresolvedCall();
    }

    public Transform GetForcusShop(ActionSetController actionSetController, int shopId)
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
        System.Int32.ToString(/* … */);
        if (w8 == 0) goto B31;

    B4:
        if (x21 == 0) goto B68;
        if (x0 == 0) goto B69;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B70;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B8:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B130;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B130:
        if ((w9 & (1UL << 0)) != 0) goto B14;

    B13:
        UnresolvedCall();

    B14:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B59;
        if (x8 == 0) goto B60;
        if (x0 == 0) goto B57;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B58;
        // cmp w8, #2
        if (ArmCondition.NE) goto B8;
        if (x8 == 0) goto B62;
        if (x0 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B63;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B8;
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B76;
        if (x0 == 0) goto B77;
        _ = UnityEngine.Component.transform;
        goto B28;

    B27:

    B28:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 != 0) goto B71;
        if ((w21 & (1UL << 0)) == 0) goto B55;
        goto B56;

    B31:
        if (x21 == 0) goto B72;
        if (x0 == 0) goto B73;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B74;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B35:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B50;
        if ((w9 & (1UL << 0)) != 0) goto B131;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B40;
        goto B41;

    B131:
        if ((w9 & (1UL << 0)) != 0) goto B41;

    B40:
        UnresolvedCall();

    B41:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B66;
        if (x8 == 0) goto B67;
        if (x0 == 0) goto B64;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B65;
        // cmp w8, #2
        if (ArmCondition.NE) goto B35;
        if (x0 == 0) goto B35;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B78;
        if (x0 == 0) goto B79;
        _ = UnityEngine.Component.transform;
        goto B51;

    B50:

    B51:

    B52:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B75;
        // cmp w23, #5
        if (ArmCondition.EQ) goto B56;
        if (w23 == 0) goto B4;

    B55:

    B56:
        return Result();

    B57:
        UnresolvedCall();
        goto B128;

    B58:
        UnresolvedCall();
        goto B128;

    B59:
        UnresolvedCall();
        goto B128;

    B60:
        UnresolvedCall();
        goto B128;

    B61:
        UnresolvedCall();
        goto B128;

    B62:
        UnresolvedCall();
        goto B128;

    B63:
        UnresolvedCall();
        goto B128;

    B64:
        UnresolvedCall();
        goto B128;

    B65:
        UnresolvedCall();
        goto B128;

    B66:
        UnresolvedCall();
        goto B128;

    B67:
        UnresolvedCall();
        goto B128;

    B68:
        UnresolvedCall();
        goto B128;

    B69:
        UnresolvedCall();
        goto B128;

    B70:
        UnresolvedCall();
        goto B128;

    B71:
        UnresolvedCall();
        goto B128;

    B72:
        UnresolvedCall();
        goto B128;

    B73:
        UnresolvedCall();
        goto B128;

    B74:
        UnresolvedCall();
        goto B128;

    B75:
        UnresolvedCall();
        goto B128;

    B76:
        UnresolvedCall();
        goto B128;

    B77:
        UnresolvedCall();
        goto B128;

    B78:
        UnresolvedCall();
        goto B128;

    B79:
        UnresolvedCall();
        goto B128;
        goto B108;
        goto B108;
        goto B118;
        goto B118;
        goto B108;
        goto B118;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;

    B96:
        goto B122;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B108;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;

    B108:
        // cmp w20, #1
        if (ArmCondition.NE) goto B111;
        UnresolvedCall();
        UnresolvedCall();
        goto B52;

    B111:
        UnresolvedCall();
        goto B122;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;
        goto B118;

    B118:
        // cmp w19, #1
        if (ArmCondition.NE) goto B121;
        UnresolvedCall();
        UnresolvedCall();
        goto B28;

    B121:
        UnresolvedCall();

    B122:
        // cmp w19, #1
        if (ArmCondition.NE) goto B129;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B127;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B126;
        UnresolvedCall();

    B126:
        CP.LogUtility.LogException(/* … */);
        goto B55;

    B127:
        UnresolvedCall();
        UnresolvedCall();

    B128:
        UnresolvedCall();

    B129:
        UnresolvedCall();
        UnresolvedCall();
    }

}
