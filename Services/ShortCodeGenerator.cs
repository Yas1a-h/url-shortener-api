namespace UrlShortener.Services;

public class ShortCodeGenerator
{
	private const string Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
	private readonly Random _random = new Random();
	public string Generate(int length = 6)
	{
		return new string(Enumerable.Repeat(Chars, length)
			.Select(s => s[_random.Next(s.Length)]).ToArray());
	}
}