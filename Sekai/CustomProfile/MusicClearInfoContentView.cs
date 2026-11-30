// Sekai.CustomProfile.MusicClearInfoContentView
namespace Sekai.CustomProfile;

class MusicClearInfoContentView
{
    public MusicClearInfoContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    public override void Release()
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w20, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public override void Setup(GetAnotherProfileResponse source)
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w21, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

    public override void Setup(GetUserProfileResponse source)
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w21, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        CallIndirect(x9);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        return;
    }

}
