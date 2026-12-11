// Sekai.ScreenLayerGachaSelect
namespace Sekai;

class ScreenLayerGachaSelect
{
    public ScreenLayerGachaSelect()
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
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer..ctor);
    }

    private void AttachEvents()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B11;
        UnityEngine.Events.UnityEvent.AddListener(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B11;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B11:
        UnresolvedCall();
    }

    protected override void Awake()
    {
        ScreenLayer.Awake(/* … */);
        TailCall(Sekai.ScreenLayerGachaSelect.AttachEvents);
    }

    private bool CanPlayAreaBGM()
    {
        if ((w8 & (1UL << 0)) == 0) goto B7;
        if (w8 == 0) goto B8;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B16:
        ScreenManager.GetNextUIScreenType(/* … */);
        // cmp w8, #0xfe
        if (ArmCondition.GT) goto B13;
        // cmp w9, #0x31
        if (ArmCondition.HI) goto B10;
        // tst x9, x10
        if (ArmCondition.EQ) goto B10;

    B6:
        return Result();

    B7:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B8:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B16;

    B9:
        UnresolvedCall();

    B13:
        // cmp w8, #0xff
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #0x102
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #0x2d0
        if (ArmCondition.EQ) goto B6;
        goto B15;

    B10:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B6;
        // cmp w8, #0x1d
        if (ArmCondition.EQ) goto B6;

    B15:
        return Result();
    }

    private void CreateData()
    {
        // Generated implementations: 6, 1008 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B292;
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

    B292:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B159;
        UnresolvedCall();
        if (x0 == 0) goto B159;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x0 == 0) goto B159;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        if (x8 == 0) goto B159;
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;
        if (x8 == 0) goto B11;
        if (x8 == 0) goto B159;
        if (x8 == 0) goto B159;

    B11:
        if (x20 != 0) goto B13;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B159;

    B13:
        UnresolvedCall();
        if (w0 == 0) goto B16;
        // cmp w2, #1
        if (ArmCondition.LT) goto B17;
        System.Array.Clear(/* … */);
        goto B17;

    B16:

    B17:
        GachaUtility.GetOpenedMasterGachaMap(/* … */);
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        if (x0 == 0) goto B144;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        if (w0 == 0) goto B144;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B159;
        AssetManager.LoadAssetBundle(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B159;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (w8 != 0) goto B296;
        UnresolvedCall();

    B296:
        TimeUtility.GetCurrentTimestamp(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B159;
        MasterDataManager.GetMasterGachaTabParents(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B63;
        if (x25 == 0) goto B159;
        // cmp w8, #1
        if (ArmCondition.LT) goto B63;
        goto B244;

    B243:
        // cmp w21, w8
        if (ArmCondition.GE) goto B63;

    B244:
        if (x28 == 0) goto B159;
        if (w8 == 0) goto B298;
        if (x1 != 0) goto B300;
        goto B37;

    B298:
        UnresolvedCall();
        if (x1 != 0) goto B300;

    B37:
        if (w9 != 0) goto B299;
        UnresolvedCall();

    B299:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B300:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B302;
        if (x1 != 0) goto B303;
        goto B249;

    B302:
        UnresolvedCall();
        if (x1 != 0) goto B303;

    B249:
        if (w9 != 0) goto B267;
        UnresolvedCall();

    B267:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B303:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B243;
        if (w9 != 0) goto B306;
        UnresolvedCall();

    B306:
        AssetBundleNames.GetGachaLogoName(/* … */);
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B243;
        if (x20 != 0) goto B53;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B53:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B308;
        if (x20 != 0) goto B60;
        goto B253;

    B308:
        UnresolvedCall();
        if (x20 != 0) goto B60;

    B253:
        if (w9 != 0) goto B254;
        UnresolvedCall();

    B254:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B60:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterGacha>(/* … */);
        if (x20 == 0) goto B159;
        MasterGachaModel.Dummy(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListThumbnailCell.ThumbnailViewData>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B159;
        UnresolvedCall();
        goto B243;

    B63:
        if (x0 == 0) goto B159;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B159;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B67:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B314;
        if ((w9 & (1UL << 0)) != 0) goto B257;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B72;
        goto B73;

    B257:
        if ((w9 & (1UL << 0)) != 0) goto B73;

    B72:
        UnresolvedCall();

    B73:
        UnresolvedCall();
        UnresolvedCall();
        if (x24 == 0) goto B160;
        _ = MasterGacha.Type;
        // cmp w0, #2
        if (ArmCondition.NE) goto B77;
        GachaUtility.IsPublishedBeginnerGacha(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;
        GachaUtility.IsBeginnerGachaExecuted(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B67;

    B77:
        GachaUtility.IsAvailable(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;
        GachaUtility.IsNeedDisplayGacha(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B67;
        if (x20 == 0) goto B164;
        UnresolvedCall();
        CallIndirect(x8);
        if (w8 != 0) goto B312;
        UnresolvedCall();

    B312:
        AssetBundleNames.GetGachaLogoName(/* … */);
        AssetBundleNames.GetGachaScreenName(/* … */);
        UnresolvedCall();
        CallConstructor<MasterGachaModel>(/* … */);
        UnresolvedCall();
        CallConstructor<UI.UIPartsLeftTabListThumbnailCell.ThumbnailViewData>(/* … */);
        UnresolvedCall();
        if (x28 == 0) goto B165;
        UnresolvedCall();
        if (x0 == 0) goto B166;
        UnresolvedCall();
        if (x0 == 0) goto B167;
        UnresolvedCall();
        if (w8 != 0) goto B87;
        UnresolvedCall();

    B87:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B94;
        if (x25 == 0) goto B170;
        if (x20 == 0) goto B94;
        // cmp w8, #1
        if (ArmCondition.LT) goto B94;

    B92:
        if (x0 == 0) goto B161;
        UnresolvedCall();
        // cmp x22, x8
        if (ArmCondition.LT) goto B92;

    B94:
        if (w8 != 0) goto B313;
        UnresolvedCall();

    B313:
        UnityEngine.Object.op_Inequality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B101;
        if (x0 == 0) goto B171;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B101;
        if (x0 == 0) goto B172;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.set_Item(/* … */);
        goto B261;

    B101:
        if (x0 == 0) goto B168;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B261:
        if ((w8 & (1UL << 0)) == 0) goto B67;
        if (x0 == 0) goto B169;
        UnresolvedCall();
        goto B67;

    B314:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B104:
        if (w8 == 0) goto B266;
        if (x1 != 0) goto B316;
        goto B108;

    B266:
        UnresolvedCall();
        if (x1 != 0) goto B316;

    B108:
        if (w9 != 0) goto B315;
        UnresolvedCall();

    B315:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B316:
        System.Linq.Enumerable.OrderBy<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x20 == 0) goto B159;
        if (w8 == 0) goto B144;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x8 != 0) goto B144;
        if (x0 == 0) goto B159;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B116:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B145;
        if ((w9 & (1UL << 0)) != 0) goto B269;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B121;
        goto B317;

    B269:
        if ((w9 & (1UL << 0)) != 0) goto B317;

    B121:
        UnresolvedCall();

    B317:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B173;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B116;
        if (x0 == 0) goto B175;
        // cmp w9, #1
        if (ArmCondition.LT) goto B328;

    B321:
        if (x8 == 0) goto B163;
        // cmp w13, w12
        if (ArmCondition.LO) goto B162;
        // cmp x11, x1
        if (ArmCondition.NE) goto B162;
        if (x11 == 0) goto B284;
        if (x11 == 0) goto B284;
        // cmp w11, w12
        if (ArmCondition.EQ) goto B142;
        if (ArmCondition.NE) goto B321;

    B328:
        if (x8 == 0) goto B176;
        if (x9 == 0) goto B174;
        if (x9 == 0) goto B174;
        // cmp w8, w9
        if (ArmCondition.NE) goto B116;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B116;
        if (x8 == 0) goto B179;
        if (w9 == 0) goto B180;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        goto B143;

    B142:
        UnresolvedCall();

    B143:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B144:
        return;

    B145:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B146:
        if (x0 == 0) goto B159;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B159;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w8 & (1UL << 0)) == 0) goto B151;
        if (x0 == 0) goto B159;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        goto B158;

    B151:
        if (x0 == 0) goto B159;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x8 == 0) goto B159;
        if (x8 == 0) goto B159;
        if (w9 == 0) goto B178;
        if (x1 == 0) goto B158;
        // cmp w11, w10
        if (ArmCondition.LO) goto B177;
        // cmp x9, x8
        if (ArmCondition.NE) goto B177;

    B158:
        UnresolvedCall();
        goto B144;

    B159:
        UnresolvedCall();

    B160:
        UnresolvedCall();
        goto B181;

    B161:
        UnresolvedCall();
        goto B181;

    B162:
        UnresolvedCall();
        goto B181;

    B284:
        UnresolvedCall();
        goto B181;

    B163:
        UnresolvedCall();
        goto B181;

    B164:
        UnresolvedCall();
        goto B181;

    B165:
        UnresolvedCall();
        goto B181;

    B166:
        UnresolvedCall();
        goto B181;

    B167:
        UnresolvedCall();
        goto B181;

    B168:
        UnresolvedCall();
        goto B181;

    B169:
        UnresolvedCall();
        goto B181;

    B170:
        UnresolvedCall();
        goto B181;

    B171:
        UnresolvedCall();
        goto B181;

    B172:
        UnresolvedCall();
        goto B181;

    B173:
        UnresolvedCall();
        goto B181;

    B174:
        UnresolvedCall();
        goto B181;

    B175:
        UnresolvedCall();
        goto B181;

    B176:
        UnresolvedCall();
        goto B181;

    B177:
        UnresolvedCall();

    B178:
        UnresolvedCall();

    B179:
        UnresolvedCall();
        goto B181;

    B180:
        UnresolvedCall();

    B181:
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B218;
        goto B231;
        goto B340;
        goto B218;
        goto B231;
        goto B231;
        goto B231;
        goto B218;
        goto B340;
        goto B340;
        goto B340;
        goto B231;
        goto B231;
        goto B340;
        goto B231;
        goto B231;
        goto B231;
        goto B231;
        goto B340;
        goto B231;
        goto B340;
        goto B340;
        goto B340;
        goto B340;
        goto B231;
        goto B218;
        goto B231;
        goto B231;
        goto B340;
        goto B231;
        goto B218;

    B218:
        // cmp w1, #1
        if (ArmCondition.NE) goto B221;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B146;
        UnresolvedCall();

    B221:
        UnresolvedCall();
        goto B235;
        goto B231;
        goto B340;
        goto B231;
        goto B340;
        goto B231;
        goto B231;

    B340:
        goto B231;
        goto B231;

    B231:
        // cmp w1, #1
        if (ArmCondition.NE) goto B233;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B104;
        UnresolvedCall();

    B233:
        UnresolvedCall();

    B235:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void DestroyScreen()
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

    B2:
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B19;
        if (x0 == 0) goto B22;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B7;

    B6:
        UnityEngine.Object.Destroy(/* … */);

    B7:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B16;
        if ((w9 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B31:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B21;
        GachaAppealContentPlayer.Stop(/* … */);
        GachaAppealContentPlayer.Destroy(/* … */);
        _ = UnityEngine.Component.gameObject;
        if (w8 != 0) goto B6;
        UnresolvedCall();
        goto B6;

    B16:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);

    B17:
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);

    B19:
        if (x0 == 0) goto B22;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);
        UnresolvedCall();
        return;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        goto B27;
        goto B27;
        goto B27;
        goto B27;
        goto B27;

    B27:
        // cmp w1, #1
        if (ArmCondition.NE) goto B30;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B17;
        UnresolvedCall();

    B30:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private UniTask ExecuteAppealReadAPI()
    {
        // Async MoveNext: 796 bytes, 33 blocks, 12 conditional branches.
        // Async call: Sekai.AppealUtility.FilterForReadAPI x1
        // Async call: Sekai.AppealUtility.GetAppealListByTargetType x1
        // Async call: Sekai.AppealUtility.GetUserAppealRequestAsync x1
        // Generated implementations: 2, 808 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private bool IsNullOpenedGacha()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B4;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Count;
        // cmp w0, #0
        return Result();

    B4:
        return Result();
    }

    protected override void OnBoot(ScreenLayer.BootArgBase bootArg)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B8:
        UnresolvedCall();
        CallConstructor<ScreenLayerGachaSelect.BootData>(/* … */);
        UnresolvedCall();
        TailCall(Sekai.ScreenLayer.ScreenBootDone);

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B8;

    B6:
        UnresolvedCall();
    }

    private void OnChangeContant(int contentIndex)
    {
        if (x0 == 0) goto B5;
        TailCall(Sekai.ScreenGacha.SetContentIndex);

    B5:
        UnresolvedCall();
    }

    public void OnClickScreenLeft()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B6:
        if (x0 == 0) goto B12;
        _ = GachaAppealContentPlayer.ContentCount;
        // cmp w0, #2
        if (ArmCondition.LT) goto B11;
        if (x0 == 0) goto B12;
        // cmp w8, #2
        if (ArmCondition.NE) goto B11;
        TailCall(Sekai.GachaAppealContentPlayer.Skip);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    public void OnClickScreenRight()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;
        goto B11;

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;

    B6:
        if (x0 == 0) goto B12;
        _ = GachaAppealContentPlayer.ContentCount;
        // cmp w0, #2
        if (ArmCondition.LT) goto B11;
        if (x0 == 0) goto B12;
        // cmp w8, #2
        if (ArmCondition.NE) goto B11;
        TailCall(Sekai.GachaAppealContentPlayer.Skip);

    B11:
        return;

    B12:
        UnresolvedCall();
    }

    private void OnCloseMemorialAnimationDialog()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B7;

    B3:
        if (x0 == 0) goto B8;
        TailCall(Sekai.GachaAppealContentPlayer.ResumeAutoProgress);

    B5:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

    private void OnDownloadError(AssetBundleManager.DownloadInfo downloadInfo)
    {
        // Generated implementations: 1, 168 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.UIUtility.ShowDownloadErrorDialog);

    B6:
        UnresolvedCall();
    }

    private void OnDownloadFinished(AssetBundleManager.DownloadInfo downloadInfo)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        ScreenLayerGachaSelect.PostProcessDownload(/* … */);
        if (w8 != 0) goto B7;
        UnresolvedCall();

    B7:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B10;
        TailCall(Sekai.ScreenManager.ReleaseLoadingScreen);

    B9:
        return;

    B10:
        UnresolvedCall();
    }

    protected override void OnExitScene()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B29;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B52:
        UnresolvedCall();

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B63;
        if ((w9 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B53;

    B42:
        if ((w9 & (1UL << 0)) != 0) goto B53;

    B10:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B32;
        if ((w8 & (1UL << 0)) != 0) goto B55;
        UnresolvedCall();

    B55:
        if (x23 == 0) goto B52;
        // cmp w8, #1
        if (ArmCondition.LT) goto B52;
        goto B59;

    B58:
        // cmp x24, w8, sxtw
        if (ArmCondition.GE) goto B52;

    B59:
        if (x0 == 0) goto B58;
        // cmp w12, w11
        if (ArmCondition.LO) goto B58;
        // cmp x10, x9
        if (ArmCondition.NE) goto B58;
        UnresolvedCall();
        goto B58;

    B63:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B64:
        if (x20 == 0) goto B33;
        UnresolvedCall();
        if (w0 == 0) goto B28;
        // cmp w2, #1
        if (ArmCondition.LT) goto B29;
        System.Array.Clear(/* … */);
        goto B29;

    B28:

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B66;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Clear(/* … */);

    B66:
        UnresolvedCall();
        return;

    B32:
        UnresolvedCall();

    B33:
        UnresolvedCall();
        goto B68;
        goto B68;
        goto B68;

    B68:
        // cmp w1, #1
        if (ArmCondition.NE) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B64;
        UnresolvedCall();

    B71:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    protected override void OnExitStart()
    {
        return;
    }

    protected override void OnExited()
    {
        ScreenLayerGachaSelect.CanPlayAreaBGM(/* … */);
        if (w0 == 0) goto B10;
        if ((w8 & (1UL << 0)) != 0) goto B9;
        UnresolvedCall();

    B9:
        if (x0 == 0) goto B6;
        OutGameController.PlayBgm(/* … */);

    B10:
        ScreenLayerGachaSelect.DestroyScreen(/* … */);
        TailCall(Sekai.ScreenLayerGachaSelect.Unload);

    B6:
        UnresolvedCall();
    }

    protected override void OnFinishStartAnimation()
    {
        // Generated implementations: 2, 452 bytes total.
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
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        _ = AssetBundleManager.TotalDownloadFileSize;
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (w8 == 0) goto B19;
        if (x23 == 0) goto B20;

    B6:
        if (w8 == 0) goto B23;

    B7:
        UIUtility.ShowDownloadConfirmDialog(/* … */);

    B8:
        if (w8 != 0) goto B10;
        UnresolvedCall();

    B10:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B24;
        ScreenManager.GetPrevUIScreenType(/* … */);
        // cmp w0, #0x73
        if (ArmCondition.NE) goto B18;
        ApplicationLocalSettings.LoadFromStorage(/* … */);
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        ApplicationLocalSettings.GetRecollectionGachaSelectedCardId(/* … */);
        // cmn w0, #1
        if (ArmCondition.EQ) goto B18;
        if (x8 == 0) goto B24;
        if (x0 == 0) goto B24;
        TailCall(Sekai.ScreenGacha.ExecuteSpinGacha);

    B18:
        return;

    B19:
        UnresolvedCall();
        if (x23 != 0) goto B6;

    B20:
        if (w9 != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B7;

    B23:
        UnresolvedCall();
        goto B7;

    B24:
        UnresolvedCall();
    }

    protected override void OnInitComponent()
    {
        // Async MoveNext: 1228 bytes, 70 blocks, 23 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: ImprovedLinq.First<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.AssetBundleManager.InitBundleListDownloadInfo x1
        // Async call: Sekai.MasterGacha.get_IsColorfulSelectGacha x1
        // Async call: Sekai.OutGameController.PlayBgm x1
        // Async call: Sekai.ScreenLayerGachaSelect.CreateData x1
        // Async call: Sekai.ScreenLayerGachaSelect.PostProcessDownload x1
        // Async call: Sekai.ScreenLayerHeader.UpdateExtensionHeader x1
        // Async call: Sekai.ScreenManager.GetLayerComponent<object> x1
        // Async call: Sekai.ScreenManager.get_Instance x1
        // Async call: Sekai.SoundManager.SetValueToBGMAISAC x2
        // Async call: Sekai.UI.UIPartsLeftTabListController.SelectSub x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 3, 1360 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Create(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        System.Runtime.CompilerServices.AsyncVoidMethodBuilder.Start<__Il2CppFullySharedGenericType>(/* … */);
        return;
    }

    private void OnInitializeGachaHeader(HeaderExtensionBase extention)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B5;
        // cmp w11, w10
        if (ArmCondition.LO) goto B5;
        // cmp x9, x8
        if (ArmCondition.EQ) goto B15;

    B5:
        if (w8 == 0) goto B7;
        TailCall(UnityEngine.Debug.LogError);

    B7:
        UnresolvedCall();
        TailCall(UnityEngine.Debug.LogError);

    B15:
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        if (x8 == 0) goto B12;
        TailCall(Sekai.GachaHeaderExtension.Setup);

    B12:
        UnresolvedCall();
    }

    private void OnRequestMemorialAnimation(int cardId)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if (w19 != 0) goto B6;
        goto B19;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w19 == 0) goto B19;

    B6:
        if ((w0 & (1UL << 0)) != 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMasterCardMemorialization(/* … */);
        if (x0 == 0) goto B19;
        if (x0 == 0) goto B23;
        GachaAppealContentPlayer.SuspendAutoProgress(/* … */);
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B23;
        ScreenManager.ShowDialog<object>(/* … */);
        if (w8 == 0) goto B20;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B21;

    B17:
        if (x0 == 0) goto B23;
        TailCall(Sekai.GachaAppealContentPlayer.ResumeAutoProgress);

    B19:
        return;

    B20:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B17;

    B21:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        if (x21 == 0) goto B23;
        DialogBase.add_OnClose(/* … */);
        TailCall(Sekai.GachaMemorialAnimationPreviewDialog.Setup);

    B23:
        UnresolvedCall();
    }

    protected override void OnScreenStart()
    {
        return;
    }

    private void OnSelectCellTabList(UIPartsLeftTabListCellBase.ViewData data)
    {
        if ((w8 & (1UL << 0)) != 0) goto B20;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B20:
        if (x1 == 0) goto B30;
        // cmp w11, w9
        if (ArmCondition.LO) goto B28;
        // cmp x10, x8
        if (ArmCondition.NE) goto B28;
        // cmp w11, w9
        if (ArmCondition.LO) goto B28;
        // cmp x9, x8
        if (ArmCondition.NE) goto B28;
        UnresolvedCall();
        if (x8 != 0) goto B31;
        goto B14;

    B30:
        UnresolvedCall();
        if (x8 == 0) goto B14;

    B31:
        if (x8 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = MasterGacha.IsColorfulSelectGacha;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w20 == 0) goto B15;
        if (x0 != 0) goto B16;

    B14:
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B14;

    B16:
        SoundManager.SetValueToBGMAISAC(/* … */);
        TailCall(Sekai.ScreenLayerGachaSelect.SetupScreen);

    B28:
        UnresolvedCall();
    }

    private void OnSetupCellTabList(UIPartsTabListCellBase cell, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B16;
        // cmp w11, w10
        if (ArmCondition.LO) goto B16;
        // cmp x9, x8
        if (ArmCondition.NE) goto B16;
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B14;
        // cmp x9, x8
        if (x8 == 0) goto B16;
        if (x19 == 0) goto B16;
        UnityEngine.RectTransform.set_anchorMin(/* … */);
        UnityEngine.RectTransform.set_anchorMax(/* … */);
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();

    B19:
        UnityEngine.RectTransform.set_anchoredPosition(/* … */);
        TailCall(UnityEngine.Transform.set_localScale);

    B14:
        if (x8 == 0) goto B16;

    B16:
        UnresolvedCall();
    }

    public override void OnWillExit()
    {
        TailCall(Sekai.ScreenLayer.ScreenWillExitDone);
    }

    private void PostProcessDownload()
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

    B2:
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B5;

    B4:
        ScreenLayerGachaSelect.SetTabListBadge(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        if ((w9 & (1UL << 0)) != 0) goto B69;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B10;
        goto B11;

    B69:
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B38;
        if (x8 == 0) goto B36;
        if (x8 == 0) goto B36;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B4;
        if (x8 == 0) goto B37;
        if (x8 == 0) goto B37;
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        AssetBundleNames.GetGachaLogoName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B43;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B41;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x8 == 0) goto B39;
        if (x8 == 0) goto B39;
        AssetBundleNames.GetGachaScreenName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B40;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B42;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B4;

    B26:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B27:
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B45;
        UnresolvedCall();
        if (x0 == 0) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        if (x20 == 0) goto B45;
        UI.UIPartsLeftTabListController.Initialize(/* … */);
        if (w8 != 0) goto B32;
        UnresolvedCall();

    B32:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B45;
        ScreenManager.EnableRenderArea(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();

    B73:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B36:
        UnresolvedCall();
        goto B44;

    B37:
        UnresolvedCall();
        goto B44;

    B38:
        UnresolvedCall();
        goto B44;

    B39:
        UnresolvedCall();
        goto B44;

    B40:
        UnresolvedCall();
        goto B44;

    B41:
        UnresolvedCall();
        goto B44;

    B42:
        UnresolvedCall();
        goto B44;

    B43:
        UnresolvedCall();

    B44:

    B45:
        UnresolvedCall();
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B77;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void SetTabListBadge(ScreenLayerGachaSelect.GachaSelectTabViewData cell)
    {
        // Generated implementations: 1, 144 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B6;
        if (x8 == 0) goto B14;
        GachaUtility.CanSpinColorfulPassOrDailyFreeGacha(/* … */);
        return;

    B6:
        if (w8 == 0) goto B9;
        if (x21 != 0) goto B13;
        goto B10;

    B9:
        UnresolvedCall();
        if (x21 != 0) goto B13;

    B10:
        if (w9 != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B13:
        ImprovedLinq.Any<__Il2CppFullySharedGenericType>(/* … */);
        return;

    B14:
        UnresolvedCall();
    }

    private void SetupScreen()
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
        if (x8 == 0) goto B61;
        if (x20 == 0) goto B66;
        if (x21 == 0) goto B67;
        if (x0 == 0) goto B68;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        AssetBundleNames.GetGachaScreenName(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B75;
        AssetManager.LoadAssetBundle(/* … */);
        if (x0 == 0) goto B76;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B77;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.ContainsKey(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B78;
        if (x0 == 0) goto B79;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x24 == 0) goto B80;
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B81;
        GachaAppealContentPlayer.Create(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B82;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);

    B18:
        if (x0 == 0) goto B69;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B70;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B21:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B31;
        if ((w9 & (1UL << 0)) != 0) goto B156;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B26;
        goto B27;

    B156:
        if ((w9 & (1UL << 0)) != 0) goto B27;

    B26:
        UnresolvedCall();

    B27:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B62;
        if (x8 == 0) goto B63;
        // cmp w8, w9
        if (ArmCondition.EQ) goto B21;
        GachaAppealContentPlayer.Stop(/* … */);
        goto B21;

    B31:

    B32:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B71;
        // cmp w28, #9
        if (ArmCondition.EQ) goto B35;
        if (w28 != 0) goto B61;

    B35:
        if (x0 == 0) goto B72;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        if (x0 == 0) goto B73;
        System.Collections.Generic.Dictionary.ValueCollection<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B38:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B48;
        if ((w9 & (1UL << 0)) != 0) goto B158;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B43;
        goto B159;

    B158:
        if ((w9 & (1UL << 0)) != 0) goto B159;

    B43:
        UnresolvedCall();

    B159:
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B64;
        if (x8 == 0) goto B65;
        // cmp w8, w9
        if (ArmCondition.NE) goto B38;
        GachaAppealContentPlayer.Play(/* … */);
        UnresolvedCall();
        goto B38;

    B48:

    B49:
        System.Collections.Generic.Dictionary.ValueCollection.Enumerator<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 != 0) goto B74;
        // cmp w24, #0xc
        if (ArmCondition.EQ) goto B52;
        if (w24 != 0) goto B61;

    B52:
        if (x8 == 0) goto B83;
        if (x0 == 0) goto B84;
        ScreenGacha.SetUp(/* … */);
        if (x8 == 0) goto B57;
        if (x0 == 0) goto B57;
        CallIndirect(x9);

    B57:
        _ = MasterGacha.ExistsGachaBonus;
        if ((w0 & (1UL << 0)) == 0) goto B59;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B59;
        TutorialUtility.ShowTutorialSlideByType(/* … */);

    B59:
        MasterGachaModel.HasSelectedCardBonus(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B61;
        TutorialUtility.ShowTutorialSlideByType(/* … */);

    B61:
        return;

    B62:
        UnresolvedCall();
        goto B151;

    B63:
        UnresolvedCall();
        goto B151;

    B64:
        UnresolvedCall();
        goto B151;

    B65:
        UnresolvedCall();
        goto B151;

    B66:
        UnresolvedCall();
        goto B151;

    B67:
        UnresolvedCall();
        goto B151;

    B68:
        UnresolvedCall();
        goto B151;

    B69:
        UnresolvedCall();
        goto B151;

    B70:
        UnresolvedCall();
        goto B151;

    B71:
        UnresolvedCall();
        goto B151;

    B72:
        UnresolvedCall();
        goto B151;

    B73:
        UnresolvedCall();
        goto B151;

    B74:
        UnresolvedCall();
        goto B151;

    B75:
        UnresolvedCall();
        goto B151;

    B76:
        UnresolvedCall();
        goto B151;

    B77:
        UnresolvedCall();
        goto B151;

    B78:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Exception>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        goto B151;

    B79:
        UnresolvedCall();
        goto B151;

    B80:
        UnresolvedCall();
        goto B151;

    B81:
        UnresolvedCall();
        goto B151;

    B82:
        UnresolvedCall();
        goto B151;

    B83:
        UnresolvedCall();
        goto B151;

    B84:
        UnresolvedCall();
        goto B151;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;
        goto B124;

    B124:
        goto B142;
        goto B134;
        goto B134;
        goto B138;
        goto B134;
        goto B134;
        goto B134;
        goto B138;
        goto B138;
        goto B138;

    B134:
        // cmp w1, #1
        if (ArmCondition.NE) goto B137;
        UnresolvedCall();
        UnresolvedCall();
        goto B49;

    B137:
        UnresolvedCall();
        goto B142;

    B138:
        // cmp w1, #1
        if (ArmCondition.NE) goto B141;
        UnresolvedCall();
        UnresolvedCall();
        goto B32;

    B141:
        UnresolvedCall();

    B142:
        // cmp w8, #1
        if (ArmCondition.NE) goto B153;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w0 == 0) goto B150;
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B146;
        UnresolvedCall();

    B146:
        CP.LogUtility.LogException(/* … */);
        UnresolvedCall();
        if (w8 != 0) goto B148;
        UnresolvedCall();

    B148:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B152;
        ScreenManager.BackUIScreen(/* … */);
        goto B61;

    B150:
        UnresolvedCall();
        UnresolvedCall();

    B151:

    B152:
        UnresolvedCall();
        UnresolvedCall();

    B153:
        UnresolvedCall();
        UnresolvedCall();
    }

    private void Unload()
    {
        // Generated implementations: 1, 12 bytes total.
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

    B2:
        if (x0 == 0) goto B67;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B12;
        if ((w9 & (1UL << 0)) != 0) goto B86;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B86:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B63;
        AssetManager.Dispose(/* … */);
        goto B4;

    B12:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B13:
        if (x20 == 0) goto B67;
        UnresolvedCall();
        if (w0 == 0) goto B17;
        // cmp w2, #1
        if (ArmCondition.LT) goto B18;
        System.Array.Clear(/* … */);
        goto B18;

    B17:

    B18:
        if (x0 == 0) goto B67;
        ScreenGacha.Unload(/* … */);
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        if (w8 == 0) goto B22;
        if (x21 != 0) goto B26;
        goto B23;

    B22:
        UnresolvedCall();
        if (x21 != 0) goto B26;

    B23:
        if (w9 != 0) goto B25;
        UnresolvedCall();

    B25:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B26:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B67;
        if (x9 == 0) goto B88;

    B29:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B32;
        if (ArmCondition.NE) goto B29;

    B88:
        UnresolvedCall();
        goto B89;

    B32:

    B89:
        CallIndirect(x9);

    B34:
        if (x20 == 0) goto B62;
        if (x9 == 0) goto B39;

    B37:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B40;
        if (ArmCondition.NE) goto B37;

    B39:
        UnresolvedCall();
        goto B41;

    B40:

    B41:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B51;
        if (x20 == 0) goto B64;
        if (x9 == 0) goto B47;

    B45:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B48;
        if (ArmCondition.NE) goto B45;

    B47:
        UnresolvedCall();
        goto B49;

    B48:

    B49:
        CallIndirect(x8);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B65;
        AssetManager.Dispose(/* … */);
        goto B34;

    B51:
        if (x21 == 0) goto B59;

    B52:
        if (x9 == 0) goto B56;

    B54:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B57;
        if (ArmCondition.NE) goto B54;

    B56:
        UnresolvedCall();
        goto B58;

    B57:

    B58:
        CallIndirect(x8);

    B59:
        if (x20 != 0) goto B83;
        if (x0 == 0) goto B67;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Clear(/* … */);
        return;

    B62:
        UnresolvedCall();
        goto B66;

    B63:
        UnresolvedCall();
        goto B66;

    B64:
        UnresolvedCall();
        goto B66;

    B65:
        UnresolvedCall();

    B66:

    B67:
        UnresolvedCall();
        goto B77;
        goto B77;
        goto B77;
        goto B77;
        goto B81;
        goto B81;
        goto B81;
        goto B77;
        goto B81;
        goto B77;

    B77:
        // cmp w1, #1
        if (ArmCondition.NE) goto B80;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B52;
        goto B59;

    B80:
        UnresolvedCall();
        goto B85;

    B81:
        // cmp w1, #1
        if (ArmCondition.NE) goto B84;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B13;

    B83:
        UnresolvedCall();

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();
        UnresolvedCall();
    }

}
