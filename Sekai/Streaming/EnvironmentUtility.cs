// Sekai.Streaming.EnvironmentUtility
namespace Sekai.Streaming;

class EnvironmentUtility
{
    public EnvironmentUtility()
    {
        TailCall(System.Object..ctor);
    }

    public static string get_AppVersion()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(UnityEngine.PlayerPrefs.GetString);
    }

    public static string get_AssetVersion()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(UnityEngine.PlayerPrefs.GetString);
    }

    public static string get_DataVersion()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(UnityEngine.PlayerPrefs.GetString);
    }

    public static Environment get_Environment()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static string get_ServerURL()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public static void set_Environment(Environment value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

}
