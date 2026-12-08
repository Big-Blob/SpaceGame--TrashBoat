using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public float gameTimer = 0f;


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
            Destroy(gameObject);
    }
    private void Update()
    {
        gameTimer += Time.deltaTime;
    }
}
