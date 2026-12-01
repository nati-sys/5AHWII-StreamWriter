namespace StreamWriter.Web
{
    public class FailingDailyChallengeTextGenerator : IDailyChallengeTextGenerator
    {
        private readonly double _ratio;
        private readonly IDailyChallengeTextGenerator _inner;

        public FailingDailyChallengeTextGenerator(
            double ratio,
            IDailyChallengeTextGenerator inner)
        {
            ArgumentNullException.ThrowIfNull(inner);

            if (double.IsNaN(ratio) || double.IsInfinity(ratio) || ratio < 0 || ratio > 1)
            {
                throw new ArgumentOutOfRangeException(nameof(ratio), "Ratio must be between 0 and 1.");
            }

            _ratio = ratio;
            _inner = inner;
        }

        public async Task<string> GetText()
        {
            if (Random.Shared.NextDouble() < _ratio)
            {
                throw new InvalidOperationException(
                    "The text server is currently unreachable. Please try again later.");
            }

            return await _inner.GetText();
        }
    }
}
