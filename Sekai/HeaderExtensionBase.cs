// Sekai.HeaderExtensionBase
namespace Sekai;

class HeaderExtensionBase
{
    protected HeaderExtensionBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void Initialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(CP.SystemUtility.SafeCallback<__Il2CppFullySharedGenericType>);
    }

    public virtual void UpdateInfo()
    {
        return;
    }

}
