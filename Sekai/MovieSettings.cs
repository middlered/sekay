// Sekai.MovieSettings
namespace Sekai;

class MovieSettings
{
    public MovieSettings()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B6;

    B2:
        // cmp w8, #2
        if (ArmCondition.EQ) goto B7;

    B3:
        // cmp w8, #1
        if (ArmCondition.NE) goto B8;
        goto B9;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B2;

    B6:
        UnresolvedCall();
        // cmp w8, #2
        if (ArmCondition.NE) goto B3;

    B7:
        UnresolvedCall();
        goto B10;

    B8:

    B9:
        UnresolvedCall();

    B10:
        _ = UnityEngine.Screen.width;
        _ = UnityEngine.Screen.height;
        return Result();
    }

    public float get_Aspect()
    {
        return Result();
    }

    public string get_MoviePath()
    {
        return Result();
    }

    private void set_Aspect(float value)
    {
        return;
    }

    private void set_MoviePath(string value)
    {
        TailCall(Unresolved);
    }

}
