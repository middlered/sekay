// Sekai.UI.ListViewItem
namespace Sekai.UI;

class ListViewItem
{
    public ListViewItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void SetData(int index)
    {
        return;
    }

    public int get_CurrentIndex()
    {
        return Result();
    }

    public Vector3 get_SettingAnchoredPosition()
    {
        return Result();
    }

    public float get_SizeX()
    {
        return Result();
    }

    public float get_SizeY()
    {
        return Result();
    }

    public void set_SettingAnchoredPosition(Vector3 value)
    {
        return;
    }

}
