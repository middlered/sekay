// Sekai.ApiData.UserMysekaiCustomFixtureRecordJacketLayout
namespace Sekai.ApiData;

class UserMysekaiCustomFixtureRecordJacketLayout
{
    public UserMysekaiCustomFixtureRecordJacketLayout()
    {
        TailCall(System.Object..ctor);
    }

    public UserMysekaiCustomFixtureRecordJacketLayout Clone()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B8;
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        if (x20 == 0) goto B8;
        UnresolvedCall();
        UnresolvedCall();
        return Result();

    B8:
        UnresolvedCall();
    }

    public static UserMysekaiCustomFixtureRecordJacketLayout CreateUserMysekaiRecordJacketLayout(FixtureController target)
    {
        // Generated implementations: 2, 256 bytes total.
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

    B2:
        if (x19 == 0) goto B77;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B77;
        if ((w8 & (1UL << 0)) != 0) goto B54;
        UnresolvedCall();

    B54:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        MasterDataManager.GetMasterMusicAssetVariant(/* … */);
        if (x20 == 0) goto B77;
        UnresolvedCall();
        if (x8 == 0) goto B50;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        MasterDataManager.GetMasterMusicAllMap(/* … */);
        if (x0 == 0) goto B50;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B36;
        if (x20 == 0) goto B36;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B77;
        MasterDataManager.GetMasterMysekaiMusicRecord(/* … */);
        if (x0 == 0) goto B66;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B77;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        Mysekai.FieldUtility.ConvertPositionToWallPosition(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToUserMysekaiFixturePosition(/* … */);
        if (x20 == 0) goto B77;
        UnresolvedCall();
        _ = Mysekai.FixtureController.FixtureDirection;
        if (w9 != 0) goto B57;
        UnresolvedCall();

    B57:
        Mysekai.MysekaiFixtureUtility.DirectionToRotation(/* … */);
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B77;
        goto B33;

    B24:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B77;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        Mysekai.FieldUtility.ConvertPositionToWallPosition(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToUserMysekaiFixturePosition(/* … */);
        if (x20 == 0) goto B77;
        UnresolvedCall();
        _ = Mysekai.FixtureController.FixtureDirection;
        if (w9 != 0) goto B62;
        UnresolvedCall();

    B62:
        Mysekai.MysekaiFixtureUtility.DirectionToRotation(/* … */);
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B77;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B77;

    B33:
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B77;
        _ = Mysekai.FixtureController.UId;
        if (x0 == 0) goto B77;
        CallIndirect(x9);
        UnresolvedCall();
        goto B51;

    B36:
        if (x8 == 0) goto B77;
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B43;
        if ((w8 & (1UL << 0)) != 0) goto B44;

    B40:
        UnresolvedCall();
        if (w8 != 0) goto B45;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B46;
        goto B47;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B40;

    B44:
        if (w8 == 0) goto B41;

    B45:
        if ((w8 & (1UL << 0)) != 0) goto B47;

    B46:
        UnresolvedCall();

    B47:
        if (w8 != 0) goto B64;
        UnresolvedCall();

    B64:

    B65:
        CP.LogUtility.LogError(/* … */);

    B50:

    B51:
        return Result();

    B66:
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B71;
        if ((w8 & (1UL << 0)) != 0) goto B72;

    B68:
        UnresolvedCall();
        if (w8 != 0) goto B73;

    B69:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B53;
        goto B74;

    B71:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B68;

    B72:
        if (w8 == 0) goto B69;

    B73:
        if ((w8 & (1UL << 0)) != 0) goto B74;

    B53:
        UnresolvedCall();

    B74:
        if (w8 != 0) goto B76;
        UnresolvedCall();

    B76:
        goto B65;

    B77:
        UnresolvedCall();
    }

}
