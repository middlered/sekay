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
        if (x8 == 0) goto B2;
        CallIndirect(x9);

    B2:
        TailCall(Sekai.CommonMultiButtonDialog.OnCloseExternal);
    }

}
