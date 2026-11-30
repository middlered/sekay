// Sekai.SampleReuseScrollItem
namespace Sekai;

class SampleReuseScrollItem
{
    public SampleReuseScrollItem()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Refresh(int num)
    {
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B2;
        CallIndirect(x9);
        return;

    B2:
        UnresolvedCall();
    }

}
