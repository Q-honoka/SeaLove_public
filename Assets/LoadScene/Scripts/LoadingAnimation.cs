using TMPro;
using UnityEngine;

public class LoadingAnimation : MonoBehaviour
{
    TextMeshProUGUI sl;
    [SerializeField] private int firstCharactersCount;
    int charactersCount;

    const float interval = 0.5f;
    float t;

    private void Start()
    {
        sl = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        sl.maxVisibleCharacters = firstCharactersCount + charactersCount;

        t += Time.deltaTime;

        if (interval < t)
        {
            charactersCount = GetCharacterCount();

            t = 0;
        }
    }

    int GetCharacterCount()
    {
        int count = 0;

        if (charactersCount < 3)
            count = charactersCount + 1;

        return count;
    }
}
