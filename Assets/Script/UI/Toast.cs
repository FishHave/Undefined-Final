
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class Toast : MonoBehaviour
    {
        public Text uiToastText;

        /// <summary>
        /// 以某提示信息显示
        /// </summary>
        /// <param name="text">提示信息</param>
        public void Show(string text)
        {
            uiToastText.text = text;
            gameObject.SetActive(true);
        }
    }
}