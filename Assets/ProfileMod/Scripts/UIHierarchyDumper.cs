using UnityEngine;
using UnityEngine.UI;
using System.Text;
using System.Collections.Generic;
using ProfileMod.Scripts;
using TMPro;

public class UIHierarchyDumper : EditorOnlyBehaviour
{
    public Canvas targetCanvas;

    [ContextMenu("Dump UI Structure to Console")]
    public void DumpUI()
    {
        if (targetCanvas == null)
        {
            Debug.LogError("UIHierarchyDumper: Target Canvas is not assigned.");
            return;
        }

        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"--- UI DUMP START: {targetCanvas.name} ---");
        TraverseTransform(targetCanvas.transform, 0, sb);
        sb.AppendLine("--- UI DUMP END ---");

        Debug.Log(sb.ToString());
    }

    private void TraverseTransform(Transform t, int indent, StringBuilder sb)
    {
        string indentStr = new string(' ', indent * 2);
        RectTransform rt = t.GetComponent<RectTransform>();
        
        sb.AppendLine($"{indentStr}GameObject: {t.name}");

        if (rt != null)
        {
            sb.AppendLine($"{indentStr}  RectTransform:");
            sb.AppendLine($"{indentStr}    AnchorMin: {rt.anchorMin}");
            sb.AppendLine($"{indentStr}    AnchorMax: {rt.anchorMax}");
            sb.AppendLine($"{indentStr}    Pivot: {rt.pivot}");
            sb.AppendLine($"{indentStr}    SizeDelta: {rt.sizeDelta}");
            sb.AppendLine($"{indentStr}    LocalPosition: {rt.localPosition}");
            sb.AppendLine($"{indentStr}    LocalScale: {rt.localScale}");
        }

        DumpComponent<Text>(t, indent, sb);
        DumpComponent<TextMeshProUGUI>(t, indent, sb);
        DumpComponent<Image>(t, indent, sb);
        DumpComponent<Button>(t, indent, sb);
        DumpComponent<Toggle>(t, indent, sb);
        DumpComponent<InputField>(t, indent, sb);
        DumpComponent<Slider>(t, indent, sb);
        DumpComponent<ScrollRect>(t, indent, sb);

        foreach (Transform child in t)
        {
            if (child.gameObject.activeSelf) 
            {
                TraverseTransform(child, indent + 1, sb);
            }
        }
    }

    private void DumpComponent<T>(Transform t, int indent, StringBuilder sb) where T : Component
    {
        T comp = t.GetComponent<T>();
        if (comp != null)
        {
            string indentStr = new string(' ', indent * 2);
            sb.AppendLine($"{indentStr}  Component: {typeof(T).Name}");

            if (comp is Text text)
            {
                sb.AppendLine($"{indentStr}    Text: \"{text.text}\"");
                sb.AppendLine($"{indentStr}    Color: {text.color}");
                sb.AppendLine($"{indentStr}    FontSize: {text.fontSize}");
            }
            else if (comp is TextMeshProUGUI tmp)
            {
                sb.AppendLine($"{indentStr}    Text: \"{tmp.text}\"");
                sb.AppendLine($"{indentStr}    Color: {tmp.color}");
                sb.AppendLine($"{indentStr}    FontSize: {tmp.fontSize}");
            }
            else if (comp is Image img)
            {
                sb.AppendLine($"{indentStr}    Color: {img.color}");
                sb.AppendLine($"{indentStr}    Sprite: {(img.sprite != null ? img.sprite.name : "None")}");
                sb.AppendLine($"{indentStr}    Type: {img.type}");
            }
            else if (comp is Button btn)
            {
                sb.AppendLine($"{indentStr}    Interactable: {btn.interactable}");
                if (btn.targetGraphic != null)
                    sb.AppendLine($"{indentStr}    TargetGraphic: {btn.targetGraphic.name}");
            }
            else if (comp is Toggle toggle)
            {
                sb.AppendLine($"{indentStr}    IsOn: {toggle.isOn}");
                if (toggle.graphic != null)
                    sb.AppendLine($"{indentStr}    Graphic: {toggle.graphic.name}");
            }
            else if (comp is InputField input)
            {
                sb.AppendLine($"{indentStr}    Content Type: {input.contentType}");
                sb.AppendLine($"{indentStr}    Placeholder: {(input.placeholder != null ? input.placeholder.name : "None")}");
            }
            else if (comp is Slider slider)
            {
                sb.AppendLine($"{indentStr}    Min: {slider.minValue}, Max: {slider.maxValue}");
                sb.AppendLine($"{indentStr}    Value: {slider.value}");
                sb.AppendLine($"{indentStr}    Direction: {slider.direction}");
            }
            else if (comp is ScrollRect scroll)
            {
                sb.AppendLine($"{indentStr}    Horizontal: {scroll.horizontal}");
                sb.AppendLine($"{indentStr}    Vertical: {scroll.vertical}");
                if (scroll.content != null)
                    sb.AppendLine($"{indentStr}    Content: {scroll.content.name}");
            }
        }
    }
}