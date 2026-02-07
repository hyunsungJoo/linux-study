using TMPro;
using UnityEngine;

public class TerminalController : MonoBehaviour
{
    public TMP_Text outputText;
    public TMP_InputField inputField;

    void Start()
    {
        Print("Linux Escape - Room1");
        Print("Type: ls");
        inputField.ActivateInputField();
    }

    public void OnSubmit()
    {
        string cmd = inputField.text.Trim();
        if (string.IsNullOrEmpty(cmd)) return;

        Print($"> {cmd}");

        if (cmd == "ls")
            Print("report.txt");
        else
            Print("command not found");

        inputField.text = "";
        inputField.ActivateInputField();
    }

    void Print(string line)
    {
        outputText.text += line + "\n";
    }
}
