using UnityEngine;

public class StorageSystem : MonoBehaviour
{ //Ejemplo de patron Singleton 
    private static readonly string NUMBER_ID ="number";
    private static readonly string NAME_ID ="name";

    public static StorageSystem INSTANCE { get; private set; }

    public int currentNumber;
    public bool writeNumber;
    public string myName;

    private void Awake()
    {

        if (INSTANCE != null)
        {
            Debug.LogWarning("StorageSystem: Attempting to create more than one singleton instance");
            Destroy(this);
            return;
        }
        
        Debug.Log("Initializing my instance");
        INSTANCE = this;
    }

    private void Update()
    {
        if (writeNumber)
        {
            writeNumber = false;
            StoreNumber(currentNumber);
        }
    }

    private void StoreNumber (int number)
    {
       PlayerPrefs.SetInt(NUMBER_ID, number);
    }

    private int GetNumber()
    {
        return PlayerPrefs.GetInt(NUMBER_ID);
    }

    private string GetName()
    {
        return PlayerPrefs.GetString(NAME_ID, name);
    }

    private void Start()
    {
        Debug.Log("Numero guardado o -5000:" + GetNumber());
        Debug.Log("Tu nombre es:" + GetName());
    }
    
}
