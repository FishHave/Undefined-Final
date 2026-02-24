
using System.Collections;
using UI;
using UnityEngine;

/// <summary>
/// 提示管理器
/// </summary>
public class ToastManager : MonoBehaviour
{
    [Tooltip("提示对象")]
    public Toast toast;
    [Tooltip("默认时长")]
    public float duration = 2f;

    
    private Coroutine current;

    /// <summary>
    /// 实例
    /// </summary>
    public static ToastManager instance { get; private set; }

    private void Awake()
    {
        if (!instance)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        if(toast) toast.gameObject.SetActive(false);
    }

    /// <summary>
    /// 显示提示框
    /// </summary>
    /// <param name="message">提示信息</param>
    public void Show(string message)
    {
        Show(message, duration);        
    }

    /// <summary>
    /// 显示提示框指定时长
    /// </summary>
    /// <param name="message">提示信息</param>
    /// <param name="duration">时长</param>
    public void Show(string message, float duration)
    {
        if (!toast)
        {
            Debug.LogError("无法获得提示框对象");
            return;
        }

        if (current != null)
        {
            StopCoroutine(current);
        }
        toast.Show(message);

        current = StartCoroutine(HideAfterDelay(duration));
    }
    
    private IEnumerator HideAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        toast.gameObject.SetActive(false);
        current = null;
    }

    /// <summary>
    /// 强制隐藏提示
    /// </summary>
    public void Hide()
    {
        if (current != null)
        {
            StopCoroutine(current);
            current = null;
        }
        toast.gameObject.SetActive(false);
    }
}
