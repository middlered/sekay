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
        if (x19 == 0) goto B53;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B53;
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        UnresolvedCall();
        if (w8 == 0) goto B24;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        MasterDataManager.GetMasterMusicAssetVariant(/* … */);
        if (x20 == 0) goto B53;
        UnresolvedCall();
        if (x8 == 0) goto B50;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        MasterDataManager.GetMasterMusicAllMap(/* … */);
        if (x0 == 0) goto B50;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B36;
        if (x20 == 0) goto B36;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B53;
        MasterDataManager.GetMasterMysekaiMusicRecord(/* … */);
        if (x0 == 0) goto B52;
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B53;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w8 != 0) goto B19;
        UnresolvedCall();

    B19:
        Mysekai.FieldUtility.ConvertPositionToWallPosition(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToUserMysekaiFixturePosition(/* … */);
        if (x20 == 0) goto B53;
        UnresolvedCall();
        _ = Mysekai.FixtureController.FixtureDirection;
        if (w8 != 0) goto B22;
        UnresolvedCall();

    B22:
        Mysekai.MysekaiFixtureUtility.DirectionToRotation(/* … */);
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B53;
        goto B33;

    B24:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B53;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        Mysekai.FieldUtility.ConvertPositionToWallPosition(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToUserMysekaiFixturePosition(/* … */);
        if (x20 == 0) goto B53;
        UnresolvedCall();
        _ = Mysekai.FixtureController.FixtureDirection;
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:
        Mysekai.MysekaiFixtureUtility.DirectionToRotation(/* … */);
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B53;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B53;

    B33:
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B53;
        _ = Mysekai.FixtureController.UId;
        if (x0 == 0) goto B53;
        CallIndirect(x9);
        UnresolvedCall();
        goto B51;

    B36:
        if (x8 == 0) goto B53;
        UnresolvedCall();
        UnresolvedCall();

    B38:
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
        if (w8 != 0) goto B49;
        UnresolvedCall();

    B49:
        CP.LogUtility.LogError(/* … */);

    B50:

    B51:
        return Result();

    B52:
        UnresolvedCall();
        UnresolvedCall();
        goto B38;

    B53:
        UnresolvedCall();
    }

}
