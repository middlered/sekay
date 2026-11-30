// Sekai.SuperVirtualLive.LobbyShineTileAnimation.TileGroup
namespace Sekai.SuperVirtualLive;

class LobbyShineTileAnimation.TileGroup
{
    public TileGroup()
    {
        TailCall(System.Object..ctor);
    }

    public void Initialize()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        SuperVirtualLive.LobbyShineTile.SetRimColor(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public void Play()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        SuperVirtualLive.LobbyShineTile.Play(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public void Stop()
    {
        if (x8 == 0) goto B8;
        goto B3;

    B2:
        if (x8 == 0) goto B8;

    B3:
        // cmp w20, w9
        if (ArmCondition.GE) goto B7;
        if (x9 == 0) goto B8;
        if (x0 == 0) goto B2;
        DG.Tweening.TweenExtensions.Kill(/* … */);
        goto B2;

    B7:
        return;

    B8:
        UnresolvedCall();
    }

}
