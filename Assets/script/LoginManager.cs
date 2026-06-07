using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using TMPro;

public class LoginManager : MonoBehaviour
{
    public TMP_InputField InputUsername;
    public TMP_InputField InputPassword;

    public void Login()
    {
        Debug.Log("Login ditekan");
        StartCoroutine(LoginRequest());
    }
    
    IEnumerator LoginRequest()
    {

        Debug.Log(InputUsername);
        Debug.Log(InputPassword);
        
        WWWForm form = new WWWForm();
        form.AddField("username", InputUsername.text);
        form.AddField("password", InputPassword.text);
        
        Debug.Log("USERNAME UNITY: " + InputUsername.text);

        UnityWebRequest www = UnityWebRequest.Post(
            "http://localhost/pawrents/login.php",
            form
        );

        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
        {
            string response = www.downloadHandler.text;
            Debug.Log("Server: " + response);
        }
        else
        {
            Debug.Log("Error: " + www.error);
        }
    }
}