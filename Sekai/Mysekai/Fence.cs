// Sekai.Mysekai.Fence
namespace Sekai.Mysekai;

class Fence
{
    public Fence()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Initialize()
    {
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public void UpdateView(TileNeighbourData neighbourData)
    {
        _ = Mysekai.TileNeighbourData.CanConnectR;
        if (w0 == 0) goto B3;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);

    B3:
        _ = Mysekai.TileNeighbourData.CanConnectU;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B7;
        UnityEngine.GameObject.SetActive(/* … */);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

}
