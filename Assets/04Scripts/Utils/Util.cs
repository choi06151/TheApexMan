using UnityEngine;

public static class Util
{
    /// <summary>
    /// 게임오브젝트에서 T 타입인 컴포넌트를 찾고,
    /// 없으면 새로 추가한다.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="go"></param>
    /// <returns></returns>
    public static T GetOrAddComponent<T>(GameObject go) where T : Component
    {
        T component = go.GetComponent<T>();
        if (component == null)
            component = go.AddComponent<T>();
        return component;
    }

    /// <summary>
    /// 컴포넌트의 게임오브젝트에서 T 타입인 컴포넌트를 찾고,
    /// 없으면 새로 추가한다.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="target"></param>
    /// <returns></returns>
    public static T GetOrAddComponent<T>(Component target) where T : Component
    {
        T component = target.GetComponent<T>();
        if (component == null)
            component = target.gameObject.AddComponent<T>();
        return component;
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
    public static T FindChild<T>(GameObject go, string name = null, bool recursive = false)
        where T : UnityEngine.Object
    {
        if (go == null)
            return null;

        // 직계 자식들만 탐색
        if (recursive == false)
        {
            for (int i = 0; i < go.transform.childCount; i++)
            {
                Transform transform = go.transform.GetChild(i);
                if (string.IsNullOrEmpty(name) ||
                    transform.name == name)
                {
                    T component = transform.GetComponent<T>();
                    if (component != null)
                        return component;
                }
            }
        }

        // 모든 자식을 탐색
        else
        {
            foreach (T component in go.GetComponentsInChildren<T>())
            {
                if (string.IsNullOrEmpty(name) || component.name == name)
                    return component;
            }
        }

        return null;
    }

    public static T AddChildWithComponent<T>(GameObject parent, string childName) where T : Component
    {
        var go = new GameObject(childName);
        go.transform.SetParent(parent.transform, false);
        return go.AddComponent<T>();
    }
}
