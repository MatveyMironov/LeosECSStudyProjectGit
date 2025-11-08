using TMPro;
using UnityEngine;

public class CounterViewMB : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countText;

    public void DisplayCount(int count)
    {
        countText.text = count.ToString();
    }
}
