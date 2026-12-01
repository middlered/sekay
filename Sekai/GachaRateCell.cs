// Sekai.GachaRateCell
namespace Sekai;

class GachaRateCell
{
    public GachaRateCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetLineActive(bool isActive)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void Setup(string itemName, float rate)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        System.Math.Round(/* … */);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x19 == 0) goto B7;
        CallIndirect(x9);
        return;

    B7:
        UnresolvedCall();
    }

}
