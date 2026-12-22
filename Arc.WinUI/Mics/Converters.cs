// Copyright (c) All contributors. All rights reserved. Licensed under the MIT license.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

namespace Arc.WinUI.Converters;

/// <summary>
/// Converts booleans to visibility, inverting the result when a parameter is supplied.
/// </summary>
public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        var b = (value is true) != (parameter is not null); // Reverse conversion on any given parameter.
        return b ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        return (value is Visibility.Visible) != (parameter is not null); // Reverse conversion on any given parameter.
    }
}

/// <summary>
/// Negates boolean values, treating null and non-boolean values as false.
/// </summary>
public class InverseBoolConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        return value is not true;
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
    {
        return value is not true;
    }
}
