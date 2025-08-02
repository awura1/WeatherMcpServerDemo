namespace WeatherMcpServerDemo;

/// <summary>
/// Паттерн Result
/// </summary>
/// <typeparam name="T">Тип результата</typeparam>
public class AppResult<T>
{
    /// <summary>
    /// Успешный ли запрос
    /// </summary>
    public bool IsSuccess { get; private init; }
    
    /// <summary>
    /// Ответ
    /// </summary>
    public T? Result { get; private init; }
    
    /// <summary>
    /// Текст ошибки
    /// </summary>
    public string? ErrorMessage { get; private init; }

    /// <summary>
    /// Запрос успешно прошел
    /// </summary>
    /// <param name="result">Результат запроса</param>
    /// <returns>Результат успешно выполненного запроса</returns>
    public static AppResult<T> Success(T result) => new() { Result = result, IsSuccess = true};
    
    /// <summary>
    /// Запрос не прошел
    /// </summary>
    /// <param name="error">Текст ошибки</param>
    /// <returns>Результат с текстом ошибки</returns>
    public static AppResult<T> Error(string? error) => new() { ErrorMessage = error, IsSuccess = false};
}