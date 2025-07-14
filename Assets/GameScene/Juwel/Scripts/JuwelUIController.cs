using System.Collections.Specialized;
using TMPro;
using UnityEngine;

public class JuwelUIController : SingletonMonoBehaviour<JuwelUIController>
{
    int[] juwelCount = new int[4];

    enum JUWEL
    {
        Diamond,
        Heart,
        Amethyst,
        Emerald
    }
    private void FixedUpdate()
    {
        for (int i = 0; i < juwelCount.Length; i++)
        {
            this.transform.GetChild(i).GetChild(0).GetComponent<TextMeshProUGUI>().text = $"Å~{juwelCount[i]}";
        }
    }

    public void SetCount(int[] count)
    {
        
    }
}
