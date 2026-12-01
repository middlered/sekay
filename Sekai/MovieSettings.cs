// Sekai.MovieSettings
namespace Sekai;

class MovieSettings
{
    public MovieSettings()
    {
        if ((w8 & (1UL << 0)) == 0) goto B5;
        CallConstructor<System.Object>(/* … */);
        if (w8 == 0) goto B15;

    B12:
        // cmp w8, #1
        if (ArmCondition.EQ) goto B4;

    B13:
        // cmp w8, #2
        if (ArmCondition.NE) goto B8;
        goto B17;

    B5:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (w8 != 0) goto B12;

    B15:
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;

    B4:
        goto B16;

    B8:

    B16:

    B17:
        UnresolvedCall();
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
