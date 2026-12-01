// Sekai.ApiData.UserMysekaiCustomFixturePhotoLayout
namespace Sekai.ApiData;

class UserMysekaiCustomFixturePhotoLayout
{
    public UserMysekaiCustomFixturePhotoLayout()
    {
        TailCall(System.Object..ctor);
    }

    public UserMysekaiCustomFixturePhotoLayout(FixtureController target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B12;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B12;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        Mysekai.FieldUtility.ConvertPositionToWallPosition(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToUserMysekaiFixturePosition(/* … */);
        UnresolvedCall();
        _ = Mysekai.FixtureController.FixtureDirection;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        Mysekai.MysekaiFixtureUtility.DirectionToRotation(/* … */);
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B12;
        _ = Mysekai.FixtureController.CustomData;
        if (x0 == 0) goto B12;
        _ = Mysekai.FixtureController.UId;
        if (x0 == 0) goto B12;
        CallIndirect(x9);
        TailCall(Unresolved);

    B12:
        UnresolvedCall();
    }

    public UserMysekaiCustomFixturePhotoLayout Clone()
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

}
