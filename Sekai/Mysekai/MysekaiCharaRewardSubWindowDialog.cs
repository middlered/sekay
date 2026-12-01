// Sekai.Mysekai.MysekaiCharaRewardSubWindowDialog
namespace Sekai.Mysekai;

class MysekaiCharaRewardSubWindowDialog
{
    public MysekaiCharaRewardSubWindowDialog()
    {
        TailCall(Sekai.CommonRewardSubWindowDialog..ctor);
    }

    public void Setup(UserResource[] resources, string itemName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        CommonRewardSubWindowDialog.Setup(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B8;
        if (x19 == 0) goto B5;
        UnresolvedCall();
        if (x0 == 0) goto B10;

    B5:
        if (w8 == 0) goto B9;
        UnresolvedCall();
        if (x20 == 0) goto B8;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
    }

}
