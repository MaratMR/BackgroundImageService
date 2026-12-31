using System;

namespace BackgroundImageService.Utils;

/// <summary>
/// Генератор случайных строк
/// </summary>
public static class RandomStringGenerator
{
    private const string CharsAndDigits = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
    private static readonly Random _random = new();

    /// <summary>
    /// Получить случайную строку
    /// </summary>
    /// <param name="length">Длина строки</param>
    /// <returns>Результативная строка</returns>
    public static string GetRandomString(int length)
    {
        var result = new char[length];

        for (var i = 0; i < length; i++)
        {
            var charIndex = _random.Next(0, CharsAndDigits.Length);
            result[i] = CharsAndDigits[charIndex];
        }

        return new string(result);
    }
}