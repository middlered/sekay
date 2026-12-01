// Sekai.ApiData.UserMysekaiCanvasLayout
namespace Sekai.ApiData;

class UserMysekaiCanvasLayout
{
    public UserMysekaiCanvasLayout()
    {
        TailCall(System.Object..ctor);
    }

    public UserMysekaiCanvasLayout(FixtureController target)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        _ = Mysekai.FixtureController.LayoutData;
        if (x0 == 0) goto B11;
        Mysekai.FixtureController.GetGridPosition(/* … */);
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        Mysekai.FieldUtility.ConvertPositionToWallPosition(/* … */);
        Mysekai.ValueObjectConvertExtensions.ToUserMysekaiFixturePosition(/* … */);
        UnresolvedCall();
        _ = Mysekai.FixtureController.FixtureDirection;
        if (w9 != 0) goto B14;
        UnresolvedCall();

    B14:
        Mysekai.MysekaiFixtureUtility.DirectionToRotation(/* … */);
        _ = Mysekai.FixtureController.FixtureId;
        if (x8 == 0) goto B11;
        _ = Mysekai.FixtureController.UId;
        if (x0 == 0) goto B11;
        CallIndirect(x9);
        TailCall(Unresolved);

    B11:
        UnresolvedCall();
    }

    public UserMysekaiCanvasLayout Clone()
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
