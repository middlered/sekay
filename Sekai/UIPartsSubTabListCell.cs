// Sekai.UIPartsSubTabListCell
namespace Sekai;

class UIPartsSubTabListCell
{
    public UIPartsSubTabListCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public override void ChangeNotSelectedDisplay()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

    public override void ChangeSelectDisplay()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.Behaviour.set_enabled);

    B5:
        UnresolvedCall();
    }

}
