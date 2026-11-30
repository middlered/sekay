// Sekai.TutorialManager.HighlightContent
namespace Sekai;

class TutorialManager.HighlightContent
{
    public HighlightContent(Transform orig, GameObject obj)
    {
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        TailCall(Unresolved);
    }

    public Transform get_OrigTrans()
    {
        return Result();
    }

    public void set_OrigTrans(Transform value)
    {
        TailCall(Unresolved);
    }

}
