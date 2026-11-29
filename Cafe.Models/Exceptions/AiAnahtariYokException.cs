namespace Cafe.Models.Exceptions;

/// <summary>Gemini API anahtarı user-secrets'ta girilmemişken çağrı yapılmak istendiğinde fırlatılır.</summary>
public class AiAnahtariYokException : Exception
{
    public AiAnahtariYokException() : base("Gemini API anahtarı girilmemiş.")
    {
    }
}
