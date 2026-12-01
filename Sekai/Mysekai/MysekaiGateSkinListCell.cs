// Sekai.Mysekai.MysekaiGateSkinListCell
namespace Sekai.Mysekai;

class MysekaiGateSkinListCell
{
    public MysekaiGateSkinListCell()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UniTask PlaySkinReleaseEffectAsync(CancellationToken cancellationToken)
    {
        // Async MoveNext: 1188 bytes, 73 blocks, 31 conditional branches.
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
        // Generated implementations: 2, 1200 bytes total.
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

    public void Setup(int index, MysekaiGateSkinListCell.ViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B19;
        if (x0 == 0) goto B19;
        UI.UITextureLoader.Load(/* … */);
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B19;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B19;
        UI.CustomImage.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B13;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.EQ) goto B16;

    B11:
        if (x0 == 0) goto B19;
        UI.UIPartsIconInfoView.Hide(/* … */);
        goto B18;

    B13:
        if (x0 == 0) goto B19;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B19;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B11;

    B16:
        if (x0 == 0) goto B19;
        UI.UIPartsIconInfoView.Show(/* … */);

    B18:
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllAndAddListener);

    B19:
        UnresolvedCall();
    }

}
