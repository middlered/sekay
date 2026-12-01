// Sekai.MyListEditConfirmDialog
namespace Sekai;

class MyListEditConfirmDialog
{
    public MyListEditConfirmDialog()
    {
        TailCall(Sekai.CommonMultiButtonDialog..ctor);
    }

    protected override void OnCloseExternal()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        TailCall(Sekai.CommonMultiButtonDialog.OnCloseExternal);
    }

}
