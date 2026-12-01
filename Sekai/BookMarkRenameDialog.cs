// Sekai.BookMarkRenameDialog
namespace Sekai;

class BookMarkRenameDialog
{
    public BookMarkRenameDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    public void Setup(string scenarioText, Action<string, BookmarkNameEditStatusType> onClickOk)
    {
        // Generated implementations: 1, 264 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B5;
        EditBookMarkNameView.Setup(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B5:
        UnresolvedCall();
    }

    public override bool get_EnableBlur()
    {
        return Result();
    }

}
