using UnityEngine;

public static class Extension
{
    /// <summary>
    /// 게임오브젝트에서 T 타입인 컴포넌트를 찾고,
    /// 없으면 새로 추가한다.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="go"></param>
    /// <returns></returns>
    public static T GetOrAddComponent<T>(this GameObject go) where T : Component
    {
        return Util.GetOrAddComponent<T>(go);
    }

    /// <summary>
    /// 컴포넌트의 게임오브젝트에서 T 타입인 컴포넌트를 찾고,
    /// 없으면 새로 추가한다.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="target"></param>
    /// <returns></returns>
    public static T GetOrAddComponent<T>(this Component target) where T : Component
    {
        return Util.GetOrAddComponent<T>(target);
    }


    /// <summary>
    /// 주어진 게임오브젝의 자식 중에서
    /// 특정 이름을 가진 T 타입의 컴포넌트를 찾습니다.
    /// </summary>
    /// <typeparam name="T">찾으려는 컴포넌트의 타입</typeparam>
    /// <param name="go">탐색할 부모 게임오브젝트</param>
    /// <param name="name">찾으려는 자식의 이름(null이면 이름 상관없이 탐색)</param>
    /// <param name="recursive">true이면 재귀적으로 모든 자식 탐색,
    /// false이면 직계 자식만 탐색</param>
    /// <returns>찾은 T 타입의 컴포넌트. 찾지 못하면 null</returns>
    public static T FindChild<T>(this GameObject go, string name = null, bool recursive = false)
        where T : UnityEngine.Object
    {
        return Util.FindChild<T>(go, name, recursive);
    }

    public static T AddChildWithComponent<T>(this GameObject parent, string childName) where T : Component
    {
        return Util.AddChildWithComponent<T>(parent, childName);
    }
}
