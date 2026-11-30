// Sekai.Mysekai.MysekaiEditSaveConfirmationDialog
namespace Sekai.Mysekai;

class MysekaiEditSaveConfirmationDialog
{
    public MysekaiEditSaveConfirmationDialog()
    {
        TailCall(Sekai.CommonMultiButtonDialog..ctor);
    }

    protected override void OnHardwareBackKeyProcess()
    {
        TailJumpIndirect(x2);
    }

}
