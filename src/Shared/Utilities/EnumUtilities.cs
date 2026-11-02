namespace Shared.Utilities;


public static class EnumUtilities
{
    public static string GetDescription<T>(this T value) where T : Enum
    {
        var fieldInfo = value.GetType().GetField(value.ToString());
        var descriptionAttribute = (System.ComponentModel.DescriptionAttribute?)Attribute.GetCustomAttribute(fieldInfo!, typeof(System.ComponentModel.DescriptionAttribute));
        return descriptionAttribute?.Description ?? value.ToString();
    }
}