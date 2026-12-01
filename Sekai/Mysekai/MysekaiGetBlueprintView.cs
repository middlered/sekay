// Sekai.Mysekai.MysekaiGetBlueprintView
namespace Sekai.Mysekai;

class MysekaiGetBlueprintView
{
    public MysekaiGetBlueprintView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask Setup(UserResource resource)
    {
        // Async MoveNext: 1472 bytes, 101 blocks, 37 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x2
        // Async call: Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener x1
        // Async call: Sekai.MasterDataManager.GetMysekaiBlueprint x1
        // Async call: Sekai.Mysekai.MysekaiBlueprint3DPreview.SetupAsync x1
        // Async call: Sekai.UI.UIPartsCommonBalloon.Initialize x1
        // Async call: Sekai.UIPartsBlueprintIcon.Setup x1
        // Async call: System.Action..ctor x1
        // Async call: System.Object..ctor x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 3, 1560 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private void ShowsBalloon(UserResource userResource)
    {
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x0 == 0) goto B2;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Setup);

    B2:
        UnresolvedCall();
    }

}
