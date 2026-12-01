// Sekai.MusicScoreMaker.Ingame.Utilities.RuntimeFileDialogHelper
namespace Sekai.MusicScoreMaker.Ingame.Utilities;

class RuntimeFileDialogHelper
{
    public static string ShowOpenFileDialog(string title, string filter = "All Files (*.*)|*.*", string initialDirectory = "")
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Debug.LogWarning(/* … */);
        return Result();
    }

    public static string ShowSaveFileDialog(string title, string defaultFileName = "All Files (*.*)|*.*", string defaultExt = "")
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Debug.LogWarning(/* … */);
        return Result();
    }

}
