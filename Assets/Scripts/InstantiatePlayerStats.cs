using UnityEngine;

public class InstantiatePlayerStats : MonoBehaviour
{
    public int defaultVioletHP;
    public int defaultVioletATK;
    public int defaultVioletDEF;
    public int defaultCarnationHP;
    public int defaultCarnationATK;
    public int defaultCarnationDEF;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    public void setDefaultStats()
    {
        PlayerPrefs.SetInt("violetHP", defaultVioletHP);
        PlayerPrefs.SetInt("carnationHP", defaultCarnationHP);
        PlayerPrefs.SetInt("violetATK", defaultVioletATK);
        PlayerPrefs.SetInt("carnationATK", defaultCarnationATK);
        PlayerPrefs.SetInt("violetDEF", defaultVioletDEF);
        PlayerPrefs.SetInt("carnationDEF", defaultCarnationDEF);
    }
}
