// Sekai.BaseMCTimelineData
namespace Sekai;

class BaseMCTimelineData
{
    public BaseMCTimelineData(MasterVirtualLiveSetlist setlist)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        TailCall(Unresolved);
    }

    public List<string> GetBGMList()
    {
        // Generated implementations: 1, 164 bytes total.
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

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B84;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x21 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B84;
        // cmp w8, #1
        if (ArmCondition.LT) goto B79;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        goto B15;

    B12:
        UnresolvedCall();

    B13:
        CallIndirect(x8);

    B14:
        if (x20 != 0) goto B82;

    B15:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B77;
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B20;
        goto B21;

    B19:
        if ((w9 & (1UL << 0)) != 0) goto B21;

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B80;
        // cmp w11, w10
        if (ArmCondition.LO) goto B80;
        // cmp x9, x8
        if (ArmCondition.NE) goto B80;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B81;
        if (x9 == 0) goto B29;

    B27:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B30;
        if (ArmCondition.NE) goto B27;

    B29:
        UnresolvedCall();
        goto B31;

    B30:

    B31:
        CallIndirect(x8);
        if (x0 != 0) goto B34;

    B32:
        UnresolvedCall();
        goto B83;

    B33:
        if (x20 == 0) goto B32;

    B34:
        if (x9 == 0) goto B38;

    B36:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B39;
        if (ArmCondition.NE) goto B36;

    B38:
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B55;
        if (x20 == 0) goto B63;
        if (x9 == 0) goto B46;

    B44:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B47;
        if (ArmCondition.NE) goto B44;

    B46:
        UnresolvedCall();
        goto B48;

    B47:

    B48:
        CallIndirect(x8);
        if (x0 == 0) goto B64;
        if (x20 == 0) goto B62;
        // cmp w11, w10
        if (ArmCondition.LO) goto B62;
        // cmp x9, x8
        if (ArmCondition.NE) goto B62;
        if (x19 == 0) goto B65;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Contains(/* … */);
        if (w0 != 0) goto B33;
        UnresolvedCall();
        goto B33;

    B55:
        if (x21 == 0) goto B14;

    B56:
        if (x9 == 0) goto B12;

    B58:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B61;
        if (ArmCondition.NE) goto B58;
        goto B12;

    B61:
        goto B13;

    B62:
        UnresolvedCall();
        goto B83;

    B63:
        UnresolvedCall();
        goto B83;

    B64:
        UnresolvedCall();
        goto B83;

    B65:
        UnresolvedCall();
        goto B83;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w21, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B56;
        goto B14;

    B77:

    B78:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B85;

    B79:
        return Result();

    B80:
        UnresolvedCall();
        goto B83;

    B81:
        UnresolvedCall();
        goto B83;

    B82:
        UnresolvedCall();

    B83:

    B84:
        UnresolvedCall();

    B85:
        UnresolvedCall();

    B86:
        UnresolvedCall();
        goto B95;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;
        goto B94;

    B94:

    B95:
        // cmp w21, #1
        if (ArmCondition.NE) goto B98;
        UnresolvedCall();
        UnresolvedCall();
        goto B78;

    B98:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<TimelineClip> GetClips(List<TrackAsset> tracks)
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B16;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B13;

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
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
        if (x0 == 0) goto B23;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        goto B5;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B17;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        return Result();

    B16:
        UnresolvedCall();

    B17:
        if ((w9 & (1UL << 0)) != 0) goto B19;
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        if ((w9 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        if (x0 != 0) goto B24;

    B23:
        UnresolvedCall();
        goto B25;

    B24:
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        UnresolvedCall();

    B25:
        goto B32;
        goto B32;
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
        if (x20 == 0) goto B15;
        UnresolvedCall();

    B35:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override List<string> GetDownloadAssetBundleNameList()
    {
        // Generated implementations: 3, 492 bytes total.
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
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B5;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B6;

    B4:
        TailCall(System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>);

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B4;

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleNames.GetVirtualLiveSEBundleName(/* … */);
        if (x19 == 0) goto B102;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        if (x0 == 0) goto B102;
        _ = UnityEngine.Object.name;
        // cmp x0, #0
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        AssetBundleNames.GetVirtualLivePerformerVoiceBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        BaseMCTimelineData.GetBGMList(/* … */);
        if (x0 == 0) goto B102;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B23;
        if ((w9 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B19;
        goto B20;

    B18:
        if ((w9 & (1UL << 0)) != 0) goto B20;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        AssetBundleNames.GetVirtualLivePerformerBGMBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B14;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B24:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x0 == 0) goto B102;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B28;
        if (x24 != 0) goto B32;
        goto B29;

    B28:
        UnresolvedCall();
        if (x24 != 0) goto B32;

    B29:
        if (w9 != 0) goto B31;
        UnresolvedCall();

    B31:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B32:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        BaseMCTimelineData.GetMoveMotionKey(/* … */);
        if (x22 == 0) goto B102;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        BaseMCTimelineData.GetFacialKey<object>(/* … */);
        if (x0 == 0) goto B102;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x0 == 0) goto B102;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B38;
        if (x24 != 0) goto B42;
        goto B39;

    B38:
        UnresolvedCall();
        if (x24 != 0) goto B42;

    B39:
        if (w9 != 0) goto B41;
        UnresolvedCall();

    B41:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B42:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        BaseMCTimelineData.GetMotionKey<object>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        BaseMCTimelineData.GetFacialKey<object>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        if (x0 == 0) goto B102;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 == 0) goto B46;
        if (x24 != 0) goto B50;
        goto B47;

    B46:
        UnresolvedCall();
        if (x24 != 0) goto B50;

    B47:
        if (w9 != 0) goto B49;
        UnresolvedCall();

    B49:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B50:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        BaseMCTimelineData.GetMotionKey<object>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        BaseMCTimelineData.GetFacialKey<object>(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x23 == 0) goto B102;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange(/* … */);
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B52:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B62;
        if ((w9 & (1UL << 0)) != 0) goto B56;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B57;
        goto B58;

    B56:
        if ((w9 & (1UL << 0)) != 0) goto B58;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;
        if (w8 != 0) goto B61;
        UnresolvedCall();

    B61:
        AssetBundleNames.GetVirtualLivePerformerMotionBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B52;

    B62:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B63:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B64:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B74;
        if ((w9 & (1UL << 0)) != 0) goto B68;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B69;
        goto B70;

    B68:
        if ((w9 & (1UL << 0)) != 0) goto B70;

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B64;
        if (w8 != 0) goto B73;
        UnresolvedCall();

    B73:
        AssetBundleNames.GetVirtualLivePerformerFacialBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B64;

    B74:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B75:
        BaseMCTimelineData.GetStageObjectKeyList(/* … */);
        if (x0 == 0) goto B102;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B77:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B86;
        if ((w9 & (1UL << 0)) != 0) goto B81;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B82;
        goto B83;

    B81:
        if ((w9 & (1UL << 0)) != 0) goto B83;

    B82:
        UnresolvedCall();

    B83:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B85;
        UnresolvedCall();

    B85:
        AssetBundleNames.GetStageObjectBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B77;

    B86:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B87:
        BaseMCTimelineData.GetEffectKeyList(/* … */);
        if (x0 == 0) goto B102;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B89:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B98;
        if ((w9 & (1UL << 0)) != 0) goto B93;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B94;
        goto B95;

    B93:
        if ((w9 & (1UL << 0)) != 0) goto B95;

    B94:
        UnresolvedCall();

    B95:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B97;
        UnresolvedCall();

    B97:
        AssetBundleNames.GetVirtualLivePerformerEffectBundleName(/* … */);
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        goto B89;

    B98:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B99:
        if (w8 != 0) goto B101;
        UnresolvedCall();

    B101:
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.Add(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        return Result();

    B102:
        UnresolvedCall();
        goto B133;
        goto B138;
        goto B124;
        goto B128;
        goto B142;
        goto B133;
        goto B133;
        goto B138;
        goto B138;
        goto B124;
        goto B124;
        goto B128;
        goto B128;
        goto B133;
        goto B138;
        goto B142;
        goto B142;
        goto B124;
        goto B128;
        goto B133;
        goto B138;
        goto B142;

    B124:
        // cmp w1, #1
        if (ArmCondition.NE) goto B127;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B99;
        UnresolvedCall();

    B127:
        UnresolvedCall();
        goto B146;

    B128:
        // cmp w1, #1
        if (ArmCondition.NE) goto B132;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B87;
        goto B144;

    B132:
        UnresolvedCall();
        goto B146;

    B133:
        // cmp w1, #1
        if (ArmCondition.NE) goto B137;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B75;
        goto B144;

    B137:
        UnresolvedCall();
        goto B146;

    B138:
        // cmp w1, #1
        if (ArmCondition.NE) goto B141;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x22 == 0) goto B63;
        UnresolvedCall();

    B141:
        UnresolvedCall();
        goto B146;

    B142:
        // cmp w1, #1
        if (ArmCondition.NE) goto B145;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B24;

    B144:
        UnresolvedCall();

    B145:
        UnresolvedCall();

    B146:
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<string> GetEffectKeyList()
    {
        // Generated implementations: 1, 360 bytes total.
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

    B2:
        if (x0 == 0) goto B56;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        BaseMCTimelineData.GetClips(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B56;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B47;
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
        if (x28 == 0) goto B49;
        if (x0 == 0) goto B50;
        System.Object.GetType(/* … */);
        if (x0 == 0) goto B11;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        if (x20 == 0) goto B51;
        // cmp w11, w10
        if (ArmCondition.LO) goto B51;
        // cmp x9, x8
        if (ArmCondition.NE) goto B51;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x19 == 0) goto B54;
        UnresolvedCall();
        goto B11;

    B29:
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if (x20 == 0) goto B52;
        // cmp w11, w10
        if (ArmCondition.LO) goto B52;
        // cmp x9, x8
        if (ArmCondition.NE) goto B52;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x19 == 0) goto B55;
        UnresolvedCall();
        goto B11;

    B38:
        if (w8 != 0) goto B40;
        UnresolvedCall();

    B40:
        System.Type.GetTypeFromHandle(/* … */);
        System.Type.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B11;
        if (x20 == 0) goto B53;
        // cmp w11, w10
        if (ArmCondition.LO) goto B53;
        // cmp x9, x8
        if (ArmCondition.NE) goto B53;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B11;
        if (x19 == 0) goto B57;
        UnresolvedCall();
        goto B11;

    B47:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B48:
        return Result();

    B49:
        UnresolvedCall();
        goto B58;

    B50:
        UnresolvedCall();
        goto B58;

    B51:
        UnresolvedCall();
        goto B58;

    B52:
        UnresolvedCall();
        goto B58;

    B53:
        UnresolvedCall();
        goto B58;

    B54:
        UnresolvedCall();
        goto B58;

    B55:
        UnresolvedCall();
        goto B58;

    B56:
        UnresolvedCall();

    B57:
        UnresolvedCall();

    B58:
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;
        goto B83;

    B83:
        // cmp w1, #1
        if (ArmCondition.NE) goto B86;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B48;
        UnresolvedCall();

    B86:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<string> GetFacialKey<T>(List<TrackAsset> tracks)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B86;
        if (w8 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B77;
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
        if (x0 == 0) goto B82;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B83;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if (x0 != 0) goto B23;

    B21:
        UnresolvedCall();
        goto B85;

    B22:
        if (x21 == 0) goto B21;

    B23:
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
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if (x21 == 0) goto B59;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);
        if (x0 == 0) goto B60;
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x21 == 0) goto B61;
        UnresolvedCall();
        if (x0 == 0) goto B62;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B22;
        if (x19 == 0) goto B63;
        UnresolvedCall();
        goto B22;

    B47:
        if (x22 == 0) goto B55;

    B48:
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);

    B55:
        if (x21 != 0) goto B84;
        // cmp w23, #3
        if (ArmCondition.EQ) goto B6;
        if (w23 == 0) goto B6;
        goto B77;

    B59:
        UnresolvedCall();
        goto B85;

    B60:
        UnresolvedCall();
        goto B85;

    B61:
        UnresolvedCall();
        goto B85;

    B62:
        UnresolvedCall();
        goto B85;

    B63:
        UnresolvedCall();
        goto B85;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w22, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B48;
        goto B55;

    B77:

    B78:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B81;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B81:
        return Result();

    B82:
        UnresolvedCall();
        goto B85;

    B83:
        UnresolvedCall();
        goto B85;

    B84:
        UnresolvedCall();

    B85:

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
        goto B96;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;

    B95:

    B96:
        // cmp w22, #1
        if (ArmCondition.NE) goto B99;
        UnresolvedCall();
        UnresolvedCall();
        goto B78;

    B99:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<string> GetMotionKey<T>(List<TrackAsset> tracks)
    {
        if (x8 != 0) goto B3;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B86;
        if (w8 == 0) goto B80;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B6:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B77;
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
        if (x0 == 0) goto B82;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B83;
        if (x9 == 0) goto B18;

    B16:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B19;
        if (ArmCondition.NE) goto B16;

    B18:
        UnresolvedCall();
        goto B20;

    B19:

    B20:
        CallIndirect(x8);
        if (x0 != 0) goto B23;

    B21:
        UnresolvedCall();
        goto B85;

    B22:
        if (x21 == 0) goto B21;

    B23:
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
        if ((w0 & (1UL << 0)) == 0) goto B47;
        if (x21 == 0) goto B59;
        if (x9 == 0) goto B35;

    B33:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B36;
        if (ArmCondition.NE) goto B33;

    B35:
        UnresolvedCall();
        goto B37;

    B36:

    B37:
        CallIndirect(x8);
        if (x0 == 0) goto B60;
        if ((w8 & (1UL << 0)) != 0) goto B40;
        UnresolvedCall();

    B40:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        if (x21 == 0) goto B61;
        UnresolvedCall();
        if (x0 == 0) goto B62;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B22;
        if (x19 == 0) goto B63;
        UnresolvedCall();
        goto B22;

    B47:
        if (x22 == 0) goto B55;

    B48:
        if (x9 == 0) goto B52;

    B50:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B53;
        if (ArmCondition.NE) goto B50;

    B52:
        UnresolvedCall();
        goto B54;

    B53:

    B54:
        CallIndirect(x8);

    B55:
        if (x21 != 0) goto B84;
        // cmp w23, #3
        if (ArmCondition.EQ) goto B6;
        if (w23 == 0) goto B6;
        goto B77;

    B59:
        UnresolvedCall();
        goto B85;

    B60:
        UnresolvedCall();
        goto B85;

    B61:
        UnresolvedCall();
        goto B85;

    B62:
        UnresolvedCall();
        goto B85;

    B63:
        UnresolvedCall();
        goto B85;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;
        goto B74;

    B74:
        // cmp w22, #1
        if (ArmCondition.NE) goto B87;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 != 0) goto B48;
        goto B55;

    B77:

    B78:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B81;
        UnresolvedCall();

    B80:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B81:
        return Result();

    B82:
        UnresolvedCall();
        goto B85;

    B83:
        UnresolvedCall();
        goto B85;

    B84:
        UnresolvedCall();

    B85:

    B86:
        UnresolvedCall();

    B87:
        UnresolvedCall();
        goto B96;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;
        goto B95;

    B95:

    B96:
        // cmp w22, #1
        if (ArmCondition.NE) goto B99;
        UnresolvedCall();
        UnresolvedCall();
        goto B78;

    B99:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<string> GetMoveMotionKey(List<TrackAsset> tracks)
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
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (w0 == 0) goto B81;
        if (x20 == 0) goto B87;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B5:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B78;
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
        if (x0 == 0) goto B83;
        UnityEngine.Timeline.TrackAsset.GetClips(/* … */);
        if (x0 == 0) goto B84;
        if (x9 == 0) goto B17;

    B15:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B18;
        if (ArmCondition.NE) goto B15;

    B17:
        UnresolvedCall();
        goto B19;

    B18:

    B19:
        CallIndirect(x8);
        if (x0 != 0) goto B22;

    B20:
        UnresolvedCall();
        goto B86;

    B21:
        if (x20 == 0) goto B20;

    B22:
        if (x9 == 0) goto B26;

    B24:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B27;
        if (ArmCondition.NE) goto B24;

    B26:
        UnresolvedCall();
        goto B28;

    B27:

    B28:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B46;
        if (x20 == 0) goto B59;
        if (x9 == 0) goto B34;

    B32:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B35;
        if (ArmCondition.NE) goto B32;

    B34:
        UnresolvedCall();
        goto B36;

    B35:

    B36:
        CallIndirect(x8);
        if (x0 == 0) goto B60;
        if (x20 == 0) goto B58;
        // cmp w11, w10
        if (ArmCondition.LO) goto B58;
        // cmp x9, x8
        if (ArmCondition.NE) goto B58;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B43;
        if (x19 == 0) goto B61;
        UnresolvedCall();

    B43:
        _ = MCTimeline.CharacterMoveClip.MoveKey;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (w0 != 0) goto B21;
        _ = MCTimeline.CharacterMoveClip.MoveKey;
        if (x19 == 0) goto B62;
        UnresolvedCall();
        goto B21;

    B46:
        if (x21 == 0) goto B54;

    B47:
        if (x9 == 0) goto B51;

    B49:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B52;
        if (ArmCondition.NE) goto B49;

    B51:
        UnresolvedCall();
        goto B53;

    B52:

    B53:
        CallIndirect(x8);

    B54:
        if (x20 != 0) goto B85;
        // cmp w25, #3
        if (ArmCondition.EQ) goto B5;
        if (w25 == 0) goto B5;
        goto B78;

    B58:
        UnresolvedCall();
        goto B86;

    B59:
        UnresolvedCall();
        goto B86;

    B60:
        UnresolvedCall();
        goto B86;

    B61:
        UnresolvedCall();
        goto B86;

    B62:
        UnresolvedCall();
        goto B86;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;
        goto B75;

    B75:
        // cmp w21, #1
        if (ArmCondition.NE) goto B88;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B47;
        goto B54;

    B78:

    B79:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B82;
        UnresolvedCall();

    B81:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);

    B82:
        return Result();

    B83:
        UnresolvedCall();
        goto B86;

    B84:
        UnresolvedCall();
        goto B86;

    B85:
        UnresolvedCall();

    B86:

    B87:
        UnresolvedCall();

    B88:
        UnresolvedCall();
        goto B97;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;
        goto B96;

    B96:

    B97:
        // cmp w21, #1
        if (ArmCondition.NE) goto B100;
        UnresolvedCall();
        UnresolvedCall();
        goto B79;

    B100:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private List<int> GetSpawnCharacterIdList()
    {
        // Generated implementations: 1, 164 bytes total.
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

    B2:
        if (x0 == 0) goto B52;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B52;
        if (x9 == 0) goto B14;

    B12:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B15;
        if (ArmCondition.NE) goto B12;

    B14:
        UnresolvedCall();
        goto B16;

    B15:

    B16:
        CallIndirect(x8);
        if (x0 == 0) goto B37;

    B18:
        if (x9 == 0) goto B22;

    B20:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B23;
        if (ArmCondition.NE) goto B20;

    B22:
        UnresolvedCall();
        goto B24;

    B23:

    B24:
        CallIndirect(x8);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        if (x20 == 0) goto B49;
        if (x9 == 0) goto B30;

    B28:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B31;
        if (ArmCondition.NE) goto B28;

    B30:
        UnresolvedCall();
        goto B32;

    B31:

    B32:
        CallIndirect(x8);
        if (x0 == 0) goto B48;
        // cmp w11, w10
        if (ArmCondition.LO) goto B48;
        // cmp x9, x8
        if (ArmCondition.NE) goto B48;
        if (x19 == 0) goto B50;
        UnresolvedCall();
        if (x20 != 0) goto B18;

    B37:
        UnresolvedCall();
        goto B51;

    B38:
        if (x21 == 0) goto B46;

    B39:
        if (x9 == 0) goto B43;

    B41:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B44;
        if (ArmCondition.NE) goto B41;

    B43:
        UnresolvedCall();
        goto B45;

    B44:

    B45:
        CallIndirect(x8);

    B46:
        if (x20 != 0) goto B53;
        return Result();

    B48:
        UnresolvedCall();
        goto B51;

    B49:
        UnresolvedCall();
        goto B51;

    B50:
        UnresolvedCall();

    B51:

    B52:
        UnresolvedCall();

    B53:
        UnresolvedCall();
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;
        goto B59;

    B59:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 != 0) goto B39;
        goto B46;

    B63:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public List<string> GetStageObjectKeyList()
    {
        // Generated implementations: 1, 164 bytes total.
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

    B2:
        if (x0 == 0) goto B61;
        UnityEngine.Timeline.TimelineAsset.GetOutputTracks(/* … */);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        if (x20 != 0) goto B9;
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType>(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        BaseMCTimelineData.GetClips(/* … */);
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B61;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B11:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;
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
        if (x8 == 0) goto B58;
        if (x8 == 0) goto B56;
        // cmp w12, w11
        if (ArmCondition.LO) goto B56;
        // cmp x10, x9
        if (ArmCondition.NE) goto B56;
        if (x0 == 0) goto B59;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);
        if (x19 == 0) goto B31;

    B23:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        if ((w9 & (1UL << 0)) != 0) goto B27;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B28;
        goto B29;

    B27:
        if ((w9 & (1UL << 0)) != 0) goto B29;

    B28:
        UnresolvedCall();

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B43;
        UnresolvedCall();
        goto B23;

    B31:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if (w0 != 0) goto B37;

    B32:

    B33:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B57;
        // cmp w24, #3
        if (ArmCondition.EQ) goto B11;
        if (w24 == 0) goto B11;
        goto B53;

    B37:
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        goto B40;

    B39:

    B40:
        if ((w9 & (1UL << 0)) != 0) goto B42;
        UnresolvedCall();

    B42:
        UnresolvedCall();
        UnresolvedCall();
        if (x8 != 0) goto B44;

    B43:
        UnresolvedCall();
        goto B60;

    B44:
        UnresolvedCall();
        goto B60;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;
        goto B51;

    B51:
        // cmp w1, #1
        if (ArmCondition.NE) goto B63;
        UnresolvedCall();
        UnresolvedCall();
        goto B33;

    B53:

    B54:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 != 0) goto B62;
        return Result();

    B56:
        UnresolvedCall();
        goto B60;

    B57:
        UnresolvedCall();
        goto B60;

    B58:
        UnresolvedCall();
        goto B60;

    B59:
        UnresolvedCall();

    B60:

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();

    B63:
        UnresolvedCall();
        goto B69;
        goto B72;
        goto B72;
        goto B72;
        goto B68;

    B68:

    B69:
        goto B72;
        goto B72;
        goto B72;

    B72:
        // cmp w1, #1
        if (ArmCondition.NE) goto B74;
        UnresolvedCall();
        UnresolvedCall();
        goto B54;

    B74:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public override void Setup()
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
        CallConstructor<Core.VirtualLive.StageModelData>(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        AssetBundleNames.GetVirtualLivePerformerTimelineBundleName(/* … */);
        if (x8 == 0) goto B15;
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        AssetBundleUtility.LoadAsset<object>(/* … */);
        UnresolvedCall();
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 == 0) goto B13;

    B10:
        if (x8 == 0) goto B15;
        System.String.Concat(/* … */);
        TailCall(Sekai.BaseVirtualLiveData.LogError);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if (w0 != 0) goto B10;

    B13:
        BaseMCTimelineData.GetSpawnCharacterIdList(/* … */);
        if (x0 == 0) goto B15;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        TailCall(Unresolved);

    B15:
        UnresolvedCall();
    }

    public TimelineAsset get_Timeline()
    {
        return Result();
    }

    private void set_Timeline(TimelineAsset value)
    {
        TailCall(Unresolved);
    }

}
