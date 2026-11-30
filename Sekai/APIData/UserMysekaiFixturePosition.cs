// Sekai.ApiData.UserMysekaiFixturePosition
namespace Sekai.ApiData;

class UserMysekaiFixturePosition
{
    public UserMysekaiFixturePosition()
    {
        TailCall(System.Object..ctor);
    }

    public UserMysekaiFixturePosition Clone()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B4;
        return Result();

    B4:
        UnresolvedCall();
    }

    public GridPosition ToGridPosition()
    {
        CallConstructor<Mysekai.GridPosition>(/* … */);
        return Result();
    }

}
