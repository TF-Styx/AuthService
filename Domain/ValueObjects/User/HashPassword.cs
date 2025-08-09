using Domain.Exceptions.Guard;

namespace Domain.ValueObjects.User
{
    public sealed record HashPassword
    {
        public string Value { get; }

        internal HashPassword(string value) { Value = value; }

        public static HashPassword Create(string value)
        {
            GuardException.Against.That(string.IsNullOrWhiteSpace(value), () => new ArgumentNullException($"Ошибка обработки пароля на стороне сервера!"));

            return new HashPassword(value);
        }

        public static implicit operator string(HashPassword hashPassword) => hashPassword.Value;
    }
}
