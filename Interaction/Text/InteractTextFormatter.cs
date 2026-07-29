using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.InputSystem;

public static class InteractTextFormatter
{
    private static readonly Regex timeRegex = new(@"\{time(?::([^}]+))?\}");
    private static readonly Regex inputRegex = new(@"\{input\}");
    
    public static string FormatInteractText(string text, InputActionReference input = null, float? time = 0)
    {
        if(time != null)
            text = FormatCooldown(text, (float)time);

        if(input != null)
            text = FormatInput(text, input);
        
        return text;
    }

    private static string FormatCooldown(string text, float time)
    {
         return timeRegex.Replace(
            text,
            match =>
            {
                string format = match.Groups[1].Success
                    ? match.Groups[1].Value
                    : "F0";

                if (format.StartsWith("F") && int.TryParse(format[1..], out int decimals))
                {
                    float multiplier = Mathf.Pow(10f, decimals);
                    time = Mathf.Ceil(time * multiplier) / multiplier;
                }

                return time.ToString(format);
            }            
        );
    }

    private static string FormatInput(string text, InputActionReference input)
    {
         return inputRegex.Replace(
            text,
            _ => InputToGlyphText(input)
        );
    }


    private static string InputToGlyphText(InputActionReference input)
    {
        string name = input.action.controls.FirstOrDefault().name;
        name = glyphAliases.ContainsKey(name) ? glyphAliases[name] : name;
        return $"<sprite name=\"{name}\">";
    }

    private static readonly Dictionary<string, string> glyphAliases = new()
    {
        ["leftButton"] = "ml",
        ["rightButton"] = "mr",

        ["escape"] = "esc",

        ["leftShift"] = "shift",
        ["rightShift"] = "shift",

        ["leftCtrl"] = "ctrl",
        ["rightCtrl"] = "ctrl",

        ["leftAlt"] = "alt",
        ["rightAlt"] = "alt",

    };
}
