// Sekai.Mysekai.MysekaiCustomButton
namespace Sekai.Mysekai;

class MysekaiCustomButton
{
    public MysekaiCustomButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void RemoveAllAndAddListener(Action action)
    {
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);
    }

    public void SetActive(bool isActive)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B3;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        UnresolvedCall();
    }

    public CustomButton get_Button()
    {
        return Result();
    }

}
