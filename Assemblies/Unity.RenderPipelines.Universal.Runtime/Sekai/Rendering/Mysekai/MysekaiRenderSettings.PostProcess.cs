// Sekai.Rendering.Mysekai.MysekaiRenderSettings.PostProcess
namespace Sekai.Rendering.Mysekai;

class MysekaiRenderSettings.PostProcess
{
    public static void Reset()
    {
        if ((w8 & (1UL << 0)) == 0) goto B13;
        if ((w9 & (1UL << 0)) == 0) goto B14;

    B11:
        if ((w9 & (1UL << 0)) == 0) goto B15;

    B12:
        if ((w9 & (1UL << 0)) == 0) goto B8;

    B5:
        return;

    B13:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B11;

    B14:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B12;

    B15:
        UnresolvedCall();
        if ((w9 & (1UL << 0)) != 0) goto B5;

    B8:
        UnresolvedCall();
        return;
    }

    public static bool get_IsDisable()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static bool get_IsDisableFlarePare()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static bool get_IsDisableFog()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static bool get_IsDisableGodRay()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static void set_IsDisable(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

    public static void set_IsDisableFlarePare(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

    public static void set_IsDisableFog(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

    public static void set_IsDisableGodRay(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

}
