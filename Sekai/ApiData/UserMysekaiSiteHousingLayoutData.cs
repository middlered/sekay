// Sekai.ApiData.UserMysekaiSiteHousingLayoutData
namespace Sekai.ApiData;

class UserMysekaiSiteHousingLayoutData
{
    public UserMysekaiSiteHousingLayoutData()
    {
        TailCall(System.Object..ctor);
    }

    public UserMysekaiSiteHousingLayoutData Clone()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        MessagePack.MessagePackSerializer.Serialize<__Il2CppFullySharedGenericType>(/* … */);
        MessagePack.MessagePackSerializer.Deserialize<__Il2CppFullySharedGenericType>(/* … */);
        return Result();
    }

    public static UserMysekaiSiteHousingLayoutData CreateLayoutData(GridData gridData)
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
        UnresolvedCall();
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
        if (x25 == 0) goto B71;
        System.Enum.ToString(/* … */);
        if (x0 == 0) goto B71;
        System.String.ToLower(/* … */);
        if (x24 == 0) goto B71;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B71;
        System.Collections.Generic.HashSet<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B7:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B64;
        if ((w9 & (1UL << 0)) != 0) goto B138;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B12;
        goto B13;

    B138:
        if ((w9 & (1UL << 0)) != 0) goto B13;

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B66;
        Mysekai.FixtureManager.GetFixture(/* … */);
        if (x0 == 0) goto B7;
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B17;
        UnresolvedCall();

    B17:
        Mysekai.MysekaiFixtureUtility.IsYoungPlant(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B20;
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiGrowingPlantLayout>(/* … */);
        if (x21 == 0) goto B68;
        UnresolvedCall();
        goto B7;

    B20:
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B67;
        if (w8 != 0) goto B23;
        UnresolvedCall();

    B23:
        Mysekai.MysekaiFixtureUtility.IsCustomFixturePenlight(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B26;
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiCustomFixturePenlightLayout>(/* … */);
        if (x21 == 0) goto B70;
        UnresolvedCall();
        goto B7;

    B26:
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B69;
        if (w8 != 0) goto B29;
        UnresolvedCall();

    B29:
        Mysekai.MysekaiFixtureUtility.IsCustomFixtureHonor(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B32;
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiCustomFixtureHonorLayout>(/* … */);
        if (x21 == 0) goto B72;
        UnresolvedCall();
        goto B7;

    B32:
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B73;
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        Mysekai.MysekaiFixtureUtility.IsCustomFixtureBondsHonor(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B38;
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiCustomFixtureBondsHonorLayout>(/* … */);
        if (x21 == 0) goto B74;
        UnresolvedCall();
        goto B7;

    B38:
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B75;
        if (w8 != 0) goto B41;
        UnresolvedCall();

    B41:
        Mysekai.MysekaiFixtureUtility.IsCustomFixtureCollection(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B44;
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiCustomFixtureCollectionLayout>(/* … */);
        if (x21 == 0) goto B76;
        UnresolvedCall();
        goto B7;

    B44:
        _ = Mysekai.FixtureController.FixtureId;
        if (w8 != 0) goto B46;
        UnresolvedCall();

    B46:
        Mysekai.MysekaiFixtureUtility.IsCanvasFixture(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiCanvasLayout>(/* … */);
        if (x21 == 0) goto B78;
        UnresolvedCall();
        goto B7;

    B49:
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B77;
        if (w8 != 0) goto B52;
        UnresolvedCall();

    B52:
        Mysekai.MysekaiFixtureUtility.IsCustomFixtureRecordJacket(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B56;
        ApiData.UserMysekaiCustomFixtureRecordJacketLayout.CreateUserMysekaiRecordJacketLayout(/* … */);
        if (x1 == 0) goto B7;
        if (x0 == 0) goto B80;
        UnresolvedCall();
        goto B7;

    B56:
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B79;
        if (w8 != 0) goto B59;
        UnresolvedCall();

    B59:
        Mysekai.MysekaiFixtureUtility.IsCustomFixturePhoto(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B62;
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiCustomFixturePhotoLayout>(/* … */);
        if (x21 == 0) goto B82;
        UnresolvedCall();
        goto B7;

    B62:
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiFixtureLayout>(/* … */);
        if (x21 == 0) goto B81;
        UnresolvedCall();
        goto B7;

    B64:
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B139:
        return Result();

    B66:
        UnresolvedCall();
        goto B83;

    B67:
        UnresolvedCall();
        goto B83;

    B68:
        UnresolvedCall();
        goto B83;

    B69:
        UnresolvedCall();
        goto B83;

    B70:
        UnresolvedCall();
        goto B83;

    B71:
        UnresolvedCall();

    B72:
        UnresolvedCall();
        goto B83;

    B73:
        UnresolvedCall();
        goto B83;

    B74:
        UnresolvedCall();
        goto B83;

    B75:
        UnresolvedCall();
        goto B83;

    B76:
        UnresolvedCall();
        goto B83;

    B77:
        UnresolvedCall();
        goto B83;

    B78:
        UnresolvedCall();
        goto B83;

    B79:
        UnresolvedCall();
        goto B83;

    B80:
        UnresolvedCall();
        goto B83;

    B81:
        UnresolvedCall();
        goto B83;

    B82:
        UnresolvedCall();

    B83:
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;
        goto B140;

    B140:
        // cmp w1, #1
        if (ArmCondition.NE) goto B142;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.HashSet.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B139;
        UnresolvedCall();

    B142:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    public int GetFixtureJointLayoutCount()
    {
        // Generated implementations: 1, 124 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        if (x20 != 0) goto B9;
        goto B6;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        if (x20 != 0) goto B9;

    B6:
        if (w9 != 0) goto B8;
        UnresolvedCall();

    B8:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B9:
        TailCall(ImprovedLinq.Count<__Il2CppFullySharedGenericType>);
    }

    public int GetFixtureLayoutCount()
    {
        // Generated implementations: 1, 112 bytes total.
        if ((w8 & (1UL << 0)) == 0) goto B5;
        if (w8 == 0) goto B6;

    B2:
        if (x21 == 0) goto B7;

    B3:
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B10;
        goto B18;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        if (x21 != 0) goto B3;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.Count<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B18;

    B10:
        if (x9 == 0) goto B18;
        if (x10 == 0) goto B18;
        if (x11 == 0) goto B18;
        if (x12 == 0) goto B18;
        if (x13 == 0) goto B18;
        if (x14 == 0) goto B18;
        if (x15 == 0) goto B18;
        return Result();

    B18:
        UnresolvedCall();
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public void RemoveFixture(string mysekaiUniqueId)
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
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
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
        if (x0 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B14;
        if ((w9 & (1UL << 0)) != 0) goto B229;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B229:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B121;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        if (x0 == 0) goto B128;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B119;

    B14:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B15:
        if (x0 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B17:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B27;
        if ((w9 & (1UL << 0)) != 0) goto B230;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B22;
        goto B23;

    B230:
        if ((w9 & (1UL << 0)) != 0) goto B23;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B122;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B17;
        if (x0 == 0) goto B130;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B119;

    B27:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B28:
        if (x0 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B30:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B40;
        if ((w9 & (1UL << 0)) != 0) goto B231;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B35;
        goto B36;

    B231:
        if ((w9 & (1UL << 0)) != 0) goto B36;

    B35:
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B123;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B30;
        if (x0 == 0) goto B132;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B119;

    B40:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B41:
        if (x0 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B43:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B53;
        if ((w9 & (1UL << 0)) != 0) goto B232;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B48;
        goto B49;

    B232:
        if ((w9 & (1UL << 0)) != 0) goto B49;

    B48:
        UnresolvedCall();

    B49:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B124;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B43;
        if (x0 == 0) goto B134;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B119;

    B53:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B54:
        if (x0 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B56:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B66;
        if ((w9 & (1UL << 0)) != 0) goto B233;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B61;
        goto B62;

    B233:
        if ((w9 & (1UL << 0)) != 0) goto B62;

    B61:
        UnresolvedCall();

    B62:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B126;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B56;
        if (x0 == 0) goto B135;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B119;

    B66:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B67:
        if (x0 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B69:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B79;
        if ((w9 & (1UL << 0)) != 0) goto B234;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B74;
        goto B75;

    B234:
        if ((w9 & (1UL << 0)) != 0) goto B75;

    B74:
        UnresolvedCall();

    B75:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B127;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B69;
        if (x0 == 0) goto B136;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B119;

    B79:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B80:
        if (x0 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B82:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B92;
        if ((w9 & (1UL << 0)) != 0) goto B235;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B87;
        goto B88;

    B235:
        if ((w9 & (1UL << 0)) != 0) goto B88;

    B87:
        UnresolvedCall();

    B88:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B129;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B82;
        if (x0 == 0) goto B137;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B119;

    B92:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B93:
        if (x0 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B95:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B105;
        if ((w9 & (1UL << 0)) != 0) goto B236;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B100;
        goto B101;

    B236:
        if ((w9 & (1UL << 0)) != 0) goto B101;

    B100:
        UnresolvedCall();

    B101:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B131;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B95;
        if (x0 == 0) goto B138;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);
        goto B119;

    B105:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B106:
        if (x0 == 0) goto B125;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B108:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B118;
        if ((w9 & (1UL << 0)) != 0) goto B237;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B113;
        goto B114;

    B237:
        if ((w9 & (1UL << 0)) != 0) goto B114;

    B113:
        UnresolvedCall();

    B114:
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B133;
        System.String.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B108;
        if (x0 == 0) goto B139;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.Remove(/* … */);

    B118:

    B119:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B120:
        return;

    B121:
        UnresolvedCall();
        goto B140;

    B122:
        UnresolvedCall();
        goto B140;

    B123:
        UnresolvedCall();
        goto B140;

    B124:
        UnresolvedCall();
        goto B140;

    B125:
        UnresolvedCall();

    B126:
        UnresolvedCall();
        goto B140;

    B127:
        UnresolvedCall();
        goto B140;

    B128:
        UnresolvedCall();
        goto B140;

    B129:
        UnresolvedCall();
        goto B140;

    B130:
        UnresolvedCall();
        goto B140;

    B131:
        UnresolvedCall();
        goto B140;

    B132:
        UnresolvedCall();
        goto B140;

    B133:
        UnresolvedCall();
        goto B140;

    B134:
        UnresolvedCall();
        goto B140;

    B135:
        UnresolvedCall();
        goto B140;

    B136:
        UnresolvedCall();
        goto B140;

    B137:
        UnresolvedCall();
        goto B140;

    B138:
        UnresolvedCall();
        goto B140;

    B139:
        UnresolvedCall();

    B140:
        goto B159;
        goto B159;
        goto B168;
        goto B168;
        goto B178;
        goto B178;
        goto B186;
        goto B186;
        goto B194;
        goto B194;
        goto B202;
        goto B202;
        goto B159;
        goto B159;
        goto B159;
        goto B210;
        goto B210;
        goto B168;
        goto B168;

    B159:
        // cmp w1, #1
        if (ArmCondition.NE) goto B162;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B120;
        UnresolvedCall();

    B162:
        UnresolvedCall();
        goto B228;
        goto B168;
        goto B218;
        goto B218;
        goto B178;
        goto B178;

    B168:
        // cmp w1, #1
        if (ArmCondition.NE) goto B172;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B106;
        goto B226;

    B172:
        UnresolvedCall();
        goto B228;
        goto B178;
        goto B224;
        goto B224;
        goto B186;
        goto B186;

    B178:
        // cmp w1, #1
        if (ArmCondition.NE) goto B182;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B93;
        goto B226;

    B182:
        UnresolvedCall();
        goto B228;
        goto B186;
        goto B194;
        goto B194;

    B186:
        // cmp w1, #1
        if (ArmCondition.NE) goto B190;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B80;
        goto B226;

    B190:
        UnresolvedCall();
        goto B228;
        goto B194;
        goto B202;
        goto B202;

    B194:
        // cmp w1, #1
        if (ArmCondition.NE) goto B198;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B67;
        goto B226;

    B198:
        UnresolvedCall();
        goto B228;
        goto B202;
        goto B210;
        goto B210;

    B202:
        // cmp w1, #1
        if (ArmCondition.NE) goto B206;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B54;
        goto B226;

    B206:
        UnresolvedCall();
        goto B228;
        goto B210;
        goto B218;
        goto B218;

    B210:
        // cmp w1, #1
        if (ArmCondition.NE) goto B214;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B41;
        goto B226;

    B214:
        UnresolvedCall();
        goto B228;
        goto B218;
        goto B224;
        goto B224;

    B218:
        // cmp w1, #1
        if (ArmCondition.NE) goto B222;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B28;
        goto B226;

    B222:
        UnresolvedCall();
        goto B228;
        goto B224;

    B224:
        // cmp w1, #1
        if (ArmCondition.NE) goto B227;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x21 == 0) goto B15;

    B226:
        UnresolvedCall();

    B227:
        UnresolvedCall();

    B228:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void RenewMysekaiUniqueId()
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
        if (x0 == 0) goto B116;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) != 0) goto B190;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B190:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUniqueID>(/* … */);
        if (x21 == 0) goto B99;
        CallIndirect(x9);
        if (x20 == 0) goto B100;
        UnresolvedCall();
        goto B4;

    B13:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B14:
        if (x0 == 0) goto B116;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B16:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        if ((w9 & (1UL << 0)) != 0) goto B191;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B21;
        goto B22;

    B191:
        if ((w9 & (1UL << 0)) != 0) goto B22;

    B21:
        UnresolvedCall();

    B22:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUniqueID>(/* … */);
        if (x21 == 0) goto B101;
        CallIndirect(x9);
        if (x20 == 0) goto B102;
        UnresolvedCall();
        goto B16;

    B25:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B26:
        if (x0 == 0) goto B116;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B28:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B37;
        if ((w9 & (1UL << 0)) != 0) goto B192;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B192:
        if ((w9 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUniqueID>(/* … */);
        if (x21 == 0) goto B103;
        CallIndirect(x9);
        if (x20 == 0) goto B104;
        UnresolvedCall();
        goto B28;

    B37:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B38:
        if (x0 == 0) goto B116;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B40:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B49;
        if ((w9 & (1UL << 0)) != 0) goto B193;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B45;
        goto B46;

    B193:
        if ((w9 & (1UL << 0)) != 0) goto B46;

    B45:
        UnresolvedCall();

    B46:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUniqueID>(/* … */);
        if (x21 == 0) goto B105;
        CallIndirect(x9);
        if (x20 == 0) goto B106;
        UnresolvedCall();
        goto B40;

    B49:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B50:
        if (x0 == 0) goto B116;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B52:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B61;
        if ((w9 & (1UL << 0)) != 0) goto B194;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B57;
        goto B58;

    B194:
        if ((w9 & (1UL << 0)) != 0) goto B58;

    B57:
        UnresolvedCall();

    B58:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUniqueID>(/* … */);
        if (x21 == 0) goto B107;
        CallIndirect(x9);
        if (x20 == 0) goto B108;
        UnresolvedCall();
        goto B52;

    B61:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B62:
        if (x0 == 0) goto B116;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B64:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B73;
        if ((w9 & (1UL << 0)) != 0) goto B195;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B69;
        goto B70;

    B195:
        if ((w9 & (1UL << 0)) != 0) goto B70;

    B69:
        UnresolvedCall();

    B70:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUniqueID>(/* … */);
        if (x21 == 0) goto B109;
        CallIndirect(x9);
        if (x20 == 0) goto B110;
        UnresolvedCall();
        goto B64;

    B73:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B74:
        if (x0 == 0) goto B116;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B76:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B85;
        if ((w9 & (1UL << 0)) != 0) goto B196;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B81;
        goto B82;

    B196:
        if ((w9 & (1UL << 0)) != 0) goto B82;

    B81:
        UnresolvedCall();

    B82:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUniqueID>(/* … */);
        if (x21 == 0) goto B111;
        CallIndirect(x9);
        if (x20 == 0) goto B112;
        UnresolvedCall();
        goto B76;

    B85:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B86:
        if (x0 == 0) goto B116;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B88:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B97;
        if ((w9 & (1UL << 0)) != 0) goto B197;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B93;
        goto B94;

    B197:
        if ((w9 & (1UL << 0)) != 0) goto B94;

    B93:
        UnresolvedCall();

    B94:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiUniqueID>(/* … */);
        if (x20 == 0) goto B113;
        CallIndirect(x9);
        if (x19 == 0) goto B114;
        UnresolvedCall();
        goto B88;

    B97:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B98:
        return;

    B99:
        UnresolvedCall();
        goto B115;

    B100:
        UnresolvedCall();
        goto B115;

    B101:
        UnresolvedCall();
        goto B115;

    B102:
        UnresolvedCall();
        goto B115;

    B103:
        UnresolvedCall();
        goto B115;

    B104:
        UnresolvedCall();
        goto B115;

    B105:
        UnresolvedCall();
        goto B115;

    B106:
        UnresolvedCall();
        goto B115;

    B107:
        UnresolvedCall();
        goto B115;

    B108:
        UnresolvedCall();
        goto B115;

    B109:
        UnresolvedCall();
        goto B115;

    B110:
        UnresolvedCall();
        goto B115;

    B111:
        UnresolvedCall();
        goto B115;

    B112:
        UnresolvedCall();
        goto B115;

    B113:
        UnresolvedCall();
        goto B115;

    B114:
        UnresolvedCall();

    B115:

    B116:
        UnresolvedCall();
        goto B142;
        goto B142;
        goto B148;
        goto B148;
        goto B121;

    B121:
        goto B154;
        goto B123;

    B123:
        goto B160;
        goto B125;

    B125:
        goto B167;
        goto B173;
        goto B173;
        goto B179;
        goto B179;
        goto B185;
        goto B185;
        goto B142;
        goto B148;
        goto B154;
        goto B160;
        goto B166;
        goto B173;
        goto B179;
        goto B185;
        goto B142;
        goto B142;

    B142:
        // cmp w1, #1
        if (ArmCondition.NE) goto B145;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x19 == 0) goto B98;
        UnresolvedCall();

    B145:
        UnresolvedCall();
        goto B189;
        goto B148;
        goto B148;

    B148:
        // cmp w1, #1
        if (ArmCondition.NE) goto B151;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B86;
        goto B187;

    B151:
        UnresolvedCall();
        goto B189;
        goto B154;
        goto B154;

    B154:
        // cmp w1, #1
        if (ArmCondition.NE) goto B157;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B74;
        goto B187;

    B157:
        UnresolvedCall();
        goto B189;
        goto B160;
        goto B160;

    B160:
        // cmp w1, #1
        if (ArmCondition.NE) goto B163;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B62;
        goto B187;

    B163:
        UnresolvedCall();
        goto B189;
        goto B166;
        goto B166;

    B166:

    B167:
        // cmp w1, #1
        if (ArmCondition.NE) goto B170;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B50;
        goto B187;

    B170:
        UnresolvedCall();
        goto B189;
        goto B173;
        goto B173;

    B173:
        // cmp w1, #1
        if (ArmCondition.NE) goto B176;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B38;
        goto B187;

    B176:
        UnresolvedCall();
        goto B189;
        goto B179;
        goto B179;

    B179:
        // cmp w1, #1
        if (ArmCondition.NE) goto B182;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B26;
        goto B187;

    B182:
        UnresolvedCall();
        goto B189;
        goto B185;
        goto B185;

    B185:
        // cmp w1, #1
        if (ArmCondition.NE) goto B188;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B14;

    B187:
        UnresolvedCall();

    B188:
        UnresolvedCall();

    B189:
        UnresolvedCall();
        UnresolvedCall();
    }

    public MysekaiLayoutType get_LayoutType()
    {
        return Result();
    }

    public void set_LayoutType(MysekaiLayoutType value)
    {
        return;
    }

}
