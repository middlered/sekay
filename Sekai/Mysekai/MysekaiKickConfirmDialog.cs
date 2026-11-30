// Sekai.Mysekai.MysekaiKickConfirmDialog
namespace Sekai.Mysekai;

class MysekaiKickConfirmDialog
{
    public MysekaiKickConfirmDialog()
    {
        TailCall(Sekai.CommonMultiButtonDialog..ctor);
    }

    protected override void OnHardwareBackKeyProcess()
    {
        TailJumpIndirect(x2);
    }

}
