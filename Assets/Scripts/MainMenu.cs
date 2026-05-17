using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private  Button ButtomStart;
    //[SerializeField] private GameObject Elevator;
    //[SerializeField] private float doorOpenSpeed = 2f;

    //private bool isOpening = false;
   // private Vector3 ElDoor1StartPos;
   // private Vector3 ElDoor2StartPos;
    void Start()
    {
        //ChangeScene();
        //ButtonStart.onClick.AddListener(StartGame);
    }

    void StartGame()
    {
        //isOpenning
    }

    void Awake()
    {
        ButtomStart.onClick.AddListener(ChangeScene);
        //ChangeScene();
    }
    
    void ChangeScene()
   {
        SceneManager.LoadSceneAsync("Floor 1");
   }
}
