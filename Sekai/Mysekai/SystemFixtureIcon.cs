// Sekai.Mysekai.SystemFixtureIcon
namespace Sekai.Mysekai;

class SystemFixtureIcon
{
    public SystemFixtureIcon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void SetActive(bool value)
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public UniTask Setup(MasterMysekaiFixture masterMysekaiFixture)
    {
        // Async MoveNext: 1304 bytes, 86 blocks, 35 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterSystemFixture x1
        // Async call: Sekai.Mysekai.MysekaiBirthdayPartyUtility.IsWithinBirthdayTimeByFixtureId x1
        // Async call: UnityEngine.Component.get_gameObject x2
        // Async call: UnityEngine.GameObject.SetActive x2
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

    public UniTask Setup(MysekaiSystemFixtureType systemFixtureType)
    {
        // Async MoveNext: 1408 bytes, 97 blocks, 33 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.AssetBundleNames.GetMysekaiSystemFixtureTypeName x1
        // Async call: Sekai.MasterDataManager.GetMasterSystemFixtureTypeIcon x1
        // Async call: Sekai.UI.UITextureLoader.LoadAsync x1
        // Async call: Sekai.UI.UITextureLoader.get_RawImage x1
        // Async call: System.String.op_Equality x2
        // Async call: UnityEngine.Component.get_gameObject x5
        // Async call: UnityEngine.GameObject.SetActive x5
        // Async call: UnityEngine.Object.op_Equality x2
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    // Generated implementations without a unique parent method: 4.
}
