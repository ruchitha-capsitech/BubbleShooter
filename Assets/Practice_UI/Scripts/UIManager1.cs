using UnityEngine;
using UnityEngine.UIElements;

public class UIManager1 : MonoBehaviour
{
   public GameObject StartPanel;
    public GameObject GamePanel;
    public GameObject PausePanel;
    public GameObject SettingsPanel;
    public GameObject StagesPanel;

   public void Start()
    {
        StartPanel.SetActive(true);
         GamePanel.SetActive(false);
         PausePanel.SetActive(false);
           SettingsPanel.SetActive(false);
           StagesPanel.SetActive(false);
    }
  public void startgame()
    {
         StartPanel.SetActive(false);
         GamePanel.SetActive(true);
         PausePanel.SetActive(false);
           SettingsPanel.SetActive(false);
           StagesPanel.SetActive(false);
    }

    public void stagesopen()
    {
         StartPanel.SetActive(false);
         GamePanel.SetActive(false);
         PausePanel.SetActive(false);
           SettingsPanel.SetActive(false);
           StagesPanel.SetActive(true);
    }

     public void settingsopen()
    {
           SettingsPanel.SetActive(true);
    }

     public void pauseopen()
    {
         PausePanel.SetActive(true);
    }

  public void settingsclose()
    {
           SettingsPanel.SetActive(false);
    }
    
 public void resumegame()
    {
          PausePanel.SetActive(false);
    }
   
}
