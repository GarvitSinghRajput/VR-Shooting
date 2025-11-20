using System;

public static class PrintButtonClickStatic
{
    public static event Action<string> onPrintButtonClick;

    public static void PrintButtonClick(string buttonName)
    {
        onPrintButtonClick?.Invoke(buttonName);
    }
    
}
