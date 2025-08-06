using UnityEngine;


using UnityEngine.UI;
public class Store : MonoBehaviour
{
    public GameObject storePanel;
    public Image close;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Button closeButton = close.GetComponent<Button>();
        closeButton.onClick.AddListener(() => storePanel.SetActive(false));
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
