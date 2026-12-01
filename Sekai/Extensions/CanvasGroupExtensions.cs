// Sekai.Extensions.CanvasGroupExtensions
namespace Sekai.Extensions;

class CanvasGroupExtensions
{
    public static void ShowImmediate(CanvasGroup canvasGroup, bool blocksRaycasts = true, bool interactable = true)
    {
        if (x0 == 0) goto B2;
        UnityEngine.CanvasGroup.set_alpha(/* … */);
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        TailCall(UnityEngine.CanvasGroup.set_interactable);

    B2:
        UnresolvedCall();
    }

}
