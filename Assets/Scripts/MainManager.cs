using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

public class MainManager : MonoBehaviour
{
    private static MainManager instance;
    public static MainManager GetInstance()
    {
        return instance;
    }

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        LoadColor();
    }

    public Color TeamColor = Color.white;

    [System.Serializable]
    class SaveData
    {
        public Color Teamcolr;
        public string Name;



    }

    public void SaveColor()
    {
        string folder = Application.persistentDataPath;
        string filename = "saveData.json";
        string fullpath = Path.Combine(folder, filename);


        SaveData data = new SaveData();
            data.Teamcolr = TeamColor;
                data.Name = "Punch";
        string j =  JsonUtility.ToJson(data);
        Debug.Log(j);
        Debug.Log(fullpath);

        File.WriteAllText(fullpath, j);

        //PlayerPrefs.SetString("SaveData", j);



    }

    public void LoadColor()
    {
        string folder = Application.persistentDataPath;
        string filename = "saveData.json";
        string fullpath = Path.Combine(folder, filename);

        if (File.Exists(fullpath))
        {
            string j = File.ReadAllText(fullpath);
            var data = JsonUtility.FromJson<SaveData>(j);
            TeamColor = data.Teamcolr;

        }
    }
}
