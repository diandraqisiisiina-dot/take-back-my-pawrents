using UnityEngine;

public class FindMissingScript : MonoBehaviour
{
    void Start()
    {
        GameObject[] allObjects = FindObjectsOfType<GameObject>();

        foreach (GameObject obj in allObjects)
        {
            Component[] components = obj.GetComponents<Component>();

            foreach (Component comp in components)
            {
                if (comp == null)
                {
                    Debug.Log("🚨 Missing Script di object: " + obj.name);
                }
            }
        }
    }
}