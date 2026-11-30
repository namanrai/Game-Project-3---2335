using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using TMPro;

public class DialogueScript : MonoBehaviour{
    public TextMeshProUGUI textBox;
    public string[] lines;
    public float textSpeed = 0.03f;
    public Color aiColor = Color.cyan;
    public Color ellenColor = Color.yellow;

    private int index;
    string name;
    string body;

    void OnEnable(){
        textBox.text = string.Empty;
        index = 0;
        StartCoroutine(TypeLine());
    }

    void Update(){
      if (Keyboard.current == null) return;

        if (Keyboard.current.eKey.wasPressedThisFrame){
            if (textBox.text == name + body){
                NextLine();
            }
            else{
                StopAllCoroutines();
                textBox.text = name + body;
            }
        }
    }
    
    IEnumerator TypeLine(){
        SplitLine(lines[index]);
        textBox.text = name; 
        foreach (char c in body){
            textBox.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

   void SplitLine(string line) //splits the text into name + body
    {
        int i = line.IndexOf(':');
        if (i <= 0)
        {
            name = "";
            body = line;
            return;
        }

        string charName = line.Substring(0, i).Trim();
        Color c = charName.ToLower() == "ai" ? aiColor : ellenColor;
        name = "<b><color=#" + ColorUtility.ToHtmlStringRGB(c) + ">" + charName + "</color></b>\n";
        body = line.Substring(i + 1).Trim();
    }

    void NextLine(){
        index++;
        if (index < lines.Length){
            StartCoroutine(TypeLine());
        }
        else{
            textBox.text = string.Empty;
            gameObject.SetActive(false);
        }
    }
}