// Sekai.UI.HomeGachaAppealBalloon
namespace Sekai.UI;

class HomeGachaAppealBalloon
{
    public HomeGachaAppealBalloon()
    {
        TailCall(Sekai.MultiBalloonView..ctor);
    }

    protected override UIPartsBalloon CreateBalloon(string comment)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        // cmp w8, #0xc
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.gameObject;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.Instantiate<object>(/* … */);
        if (x0 == 0) goto B6;
        UIPartsBalloon.set_MessageText(/* … */);
        return Result();

    B6:
        UnresolvedCall();
    }

}
