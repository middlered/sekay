// Sekai.ColorfulPassCellContentBase
namespace Sekai;

class ColorfulPassCellContentBase
{
    protected ColorfulPassCellContentBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetProductImage(Sprite sprite)
    {
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.UI.Image.set_sprite);

    B2:
        UnresolvedCall();
    }

}
