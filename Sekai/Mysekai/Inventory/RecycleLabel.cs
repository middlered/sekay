// Sekai.Mysekai.Inventory.RecycleLabel
namespace Sekai.Mysekai.Inventory;

class RecycleLabel
{
    public RecycleLabel()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(bool isRecycle)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.gameObject;
        if ((w20 & (1UL << 0)) == 0) goto B5;
        if (x0 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        if (x0 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B8:
        UnresolvedCall();
    }

}
